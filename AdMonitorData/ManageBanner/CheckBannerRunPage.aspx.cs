using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using AdMonitorData.Data;

namespace AdMonitorData
{
    public partial class CheckBannerRunPage : System.Web.UI.Page
    {
        protected string msgerror = "", msg = "";
        protected string sitecb = "", idpage = "", idposition;
        protected int flag = 0;
        protected int bannerNotAddCampaign, bannerAddCampaign_ToDay;
        protected int newCampaignToday;
        protected void Page_Load(object sender, EventArgs e)
        {
            newCampaignToday = CampaignDA.CountNewCampaignToDay();
            bannerAddCampaign_ToDay = BannerDA.CountBannerAddCampaignToDay();
            bannerNotAddCampaign = BannerDA.CountBannerNotAddCampaign();
            Input_rcbxSite();
            if (!IsPostBack)
            {
                txtday.Date = DateTime.Now;
                if (!string.IsNullOrEmpty(Request["page"]) && !string.IsNullOrEmpty(Request["date"]))
                {
                    int pageID = int.Parse(Request["page"]);
                    Data.Page page = PageDA.SelectByID(pageID);
                    Input_rcbxPage(page.SiteID.Value);
                    rcbxSite.Text = page.Site.Name;
                    rcbxPage.Text = page.Name;
                    
                    DateTime date = Convert.ToDateTime(Request["date"]);
                    txtday.Date = date.Date;
                    if (date != null && pageID > 0)
                    {
                        BannerCollection bannercollect = BannerDA.SelectNewBannerByPageID(pageID, date.Date);
                        if (bannercollect.Count > 0)
                        {
                            rGrid.DataSource = bannercollect;
                            rGrid.DataBind();
                        }
                    }
                }
            }
            else
            {
                if (rcbxPage.Value != null)
                {
                    Data.Page page = PageDA.SelectByID(int.Parse(rcbxPage.Value.ToString()));
                    literalShowLink.Text = "<a href='" + page.Link + "' TARGET=\"_blank\">View page</a>";
                }
                if (!string.IsNullOrEmpty(Request["id"]))
                {
                    long bannerID = long.Parse(Request["id"]);
                    Data.Banner banner = BannerDA.SelectByID(bannerID);
                    banner.IsDeleted = true;
                    BannerDA.Update(banner);
                    Response.Redirect(Request.Url.LocalPath + "?page=" + Request["page"] + "&date=" + Request["date"]);
                }
            }
            string script = "$(document).ready(function () { $(\".showimage\").each(function () {$(this).fancybox({'width': '85%','height': '85%','autoScale': false,'transitionIn': 'none','transitionOut': 'none','type': 'iframe' });});});";
            ScriptManager.RegisterStartupScript(this, this.GetType(), "script", script, true);
            string script2 = " $(document).ready(function () {$(\".showbanner\").each(function () {$(this).fancybox({'transitionIn': 'elastic','transitionOut': 'elastic' });});});";
            ScriptManager.RegisterStartupScript(this, this.GetType(), "script2", script2, true);
        }

        void Input_rcbxSite()
        {
            SiteCollection siteCollect = SiteDA.SelectAll();
            rcbxSite.DataSource = siteCollect;
            rcbxSite.TextField = "Name";
            rcbxSite.ValueField = "ID";
            rcbxSite.DataBind();
        }

        void Input_rcbxPage(int siteID)
        {
            rcbxPage.Items.Clear();
            rcbxPage.Text = "";
            rcbxPage.Value = null;
            PageCollection pageCollect = PageDA.SelectBySiteID(siteID);
            rcbxPage.DataSource = pageCollect;
            rcbxPage.TextField = "Name";
            rcbxPage.ValueField = "ID";
            rcbxPage.DataBind();

        }

        protected void rcbxSite_SelectedIndexChanged(object sender, EventArgs e)
        {
            int siteid;
            if (int.TryParse(rcbxSite.Value.ToString(), out siteid))
            {
                Input_rcbxPage(siteid);
            }
        }

        protected void rcbxPage_SelectedIndexChanged(object sender, EventArgs e)
        {
            int pageID = int.Parse(rcbxPage.Value.ToString());
            if (pageID > 0)
            {
                BannerCollection bannercollect = new BannerCollection();
                if (txtday.Date != null)
                {
                    bannercollect = BannerDA.SelectNewBannerByPageID(pageID, txtday.Date.Date);
                }
                else
                {
                    bannercollect = BannerDA.SelectNewBannerByPageID(pageID, DateTime.Now.Date);
                }
                    if (bannercollect.Count > 0)
                {
                    rGrid.DataSource = bannercollect;
                    rGrid.DataBind();
                }
            }
        }

        protected void txtday_DateChanged(object sender, EventArgs e)
        {
            if (rcbxPage.Value != null)
            {
                int pageID = int.Parse(rcbxPage.Value.ToString());
                DateTime date = txtday.Date;
                if (date != null && pageID > 0)
                {
                    BannerCollection bannercollect = BannerDA.SelectNewBannerByPageID(pageID, date.Date);
                    if (bannercollect.Count > 0)
                    {
                        rGrid.DataSource = bannercollect;
                        rGrid.DataBind();
                    }
                }
            }
        }
    }
}