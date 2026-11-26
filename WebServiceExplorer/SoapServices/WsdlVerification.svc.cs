using System;
using System.Collections.Generic;
using System.Data;
using System.EnterpriseServices;
using System.IO;
using System.Linq;
using System.Net;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace SoapServices
{
    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the class name "Service1" in code, svc and config file together.
    // NOTE: In order to launch WCF Test Client for testing this service, please select Service1.svc or Service1.svc.cs at the Solution Explorer and start debugging.
    public class WsdlVerification : IWsdlVerification
    {
        private const int max_size = 2 * 1024 * 1024; //only allow size of 2MB
        private const int timeout_length = 8000;    //8 seconds in milliseconds
        private const string wsdl11Ns = "http://schemas.xmlsoap.org/wsdl/";
        private const string wsdl20Ns = "http://www.w3.org/ns/wsdl";
        public bool verify_wsdl_url(string url)
        {
            Uri uri;
            //check to see if valid http/https address
            if(string.IsNullOrWhiteSpace(url) || 
                !Uri.TryCreate(url.Trim(), UriKind.Absolute, out uri) ||
                (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
            {
                return false;
            }
            try
            {
                //download doc with a timeout
                var request = (HttpWebRequest)WebRequest.Create(uri);
                request.Method = "GET";
                request.Timeout = timeout_length;
                request.ReadWriteTimeout = timeout_length;

                using (var response = (HttpWebResponse)request.GetResponse())
                using (var stream = response.GetResponseStream())
                using (var buffer = new MemoryStream())
                {
                    //copy max_size + 1 to check for oversized files
                    var chunk = new byte[8192];
                    int read;
                    while ((read = stream.Read(chunk, 0, chunk.Length)) > 0)
                    {
                        buffer.Write(chunk, 0, read);
                        //check if buffer is bigger than size
                        if (buffer.Length > max_size) return false;
                    }
                    buffer.Position = 0;

                    //parse as a XML file; no DTDs to prevent XXE attacks
                    var settings = new XmlReaderSettings
                    {
                        DtdProcessing = DtdProcessing.Prohibit,
                        XmlResolver = null
                    };
                    using (var reader = XmlReader.Create(buffer, settings))
                    {
                        XElement root = XDocument.Load(reader).Root;
                        //return false as an error, possibly error
                        if(root == null)
                        {
                            Console.WriteLine("root is null");
                            return false;
                        }

                        bool iswsdl11 = root.Name.Namespace == wsdl11Ns && root.Name.LocalName == "definitions";
                        bool iswsdl20 = root.Name.Namespace == wsdl20Ns && root.Name.LocalName == "description";

                        //checks the root node name of xml to see if it matches with expected name
                        return iswsdl11 || iswsdl20;
                    }
                }
                        
                        
                        
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error caught: " + ex.ToString());
                return false;

            }
        }

    }
}
