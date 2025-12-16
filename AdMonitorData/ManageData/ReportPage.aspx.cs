using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using AdMonitorData.Data.Core;
using System.Data;
using System.Text;
using AdMonitorData.Data;
using System.Collections;

namespace AdMonitorData
{
    public partial class ReportPage : System.Web.UI.Page
    {
        protected string msg = "", msgerror = "", msgBrand = "", msgSector = "", msgSite = "";
        protected Report report = new Report();
        protected int id;
        protected DataTable tbl;
        protected void Page_Load(object sender, EventArgs e)
        {
            msgerror = "";
           InputData_crbxSite();
           InputData_rcbxSector();
           InputData_rcbxProduct();
           InputData_rcbxAdvertiser();
           InputData_rcbxBrand();
        }

        protected void ProcessReport()
        {


        }

        protected void reportbutton_Click(object sender, EventArgs e)
        {
            msgerror = "";
            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("<html><head><meta http-equiv=\"content-type\" content=\"text/html; charset=utf-8\"></head><body><table border='1'>");
                    var query = (from brand in context.Brands
                                 from model in context.Models
                                 from campaign in context.Campaigns
                                 from banner in context.Banners
                                 from site in context.Sites
                                 from publisher in context.Publishers
                                 from page in context.Pages
                                 from typepage in context.TypePages
                                 from sector in context.Sectors
                                 from groub in context.Groups
                                 from product in context.Products
                                 from advertiser in context.Advertisers
                                 from position in context.Positions
                                 from positionPrice in context.PositionPrices
                                 //from datebannerrun in context.DateBannerRuns
                                 where
                                     brand.ProductID == product.ID
                                     && brand.AdvertiserID == advertiser.ID
                                     && model.BrandID == brand.ID
                                     && campaign.ModelID == model.ID
                                     && banner.CampaignID == campaign.ID
                                     && banner.PageID == page.ID
                                     && banner.PositionID == position.ID
                                     && position.TypePageID == typepage.ID
                                     && positionPrice.PositionID == position.ID
                                     && typepage.SiteID == site.ID
                                     && site.PublisherID == publisher.ID
                                     && product.GroupID == groub.ID
                                     && page.SiteID == site.ID
                                     && page.TypePageID == typepage.ID
                                     && groub.SectorID == sector.ID
                                     //&& datebannerrun.BannerID == banner.ID
                                     // orderby campaign.StartDate ascending
                                     && campaign.IsDeleted != true
                                     && position.IsDeleted != true
                                     && page.IsDeleted != true
                                     && site.IsDeleted != true
                                     && banner.IsDeleted != true
                                     && typepage.IsDeleted != true
                                     && sector.IsDeleted != true
                                     && groub.IsDeleted != true
                                     && product.IsDeleted != true
                                     && advertiser.IsDeleted != true
                                     && brand.IsDeleted != true
                                     && model.IsDeleted != true
                                 select new
                                 {
                                     BannerID = banner.ID,
                                     BrandName = brand.Name,
                                     ModelName = model.Name,
                                     CampaignID = campaign.ID,
                                     PositionID = position.ID,
                                     CampaignName = campaign.Name,
                                     CampaignStartDay = campaign.StartDate,
                                     CampaignEndDay = campaign.EndDate,
                                     SiteName = site.Name,
                                     PageName = page.Name,
                                     TypePageName = typepage.Name,
                                     SectorName = sector.Name,
                                     GroupName = groub.Name,
                                     ProductName = product.Name,
                                     Size = position.Size,
                                     AdNewAtatus = campaign.AdNewStatus,
                                     AdvertiserName = advertiser.Name,
                                     PositionName = position.Name,
                                     price = positionPrice.Price,
                                 });
                    var queryLast = from qry in query select qry;
                    
                #region comment
                    //if (!string.IsNullOrEmpty(rcbxSector.Value.ToString()))
                    //{
                    //    queryLast = queryLast.Where(qry => qry.SectorName == rcbxSector.Text);
                    //}

                    //if (!string.IsNullOrEmpty(rcbxAdvertiser.Value.ToString()))
                    //{
                    //    queryLast = queryLast.Where(qry => qry.AdvertiserName == rcbxAdvertiser.Text);
                    //}

                    //if (!string.IsNullOrEmpty(rcbxProduct.Value.ToString()))
                    //{
                    //    queryLast = queryLast.Where(qry => qry.ProductName == rcbxProduct.Text);
                    //}

                    //if (!string.IsNullOrEmpty(rcbxBrand.Value.ToString()))
                    //{
                    //    queryLast = queryLast.Where(qry => qry.BrandName == rcbxBrand.Text);
                    //}

                    //if (!string.IsNullOrEmpty(rcbxSite.Value.ToString()))
                    //{
                    //    queryLast = queryLast.Where(qry => qry.SiteName == rcbxSite.Text);
                    //}
                    //if (!string.IsNullOrEmpty(txtfromday.Text) && !string.IsNullOrEmpty(txttoday.Text))
                    //{
                    //    DateTime fromdate = new DateTime();
                    //    DateTime todate = new DateTime();
                    //    fromdate = DateTime.ParseExact(txtfromday.Text, "dd/MM/yyyy", null);
                    //    todate = DateTime.ParseExact(txttoday.Text, "dd/MM/yyyy", null);
                    //    queryLast = queryLast.Where(qry => qry.CampaignStartDay >= fromdate.Date);
                    //    queryLast = queryLast.Where((qry) => qry.CampaignEndDay <= todate.Date);
                    //}

                    //else if (!string.IsNullOrEmpty(txtfromday.Text))
                    //{
                    //    DateTime fromdate = new DateTime();
                    //    fromdate = DateTime.ParseExact(txtfromday.Text, "dd/MM/yyyy", null);
                    //    queryLast = queryLast.Where(qry => qry.CampaignStartDay >= fromdate.Date);
                    //}

                    //else if (!string.IsNullOrEmpty(txttoday.Text))
                    //{
                    //    DateTime todate = new DateTime();
                    //    todate = DateTime.ParseExact(txttoday.Text, "dd/MM/yyyy", null);
                    //    queryLast = queryLast.Where(qry => qry.CampaignEndDay <= todate.Date);
                    //}
                    #endregion

                    if (queryLast.Count() == 0)
                    {
                        msgerror = "No result with these criteria!";
                        return;
                    }

                    // Column name
                    sb.AppendLine("<tr>");
                    sb.AppendLine("<th>Brand</th>");
                    sb.AppendLine("<th>Model</th>");
                    sb.AppendLine("<th>Campaign</th>");
                    sb.AppendLine("<th>Campaign Starting Day</th>");
                    sb.AppendLine("<th>Campaign End Day</th>");
                    sb.AppendLine("<th>Banner Start Day</th>");
                    sb.AppendLine("<th>Banner Stop Day</th>");
                    sb.AppendLine("<th>Site</th>");
                    sb.AppendLine("<th>Page</th>");
                    sb.AppendLine("<th>Type page</th>");
                    sb.AppendLine("<th>Sector</th>");
                    sb.AppendLine("<th>Group</th>");
                    sb.AppendLine("<th>Product</th>");
                    sb.AppendLine("<th>Size</th>");
                    sb.AppendLine("<th>Ad News Status</th>");
                    sb.AppendLine("<th>Advertiser</th>");
                    sb.AppendLine("<th>Position</th>");
                    sb.AppendLine("<th>Price</th>");
                    sb.AppendLine("<th>Day</th>");
                    sb.AppendLine("<th>Spot cost</th>");
                    sb.AppendLine("</tr>");
                    DateBannerRun bannerstartday, bannerendday;
                    long pri, spotcost;
                    long dateRunCampaign;
                    foreach (var item in queryLast)
                    {
                        DateBannerRunDA.GetStartEndDateRunBanner(item.BannerID, out bannerstartday, out bannerendday, out dateRunCampaign);
                        
                        //PositionPriceCollection posPriceCollect = PositionPriceDA.SelectByPositionID(item.PositionID);
                        //if (posPriceCollect.Count > 1)
                        //{
                        //    foreach (var i in posPriceCollect)
                        //    {

                        //    }
                        //}
                        sb.AppendLine("<tr>");
                        sb.AppendLine(string.Format("<td>{0}</td>\n", item.BrandName));
                        sb.AppendLine(string.Format("<td>{0}</td>\n", item.ModelName));
                        sb.AppendLine(string.Format("<td>{0}</td>\n", item.CampaignName));
                        sb.AppendLine(string.Format("<td>{0}</td>\n", bannerstartday.Date.HasValue ? bannerstartday.Date.Value.ToString("MM-dd-yyyy") : ""));
                        sb.AppendLine(string.Format("<td>{0}</td>\n", bannerendday.Date.HasValue ? bannerendday.Date.Value.ToString("MM-dd-yyyy") : ""));
                        sb.AppendLine(string.Format("<td>{0}</td>\n", bannerstartday.Date.HasValue ? bannerstartday.Date.Value.ToString("MM-dd-yyyy") : ""));
                        sb.AppendLine(string.Format("<td>{0}</td>\n", bannerendday.Date.HasValue ? bannerendday.Date.Value.ToString("MM-dd-yyyy") : ""));                       
                        sb.AppendLine(string.Format("<td>{0}</td>\n", item.SiteName));
                        sb.AppendLine(string.Format("<td>{0}</td>\n", item.PageName));
                        sb.AppendLine(string.Format("<td>{0}</td>\n", item.TypePageName));
                        sb.AppendLine(string.Format("<td>{0}</td>\n", item.SectorName));
                        sb.AppendLine(string.Format("<td>{0}</td>\n", item.GroupName));
                        sb.AppendLine(string.Format("<td>{0}</td>\n", item.ProductName));
                        sb.AppendLine(string.Format("<td>{0}</td>\n", item.Size));
                        sb.AppendLine(string.Format("<td>{0}</td>\n", item.AdNewAtatus));
                        sb.AppendLine(string.Format("<td>{0}</td>\n", item.AdvertiserName));
                        sb.AppendLine(string.Format("<td>{0}</td>\n", item.PositionName));
                        sb.AppendLine(string.Format("<td>{0}</td>\n", item.price));

                        if (dateRunCampaign == 0)
                        {
                            sb.AppendLine(string.Format("<td>{0}</td>\n", "1"));
                            pri = Convert.ToInt32(item.price);
                            spotcost = pri;
                            sb.AppendLine(string.Format("<td>{0}</td>\n", spotcost));
                        }
                        else
                        {
                            sb.AppendLine(string.Format("<td>{0}</td>\n", Convert.ToInt32(dateRunCampaign)));
                            
                            long.TryParse(item.price.Value.ToString(), out pri);
                            spotcost = pri * dateRunCampaign;
                            sb.AppendLine(string.Format("<td>{0}</td>\n", spotcost));
                        }
                        sb.AppendLine("</tr>");
                    }
                
                sb.AppendLine("</table></body></html>");
                Response.Clear();
                Response.Buffer = true;
                Response.ContentType = "application/vnd.ms-excel";
                Response.Charset = "utf-8";
                Response.AddHeader("Content-Disposition", "attachment;filename=AdmonitorReport.xls");
                Response.ContentEncoding = Encoding.UTF8;
                Response.Write(sb.ToString());
                Response.End();
            }
        }

        protected void viewbutton_Click(object sender, EventArgs e)
        {
            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {    
                var query = from brand in context.Brands
                            from model in context.Models
                            from campaign in context.Campaigns
                            from banner in context.Banners
                            from site in context.Sites
                            from publisher in context.Publishers
                            from page in context.Pages
                            from typepage in context.TypePages
                            from sector in context.Sectors
                            from groub in context.Groups
                            from product in context.Products
                            from advertiser in context.Advertisers
                            //from avpro in context.AdvertiserProducts
                            from position in context.Positions
                            where brand.ProductID == product.ID && brand.AdvertiserID == advertiser.ID
                            && model.BrandID == brand.ID
                            && campaign.ModelID == model.ID
                            && banner.CampaignID == campaign.ID && banner.PageID == page.ID && banner.PositionID == position.ID
                            && position.SiteID == site.ID && position.TypePageID == typepage.ID
                            && typepage.SiteID == site.ID
                            && site.PublisherID == publisher.ID
                            && product.GroupID == groub.ID
                            && brand.AdvertiserID == advertiser.ID
                            //&& avpro.AdvertiserID == advertiser.ID && avpro.ProductID == product.ID
                            && page.SiteID == site.ID && page.TypePageID == typepage.ID
                            && groub.SectorID == sector.ID
                            select new
                            {
                                BrandName = brand.Name,
                                ModelName = model.Name,
                                CampaignName = campaign.Name,
                                CampaignStartDay = campaign.StartDate,
                                CampaignEndDay = campaign.EndDate,
                                SiteName = site.Name,
                                PageName = page.Name,
                                TypePageName = typepage.Name,
                                SectorName = sector.Name,
                                GroupName = groub.Name,
                                ProductName = product.Name,
                                Size = position.Size,
                                AdNewAtatus = campaign.AdNewStatus,
                                AdvertiserName = advertiser.Name,
                                PositionName = position.Name,
                                price = position.Price,
                                day = campaign.EndDate - campaign.StartDate,
                                spotcost = position.Price *(campaign.EndDate.Value.Day-campaign.StartDate.Value.Day),
                            };
                gridviewdata.DataSource = query;
                gridviewdata.DataBind();

            }
        }

        void InputData_rcbxSector()
        {
            var sectorCollect = SectorDA.SelectAll();
            rcbxSector.DataSource = sectorCollect;
            rcbxSector.ValueField = "ID";
            rcbxSector.TextField = "Name";
            rcbxSector.DataBind();
        }

        void InputData_rcbxAdvertiser()
        {
            var advertiserCollect = AdvertiserDA.SelectAll();
            rcbxAdvertiser.DataSource = advertiserCollect;
            rcbxAdvertiser.ValueField = "ID";
            rcbxAdvertiser.TextField = "Name";
            rcbxAdvertiser.DataBind();
        }

        void InputData_rcbxProduct()
        {
            var productCollect = ProductDA.SelectAll();
            rcbxProduct.DataSource = productCollect;
            rcbxProduct.ValueField = "ID";
            rcbxProduct.TextField = "Name";
            rcbxProduct.DataBind();
        }

        void InputData_rcbxBrand()
        {
            var brandCollect = BrandDA.SelectAll();
            rcbxBrand.DataSource = brandCollect;
            rcbxBrand.ValueField = "ID";
            rcbxBrand.TextField = "Name";
            rcbxBrand.DataBind();
        }

        void InputData_crbxSite()
        {
            var siteCollect = SiteDA.SelectAll();
            rcbxSite.DataSource = siteCollect;
            rcbxSite.ValueField = "ID";
            rcbxSite.TextField = "Name";
            rcbxSite.DataBind();
        }
    }
}