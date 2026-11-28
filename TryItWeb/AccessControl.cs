using System;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web.Hosting;
using System.Xml.Linq;
using HashLib;

namespace TryItWeb
{
    public static class AccessControl
    {
        private static readonly object FileLock = new object();
        private static readonly Regex UsernamePattern = new Regex("^[A-Za-z0-9_]{3,20}$");
        private const int MinPasswordLength = 6;

        // Returns the physical path of App_Data/Member.xml, no parameters (string).
        private static string MemberPath()
        {
            return HostingEnvironment.MapPath("~/App_Data/Member.xml");
        }

        // Returns the physical path of App_Data/Staff.xml, no parameters (string).
        private static string StaffPath()
        {
            return HostingEnvironment.MapPath("~/App_Data/Staff.xml");
        }

        // Creates App_Data, an empty Member.xml and Staff.xml if missing, and adds the TA staff account if it is not there, no parameters, returns void.
        public static void EnsureFiles()
        {
            lock (FileLock)
            {
                string memberPath = MemberPath();
                string staffPath = StaffPath();
                Directory.CreateDirectory(Path.GetDirectoryName(memberPath));

                if (!File.Exists(memberPath))
                    new XDocument(new XElement("Members")).Save(memberPath);
                if (!File.Exists(staffPath))
                    new XDocument(new XElement("StaffMembers")).Save(staffPath);

                XDocument staffDoc = XDocument.Load(staffPath);
                if (FindUser(staffDoc, "Staff", "TA") == null)
                {
                    AppendUser(staffDoc, "Staff", "TA", "Cse445!");
                    staffDoc.Save(staffPath);
                }
            }
        }

        // Adds a member with username (string) and password (string) to Member.xml, returns "" on success or an error message (string).
        public static string AddMember(string username, string password)
        {
            return AddUser(MemberPath(), "Member", username, password);
        }

        // Adds a staff account with username (string) and password (string) to Staff.xml, returns "" on success or an error message (string).
        public static string AddStaff(string username, string password)
        {
            return AddUser(StaffPath(), "Staff", username, password);
        }

        // Checks username (string) and password (string) against Member.xml, returns true if they match (bool).
        public static bool ValidateMember(string username, string password)
        {
            return ValidateUser(MemberPath(), "Member", username, password);
        }

        // Checks username (string) and password (string) against Staff.xml, returns true if they match (bool).
        public static bool ValidateStaff(string username, string password)
        {
            return ValidateUser(StaffPath(), "Staff", username, password);
        }

        // Lists the usernames stored in Member.xml, no parameters (string[]).
        public static string[] ListMembers()
        {
            return ListUsers(MemberPath(), "Member");
        }

        // Lists the usernames stored in Staff.xml, no parameters (string[]).
        public static string[] ListStaff()
        {
            return ListUsers(StaffPath(), "Staff");
        }

        // Looks up username (string) in Member.xml, returns { salt, hash } or null if not found (string[]).
        public static string[] GetMemberRecord(string username)
        {
            if (string.IsNullOrWhiteSpace(username))
                return null;
            lock (FileLock)
            {
                XElement user = FindUser(LoadDocument(MemberPath(), "Member"), "Member", username.Trim());
                if (user == null)
                    return null;
                return new string[] { (string)user.Element("Salt"), (string)user.Element("Hash") };
            }
        }

        // Returns an error message for an invalid username (string) or password (string), or "" if both are valid (string).
        private static string InputError(string username, string password)
        {
            if (username == null || !UsernamePattern.IsMatch(username))
                return "Username must be 3-20 letters, digits or underscores.";
            if (password == null || password.Length < MinPasswordLength)
                return "Password must be at least " + MinPasswordLength + " characters.";
            return "";
        }

        // Validates and appends a user to the file at path (string) using element name (string), username (string) and password (string), returns "" or an error message (string).
        private static string AddUser(string path, string elementName, string username, string password)
        {
            username = username == null ? null : username.Trim();
            string error = InputError(username, password);
            if (error != "")
                return error;

            lock (FileLock)
            {
                XDocument doc = LoadDocument(path, elementName);
                if (FindUser(doc, elementName, username) != null)
                    return "Username already exists.";
                AppendUser(doc, elementName, username, password);
                doc.Save(path);
                return "";
            }
        }

        // Verifies password (string) for username (string) in the file at path (string) with element name (string), returns true on a match (bool).
        private static bool ValidateUser(string path, string elementName, string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrEmpty(password))
                return false;

            string salt;
            string hash;
            lock (FileLock)
            {
                XElement user = FindUser(LoadDocument(path, elementName), elementName, username.Trim());
                if (user == null)
                    return false;
                salt = (string)user.Element("Salt");
                hash = (string)user.Element("Hash");
            }

            try
            {
                return PasswordHasher.VerifyPassword(password, salt, hash);
            }
            catch (ArgumentException)
            {
                return false;
            }
        }

        // Reads the usernames of all element name (string) entries in the file at path (string), returns them (string[]).
        private static string[] ListUsers(string path, string elementName)
        {
            lock (FileLock)
            {
                XDocument doc = LoadDocument(path, elementName);
                return doc.Root.Elements(elementName).Select(u => (string)u.Element("Username") ?? "").ToArray();
            }
        }

        // Loads the XML file at path (string), or an empty Members or StaffMembers document for element name (string) if it does not exist (XDocument).
        private static XDocument LoadDocument(string path, string elementName)
        {
            if (!File.Exists(path))
                return new XDocument(new XElement(elementName == "Member" ? "Members" : "StaffMembers"));
            return XDocument.Load(path);
        }

        // Finds the element name (string) entry whose Username matches username (string) ignoring case in doc (XDocument), returns it or null (XElement).
        private static XElement FindUser(XDocument doc, string elementName, string username)
        {
            return doc.Root.Elements(elementName).FirstOrDefault(u =>
                string.Equals((string)u.Element("Username"), username, StringComparison.OrdinalIgnoreCase));
        }

        // Appends an element name (string) entry with username (string) and the salt and hash of password (string) to doc (XDocument), returns void.
        private static void AppendUser(XDocument doc, string elementName, string username, string password)
        {
            string salt = PasswordHasher.GenerateSalt();
            string hash = PasswordHasher.HashPassword(password, salt);
            doc.Root.Add(new XElement(elementName,
                new XElement("Username", username),
                new XElement("Salt", salt),
                new XElement("Hash", hash)));
        }
    }
}
