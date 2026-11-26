using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace WebServiceExplorer.Wsdl
{
    public class WsdlParseException : Exception
    {
        // Creates the exception with a user-safe message (string), returns the new WsdlParseException.
        public WsdlParseException(string message) : base(message) { }

        // Creates the exception with a user-readable message (string) and the original error (Exception), returns the new WsdlParseException.
        public WsdlParseException(string message, Exception inner) : base(message, inner) { }
    }

    public class WsdlParser
    {
        private static readonly XNamespace WsdlNs = "http://schemas.xmlsoap.org/wsdl/";
        private static readonly XNamespace XsdNs = "http://www.w3.org/2001/XMLSchema";
        private const string Wsdl2Namespace = "http://www.w3.org/ns/wsdl";

        private const int MaxDocuments = 25;
        private const int MaxBytes = 5 * 1024 * 1024;
        private const int TimeoutMilliseconds = 15000;
        private const int MaxDepth = 5;

        private readonly Func<Uri, string> _fetch;

        // Creates a parser that downloads documents over HTTP/HTTPS, no parameters, returns the new WsdlParser.
        public WsdlParser() : this(DownloadText) { }

        // Creates a parser that gets document text from fetch (Func<Uri,string>), used for tests, returns the new WsdlParser.
        public WsdlParser(Func<Uri, string> fetch)
        {
            if (fetch == null) throw new ArgumentNullException("fetch");
            _fetch = fetch;
        }

        // Reads the WSDL 1.1 file at wsdlUrl (string, http/https) and returns its operations as List<WsdlOperation>; throws WsdlParseException on failure.
        public List<WsdlOperation> GetOperations(string wsdlUrl)
        {
            Uri rootUri = ToHttpUri(wsdlUrl);

            var docs = new List<XDocument>();
            var visited = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            LoadDocument(rootUri, docs, visited);

            return new WsdlIndex(docs).BuildOperations();
        }

        // Checks that wsdlUrl (string) is an absolute http/https URL and returns it (Uri); throws WsdlParseException otherwise.
        private static Uri ToHttpUri(string wsdlUrl)
        {
            if (string.IsNullOrWhiteSpace(wsdlUrl))
                throw new WsdlParseException("The WSDL address is empty.");

            Uri uri;
            if (!Uri.TryCreate(wsdlUrl.Trim(), UriKind.Absolute, out uri) ||
                (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
                throw new WsdlParseException("The WSDL address must be a full http:// or https:// URL.");

            return uri;
        }

        // Downloads the document at uri (Uri) plus every WSDL/XSD file it imports, adds them to docs (List<XDocument>) and tracks visited (HashSet<string>), returns void; imports that cannot be fetched are skipped.
        private void LoadDocument(Uri uri, List<XDocument> docs, HashSet<string> visited)
        {
            string key = uri.AbsoluteUri;
            int hash = key.IndexOf('#');
            if (hash >= 0) key = key.Substring(0, hash);
            if (!visited.Add(key)) return;

            if (docs.Count >= MaxDocuments)
                throw new WsdlParseException("The WSDL imports more than " + MaxDocuments + " documents; stopping.");

            XDocument doc = ParseXml(_fetch(uri), uri.AbsoluteUri);
            docs.Add(doc);
            if (doc.Root == null) return;

            var links = new List<string>();
            foreach (XElement e in doc.Root.DescendantsAndSelf())
            {
                if (e.Name == WsdlNs + "import")
                    links.Add((string)e.Attribute("location"));
                else if (e.Name == XsdNs + "import" || e.Name == XsdNs + "include")
                    links.Add((string)e.Attribute("schemaLocation"));
            }

            foreach (string link in links)
            {
                if (string.IsNullOrWhiteSpace(link)) continue;

                Uri next;
                if (!Uri.TryCreate(uri, link, out next)) continue;
                if (next.Scheme != Uri.UriSchemeHttp && next.Scheme != Uri.UriSchemeHttps) continue;

                try
                {
                    LoadDocument(next, docs, visited);
                }
                catch (WsdlParseException)
                {
                }
            }
        }

        // Downloads the document at uri (Uri) with a timeout and a size limit and returns its text (string).
        private static string DownloadText(Uri uri)
        {
            try
            {
                var request = (HttpWebRequest)WebRequest.Create(uri);
                request.Timeout = TimeoutMilliseconds;
                request.ReadWriteTimeout = TimeoutMilliseconds;
                request.UserAgent = "WebServiceExplorer/1.0";
                request.Accept = "text/xml, application/xml, application/wsdl+xml, */*";

                using (WebResponse response = request.GetResponse())
                using (Stream stream = response.GetResponseStream())
                {
                    var buffer = new MemoryStream();
                    var chunk = new byte[8192];
                    int read;
                    while ((read = stream.Read(chunk, 0, chunk.Length)) > 0)
                    {
                        buffer.Write(chunk, 0, read);
                        if (buffer.Length > MaxBytes)
                            throw new WsdlParseException("The document at " + uri + " is larger than " + (MaxBytes / 1024 / 1024) + " MB.");
                    }

                    buffer.Position = 0;
                    using (var reader = new StreamReader(buffer, Encoding.UTF8, true))
                        return reader.ReadToEnd();
                }
            }
            catch (WebException ex)
            {
                throw new WsdlParseException("Could not download " + uri + ": " + ex.Message, ex);
            }
            catch (IOException ex)
            {
                throw new WsdlParseException("Could not read " + uri + ": " + ex.Message, ex);
            }
        }

        // Parses text (string) with DTD processing disabled, naming source (string) in error messages, returns the document (XDocument).
        private static XDocument ParseXml(string text, string source)
        {
            if (string.IsNullOrWhiteSpace(text))
                throw new WsdlParseException("The document at " + source + " is empty.");

            string start = text.TrimStart('﻿', ' ', '\t', '\r', '\n');
            if (start.StartsWith("<!DOCTYPE html", StringComparison.OrdinalIgnoreCase) ||
                start.StartsWith("<html", StringComparison.OrdinalIgnoreCase))
                throw new WsdlParseException("The address " + source + " returned a web page, not a WSDL document.");

            var settings = new XmlReaderSettings();
            settings.DtdProcessing = DtdProcessing.Prohibit;
            settings.XmlResolver = null;

            try
            {
                using (var stringReader = new StringReader(text.TrimStart('﻿', ' ', '\t', '\r', '\n')))
                using (XmlReader xmlReader = XmlReader.Create(stringReader, settings))
                {
                    return XDocument.Load(xmlReader);
                }
            }
            catch (XmlException ex)
            {
                throw new WsdlParseException("The document at " + source + " is not valid XML: " + ex.Message, ex);
            }
        }

        private sealed class WsdlIndex
        {
            private readonly Dictionary<string, XElement> _messages = new Dictionary<string, XElement>();
            private readonly List<XElement> _portTypes = new List<XElement>();
            private readonly Dictionary<string, XElement> _elements = new Dictionary<string, XElement>();
            private readonly Dictionary<string, XElement> _types = new Dictionary<string, XElement>();

            // Indexes the messages, portTypes, schema elements and schema types found in docs (List<XDocument>), returns the new WsdlIndex; throws if the first document is not WSDL 1.1.
            public WsdlIndex(List<XDocument> docs)
            {
                XElement root = docs[0].Root;
                if (root == null)
                    throw new WsdlParseException("The WSDL document is empty.");
                if (root.Name.NamespaceName == Wsdl2Namespace)
                    throw new WsdlParseException("WSDL 2.0 is not supported. Use the address of a WSDL 1.1 document.");
                if (root.Name != WsdlNs + "definitions")
                    throw new WsdlParseException("The address did not return a WSDL 1.1 document (no 'definitions' element at the top).");

                foreach (XDocument doc in docs)
                {
                    if (doc.Root == null) continue;

                    if (doc.Root.Name == WsdlNs + "definitions")
                    {
                        string wsdlTns = (string)doc.Root.Attribute("targetNamespace") ?? "";
                        foreach (XElement message in doc.Root.Elements(WsdlNs + "message"))
                        {
                            string messageName = (string)message.Attribute("name");
                            if (messageName != null) _messages[Key(wsdlTns, messageName)] = message;
                        }
                        _portTypes.AddRange(doc.Root.Elements(WsdlNs + "portType"));
                    }

                    foreach (XElement schema in doc.Root.DescendantsAndSelf(XsdNs + "schema"))
                    {
                        string schemaTns = (string)schema.Attribute("targetNamespace") ?? "";
                        foreach (XElement child in schema.Elements())
                        {
                            string childName = (string)child.Attribute("name");
                            if (childName == null) continue;

                            if (child.Name == XsdNs + "element")
                                _elements[Key(schemaTns, childName)] = child;
                            else if (child.Name == XsdNs + "complexType" || child.Name == XsdNs + "simpleType")
                                _types[Key(schemaTns, childName)] = child;
                        }
                    }
                }
            }

            // Builds the operation list from the portTypes, no parameters, returns List<WsdlOperation>; uses the first portType that declares each name and keeps overloads inside one portType.
            public List<WsdlOperation> BuildOperations()
            {
                var result = new List<WsdlOperation>();
                var seenNames = new HashSet<string>();

                foreach (XElement portType in _portTypes)
                {
                    var fromThisPortType = new List<WsdlOperation>();

                    foreach (XElement op in portType.Elements(WsdlNs + "operation"))
                    {
                        string name = (string)op.Attribute("name");
                        if (name == null || seenNames.Contains(name)) continue;

                        var operation = new WsdlOperation();
                        operation.Name = name;

                        XElement input = op.Element(WsdlNs + "input");
                        XElement output = op.Element(WsdlNs + "output");

                        if (input != null)
                            operation.Parameters = ResolveParts(input, name, false);

                        List<WsdlParameter> returned = output != null
                            ? ResolveParts(output, name, true)
                            : new List<WsdlParameter>();

                        if (returned.Count == 0)
                            operation.ReturnType = "void";
                        else if (returned.Count == 1)
                            operation.ReturnType = returned[0].Type;
                        else
                            operation.ReturnType = "(" + string.Join(", ", returned.Select(r => r.Type)) + ")";

                        fromThisPortType.Add(operation);
                    }

                    foreach (WsdlOperation o in fromThisPortType) seenNames.Add(o.Name);
                    result.AddRange(fromThisPortType);
                }

                if (result.Count == 0)
                    throw new WsdlParseException("No operations were found in the WSDL (no portType with operations).");

                return result;
            }

            // Turns the message of io (XElement) for operation opName (string), output if isOutput (bool), into a parameter list (List<WsdlParameter>), opening wrapped document/literal elements.
            private List<WsdlParameter> ResolveParts(XElement io, string opName, bool isOutput)
            {
                var list = new List<WsdlParameter>();

                string messageQName = (string)io.Attribute("message");
                string messageKey = ResolveQName(io, messageQName);
                XElement message;
                if (messageKey == null || !_messages.TryGetValue(messageKey, out message))
                    throw new WsdlParseException("Operation '" + opName + "' uses a message that is not defined in the WSDL (" + messageQName + ").");

                foreach (XElement part in message.Elements(WsdlNs + "part"))
                {
                    string partName = (string)part.Attribute("name") ?? "";
                    string elementQName = (string)part.Attribute("element");
                    string typeQName = (string)part.Attribute("type");

                    if (elementQName != null)
                    {
                        string elementKey = ResolveQName(part, elementQName);
                        XElement element;
                        if (!_elements.TryGetValue(elementKey, out element))
                        {
                            list.Add(new WsdlParameter { Name = partName, Type = LocalName(elementKey) });
                            continue;
                        }

                        string wrapperName = isOutput ? opName + "Response" : opName;
                        if (LocalName(elementKey) == wrapperName)
                            list.AddRange(ParametersOfWrapper(element));
                        else
                            list.Add(new WsdlParameter { Name = partName, Type = BaseTypeName(element, 0) });
                    }
                    else if (typeQName != null)
                    {
                        list.Add(new WsdlParameter { Name = partName, Type = TypeDisplay(ResolveQName(part, typeQName), 0) });
                    }
                }

                return list;
            }

            // Lists the child elements of wrapper (XElement) as parameters, returns List<WsdlParameter>.
            private List<WsdlParameter> ParametersOfWrapper(XElement wrapper)
            {
                var list = new List<WsdlParameter>();

                XElement complexType = wrapper.Element(XsdNs + "complexType");
                if (complexType == null)
                {
                    string typeQName = (string)wrapper.Attribute("type");
                    string typeKey = ResolveQName(wrapper, typeQName);
                    XElement named;
                    if (typeKey != null && _types.TryGetValue(typeKey, out named) && named.Name == XsdNs + "complexType")
                    {
                        complexType = named;
                    }
                    else
                    {
                        list.Add(new WsdlParameter { Name = ElementName(wrapper), Type = BaseTypeName(wrapper, 0) });
                        return list;
                    }
                }

                foreach (XElement child in ChildElements(complexType))
                    list.Add(new WsdlParameter { Name = ElementName(child), Type = ElementTypeName(child, 0) });

                return list;
            }

            // Returns the element declarations inside the sequence, all or choice of complexType (XElement), returns List<XElement>.
            private static List<XElement> ChildElements(XElement complexType)
            {
                XElement container = complexType;
                XElement content = complexType.Element(XsdNs + "complexContent");
                if (content != null)
                    container = content.Elements().FirstOrDefault() ?? complexType;

                XElement group = container.Elements().FirstOrDefault(e =>
                    e.Name == XsdNs + "sequence" || e.Name == XsdNs + "all" || e.Name == XsdNs + "choice");

                return group == null
                    ? new List<XElement>()
                    : group.Elements(XsdNs + "element").ToList();
            }

            // Returns the short type name of element (XElement) at nesting depth (int), adding "[]" when it can repeat (string).
            private string ElementTypeName(XElement element, int depth)
            {
                string name = BaseTypeName(element, depth);
                return IsRepeating(element) ? name + "[]" : name;
            }

            // Returns the short type name of element (XElement) at nesting depth (int), ignoring maxOccurs (string).
            private string BaseTypeName(XElement element, int depth)
            {
                string typeQName = (string)element.Attribute("type");
                if (typeQName != null)
                    return TypeDisplay(ResolveQName(element, typeQName), depth);

                string refQName = (string)element.Attribute("ref");
                if (refQName != null)
                {
                    string refKey = ResolveQName(element, refQName);
                    XElement target;
                    if (depth < MaxDepth && _elements.TryGetValue(refKey, out target))
                        return BaseTypeName(target, depth + 1);
                    return LocalName(refKey);
                }

                XElement simple = element.Element(XsdNs + "simpleType");
                if (simple != null)
                {
                    XElement restriction = simple.Element(XsdNs + "restriction");
                    string baseQName = restriction == null ? null : (string)restriction.Attribute("base");
                    return baseQName == null ? "string" : LocalName(ResolveQName(restriction, baseQName));
                }

                if (element.Element(XsdNs + "complexType") != null)
                    return (string)element.Attribute("name") ?? "complexType";

                return "anyType";
            }

            // Returns the display name of the schema type typeKey (string) at nesting depth (int); array wrappers such as ArrayOfstring show as "string[]" (string).
            private string TypeDisplay(string typeKey, int depth)
            {
                XElement type;
                if (depth < MaxDepth && typeKey != null && _types.TryGetValue(typeKey, out type) && type.Name == XsdNs + "complexType")
                {
                    List<XElement> children = ChildElements(type);
                    if (children.Count == 1 && IsRepeating(children[0]))
                        return ElementTypeName(children[0], depth + 1);
                }
                return LocalName(typeKey);
            }

            // Returns true when the maxOccurs of element (XElement) allows more than one occurrence (bool).
            private static bool IsRepeating(XElement element)
            {
                string max = (string)element.Attribute("maxOccurs");
                if (max == null) return false;
                if (max == "unbounded") return true;
                int n;
                return int.TryParse(max, out n) && n > 1;
            }

            // Returns the name of element (XElement), following "ref" when it has no name (string).
            private static string ElementName(XElement element)
            {
                string name = (string)element.Attribute("name");
                if (name != null) return name;

                string refQName = (string)element.Attribute("ref");
                return refQName == null ? "" : LocalName(ResolveQName(element, refQName));
            }

            // Builds the lookup key "{namespace}name" from ns (string) and local (string), returns the key (string).
            private static string Key(string ns, string local)
            {
                return "{" + ns + "}" + local;
            }

            // Returns the part of key (string) after the namespace, for example "int" from "{urn:x}int" (string).
            private static string LocalName(string key)
            {
                if (key == null) return "";
                int close = key.IndexOf('}');
                return close < 0 ? key : key.Substring(close + 1);
            }

            // Converts qname (string) such as "tns:GetData" into a "{namespace}name" key using the namespaces in scope at context (XElement), returns the key (string).
            private static string ResolveQName(XElement context, string qname)
            {
                if (string.IsNullOrEmpty(qname)) return null;

                string prefix = "";
                string local = qname.Trim();
                int colon = local.IndexOf(':');
                if (colon >= 0)
                {
                    prefix = local.Substring(0, colon);
                    local = local.Substring(colon + 1);
                }

                XNamespace ns = prefix.Length == 0
                    ? context.GetDefaultNamespace()
                    : context.GetNamespaceOfPrefix(prefix);

                return Key(ns == null ? "" : ns.NamespaceName, local);
            }
        }
    }
}
