using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using AdMonitorData.Data;

namespace AdMonitorData
{
    public partial class AddCampaignPage : System.Web.UI.Page
    {
        protected string msgerror = "", msg = "";
        protected string sitecb = "", idpage = "", idposition;
        protected int flag = 0;
        protected int bannerNotAddCampaign, bannerAddCampaign_ToDay;
        protected int newCampaignToday;
        //private static int siteID;
        //public static int SiteID
        //{
        //    get { return siteID; }
        //    set { siteID = value; }
        //}
        //private static int pageID;
        //public static int PageID
        //{
        //    get { return pageID; }
        //    set { pageID = value; }
        //}
        protected void Page_Load(object sender, EventArgs e)
        {
            newCampaignToday = CampaignDA.CountNewCampaignToDay();
            bannerAddCampaign_ToDay = BannerDA.CountBannerAddCampaignToDay();
            bannerNotAddCampaign = BannerDA.CountBannerNotAddCampaign();
            Input_rcbxSite();
            if (!IsPostBack)
            {
                if (Session["site_page"] != null)
                {
                    string session = Session["site_page"].ToString();
                    string [] items = session.Split(new char[] { '_' }, StringSplitOptions.RemoveEmptyEntries); 
                    int pageID = 0;
                    int siteID = 0;
                    if (items.Count() > 0)
                    {
                        siteID = int.Parse(items[0]);
                        pageID = int.Parse(items[1]);
                    }
                    if (pageID > 0)
                    {
                        Input_rcbxPage(siteID);
                        rcbxSite.Value = siteID;
                        rcbxSite.Text = SiteDA.SelectByID(siteID).Name;
                        rcbxPage.Value = pageID;
                        rcbxPage.Text = PageDA.SelectByID(pageID).Name;
                    }
                    else if (siteID > 0)
                    {
                        rcbxSite.Value = siteID;
                        rcbxSite.Text = SiteDA.SelectByID(siteID).Name;
                        Input_rcbxPage(siteID);
                    }
                }
            }
            else
            {

            }
            string script = "$(document).ready(function () { $(\".showimage\").each(function () {$(this).fancybox({'width': '85%','height': '85%','autoScale': false,'transitionIn': 'none','transitionOut': 'none','type': 'iframe' });});});";
            ScriptManager.RegisterStartupScript(this, this.GetType(), "script", script, true);
            string script2 = " $(document).ready(function () {$(\".showbanner\").each(function () {$(this).fancybox({'transitionIn': 'elastic','transitionOut': 'elastic' });});});";
            ScriptManager.RegisterStartupScript(this, this.GetType(), "script2", script2, true);
            string script3 = "$(document).ready(function () { $(\".showcampaignpage\").each(function () {$(this).fancybox({'width': '85%','height': '80%','autoScale': true,'transitionIn': 'none','transitionOut': 'none','type': 'iframe' });});});";
            ScriptManager.RegisterStartupScript(this, this.GetType(), "script3", script3, true);
        }

        protected string EditPosition(string id, string position)
        {
            if (!string.IsNullOrEmpty(position))
            {
                return "<b>Position: </b>" + position;
            }
            return null;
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

        void InputGridView()
        {
            if (rcbxPage.Value != null)
            {
                int pageID = 0;
                if (int.TryParse(rcbxPage.Value.ToString(), out pageID))
                {
                    AdMonitorData.Data.Page page = PageDA.SelectByID(pageID);
                    if (page != null)
                    {
                        literalShowLink.Text = "Link: <a href='" + page.Link + "' TARGET=\"_blank\">View page</a>";
                    }
                    var bannerCollect = BannerDA.SelectBannerNotAddCampaignByPageID(pageID);
                    rGrid.DataSource = bannerCollect;
                }
            }
            else if (rcbxSite.Value != null)
            {
                int siteID = 0;
                if (int.TryParse(rcbxSite.Value.ToString(), out siteID))
                {
                    var bannerCollect = BannerDA.SelectBannerNotAddCampaignBySiteID(siteID);
                    rGrid.DataSource = bannerCollect;
                }
            }
            else
            {
                var bannerCollect = BannerDA.SelectBannerNotAddCampaign();
                rGrid.DataSource = bannerCollect;
            }
            rGrid.DataBind();
            if (rcbxPage.Value != null && rcbxSite.Value != null)
            {
                Session["site_page"] = rcbxSite.Value.ToString() + "_" + rcbxPage.Value.ToString();
            }
        }

        protected void LinkButton1_Click(object sender, EventArgs e)
        {
            LinkButton Lnk = (LinkButton)sender;
            int id = int.Parse(Lnk.CommandArgument);
            Data.Banner banner = BannerDA.SelectByID(id);
            banner.IsDeleted = true;
            BannerDA.Update(banner);
            msg = "Banner deleted";
            this.Page.Response.Redirect(Request.Url.ToString());
        }

        protected void rcbxSite_SelectedIndexChanged(object sender, EventArgs e)
        {
            int siteid;
            if (int.TryParse(rcbxSite.Value.ToString(), out siteid))
            {
                Input_rcbxPage(siteid);
            }
            literalShowLink.Text = "";
            rGrid.PageIndex = 0;
        }

        protected void rcbxPage_SelectedIndexChanged(object sender, EventArgs e)
        {
            rGrid.PageIndex = 0;
        }


        protected void rGrid_PageIndexChanged(object sender, EventArgs e)
        {
            //rGrid.CurrentPageIndex = e.NewPageIndex;
            //ResetGridviewData();
            //rGrid.DataBind();
        }

        protected void rGrid_PageSizeChanged(object sender, EventArgs e)
        {
            //rGrid.CurrentPageIndex = 0;
            //ResetGridviewData();
            // rGrid.DataBind();
        }

        protected void rGrid_Load(object sender, EventArgs e)
        {
            InputGridView();
        }
    }
}