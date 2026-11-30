using System;
using System.Collections.Generic;
using HashLib;

namespace TryItWeb
{
    
    public partial class TryItLocal : System.Web.UI.Page
    {
        //didn't make methods static :P
        private readonly UserState state = new UserState();
        // Runs when the page loads (object sender, EventArgs e), returns void; no per-request setup is needed.
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string saved = state.get_last_url(Request);
                StateUrlInput.Text = saved;
                CookieValueLabel.Text = saved == "" ? "(no cookie yet)" : Server.HtmlEncode(saved);
                ShowHistory();
            }
        }

        // Generates a salt, hashes the entered password with HashLib, shows both and keeps them in ViewState (object sender, EventArgs e), returns void.
        protected void HashButton_Click(object sender, EventArgs e)
        {
            HashErrorLabel.Text = "";
            VerifyLabel.Text = "-";
            try
            {
                string salt = PasswordHasher.GenerateSalt();
                string hash = PasswordHasher.HashPassword(PasswordInput.Text, salt);
                ViewState["Salt"] = salt;
                ViewState["Hash"] = hash;
                SaltLabel.Text = Server.HtmlEncode(salt);
                HashLabel.Text = Server.HtmlEncode(hash);
            }
            catch (ArgumentException)
            {
                HashErrorLabel.Text = "Please enter a password before clicking Hash.";
            }
            catch (Exception ex)
            {
                HashErrorLabel.Text = Server.HtmlEncode("Hashing failed: " + ex.Message);
            }
        }

        // Checks the entered password against the salt and hash saved by the last Hash click and shows True or False (object sender, EventArgs e), returns void.
        protected void VerifyButton_Click(object sender, EventArgs e)
        {
            HashErrorLabel.Text = "";
            string salt = ViewState["Salt"] as string;
            string hash = ViewState["Hash"] as string;
            if (salt == null || hash == null)
            {
                VerifyLabel.Text = "-";
                HashErrorLabel.Text = "Click Hash first so there is a salt and hash to verify against.";
                return;
            }

            try
            {
                bool match = PasswordHasher.VerifyPassword(VerifyInput.Text, salt, hash);
                VerifyLabel.Text = match ? "True - password matches" : "False - password does not match";
            }
            catch (ArgumentException)
            {
                VerifyLabel.Text = "-";
                HashErrorLabel.Text = "Please enter a password to verify.";
            }
            catch (Exception ex)
            {
                VerifyLabel.Text = "-";
                HashErrorLabel.Text = Server.HtmlEncode("Verify failed: " + ex.Message);
            }
        }

        // Reads the start time, visit counters and last error from Application state and shows them (object sender, EventArgs e), returns void.
        protected void RefreshButton_Click(object sender, EventArgs e)
        {
            GlobalErrorLabel.Text = "";
            try
            {
                Application.Lock();
                object startTime = Application["StartTime"];
                object totalVisits = Application["TotalVisits"];
                object activeSessions = Application["ActiveSessions"];
                string lastError = Application["LastError"] as string;
                Application.UnLock();

                StartTimeLabel.Text = startTime is DateTime ? ((DateTime)startTime).ToString("yyyy-MM-dd HH:mm:ss") : "not set";
                TotalVisitsLabel.Text = (totalVisits ?? 0).ToString();
                ActiveSessionsLabel.Text = (activeSessions ?? 0).ToString();
                LastErrorLabel.Text = string.IsNullOrEmpty(lastError) ? "none" : Server.HtmlEncode(lastError);
            }
            catch (Exception ex)
            {
                GlobalErrorLabel.Text = Server.HtmlEncode("Could not read Application state: " + ex.Message);
            }
        }
        protected void CaptchaStatusButton_Click(object sender, EventArgs e)
        {
            CaptchaStatusLabel.Text = Captcha1.IsVerified ? "True" : "False";
        }
        // Calls the WsdlVerification service for the entered URL, then saves the result in the session history and the URL in a cookie (object sender, EventArgs e), returns void.
        protected void RememberButton_Click(object sender, EventArgs e)
        {
            StateErrorLabel.Text = "";
            string url = StateUrlInput.Text.Trim();
            if (url == "")
            {
                StateErrorLabel.Text = "Enter a URL first.";
                return;
            }

            var client = new WsdlVerificationRef.WsdlVerificationClient("BasicHttpBinding_IWsdlVerification");
            try
            {
                bool ok = client.verify_wsdl_url(url);
                client.Close();

                StateResultLabel.Text = ok ? "Valid WSDL document" : "Not a valid WSDL document";
                state.add_check(Session, url, ok);       // session: add to this visit's history
                state.save_last_url(Response, url);      // cookie: remember for the next visit
                CookieValueLabel.Text = Server.HtmlEncode(url);
                ShowHistory();
            }
            catch (Exception ex)
            {
                client.Abort();
                StateErrorLabel.Text = Server.HtmlEncode("Service call failed: " + ex.Message);
            }
        }

        // deletes cookies and empties session
        protected void ClearStateButton_Click(object sender, EventArgs e)
        {
            state.clear_history(Session);
            state.clear_cookie(Response);
            StateUrlInput.Text = "";
            StateResultLabel.Text = "-";
            CookieValueLabel.Text = "(cleared)";
            ShowHistory();
        }

        //builds history list
        private void ShowHistory()
        {
            List<check_record> history = state.get_history(Session);
            if (history.Count == 0)
            {
                HistoryLiteral.Text = "(empty)";
                return;
            }

            var sb = new System.Text.StringBuilder();
            foreach (check_record r in history)
            {
                sb.Append(Server.HtmlEncode(r.when.ToString("HH:mm:ss")) + " | "
                          + (r.isValid ? "valid" : "not valid") + " | "
                          + Server.HtmlEncode(r.url) + "<br />");
            }
            HistoryLiteral.Text = sb.ToString();
        }

        // Adds the entered username and password to Member.xml through AccessControl.AddMember and shows the result (object sender, EventArgs e), returns void.
        protected void AddMemberButton_Click(object sender, EventArgs e)
        {
            if (!Captcha1.IsVerified)
            {
                AddMemberLabel.Text = "Solve the captcha in section 3 and click Verify first.";
                return;
            }
            AccessErrorLabel.Text = "";
            try
            {
                string error = AccessControl.AddMember(AcUsernameInput.Text, AcPasswordInput.Text);
                if (error == "") Captcha1.reset();
                AddMemberLabel.Text = error == "" ? "Member added" : Server.HtmlEncode(error);
            }
            catch (Exception ex)
            {
                AddMemberLabel.Text = "-";
                AccessErrorLabel.Text = Server.HtmlEncode("Add failed: " + ex.Message);
            }
        }

        // Checks the entered username and password with AccessControl.ValidateMember and shows True or False (object sender, EventArgs e), returns void.
        protected void ValidateMemberButton_Click(object sender, EventArgs e)
        {
            AccessErrorLabel.Text = "";
            try
            {
                bool ok = AccessControl.ValidateMember(AcUsernameInput.Text, AcPasswordInput.Text);
                ValidateMemberLabel.Text = ok ? "True - credentials are valid" : "False - invalid username or password";
            }
            catch (Exception ex)
            {
                ValidateMemberLabel.Text = "-";
                AccessErrorLabel.Text = Server.HtmlEncode("Validate failed: " + ex.Message);
            }
        }

        // Reads the salt and hash stored in Member.xml for the entered username with AccessControl.GetMemberRecord and shows them (object sender, EventArgs e), returns void.
        protected void ShowRecordButton_Click(object sender, EventArgs e)
        {
            if (!AcUsernameInput.Text.Trim().StartsWith("test_", StringComparison.OrdinalIgnoreCase))
            {
                StoredSaltLabel.Text = "-";
                StoredHashLabel.Text = "-";
                AccessErrorLabel.Text = "Only test_ accounts can be shown.";
                return;
            }
            AccessErrorLabel.Text = "";
            try
            {
                string[] record = AccessControl.GetMemberRecord(AcUsernameInput.Text);
                if (record == null)
                {
                    StoredSaltLabel.Text = "-";
                    StoredHashLabel.Text = "-";
                    AccessErrorLabel.Text = "No member with that username in Member.xml.";
                    return;
                }
                StoredSaltLabel.Text = Server.HtmlEncode(record[0]);
                StoredHashLabel.Text = Server.HtmlEncode(record[1]);
            }
            catch (Exception ex)
            {
                AccessErrorLabel.Text = Server.HtmlEncode("Read failed: " + ex.Message);
            }
        }
    }
}
