using System;

namespace TryItWeb
{
    public partial class Default : System.Web.UI.Page
    {
        // Shows the access-denied message when the query string has denied=1 (object sender, EventArgs e), returns void.
        protected void Page_Load(object sender, EventArgs e)
        {
            DeniedPanel.Visible = Request.QueryString["denied"] == "1";
        }
    }
}
