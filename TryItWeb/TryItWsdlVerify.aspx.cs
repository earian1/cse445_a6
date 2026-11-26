using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace TryItWeb
{
    public partial class TryItWsdlVerify : System.Web.UI.Page
    {
       // calls verification services and just checks to see if url entered is valid
        protected void VerifyWsdlButton_Click(object sender, EventArgs e)
        {
            WsdlErrorLabel.Text = "http://webstrarportal-env.eba-uzcvm8rb.us-west-2.elasticbeanstalk.com/sites/website83/Page3/WsdlVerification.svc";
            var client = new WsdlVerificationRef.WsdlVerificationClient();
            try
            {
                bool isValid = client.verify_wsdl_url(WsdlUrlInput.Text);
                client.Close();
                WsdlResultLabel.Text = isValid ? "Valid WSDL document" : "Not a valid WSDL document";
            }
            catch (Exception ex)
            {
                client.Abort();                       //exits if service failed
                WsdlResultLabel.Text = "-";
                WsdlErrorLabel.Text = "Service call failed: " + ex.Message; //error msg
            }
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            //for tryit page
            if (!IsPostBack)
            {
                var client = new WsdlVerificationRef.WsdlVerificationClient();
                AddressLiteral.Text = Server.HtmlEncode(client.Endpoint.Address.Uri.ToString());
                client.Close();
            }
        }
    }
}