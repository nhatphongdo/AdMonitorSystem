using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using AdMonitorData.Data;
namespace AdMonitorData
{
    public partial class AjaxUpdatePosition : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            string strid = Request["id"];
            long id = 0;
            if(!long.TryParse(strid, out id)){
                Response.Write("none");
                return ;
            }
            var banner = BannerDA.SelectByIDDefault(id);
            if (banner == null)
            {
                Response.Write("none");
                return;
            }
            int positionID ;
            if (!int.TryParse(Request["ps"], out positionID))
            {
                Response.Write("positionerr");
                return;
            }
            var position = PositionDA.SelectByID(positionID);
            if (position == null)
            {
                Response.Write("positionerr");
                return;
            }
            banner.PositionID = positionID;
            banner.ModifyDate = DateTime.Now;
            if (Session["Userlogin"] != null)
            {
                banner.ModifyUser = Session["Userlogin"].ToString();
            }
            BannerDA.Update(banner);
            Response.Write(position.Name);
        }
    }
}