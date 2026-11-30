using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace TryItWeb
{
    public partial class TryItCaptcha : System.Web.UI.Page
    {
        bool captcha_verified = false;
        protected void Page_Load(object sender, EventArgs e)
        {

        }
        //checks to see if user got captcha right
        protected void StatusButton_Click(object sender, EventArgs e)
        {
            StatusLabel.Text = Captcha1.IsVerified ? "True" : "False";
            captcha_verified = true;
            Console.WriteLine(captcha_verified);
        }
    }
}