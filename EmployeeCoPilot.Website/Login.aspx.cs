using EmployeeCoPilot.Website.Masters;
using EmployeeCoPilot.Website.UserManagement;
using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.DirectoryServices;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace EmployeeCoPilot.Website
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            //if (!Page.IsPostBack)
            //{
            //    Authenticator authenticator = new Authenticator();

            //    string loggedInUser = authenticator.GetLoggedInUser(); //check if the cookie is valid

            //    if (loggedInUser != null)
            //    {
            //        Response.Redirect(UIConstants.LANDING_PAGE, true);
            //    }

            //    //if (loggedInUser != null)
            //    //{
            //    //    this.txtUsername.Text = loggedInUser;
            //    //}

            //    //((MainMaster)this.Page.Master).LogoutButton.Visible = false;
            //}

            Response.Redirect("Login.html");
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            string domain = "dubailand.gov.ae";
            string username = this.txtUsername.Text.TrimStart().TrimEnd();
            string password = this.txtPassword.Text.TrimStart().TrimEnd();

            Authenticator authenticator = new Authenticator();

            bool createCookie = this.chkRememberMe.Checked;
            
            if (authenticator.AuthenticateUser(domain, username, password, createCookie) != null)
            {
                loginError.Visible = false;

                Response.Redirect(UIConstants.LANDING_PAGE, true);
            }
            else
            {
                loginError.Visible = true;
            }
        }
    }
}