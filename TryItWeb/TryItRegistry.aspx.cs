using System;
using System.ServiceModel;
using TryItWeb.RegistryRef;

namespace TryItWeb
{
    public partial class TryItRegistry : System.Web.UI.Page
    {
        // Shows the SOAP endpoint address from the generated client in every section on first load (object sender, EventArgs e), returns void.
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                var client = new WsdlRegistryClient();
                string address = Server.HtmlEncode(client.Endpoint.Address.Uri.ToString());
                AddAddressLiteral.Text = address;
                ListAddressLiteral.Text = address;
                HistoryAddressLiteral.Text = address;
                SearchAddressLiteral.Text = address;
                RefreshAddressLiteral.Text = address;
                RemoveAddressLiteral.Text = address;
            }
        }

        // Calls AddService with the entered WSDL URL and shows the confirmation or the error (object sender, EventArgs e), returns void.
        protected void AddButton_Click(object sender, EventArgs e)
        {
            string inputError = InputCheck.UrlError(AddUrlInput.Text);
            if (inputError != null) { AddOutputBox.Text = "Error: " + inputError; return; }

            var client = new WsdlRegistryClient();
            try
            {
                AddOutputBox.Text = client.AddService(AddUrlInput.Text.Trim());
                client.Close();
            }
            catch (FaultException faultEx)
            {
                AddOutputBox.Text = "Error: " + faultEx.Message;
                client.Abort();
            }
            catch (Exception ex)
            {
                AddOutputBox.Text = "Error: " + ex.Message;
                client.Abort();
            }
        }

        // Calls ListServices and shows the saved WSDL addresses or the error (object sender, EventArgs e), returns void.
        protected void ListButton_Click(object sender, EventArgs e)
        {
            var client = new WsdlRegistryClient();
            try
            {
                string[] services = client.ListServices();
                ListOutputBox.Text = string.Join(Environment.NewLine, services);
                client.Close();
            }
            catch (FaultException faultEx)
            {
                ListOutputBox.Text = "Error: " + faultEx.Message;
                client.Abort();
            }
            catch (Exception ex)
            {
                ListOutputBox.Text = "Error: " + ex.Message;
                client.Abort();
            }
        }

        // Calls GetHistory with the entered WSDL URL and shows the snapshot history or the error (object sender, EventArgs e), returns void.
        protected void HistoryButton_Click(object sender, EventArgs e)
        {
            string inputError = InputCheck.UrlError(HistoryUrlInput.Text);
            if (inputError != null) { HistoryOutputBox.Text = "Error: " + inputError; return; }

            var client = new WsdlRegistryClient();
            try
            {
                string[] history = client.GetHistory(HistoryUrlInput.Text.Trim());
                HistoryOutputBox.Text = string.Join(Environment.NewLine, history);
                client.Close();
            }
            catch (FaultException faultEx)
            {
                HistoryOutputBox.Text = "Error: " + faultEx.Message;
                client.Abort();
            }
            catch (Exception ex)
            {
                HistoryOutputBox.Text = "Error: " + ex.Message;
                client.Abort();
            }
        }

        // Calls SearchByOperation with the entered keyword and shows the matches or the error (object sender, EventArgs e), returns void.
        protected void SearchButton_Click(object sender, EventArgs e)
        {
            string inputError = InputCheck.KeywordError(SearchKeywordInput.Text);
            if (inputError != null) { SearchOutputBox.Text = "Error: " + inputError; return; }

            var client = new WsdlRegistryClient();
            try
            {
                string[] matches = client.SearchByOperation(SearchKeywordInput.Text.Trim());
                SearchOutputBox.Text = matches.Length == 0 ? "No matches." : string.Join(Environment.NewLine, matches);
                client.Close();
            }
            catch (FaultException faultEx)
            {
                SearchOutputBox.Text = "Error: " + faultEx.Message;
                client.Abort();
            }
            catch (Exception ex)
            {
                SearchOutputBox.Text = "Error: " + ex.Message;
                client.Abort();
            }
        }

        // Calls RefreshService with the entered WSDL URL and shows the change report or the error (object sender, EventArgs e), returns void.
        protected void RefreshButton_Click(object sender, EventArgs e)
        {
            string inputError = InputCheck.UrlError(RefreshUrlInput.Text);
            if (inputError != null) { RefreshOutputBox.Text = "Error: " + inputError; return; }

            var client = new WsdlRegistryClient();
            try
            {
                RefreshOutputBox.Text = client.RefreshService(RefreshUrlInput.Text.Trim());
                client.Close();
            }
            catch (FaultException faultEx)
            {
                RefreshOutputBox.Text = "Error: " + faultEx.Message;
                client.Abort();
            }
            catch (Exception ex)
            {
                RefreshOutputBox.Text = "Error: " + ex.Message;
                client.Abort();
            }
        }

        // Calls RemoveService with the entered WSDL URL and shows whether it was removed or the error (object sender, EventArgs e), returns void.
        protected void RemoveButton_Click(object sender, EventArgs e)
        {
            string inputError = InputCheck.UrlError(RemoveUrlInput.Text);
            if (inputError != null) { RemoveOutputBox.Text = "Error: " + inputError; return; }

            var client = new WsdlRegistryClient();
            try
            {
                bool removed = client.RemoveService(RemoveUrlInput.Text.Trim());
                RemoveOutputBox.Text = removed ? "Removed." : "Not found.";
                client.Close();
            }
            catch (FaultException faultEx)
            {
                RemoveOutputBox.Text = "Error: " + faultEx.Message;
                client.Abort();
            }
            catch (Exception ex)
            {
                RemoveOutputBox.Text = "Error: " + ex.Message;
                client.Abort();
            }
        }
    }
}
