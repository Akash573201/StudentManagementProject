using System;

namespace StudentManagementProject
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            string uname = txtUsername.Text.Trim();
            string pass = txtPassword.Text.Trim();

            // SIMPLE LOGIN CREDENTIALS
            string correctUser = "akash";
            string correctPass = "kutty@123";

            if (uname == correctUser && pass == correctPass)
            {
                Session["admin"] = uname;
                Response.Redirect("Dashboard.aspx");  // Redirect to your home page
            }
            else
            {
                lblMessage.Visible = true;
                lblMessage.Text = "Invalid username or password!";
            }
        }
    }
}
