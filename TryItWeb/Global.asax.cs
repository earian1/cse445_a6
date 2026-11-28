using System;
using System.Security.Principal;
using System.Web;
using System.Web.Security;

namespace TryItWeb
{
    public class Global : System.Web.HttpApplication
    {
        // Records the application start time and sets TotalVisits and ActiveSessions to 0 (object sender, EventArgs e), returns void.
        protected void Application_Start(object sender, EventArgs e)
        {
            Application["StartTime"] = DateTime.Now;
            Application["TotalVisits"] = 0;
            Application["ActiveSessions"] = 0;
            Application["LastError"] = null;
            AccessControl.EnsureFiles();
        }

        // Rebuilds Context.User from the forms authentication cookie with the role stored in the ticket UserData (object sender, EventArgs e), returns void.
        protected void Application_AuthenticateRequest(object sender, EventArgs e)
        {
            HttpCookie cookie = Context.Request.Cookies[FormsAuthentication.FormsCookieName];
            if (cookie == null || string.IsNullOrEmpty(cookie.Value))
                return;

            FormsAuthenticationTicket ticket;
            try
            {
                ticket = FormsAuthentication.Decrypt(cookie.Value);
            }
            catch (Exception)
            {
                return;
            }
            if (ticket == null || ticket.Expired)
                return;

            Context.User = new GenericPrincipal(new FormsIdentity(ticket), new string[] { ticket.UserData });
        }

        // Counts a new visitor by incrementing TotalVisits and ActiveSessions under the application lock (object sender, EventArgs e), returns void.
        protected void Session_Start(object sender, EventArgs e)
        {
            Session["SessionStarted"] = DateTime.Now;
            Application.Lock();
            Application["TotalVisits"] = (int)(Application["TotalVisits"] ?? 0) + 1;
            Application["ActiveSessions"] = (int)(Application["ActiveSessions"] ?? 0) + 1;
            Application.UnLock();
        }

        // Decrements ActiveSessions under the application lock when an in-process session expires or is abandoned (object sender, EventArgs e), returns void.
        protected void Session_End(object sender, EventArgs e)
        {
            Application.Lock();
            int active = (int)(Application["ActiveSessions"] ?? 0);
            Application["ActiveSessions"] = active > 0 ? active - 1 : 0;
            Application.UnLock();
        }

        // Saves the message of the last unhandled error into Application["LastError"] (object sender, EventArgs e), returns void.
        protected void Application_Error(object sender, EventArgs e)
        {
            Exception ex = Server.GetLastError();
            if (ex == null)
                return;
            if (ex is HttpUnhandledException && ex.InnerException != null)
                ex = ex.InnerException;

            Application.Lock();
            Application["LastError"] = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " - " + ex.GetType().Name + ": " + ex.Message;
            Application.UnLock();
        }
    }
}
