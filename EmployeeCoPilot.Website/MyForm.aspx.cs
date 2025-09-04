using EmployeeCoPilot.Website.Masters;
using EmployeeCoPilot.Website.UserManagement;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace EmployeeCoPilot.Website
{
    public partial class MyForm : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            ////check if the cookies expired
            //Authenticator authenticator = new Authenticator();

            //string userName = authenticator.GetLoggedInUser();

            //if (userName != null)
            //{
            //    authenticator.CreateCookieAndSetSession(userName);//to refresh the cookies
            //}
            //else
            //{
            //    Response.Redirect(UIConstants.LOGIN, true);//to login again
            //}
        }
    }
}