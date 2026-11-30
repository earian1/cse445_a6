using System;

namespace TryItWeb
{
    public partial class SignUp : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void SignUpButton_Click(object sender, EventArgs e)
        {
            if (!SignUpCaptcha.IsVerified)
            {
                ErrorLabel.Text = "Please do CAPTCHA before signing up";
                return;
            }

            string error = AccessControl.AddMember(UsernameInput.Text, PasswordInput.Text);

            if (error != "")
            {
                ErrorLabel.Text = error;
                return;
            }

            SignUpCaptcha.reset();
            Response.Redirect("~/Login.aspx");
        }
    }
}