using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using AdMonitorData.Data;

namespace AdMonitorData
{
    public partial class CampaignDetailPage : System.Web.UI.Page
    {
        Data.Banner banner;
        protected BannerCollection bannerCollect;
        protected PageCollection pageCollect;
        protected SiteCollection siteCollect;
        protected int pageID;
        protected int id;
        protected Campaign campaign;
        protected string msgerror = "", msg = "";
        protected void Page_Load(object sender, EventArgs e)
        {

            if (!IsPostBack)
            {
                if (int.TryParse(Request["id"], out id))
                {
                    campaign = CampaignDA.SelectByID(id);
                    InputGridView(id);
                }
                else
                {
                }
            }
            else
            {
                int.TryParse(Request["id"], out id);
            }
        }


        void InputGridView(int campaignid)
        {

            bannerCollect = BannerDA.SelectByCampaignID(campaignid);
            rGrid.DataSource = bannerCollect;
            rGrid.DataBind();
        }

        protected void rGrid_Load(object sender, EventArgs e)
        {
            if (id != 0 && id != null)
            {
                InputGridView(id);
            }
        }

        //protected void rGrid_PageIndexChanged(object sender, Telerik.Web.UI.GridPageChangedEventArgs e)
        //{
        //    rGrid.CurrentPageIndex = e.NewPageIndex;
        //    InputGridView(id);
        //}

        //protected void rGrid_PageSizeChanged(object sender, Telerik.Web.UI.GridPageSizeChangedEventArgs e)
        //{
        //    rGrid.CurrentPageIndex = 0;
        //    InputGridView(id);
        //}
    }
}