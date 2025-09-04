using EmployeeCoPilot.Website.UserManagement;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace EmployeeCoPilot.Website.Masters
{
    public partial class MainMaster : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        public void SetUserHiddenField(string value)
        {
            this.hdnUser.Value = value;
        }

        protected override void OnPreRender(EventArgs e)
        {
            base.OnPreRender(e);

            if (Session != null && Session[UIConstants.LOGGED_IN_USER] != null)
            {
                SetUserHiddenField(Session[UIConstants.LOGGED_IN_USER].ToString());
            }
            else if (HttpContext.Current.Request.Cookies[UIConstants.LOGGED_IN_USER] !=null)
            {
                HttpCookie cookie = HttpContext.Current.Request.Cookies[UIConstants.LOGGED_IN_USER];

                SetUserHiddenField(cookie.Value);
            }
        }

        protected void btnLogout_Click(object sender, EventArgs e)
        {
            Authenticator authenticator = new Authenticator();
            authenticator.ExpireCookie();
            Session[UIConstants.LOGGED_IN_USER] = null;
            Response.Redirect(UIConstants.LOGIN, true);
        }

        //public LinkButton LogoutButton
        //{
        //    get
        //    {
        //        return this.btnLogout;
        //    }
        //}
    }
}