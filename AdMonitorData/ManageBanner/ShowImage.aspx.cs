using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using AdMonitorData.Data;
namespace AdMonitorData
{
    public partial class ShowImage : System.Web.UI.Page
    {
        protected AdMonitorData.Data.Banner banner;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(Request["ID"]))
            {
                long id;
                if (long.TryParse(Request["ID"], out id))
                {
                    banner = BannerDA.SelectByID(id);
                }
            }
        }
        protected string ReplaceSource(string str)
        {
            string str1 = str.Replace("mekongmedia.com.vn", "vietdev.vn");
            return str1;
        }
    }
}