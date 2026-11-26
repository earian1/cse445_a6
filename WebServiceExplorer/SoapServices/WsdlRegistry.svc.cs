using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.ServiceModel;
using System.Web.Hosting;
using System.Xml;
using System.Xml.Linq;
using WebServiceExplorer.Wsdl;

namespace SoapServices
{
    public class WsdlRegistry : IWsdlRegistry
    {
        private static readonly object FileLock = new object();

        // Parses wsdlUrl (string), stores its first snapshot and returns a confirmation message (string); says to use RefreshService if already saved.
        public string AddService(string wsdlUrl)
        {
            string url = RequireUrl(wsdlUrl);

            lock (FileLock)
            {
                XDocument doc = LoadOrCreateDocument();
                if (FindServiceElement(doc, url) != null)
                    return "The service at " + url + " is already saved. Use RefreshService to check for changes.";
            }

            List<WsdlOperation> operations = ParseOperations(url);

            lock (FileLock)
            {
                XDocument doc = LoadOrCreateDocument();
                if (FindServiceElement(doc, url) != null)
                    return "The service at " + url + " is already saved. Use RefreshService to check for changes.";

                var serviceElement = new XElement("service", new XAttribute("url", url));
                serviceElement.Add(BuildSnapshotElement(operations));
                doc.Root.Add(serviceElement);
                SaveDocument(doc);

                return "Saved " + url + " with " + operations.Count + " operation(s).";
            }
        }

        // Returns the WSDL addresses of every saved service (string[]).
        public string[] ListServices()
        {
            lock (FileLock)
            {
                XDocument doc = LoadOrCreateDocument();
                return doc.Root.Elements("service")
                    .Select(e => (string)e.Attribute("url"))
                    .ToArray();
            }
        }

        // Returns one line per saved snapshot of wsdlUrl (string) with its timestamp, operation count and changes versus the previous snapshot (string[]).
        public string[] GetHistory(string wsdlUrl)
        {
            string url = RequireUrl(wsdlUrl);

            lock (FileLock)
            {
                XDocument doc = LoadOrCreateDocument();
                XElement service = FindServiceElement(doc, url);
                if (service == null)
                    throw new FaultException("No saved service matches " + url + ".");

                List<XElement> snapshots = service.Elements("snapshot").ToList();
                var lines = new List<string>();
                Dictionary<string, string> previous = null;

                foreach (XElement snapshot in snapshots)
                {
                    Dictionary<string, string> current = OperationsOf(snapshot);
                    string time = (string)snapshot.Attribute("time");
                    string summary = previous == null
                        ? "Initial snapshot"
                        : SummaryLine(previous, current);

                    lines.Add(time + " - " + current.Count + " operation(s) - " + summary);
                    previous = current;
                }

                return lines.ToArray();
            }
        }

        // Returns "wsdlUrl -> signature" for every operation in each service's latest snapshot whose name contains keyword (string), case-insensitive (string[]).
        public string[] SearchByOperation(string keyword)
        {
            string term = RequireKeyword(keyword);

            lock (FileLock)
            {
                XDocument doc = LoadOrCreateDocument();
                var results = new List<string>();

                foreach (XElement service in doc.Root.Elements("service"))
                {
                    string url = (string)service.Attribute("url");
                    XElement latest = service.Elements("snapshot").LastOrDefault();
                    if (latest == null) continue;

                    foreach (XElement operation in latest.Elements("operation"))
                    {
                        string name = (string)operation.Attribute("name");
                        if (name != null && name.IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0)
                            results.Add(url + " -> " + (string)operation.Attribute("signature"));
                    }
                }

                return results.ToArray();
            }
        }

        // Re-parses wsdlUrl (string), compares it to the latest snapshot and returns an Added/Removed/Changed report (string); appends a snapshot unless there were no changes.
        public string RefreshService(string wsdlUrl)
        {
            string url = RequireUrl(wsdlUrl);
            Dictionary<string, string> previous;

            lock (FileLock)
            {
                XDocument doc = LoadOrCreateDocument();
                XElement service = FindServiceElement(doc, url);
                if (service == null)
                    throw new FaultException("No saved service matches " + url + ". Use AddService first.");

                XElement latest = service.Elements("snapshot").LastOrDefault();
                previous = latest == null ? new Dictionary<string, string>() : OperationsOf(latest);
            }

            List<WsdlOperation> operations = ParseOperations(url);
            Dictionary<string, string> current = operations.ToDictionary(o => o.Name, o => o.ToDisplayString());

            List<string> added, removed, changed;
            ComputeDiff(previous, current, out added, out removed, out changed);

            if (added.Count == 0 && removed.Count == 0 && changed.Count == 0)
                return "No changes";

            lock (FileLock)
            {
                XDocument doc = LoadOrCreateDocument();
                XElement service = FindServiceElement(doc, url);
                if (service == null)
                    throw new FaultException("No saved service matches " + url + ". Use AddService first.");

                service.Add(BuildSnapshotElement(operations));
                SaveDocument(doc);
            }

            var lines = new List<string>();
            if (added.Count > 0) lines.Add("Added: " + string.Join(", ", added));
            if (removed.Count > 0) lines.Add("Removed: " + string.Join(", ", removed));
            if (changed.Count > 0) lines.Add("Changed: " + string.Join(", ", changed));
            return string.Join("\n", lines);
        }

        // Removes the saved service at wsdlUrl (string) and returns true if it was found, false otherwise (bool).
        public bool RemoveService(string wsdlUrl)
        {
            string url = RequireUrl(wsdlUrl);

            lock (FileLock)
            {
                XDocument doc = LoadOrCreateDocument();
                XElement service = FindServiceElement(doc, url);
                if (service == null) return false;

                service.Remove();
                SaveDocument(doc);
                return true;
            }
        }

        // Checks that wsdlUrl (string) is not empty and returns it trimmed (string); throws FaultException otherwise.
        private static string RequireUrl(string wsdlUrl)
        {
            if (string.IsNullOrWhiteSpace(wsdlUrl))
                throw new FaultException("The WSDL address is empty.");
            return wsdlUrl.Trim();
        }

        // Checks that keyword (string) is not empty and returns it trimmed (string); throws FaultException otherwise.
        private static string RequireKeyword(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                throw new FaultException("The search keyword is empty.");
            return keyword.Trim();
        }

        // Parses url (string) with WsdlParser and returns its operations (List<WsdlOperation>); turns a parser failure into a FaultException.
        private static List<WsdlOperation> ParseOperations(string url)
        {
            try
            {
                return new WsdlParser().GetOperations(url);
            }
            catch (WsdlParseException ex)
            {
                throw new FaultException(ex.Message);
            }
        }

        // Finds the <service> element in doc (XDocument) whose url attribute matches url (string) case-insensitively, returns it (XElement) or null if not found.
        private static XElement FindServiceElement(XDocument doc, string url)
        {
            return doc.Root.Elements("service").FirstOrDefault(e =>
                string.Equals(((string)e.Attribute("url") ?? "").Trim(), url, StringComparison.OrdinalIgnoreCase));
        }

        // Builds a <snapshot> element with the current UTC time and one <operation> child per entry in operations (List<WsdlOperation>), returns it (XElement).
        private static XElement BuildSnapshotElement(List<WsdlOperation> operations)
        {
            var snapshot = new XElement("snapshot", new XAttribute("time", DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ")));
            foreach (WsdlOperation operation in operations)
            {
                snapshot.Add(new XElement("operation",
                    new XAttribute("name", operation.Name),
                    new XAttribute("signature", operation.ToDisplayString())));
            }
            return snapshot;
        }

        // Reads the <operation> children of snapshot (XElement) into a name-to-signature map (Dictionary<string,string>).
        private static Dictionary<string, string> OperationsOf(XElement snapshot)
        {
            return snapshot.Elements("operation")
                .ToDictionary(e => (string)e.Attribute("name"), e => (string)e.Attribute("signature"));
        }

        // Compares previous and current operation maps (Dictionary<string,string>) and fills the out lists added, removed and changed (List<string>), returns void.
        private static void ComputeDiff(Dictionary<string, string> previous, Dictionary<string, string> current,
            out List<string> added, out List<string> removed, out List<string> changed)
        {
            added = current.Keys.Where(k => !previous.ContainsKey(k)).OrderBy(k => k).ToList();
            removed = previous.Keys.Where(k => !current.ContainsKey(k)).OrderBy(k => k).ToList();
            changed = current.Keys.Where(k => previous.ContainsKey(k) && previous[k] != current[k]).OrderBy(k => k).ToList();
        }

        // Builds a single-line Added/Removed/Changed summary from previous and current operation maps (Dictionary<string,string>), returns it (string).
        private static string SummaryLine(Dictionary<string, string> previous, Dictionary<string, string> current)
        {
            List<string> added, removed, changed;
            ComputeDiff(previous, current, out added, out removed, out changed);

            if (added.Count == 0 && removed.Count == 0 && changed.Count == 0)
                return "No changes";

            var parts = new List<string>();
            if (added.Count > 0) parts.Add("Added: " + string.Join(", ", added));
            if (removed.Count > 0) parts.Add("Removed: " + string.Join(", ", removed));
            if (changed.Count > 0) parts.Add("Changed: " + string.Join(", ", changed));
            return string.Join("; ", parts);
        }

        // Returns the full path of App_Data/registry.xml, no parameters (string).
        private static string RegistryPath()
        {
            return HostingEnvironment.MapPath("~/App_Data/registry.xml");
        }

        // Loads the registry document from disk, no parameters, creating an empty one if missing, returns it (XDocument); throws FaultException if it cannot be read or created.
        private static XDocument LoadOrCreateDocument()
        {
            string path = RegistryPath();
            try
            {
                string directory = Path.GetDirectoryName(path);
                if (!Directory.Exists(directory))
                    Directory.CreateDirectory(directory);

                if (!File.Exists(path))
                {
                    var empty = new XDocument(new XElement("registry"));
                    empty.Save(path);
                    return empty;
                }

                return XDocument.Load(path);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is XmlException)
            {
                throw new FaultException("The registry file App_Data/registry.xml could not be read or created: " + ex.Message);
            }
        }

        // Saves doc (XDocument) to App_Data/registry.xml (void); throws FaultException if the file cannot be written.
        private static void SaveDocument(XDocument doc)
        {
            try
            {
                doc.Save(RegistryPath());
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                throw new FaultException("The registry file App_Data/registry.xml could not be saved: " + ex.Message);
            }
        }
    }
}
