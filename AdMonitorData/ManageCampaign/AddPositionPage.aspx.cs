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
    public partial class AddPositionPage : System.Web.UI.Page
    {
        Data.Banner banner;
        protected string msgerror = "", msg = "";
        protected int bannerNotPosition, bannerAddCampaign_ToDay,bannerNotCampaign,newCampaignToday;
        protected void Page_Load(object sender, EventArgs e)
        {
            bannerNotCampaign = BannerDA.CountBannerNotAddCampaignOrPosition();
            newCampaignToday = CampaignDA.CountNewCampaignToDay();
            bannerAddCampaign_ToDay = BannerDA.CountBannerAddCampaignToDay();
            bannerNotPosition = BannerDA.CountBannerNotAddPosition();
            Input_rcbxSite();
            //   InputGridView();
            if (!IsPostBack)
            {
                // InputGridView();
            }
            else
            {
                //if (rcbxPage.Value == null && rcbxSite.Value == null)
                //{
                //    InputGridView();
                //}
            }
            string script = "$(document).ready(function () { $(\".showimage\").each(function () {$(this).fancybox({'width': '85%','height': '85%','autoScale': false,'transitionIn': 'none','transitionOut': 'none','type': 'iframe' });});});";
            ScriptManager.RegisterStartupScript(this, this.GetType(), "script", script, true);
            string script2 = " $(document).ready(function () {$(\".showbanner\").each(function () {$(this).fancybox({'transitionIn': 'elastic','transitionOut': 'elastic' });});});";
            ScriptManager.RegisterStartupScript(this, this.GetType(), "script2", script2, true);
        }

        protected string EditPosition(string id, string campaign, string position)
        {
            if (string.IsNullOrEmpty(campaign) && string.IsNullOrEmpty(position))
            {
                return "";
            }
            if (!string.IsNullOrEmpty(position) && !string.IsNullOrEmpty(campaign))
            {
                return position;
            }
            if (!string.IsNullOrEmpty(position) && string.IsNullOrEmpty(campaign))
            {
                return position;
            }
            var banner = BannerDA.SelectByID(long.Parse(id));
            if (banner == null)
            {
                return "";
            }
            var listPosition = PositionDA.SelectByPageID(banner.PageID.Value);
            if (listPosition.Count == 0)
            {
                return "Not found positions!";
            }
            StringBuilder result = new StringBuilder("<select style = 'width:150px' id='postion" + id + "' onchange='updatePosition(this, \"" + id + "\", \"result" + id + "\")' >");
            result.Append("<option value=''>Select position</option>");
            foreach (var item in listPosition)
            {
                result.Append("<option value='");
                result.Append(item.ID.ToString());
                result.Append("'>");
                result.Append(item.Name);
                result.Append("</option>");
            }
            result.Append("</select>");

            return result.ToString();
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
                    if (page != null && page.SiteID.ToString().Equals(rcbxSite.Value.ToString()))
                    {
                        literalShowLink.Text = "Link: <a href='" + page.Link + "' TARGET=\"_blank\">View page</a>";

                        var bannerCollect = BannerDA.SelectByPageIDNotPosition(pageID);
                        rGrid.DataSource = bannerCollect;
                    }
                    else
                    {
                        var bannerCollect = BannerDA.SelectBySiteIDNotPosition(int.Parse(rcbxSite.Value.ToString()));
                        rGrid.DataSource = bannerCollect;
                    }
                    rGrid.DataBind();
                }
            }
            else if (rcbxSite.Value != null)
            {
                int siteID = 0;
                if (int.TryParse(rcbxSite.Value.ToString(), out siteID))
                {
                    var bannerCollect = BannerDA.SelectBySiteIDNotPosition(siteID);
                    rGrid.DataSource = bannerCollect;
                    rGrid.DataBind();
                }
            }
            else
            {
                var bannerCollect = BannerDA.SelectBannerNotPosition();
                rGrid.DataSource = bannerCollect;
                rGrid.DataBind();
            }

            //rGrid.DataSource = bannerCollect;
            //rGrid.DataBind();
        }

        protected void LinkButton1_Click(object sender, EventArgs e)
        {
            LinkButton Lnk = (LinkButton)sender;
            int id = int.Parse(Lnk.CommandArgument);
            banner = BannerDA.SelectByID(id);
            banner.IsDeleted = true;
            BannerDA.Update(banner);
            msg = "Banner deleted";
            this.Page.Response.Redirect(Request.Url.ToString());
        }

        protected void gridviewdata_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName.Equals("MyCustomCommand"))
            {
                GridViewRow clickedRow = ((LinkButton)e.CommandSource).NamingContainer as GridViewRow;
                Label lblID = (Label)clickedRow.FindControl("LinkButton1");
            }
        }

        protected void rcbxPage_SelectedIndexChanged(object sender, EventArgs e)
        {
            rGrid.PageIndex = 0;
            // InputGridView();
        }

        protected void rcbxSite_SelectedIndexChanged(object sender, EventArgs e)
        {
            int siteid;
            if (int.TryParse(rcbxSite.Value.ToString(), out siteid))
            {
                Input_rcbxPage(siteid);
            }
            rGrid.PageIndex = 0;
            //  InputGridView();

        }

        protected void rGrid_PageIndexChanged(object sender, EventArgs e)
        {
        }

        protected void rGrid_PageSizeChanged(object sender, EventArgs e)
        {
            // InputGridView();
        }

        protected void rGrid_Load(object sender, EventArgs e)
        {
            InputGridView();
        }
    }
}