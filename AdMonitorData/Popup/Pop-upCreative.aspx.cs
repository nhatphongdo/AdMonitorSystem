using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using AdMonitorData.Data;
using System.Text;

namespace AdMonitorData.Popup
{
    public partial class Pop_upCreative : System.Web.UI.Page
    {
        protected long campID = 0, siteID;
        protected StringBuilder viewlistbanner = new StringBuilder();
        protected string msg = "";
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(Request["camp"]) && !string.IsNullOrEmpty(Request["site"]))
            {
                campID = long.Parse(Request["camp"]);
                siteID = long.Parse(Request["site"]);
                BannerCollection bannerCollection = BannerDA.SelectByCampaignID_SiteID(campID, siteID);
                if (bannerCollection.Count > 0)
                {
                    viewlistbanner.Append("<table id='PlanReportCreative' cellspacing='0' cellpadding='0' style=\"width: 100%;\">");
                    string checksum = bannerCollection[0].Checksum;
                    viewlistbanner.Append("<tr> <td colspan=\"3\">"); // banner

                    if (bannerCollection[0].Type.ToLower().Equals("image")) //image
                    {
                        viewlistbanner.Append("<img style='width:auto' src='" + bannerCollection[0].Source + "'/>");
                    }
                    else // flash
                    {
                        viewlistbanner.Append("<embed src='" + bannerCollection[0].Source + "' width='auto' wmode='transparent'></embed>");
                    }
                    viewlistbanner.Append("<tr style='font-weight: bold;'><td>Site Name</td><td>Page Name</td> <td>Position Name</td></tr>");
                    viewlistbanner.Append("<tr><td><a href='" + bannerCollection[0].Page.Site.Link + "' style='text-decoration:none' target='_blank' >" + bannerCollection[0].Page.Site.Name + "</a></td>");
                    viewlistbanner.Append("<td> <a href='" + bannerCollection[0].Page.Link + "' style='text-decoration:none' target='_blank'>" + bannerCollection[0].Page.Name + "</a></td>");
                    viewlistbanner.Append("<td>" + bannerCollection[0].Position.Name + "</td></tr>");
                    for (int i = 1; i < bannerCollection.Count; ++i)
                    {
                        viewlistbanner.Append("</td></tr>");
                        if (bannerCollection[i].Checksum == checksum)
                        {
                            viewlistbanner.Append("<tr><td><a href='" + bannerCollection[i].Page.Site.Link + "' style='text-decoration:none' target='_blank' >" + bannerCollection[i].Page.Site.Name + "</a></td>");
                            viewlistbanner.Append("<td> <a href='" + bannerCollection[i].Page.Link + "' style='text-decoration:none' target='_blank'>" + bannerCollection[i].Page.Name + "</a></td>");
                            viewlistbanner.Append("<td>" + bannerCollection[i].Position.Name + "</td></tr>");
                        }
                        else
                        {
                            checksum = bannerCollection[i].Checksum;
                            viewlistbanner.Append("<tr style='background: #DBDDE0'> <td colspan=\"3\"><br/></td></tr>");
                            viewlistbanner.Append("<tr> <td colspan=\"3\">"); // banner
                            if (bannerCollection[i].Type.ToLower().Equals("image")) //image
                            {
                                viewlistbanner.Append("<img style='width:auto' src='" + bannerCollection[i].Source + "'/>");
                            }
                            else // flash
                            {
                                viewlistbanner.Append("<embed src='" + bannerCollection[i].Source + "' width='auto' wmode='transparent'></embed>");
                            }
                            viewlistbanner.Append("<tr style='font-weight: bold;'><td>Site Name</td><td>Page Name</td> <td>Position Name</td></tr>");
                            viewlistbanner.Append("<tr><td><a href='" + bannerCollection[i].Page.Site.Link + "' style='text-decoration:none' target='_blank' >" + bannerCollection[i].Page.Site.Name + "</a></td>");
                            viewlistbanner.Append("<td> <a href='" + bannerCollection[i].Page.Link + "' style='text-decoration:none' target='_blank'>" + bannerCollection[i].Page.Name + "</a></td>");
                            viewlistbanner.Append("<td>" + bannerCollection[i].Position.Name + "</td></tr>");
                        }
                    }
                    viewlistbanner.Append("</table>");
                }
                else
                {
                    Campaign camp = CampaignDA.SelectByID(campID);
                    Site site = SiteDA.SelectByID(siteID);
                    msg = "Not info";
                }
            }
        }
    }
}