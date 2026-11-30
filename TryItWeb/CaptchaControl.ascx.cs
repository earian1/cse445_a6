using System;
using System.IO;

namespace TryItWeb
{
    //user control
    //show user a captcha
    public partial class CaptchaControl : System.Web.UI.UserControl
    {
        private const string AnswerKey = "CaptchaAnswer";
        private const string VerifiedKey = "CaptchaVerified";

        //number of chars, can be changed on host page
        public int CodeLength { get; set; }

        // flag for when the user gets the captcha right
        public bool IsVerified
        {
            get { return Session[VerifiedKey] is bool && (bool)Session[VerifiedKey]; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (CodeLength < 4) CodeLength = 5;       // default length for captcha
            if (!IsPostBack) LoadNewCaptcha();
        }

        // gets a random string and calls service
        private void LoadNewCaptcha()
        {
            var client = new ImageVerifierRef.ServiceClient("BasicHttpsBinding_IService");   
            try
            {
                string text = client.GetVerifierString(CodeLength.ToString());

                byte[] imageBytes;
                using (Stream s = client.GetImage(text))
                using (var ms = new MemoryStream())
                {
                    s.CopyTo(ms);
                    imageBytes = ms.ToArray();
                }
                client.Close();

                Session[AnswerKey] = text;             // remember the answer server-side
                Session[VerifiedKey] = false;
                // shows image directly from memory, no need to store it.
                CaptchaImage.ImageUrl = "data:image/png;base64," + Convert.ToBase64String(imageBytes);
            }
            catch (Exception ex)
            {
                client.Abort();
                CaptchaResultLabel.Text = "Captcha service unavailable: " + ex.Message;
            }
        }

        protected void VerifyButton_Click(object sender, EventArgs e)
        {
            string expected = Session[AnswerKey] as string;
            bool ok = expected != null &&
                      string.Equals(expected, AnswerBox.Text.Trim(), StringComparison.OrdinalIgnoreCase);

            if (ok)
            {
                Session[VerifiedKey] = true;
                Session.Remove(AnswerKey);              // each captcha works only once
                CaptchaResultLabel.Text = "Correct! Captcha verified.";
            }
            else
            {
                CaptchaResultLabel.Text = "Incorrect. Try the new image.";
                AnswerBox.Text = "";
                LoadNewCaptcha();                        // loads new captcha after miss
            }
        }

        //used to load new captcha
        protected void NewImageButton_Click(object sender, EventArgs e)
        {
            AnswerBox.Text = "";
            CaptchaResultLabel.Text = "";
            LoadNewCaptcha();
        }

        public void reset()
        {
            Session[VerifiedKey] = false;
        }
    }
}