using System;

namespace TryItWeb
{
    public partial class Staff : System.Web.UI.Page
    {
        // Shows the signed-in staff name and reloads the member and staff lists on every request (object sender, EventArgs e), returns void.
        protected void Page_Load(object sender, EventArgs e)
        {
            SignedInLabel.Text = Server.HtmlEncode("Signed in as " + User.Identity.Name);
            LoadLists();
        }

        // Adds a staff account through AccessControl.AddStaff, shows the result and refreshes the lists (object sender, EventArgs e), returns void.
        protected void AddStaffButton_Click(object sender, EventArgs e)
        {
            string error = AccessControl.AddStaff(StaffUsernameInput.Text, StaffPasswordInput.Text);
            if (error == "")
            {
                AddStaffLabel.Text = "Staff account added.";
                StaffUsernameInput.Text = "";
            }
            else
            {
                AddStaffLabel.Text = Server.HtmlEncode(error);
            }
            LoadLists();
        }

        // Fills the member count, member list and staff list from AccessControl, no parameters, returns void.
        private void LoadLists()
        {
            string[] members = AccessControl.ListMembers();
            MemberCountLabel.Text = members.Length.ToString();
            MemberList.DataSource = members;
            MemberList.DataBind();
            MemberList.Visible = members.Length > 0;
            NoMembersLabel.Visible = members.Length == 0;

            StaffList.DataSource = AccessControl.ListStaff();
            StaffList.DataBind();
        }

        //Used to sign out staff account
        protected void LogoutButton_Click(object sender, EventArgs e)
        {
            System.Web.Security.FormsAuthentication.SignOut();
            Response.Redirect("~/Default.aspx");
        }
    }
}
