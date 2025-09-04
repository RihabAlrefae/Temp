using System;
using System.Collections.Generic;
using System.DirectoryServices;
using System.Linq;
using System.Web;

namespace EmployeeCoPilot.Website.UserManagement
{
    public class Authenticator
    {

        public UserAccountContainer AuthenticateUser(string domain, string username, string password, bool createCookie)
        {
            UserAccountContainer userAccountContainer = null;
            try
            {
                using (DirectoryEntry entry = new DirectoryEntry($"LDAP://{domain}", username, password))
                {
                    // Bind to the directory to force authentication
                    object nativeObject = entry.NativeObject;

                    //Build the compsite encrypted value
                    userAccountContainer = new UserAccountContainer() { Username = username };
                    // Search for the user's information
                    using (DirectorySearcher searcher = new DirectorySearcher(entry))
                    {
                        // Filter to find the user by their sAMAccountName
                        searcher.Filter = $"(&(objectClass=user)(sAMAccountName={username}))";

                        // Specify the properties to load (optional but recommended for performance)
                        searcher.PropertiesToLoad.Add("displayName");

                        // Perform the search
                        SearchResult result = searcher.FindOne();

                        if (result != null)
                        {
                            // Retrieve the display name (full name) of the user
                            string fullName = result.Properties["displayName"][0].ToString();
                            userAccountContainer.FullName = fullName;
                        }
                    }

                    CreateCookieAndSetSession(userAccountContainer, createCookie);

                    return userAccountContainer;
                }
            }
            catch (Exception ex)
            {
                return userAccountContainer;
            }
        }

        public bool CreateCookieAndSetSession(UserAccountContainer value, bool createCookie)
        {
            try
            {
                string guid = Guid.NewGuid().ToString().Replace("-", "");

                string userNameComposite = string.Format("{0}|{1}", value.Username, guid);

                string encryptedUserName = new EncrypterEngine().EncryptString(userNameComposite);

                if (createCookie)
                {
                    HttpCookie cookie = new HttpCookie(UIConstants.LOGGED_IN_USER, encryptedUserName)
                    {
                        Expires = DateTime.Now.AddHours(24), // Set expiration time to 24 hours
                        HttpOnly = true, // Makes the cookie accessible only via HTTP (not JavaScript)
                        Secure = false // Set true if your website uses HTTPS
                    };

                    HttpContext.Current.Response.Cookies.Add(cookie);
                }
                else
                {
                    ExpireCookie();
                }

                HttpContext.Current.Session[UIConstants.LOGGED_IN_USER] = encryptedUserName;

                return true;
            }
            catch (Exception ex)
            {
                //TODO: log the exception.
                throw ex;
            }

            return false;
        }

        public string GetLoggedInUser()
        {
            //Check if the session is exist
            if (HttpContext.Current.Session != null && HttpContext.Current.Session[UIConstants.LOGGED_IN_USER] != null)
            {
                string decryptedValue = new EncrypterEngine().DecryptString(HttpContext.Current.Session[UIConstants.LOGGED_IN_USER].ToString()).Split('|')[0];

                return decryptedValue;
            }
            else
            {
                //check if the cookie is exist
                HttpCookie cookie = HttpContext.Current.Request.Cookies[UIConstants.LOGGED_IN_USER];

                if (cookie != null)
                {
                    string decryptedValue = new EncrypterEngine().DecryptString(cookie.Value).Split('|')[0];

                    return decryptedValue;
                }
            }

            return null; // Return null if the cookie is not found
        }

        public void ExpireCookie()
        {
            if (HttpContext.Current.Response.Cookies[UIConstants.LOGGED_IN_USER] != null)
            {
                HttpCookie cookie = new HttpCookie(UIConstants.LOGGED_IN_USER)
                {
                    Expires = DateTime.Now.AddDays(-1), // Set expiration to a past date
                    Value = string.Empty // Optional: Clear the value
                };

                HttpContext.Current.Response.Cookies.Add(cookie); // Add the expired cookie back to overwrite the existing one
            }
        }
    }
}