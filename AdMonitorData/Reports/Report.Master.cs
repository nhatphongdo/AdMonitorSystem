using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using AdMonitorData.Data;

namespace AdMonitorData
{
    public partial class Report : System.Web.UI.MasterPage
    {
        protected string username = "";
        protected void Page_Load(object sender, EventArgs e)
        {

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
                    Response.Redirect("../Account/Login.aspx");
                }
                else
                {
                    username = Session["Userlogin"].ToString();
                }
            }

            
        }
    }
}