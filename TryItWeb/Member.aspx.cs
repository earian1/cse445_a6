using System;
using System.Runtime.Remoting.Channels;
using System.Web.Security;

namespace TryItWeb
{
    public partial class Member : System.Web.UI.Page
    {
        // Runs when the member placeholder page loads (object sender, EventArgs e), returns void; nothing to set up yet.
        protected void Page_Load(object sender, EventArgs e)
        {
            var ident = User.Identity as FormsIdentity;
            if(ident == null || !ident.IsAuthenticated ||ident.Ticket.UserData != "Member")
            {
                FormsAuthentication.RedirectToLoginPage();
                Response.End();
                return;
            }
            UsernameLabel.Text = Server.HtmlEncode(ident.Name);
        }

        protected void LogoutButton_Click(object sender, EventArgs e)
        {
            FormsAuthentication.SignOut();
            Response.Redirect("~/Default.aspx");
        }


    }
}
