using System;
using System.Collections.Generic;
using System.ServiceModel;
using System.Text;
using TryItWeb.WsHashRef;

namespace TryItWeb
{
    public partial class TryItWsHash : System.Web.UI.Page
    {
        // Shows the SOAP endpoint address from the generated client on first load (object sender, EventArgs e), returns void.
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                var client = new WsHashServiceClient();
                AddressLiteral.Text = Server.HtmlEncode(client.Endpoint.Address.Uri.ToString());
            }
        }

        // Calls Service 10 WsHashOperations with the entered WSDL URL and shows the result dictionary or the error (object sender, EventArgs e), returns void.
        protected void InvokeButton_Click(object sender, EventArgs e)
        {
            string wsdlUrl = WsdlUrlInput.Text.Trim();
            string inputError = InputCheck.UrlError(wsdlUrl);
            if (inputError != null)
            {
                OutputLiteral.Text = "<div class=\"error\">" + Server.HtmlEncode(inputError) + "</div>";
                return;
            }

            var client = new WsHashServiceClient();

            try
            {
                Dictionary<string, string> operations = client.WsHashOperations(wsdlUrl);
                OutputLiteral.Text = BuildTable(operations);
                client.Close();
            }
            catch (FaultException faultEx)
            {
                OutputLiteral.Text = "<div class=\"error\">" + Server.HtmlEncode(faultEx.Message) + "</div>";
                client.Abort();
            }
            catch (Exception ex)
            {
                OutputLiteral.Text = "<div class=\"error\">" + Server.HtmlEncode(ex.Message) + "</div>";
                client.Abort();
            }
        }

        // Builds an HTML table from operations (IDictionary<string,string>) of operation name to signature, returns the HTML (string).
        private string BuildTable(IDictionary<string, string> operations)
        {
            var sb = new StringBuilder();
            sb.Append("<table class=\"result-table\"><tr><th>Operation</th><th>Return type, parameter types</th></tr>");
            foreach (KeyValuePair<string, string> pair in operations)
            {
                sb.Append("<tr><td>").Append(Server.HtmlEncode(pair.Key)).Append("</td><td>")
                  .Append(Server.HtmlEncode(pair.Value)).Append("</td></tr>");
            }
            sb.Append("</table>");
            return sb.ToString();
        }
    }
}
