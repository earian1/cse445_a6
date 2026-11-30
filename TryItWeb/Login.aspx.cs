using System;
using System.Web;
using System.Web.Security;

namespace TryItWeb
{
    public partial class Login : System.Web.UI.Page
    {
        // Sends signed-in users to Default.aspx (with denied=1 when bounced from a page) and preselects Staff when the ReturnUrl points to Staff.aspx (object sender, EventArgs e), returns void.
        
        protected void Page_Load(object sender, EventArgs e)
        {
            string returnUrl = Request.QueryString["ReturnUrl"];
            if (User.Identity.IsAuthenticated)
            {
                Response.Redirect(string.IsNullOrEmpty(returnUrl) ? "~/Default.aspx" : "~/Default.aspx?denied=1");
                return;
            }

            if (!IsPostBack && returnUrl != null && returnUrl.IndexOf("Staff.aspx", StringComparison.OrdinalIgnoreCase) >= 0)
                RoleList.SelectedValue = "Staff";
        }

        // Validates the credentials for the chosen role, issues the forms ticket cookie and redirects (object sender, EventArgs e), returns void.
        protected void LoginButton_Click(object sender, EventArgs e)
        {
            ErrorLabel.Text = "";
            string role = RoleList.SelectedValue == "Staff" ? "Staff" : "Member";
            string username = UsernameInput.Text.Trim();
            string password = PasswordInput.Text;

            
            bool valid = role == "Staff"
                ? AccessControl.ValidateStaff(username, password)
                : AccessControl.ValidateMember(username, password);

            
            if (!valid)
            {
                ErrorLabel.Text = "Invalid username or password.";
                PasswordInput.Text = "";
                return;
            }

            var ticket = new FormsAuthenticationTicket(1, username, DateTime.Now, DateTime.Now.AddMinutes(30), false, role);
            var cookie = new HttpCookie(FormsAuthentication.FormsCookieName, FormsAuthentication.Encrypt(ticket));
            cookie.HttpOnly = true;
            Response.Cookies.Add(cookie);

            string returnUrl = Request.QueryString["ReturnUrl"];
            if (IsLocalUrl(returnUrl))
                Response.Redirect(returnUrl);
            else
                Response.Redirect(role == "Staff" ? "~/Staff.aspx" : "~/Member.aspx");
        }

        // Checks that url (string) is a local relative path starting with "/" but not "//" or "/\", returns true if it is safe to redirect to (bool).
        private static bool IsLocalUrl(string url)
        {
            return !string.IsNullOrEmpty(url) && url.StartsWith("/") && !url.StartsWith("//") && !url.StartsWith("/\\");
        }
    }
}
