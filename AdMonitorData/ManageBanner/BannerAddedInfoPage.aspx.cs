using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using AdMonitorData.Data;

namespace AdMonitorData.ManageBanner
{
    public partial class BannerAddedInfoPage : System.Web.UI.Page
    {
        Data.Banner banner;
        protected BannerCollection bannerCollect;
        protected PageCollection pageCollect;
        protected SiteCollection siteCollect;
        protected PositionCollection positionCollect;
        protected int pageID;
        protected string sitecb = "", idpage = "", idposition;

        protected void Page_Load(object sender, EventArgs e)
        {
            Input_rcbxSite();
            if (!IsPostBack)
            {
                InputGridView();
            }
            else
            {
                if (!string.IsNullOrEmpty(sitecb))
                {
                    rcbxSite.Value = sitecb;
                }
            }
            string script = "$(document).ready(function () { $(\".showimage\").each(function () {$(this).fancybox({'width': '85%','height': '85%','autoScale': false,'transitionIn': 'none','transitionOut': 'none','type': 'iframe' });});});";
            ScriptManager.RegisterStartupScript(this, this.GetType(), "script", script, true);
            string script2 = " $(document).ready(function () {$(\".showbanner\").each(function () {$(this).fancybox({'transitionIn': 'elastic','transitionOut': 'elastic' });});});";
            ScriptManager.RegisterStartupScript(this, this.GetType(), "script2", script2, true);
        }

        void Input_rcbxSite()
        {
            siteCollect = SiteDA.SelectAll();
            rcbxSite.DataSource = siteCollect;
            rcbxSite.TextField = "Name";
            rcbxSite.ValueField = "ID";
            rcbxSite.DataBind();
        }
        void Input_rcbxPage(int siteID)
        {
            pageCollect = PageDA.SelectBySiteID(siteID);
            rcbxPage.DataSource = pageCollect;
            rcbxPage.TextField = "Name";
            rcbxPage.ValueField = "ID";
            rcbxPage.DataBind();
        }

        void Input_rcbxPosition(int pageID)
        {
            positionCollect = PositionDA.SelectByPageID(pageID);
            rcbxPosition.DataSource = positionCollect;
            rcbxPosition.TextField = "Name";
            rcbxPosition.ValueField = "ID";
            rcbxPosition.DataBind();
        }

        void InputGridView()
        {
            AdMonitorDataContext context = new AdMonitorDataContext();
            var bannerCollect = from banner in context.Banners
                            where banner.CampaignID != null && banner.PositionID != null
                            && banner.IsDeleted != true && banner.Type != null && banner.Source != null
                            orderby banner.CreateDate descending
                            select new
                            {
                                ID = banner.ID,
                                Type = banner.Type,
                                CreateDate = banner.CreateDate,
                                Position = banner.Position.Name,
                                Campaign = banner.Campaign.Name,
                                Source = banner.Source,
                                PageImage = banner.PageImage,
                            };
            rGrid.DataSource = bannerCollect;
            rGrid.DataBind();
        }

        void InputGridView(int pageid)
        {
            AdMonitorDataContext context = new AdMonitorDataContext();
            var bannerCollect = from banner in context.Banners
                                where banner.CampaignID != null && banner.PositionID != null
                                && banner.IsDeleted != true && banner.Type != null && banner.Source != null && banner.PageID == pageid
                                orderby banner.CreateDate descending
                                select new
                                {
                                    ID = banner.ID,
                                    Type = banner.Type,
                                    CreateDate = banner.CreateDate,
                                    Position = banner.Position.Name,
                                    Campaign = banner.Campaign.Name,
                                    Source = banner.Source,
                                    PageImage = banner.PageImage,
                                };
            rGrid.DataSource = bannerCollect;
            rGrid.DataBind();
        }

        void InputGridView(int pageid, int positionid)
        {
            AdMonitorDataContext context = new AdMonitorDataContext();
            var bannerCollect = from banner in context.Banners
                                where banner.CampaignID != null && banner.PositionID != null
                                && banner.IsDeleted != true && banner.Type != null && banner.Source != null && banner.PositionID == positionid && banner.PageID == pageid
                                orderby banner.CreateDate descending
                                select new
                                {
                                    ID = banner.ID,
                                    Type = banner.Type,
                                    CreateDate = banner.CreateDate,
                                    Position = banner.Position.Name,
                                    Campaign = banner.Campaign.Name,
                                    Source = banner.Source,
                                    PageImage = banner.PageImage,
                                };
            rGrid.DataSource = bannerCollect;
            rGrid.DataBind();
        }

        protected void LinkButton1_Click(object sender, EventArgs e)
        {
            LinkButton Lnk = (LinkButton)sender;
            int id = int.Parse(Lnk.CommandArgument);
            banner = BannerDA.SelectByID(id);
            banner.IsDeleted = true;
            BannerDA.Update(banner);
        }

        protected void gridviewdata_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName.Equals("MyCustomCommand"))
            {
                GridViewRow clickedRow = ((LinkButton)e.CommandSource).NamingContainer as GridViewRow;
                Label lblID = (Label)clickedRow.FindControl("LinkButton1");
            }
        }



        protected void rcbxSite_SelectedIndexChanged(object sender, EventArgs e)
        {
            rcbxPage.SelectedItem = null;
            rcbxPosition.SelectedItem = null;
            Input_rcbxPage(int.Parse(rcbxSite.Value.ToString()));
            if (rcbxPage.Items.Count > 0)
            {
                InputGridView(int.Parse(rcbxPage.Items[0].Value.ToString()));
                idpage = rcbxPage.Items[0].Value.ToString();
                rcbxPage.Value = idpage;
                AdMonitorData.Data.Page page = PageDA.SelectByID(int.Parse(rcbxPage.Items[0].Value.ToString()));
                Input_rcbxPosition(page.ID);
            }
            else
            {
                InputGridView();
            }
            rGrid.DataBind();
        }

        protected void rcbxPage_SelectedIndexChanged(object sender, EventArgs e)
        {
            sitecb = rcbxSite.Value.ToString();
            int pageID = int.Parse(rcbxPage.Value.ToString());
            AdMonitorData.Data.Page page = PageDA.SelectByID(pageID);
            rcbxPosition.SelectedItem = null;
            Input_rcbxPosition(page.ID);
            InputGridView(int.Parse(rcbxPage.Value.ToString()));
        }

        protected void rcbxPosition_SelectedIndexChanged(object sender, EventArgs e)
        {
            sitecb = rcbxSite.Value.ToString();
            idpage = rcbxPage.Value.ToString();
            idposition = rcbxPosition.Value.ToString();
            InputGridView(int.Parse(rcbxPage.Value.ToString()),int.Parse(rcbxPosition.Value.ToString()));
            rGrid.DataBind();
        }
    }
}