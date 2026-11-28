using System;
using System.Web.Security;

namespace TryItWeb
{
    public partial class SiteMaster : System.Web.UI.MasterPage
    {
        // Shows the Log in link for anonymous users, or the signed-in username, role and Log out link (object sender, EventArgs e), returns void.
        protected void Page_Load(object sender, EventArgs e)
        {
            bool signedIn = Page.User != null && Page.User.Identity.IsAuthenticated;
            AnonymousPanel.Visible = !signedIn;
            SignedInPanel.Visible = signedIn;
            if (signedIn)
            {
                string role = Page.User.IsInRole("Staff") ? "Staff" : "Member";
                SignedInLiteral.Text = Server.HtmlEncode("Signed in as " + Page.User.Identity.Name + " (" + role + ")");
            }
        }

        // Signs the user out, abandons the session and returns to Default.aspx (object sender, EventArgs e), returns void.
        protected void LogoutButton_Click(object sender, EventArgs e)
        {
            FormsAuthentication.SignOut();
            Session.Abandon();
            Response.Redirect("~/Default.aspx");
        }
    }
}
