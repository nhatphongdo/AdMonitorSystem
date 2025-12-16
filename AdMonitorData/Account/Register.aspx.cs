using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using AdMonitorData.Data;
using System.Text.RegularExpressions;
using System.Web.Security;

namespace AdMonitorData.Account
{
    public partial class Register1 : System.Web.UI.Page
    {
        protected User user;
        protected string match = @"\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*";
        protected string username = "";
        protected void Page_Load(object sender, EventArgs e)
        {
            //string ssss = HttpContext.Current.Request.ServerVariables["HTTP_REFERER"];
            if (Request.Cookies["user_name"] != null)
            {
                username = (Request.Cookies["user_name"].Value);
                if (!string.IsNullOrEmpty(username))
                {
                    Session["Userlogin"] = username;
                    Session.Timeout = 120;
                }
            }
            else
            {
                if (Session["Userlogin"] == null)
                {
                    Response.Redirect("Account/Login.aspx");
                }
                else
                {
                    username = Session["Userlogin"].ToString();
                }
            }
        }

        bool ValidateData()
        {
            user = new User();
            if (string.IsNullOrEmpty(txtUserName.Text))
            {
                lbmassage.Text = "Error! You must enter user name!";
                return false;
            }
            if (Membership.FindUsersByName(txtUserName.Text).Count > 0)
            {
                lbmassage.Text = "Error!This user name was exists!";
                return false;
            }
            user.UserName = txtUserName.Text;

            if (string.IsNullOrEmpty(txtPassword.Text) || txtPassword.Text.Length < 6)
            {
                lbmassage.Text = "Error! You must enter password or password less than 6 characters!";
                return false;
            }
            if (string.IsNullOrEmpty(txtConfirmPassword.Text))
            {
                lbmassage.Text = "Error! Password confirm do not match!";
                return false;
            }
            user.Password = txtPassword.Text;
            Regex reg = new Regex(match);
            if (reg.IsMatch(this.txtEmail.Text))
            {
                user.Email = txtEmail.Text;
            }
            else
            {
                lbmassage.Text = "Error! Email Invalid!";
                return false;
            }
            if (Membership.FindUsersByEmail(txtEmail.Text).Count > 0)
            {
                lbmassage.Text = "Error! This email was exists!";
                return false;
            }
            user.OnCreate = DateTime.Now;
            user.FullName = txtFullName.Text;
            user.IsDeleted = false;
            return true;
        }

        protected void createUser_Click(object sender, EventArgs e)
        {
            if (ValidateData())
            {
                var u = Membership.CreateUser(user.UserName, user.Password, user.Email);
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Information", "alert('You have create user " + u.UserName + " cuccessfull!')", true);
            }
        }
    }
}