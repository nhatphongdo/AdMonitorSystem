using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using AdMonitorData.Data;
using System.Security.Cryptography;
using System.Web.Security;

namespace AdMonitorData
{
    public partial class login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Userlogin"] != null)
            {
                Response.Redirect("/default.aspx");
            }
        }

        protected void btlogin_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtUsername.Text))
            {
                lbmassage.Text = "Invalid login, please supply a user name.";
            }
            else if (string.IsNullOrEmpty(txtpass.Text))
            {
                lbmassage.Text = "Invalid login, please supply a password.";
            }
            else
            {
                lbmassage.Text = "";
                //user = UserDA.SelectUser(txtUsername.Text, txtpass.Text);
                bool user = Membership.ValidateUser(txtUsername.Text, txtpass.Text);
                if (user == true && txtUsername.Text=="admuser")
                {
                    Session["Userlogin"] = txtUsername.Text;
                    Session.Timeout = 120;
                    if (cbRememberMe.Checked)
                    {
                        HttpCookie cookie_UserName = new HttpCookie("user_name",txtUsername.Text);
                        cookie_UserName.Expires = DateTime.Now.AddDays(10);
                        Response.Cookies.Add(cookie_UserName);
                    }
                    Response.Redirect("/BannerByHands.aspx");
                }else if(user == true)
                {
                    Session["Userlogin"] = txtUsername.Text;
                    Session.Timeout = 120;
                    if (cbRememberMe.Checked)
                    {
                        HttpCookie cookie_UserName = new HttpCookie("user_name",txtUsername.Text);
                        cookie_UserName.Expires = DateTime.Now.AddDays(10);
                        Response.Cookies.Add(cookie_UserName);
                    }
                    Response.Redirect("/default.aspx");
                }
                else
                {
                    lbmassage.Text = "Unable to logon. The login user name and password do not match.";
                }
            }
        }
    }
}