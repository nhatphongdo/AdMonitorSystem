using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using AdMonitorData.Data;

namespace AdMonitorData
{
    public partial class SiteMaster : System.Web.UI.MasterPage
    {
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
                    Response.Redirect("/Account/Login.aspx");
                }
                else
                {
                    username = Session["Userlogin"].ToString();
                }
            }

        }

        protected void linkbtnLogout_Click(object sender, EventArgs e)
        {
            Session.Remove("Userlogin");
            HttpCookie cookie_UserName = new HttpCookie("user_name", "");
            cookie_UserName.Expires = DateTime.Now;
            Response.Cookies.Add(cookie_UserName);
            Response.Redirect("/Default.aspx");
        }
    }
}
