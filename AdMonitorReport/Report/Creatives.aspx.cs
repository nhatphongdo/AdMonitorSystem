using System;
using System.Linq;
using System.Web.UI.WebControls;
using AdMonitor.Data;

namespace AdMonitorReport.Report
{
    public partial class Creatives : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(Request["id"]))
            {
                var str = Request["id"].Split('_');
                long campaignId = 0;
                int siteId = 0;
                if (long.TryParse(str[0], out campaignId) && int.TryParse(str[1], out siteId))
                {
                    var context = new AdMonitorDataContext();
                    var banners = (from banner in context.Banners
                                   where banner.CampaignID == campaignId && banner.Page.SiteID == siteId && banner.IsDeleted != true
                                    && banner.Page.IsDeleted != true
                                    && banner.Position.IsDeleted != true
                                    && banner.Position.Site.IsDeleted != true
                                   select new
                                   {
                                       BannerID = banner.ID,
                                       BannerChecksum = banner.Checksum,
                                       Site = banner.Position.Site.Name,
                                       SiteLink = banner.Position.Site.Link,
                                       Page = banner.Page.Name,
                                       PageLink = banner.Page.Link,
                                       Position = banner.Position.Name,
                                       Banner = banner.Source,
                                       Width = banner.Width,
                                       Height = banner.Height
                                   }).OrderBy(b => b.BannerID).ToList();

                    if (banners.Count == 0)
                    {
                        return;
                    }

                    if (!string.IsNullOrEmpty(Request["bannersource"]))
                    {
                        DownloadLink.Value = Request["bannersource"];
                        CreativeObject.ObjectUrl = Request["bannersource"];
                    }
                    else
                    {
                        DownloadLink.Value = banners[0].Banner;
                        CreativeObject.ObjectUrl = banners[0].Banner;
                    }

                    var width = banners[0].Width.HasValue ? banners[0].Width.Value : 0;
                    var height = banners[0].Height.HasValue ? banners[0].Height.Value : 0;
                    if (width > 480)
                    {
                        height = 480 / width * height;
                        width = 480;
                    }
                    if (height > 300)
                    {
                        width = 300 / height * width;
                        height = 300;
                    }
                    if (width == 0 && height == 0)
                    {
                        CreativeObject.Height = Unit.Pixel(300);
                    }
                    else
                    {
                        if (width > 0)
                        {
                            CreativeObject.Width = Unit.Pixel(width);
                        }
                        if (height > 0)
                        {
                            CreativeObject.Height = Unit.Pixel(height);
                        }
                    }

                    PositionView.DataSource = banners;
                    PositionView.DataBind();
                }
            }
        }

        protected void DownloadButton_Click(object sender, EventArgs e)
        {
            Response.Redirect("/Report/DownloadBanner.aspx?link=" + DownloadLink.Value);
        }
    }
}