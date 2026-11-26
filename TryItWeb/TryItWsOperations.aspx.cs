using System;
using System.Configuration;
using System.IO;
using System.Net;
using System.Web.Script.Serialization;

namespace TryItWeb
{
    public partial class TryItWsOperations : System.Web.UI.Page
    {
        // Shows the REST base address from Web.config on first load (object sender, EventArgs e), returns void.
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                AddressLiteral.Text = Server.HtmlEncode(RestBaseUrl() + "/WsOperations.svc/GetWsOperations");
        }

        // Calls Service 9 GetWsOperations with the entered WSDL URL and shows the results or the error (object sender, EventArgs e), returns void.
        protected void InvokeButton_Click(object sender, EventArgs e)
        {
            string wsdlUrl = WsdlUrlInput.Text.Trim();
            string inputError = InputCheck.UrlError(wsdlUrl);
            if (inputError != null)
            {
                OutputBox.Text = "Error: " + inputError;
                return;
            }

            string requestUrl = RestBaseUrl() + "/WsOperations.svc/GetWsOperations?wsdlUrl=" + Uri.EscapeDataString(wsdlUrl);

            try
            {
                var request = (HttpWebRequest)WebRequest.Create(requestUrl);
                request.Accept = "application/json";
                request.Method = "GET";

                using (var response = (HttpWebResponse)request.GetResponse())
                using (var reader = new StreamReader(response.GetResponseStream()))
                {
                    string json = reader.ReadToEnd();
                    var serializer = new JavaScriptSerializer();
                    string[] operations = serializer.Deserialize<string[]>(json);
                    OutputBox.Text = string.Join(Environment.NewLine, operations);
                }
            }
            catch (WebException webEx)
            {
                OutputBox.Text = ReadErrorBody(webEx);
            }
            catch (Exception ex)
            {
                OutputBox.Text = "Error: " + ex.Message;
            }
        }

        // Reads RestBaseUrl from Web.config, no parameters, returns it with no trailing slash (string).
        private static string RestBaseUrl()
        {
            return ConfigurationManager.AppSettings["RestBaseUrl"].TrimEnd('/');
        }

        // Reads the response body of a failed HTTP call (WebException) and returns it as a readable message (string).
        private static string ReadErrorBody(WebException webEx)
        {
            var response = webEx.Response as HttpWebResponse;
            if (response == null)
                return "Error: " + webEx.Message;

            string body;
            using (var reader = new StreamReader(response.GetResponseStream()))
                body = reader.ReadToEnd();

            try
            {
                string[] messages = new JavaScriptSerializer().Deserialize<string[]>(body);
                if (messages != null && messages.Length > 0)
                    return "Error: " + string.Join(" ", messages);
            }
            catch (ArgumentException)
            {
            }
            catch (InvalidOperationException)
            {
            }

            return "Error: HTTP " + (int)response.StatusCode + " " + response.StatusDescription;
        }
    }
}
