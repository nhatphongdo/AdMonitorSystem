using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Linq.Dynamic;
using System.Web.UI;
using AdMonitor.Data;
using AdMonitorReport.Model;
using DevExpress.XtraPivotGrid;
using AdMonitor.Data.Core;
using DevExpress.XtraPrinting;
using DevExpress.XtraPrintingLinks;
using PivotFieldDisplayTextEventArgs = DevExpress.Web.ASPxPivotGrid.PivotFieldDisplayTextEventArgs;

namespace AdMonitorReport.Report
{
    public partial class PlanReport : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(Request["action"]) && Request["action"].ToLower() == "export")
            {
                BuildTreeList(0, "");

                SavedInformation.Set("ReportLoaded", true);
                GeneratePivot();
                Export(false);
                return;
            }

            if (!IsPostBack)
            {
                var context = new AdMonitorDataContext();
                if (CacheManager.HasValue(CacheManager.GetCacheName(CacheManager.ADVERTISER, CacheManager.LIST, "Name_ID")))
                {
                    cbxAdvertiser.DataSource = CacheManager.GetValue(CacheManager.GetCacheName(CacheManager.ADVERTISER, CacheManager.LIST, "Name_ID"));
                }
                else
                {
                    var advertisers = context.Advertisers.Where(a => a.IsDeleted != true).OrderBy(a => a.Name).Select(a => new
                    {
                        a.Name,
                        a.ID
                    });
                    CacheManager.AddCache(CacheManager.GetCacheName(CacheManager.ADVERTISER, CacheManager.LIST, "Name_ID"), advertisers);
                    cbxAdvertiser.DataSource = advertisers;
                }
                cbxAdvertiser.DataBind();

                if (CacheManager.HasValue(CacheManager.GetCacheName(CacheManager.BRAND, CacheManager.LIST, "Name")))
                {
                    cbxBrand.DataSource = CacheManager.GetValue(CacheManager.GetCacheName(CacheManager.BRAND, CacheManager.LIST, "Name"));
                }
                else
                {
                    var brands = context.Brands.Where(b => b.IsDeleted != true).OrderBy(b => b.Name).GroupBy(b => b.Name).Select(b => new
                    {
                        b.Key
                    });
                    CacheManager.AddCache(CacheManager.GetCacheName(CacheManager.BRAND, CacheManager.LIST, "Name"), brands);
                    cbxBrand.DataSource = brands;
                }
                cbxBrand.DataBind();

                cbxUSD.Checked = true;
                cbxVND.Checked = true;

                SavedInformation.Set("ReportLoaded", false);
                SavedInformation.Set("IsEditing", true);
            }

            var advertiserIds =
                (CampaignsInformation.Contains("Advertisers")
                     ? CampaignsInformation.Get("Advertisers").ToString()
                     : string.Empty).Split(new char[]
                                               {
                                                   ';'
                                               }, StringSplitOptions.RemoveEmptyEntries);
            foreach (var advertiser in advertiserIds)
            {
                BuildTreeList(long.Parse(advertiser), "", true);
            }

            var brandIds =
                (CampaignsInformation.Contains("Brands")
                     ? CampaignsInformation.Get("Brands").ToString()
                     : string.Empty).Split(new char[]
                                               {
                                                   ';'
                                               }, StringSplitOptions.RemoveEmptyEntries);
            foreach (var brand in brandIds)
            {
                BuildTreeList(0, brand, true);
            }

            if (!SavedInformation.Contains("IsEditing") || (bool)SavedInformation.Get("IsEditing") == false)
            {
                if (SavedInformation.Contains("ReportLoaded") && (bool)SavedInformation.Get("ReportLoaded") == true)
                {
                    GeneratePivot();
                }
            }

            // Register full post back requests
            ScriptManager.GetCurrent(this).RegisterPostBackControl(buttonSaveAs);
        }

        protected void btnAdvertiser_Click(object sender, EventArgs e)
        {
            if (cbxAdvertiser.Value != null && !string.IsNullOrEmpty(cbxAdvertiser.Value.ToString()))
            {
                cbxBrand.Value = null;
                var index = treeList.Nodes.Count;
                BuildTreeList(long.Parse(cbxAdvertiser.Value.ToString()), "", true);

                if (index >= 0 && index < treeList.Nodes.Count)
                {
                    treeList.Nodes[index].Selected = true;
                }

                var advertisers = CampaignsInformation.Contains("Advertisers") ? CampaignsInformation.Get("Advertisers") : string.Empty;
                advertisers += ";" + cbxAdvertiser.Value.ToString();
                CampaignsInformation.Set("Advertisers", advertisers);
            }
        }

        protected void btnBrand_Click(object sender, EventArgs e)
        {
            if (cbxBrand.Value != null && !string.IsNullOrEmpty(cbxBrand.Value.ToString()))
            {
                cbxAdvertiser.Value = null;
                var index = treeList.Nodes.Count;
                BuildTreeList(0, cbxBrand.Value.ToString(), true);

                if (index >= 0 && index < treeList.Nodes.Count)
                {
                    treeList.Nodes[index].Selected = true;
                }

                var brands = CampaignsInformation.Contains("Brands") ? CampaignsInformation.Get("Brands") : string.Empty;
                brands += ";" + cbxBrand.Value.ToString();
                CampaignsInformation.Set("Brands", brands);
            }
        }

        protected void BuildTreeList(long advertiserID, string brandName, bool forceRefresh = false)
        {
            var context = new AdMonitorDataContext();
            var banners = new List<PlanBannerItem>();

            if (!forceRefresh && CacheManager.HasValue(CacheManager.GetCacheName(CacheManager.PLAN_REPORT_CAMPAIGN_SELECTION, CacheManager.LIST, Request["prefix"], CacheScope.Session)))
            {
                banners = (List<PlanBannerItem>)CacheManager.GetValue(CacheManager.GetCacheName(CacheManager.PLAN_REPORT_CAMPAIGN_SELECTION, CacheManager.LIST, Request["prefix"], CacheScope.Session));
            }
            else
            {
                var startTime = new DateTime(1970, 1, 1);
                var endTime = DateTime.Now.AddDays(1);
                if (Period.SelectedItem == null)
                {
                    return;
                }

                if (Period.SelectedItem.Value.ToString() == "0")
                {
                    if (dateFrom.Value == null || dateTo.Value == null || dateFrom.Date > dateTo.Date)
                    {
                        return;
                    }

                    // Date range
                    startTime = dateFrom.Date;
                    endTime = dateTo.Date;
                }
                else
                {
                    endTime = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
                    startTime = endTime.AddMonths(-int.Parse(Period.SelectedItem.Value.ToString()));
                }

                if (advertiserID > 0)
                {
                    banners = (from bannerRun in context.DateBannerRuns
                               where bannerRun.Date >= startTime && bannerRun.Date <= endTime
                                && bannerRun.Banner.Campaign.Model.Brand.Advertiser.ID == advertiserID
                                && bannerRun.Banner.IsDeleted != true
                                && bannerRun.Banner.Campaign.IsDeleted != true
                                && bannerRun.Banner.Campaign.Model.IsDeleted != true
                                && bannerRun.Banner.Campaign.Model.Brand.IsDeleted != true
                                && bannerRun.Banner.Campaign.Model.Brand.Product.IsDeleted != true
                                && bannerRun.Banner.Campaign.Model.Brand.Product.Group.IsDeleted != true
                                && bannerRun.Banner.Campaign.Model.Brand.Product.Group.Sector.IsDeleted != true
                                && bannerRun.Banner.Campaign.Model.Brand.Advertiser.IsDeleted != true
                                && bannerRun.Banner.Page.IsDeleted != true
                                && bannerRun.Banner.Page.TypePage.IsDeleted != true
                                && bannerRun.Banner.Page.TypePage.Site.IsDeleted != true
                                && bannerRun.Banner.Page.TypePage.Site.Publisher.IsDeleted != true
                                && bannerRun.Banner.Position.IsDeleted != true
                               select new PlanBannerItem()
                               {
                                   Advertiser = bannerRun.Banner.Campaign.Model.Brand.Advertiser.Name,
                                   AdvertiserID = bannerRun.Banner.Campaign.Model.Brand.Advertiser.ID,
                                   Brand = bannerRun.Banner.Campaign.Model.Brand.Name,
                                   BrandID = bannerRun.Banner.Campaign.Model.Brand.ID,
                                   Campaign = bannerRun.Banner.Campaign.Name,
                                   CampaignID = bannerRun.Banner.Campaign.ID,
                                   //CampaignDate = bannerRun.Banner.Campaign.StartDate,
                                   Site = bannerRun.Banner.Page.TypePage.Site.Name,
                                   SiteID = bannerRun.Banner.Page.TypePage.Site.ID,
                                   //Page = bannerRun.Banner.Page.Name,
                                   //PageID = bannerRun.Banner.PageID,
                                   //BannerID = bannerRun.BannerID,
                                   //Checksum = bannerRun.Banner.Checksum,
                                   Parent = string.Empty,
                                   IsChecked = true,
                               })
                               .Distinct()
                               .OrderBy(b => b.Advertiser).ThenBy(b => b.Brand).ThenBy(b => b.Campaign).ThenBy(b => b.Site)
                               .ToList();
                }
                else
                {
                    banners = (from bannerRun in context.DateBannerRuns
                               where bannerRun.Date >= startTime && bannerRun.Date <= endTime
                                && bannerRun.Banner.Campaign.Model.Brand.Name == brandName
                                && bannerRun.Banner.IsDeleted != true
                                && bannerRun.Banner.Campaign.IsDeleted != true
                                && bannerRun.Banner.Campaign.Model.IsDeleted != true
                                && bannerRun.Banner.Campaign.Model.Brand.IsDeleted != true
                                && bannerRun.Banner.Campaign.Model.Brand.Product.IsDeleted != true
                                && bannerRun.Banner.Campaign.Model.Brand.Product.Group.IsDeleted != true
                                && bannerRun.Banner.Campaign.Model.Brand.Product.Group.Sector.IsDeleted != true
                                && bannerRun.Banner.Page.IsDeleted != true
                                && bannerRun.Banner.Page.TypePage.IsDeleted != true
                                && bannerRun.Banner.Page.TypePage.Site.IsDeleted != true
                                && bannerRun.Banner.Page.TypePage.Site.Publisher.IsDeleted != true
                                && bannerRun.Banner.Position.IsDeleted != true
                               select new PlanBannerItem()
                               {
                                   Advertiser = bannerRun.Banner.Campaign.Model.Brand.Advertiser.Name,
                                   AdvertiserID = bannerRun.Banner.Campaign.Model.Brand.Advertiser.ID,
                                   Brand = bannerRun.Banner.Campaign.Model.Brand.Name,
                                   BrandID = bannerRun.Banner.Campaign.Model.Brand.ID,
                                   Campaign = bannerRun.Banner.Campaign.Name,
                                   CampaignID = bannerRun.Banner.Campaign.ID,
                                   //CampaignDate = bannerRun.Banner.Campaign.StartDate,
                                   Site = bannerRun.Banner.Page.TypePage.Site.Name,
                                   SiteID = bannerRun.Banner.Page.TypePage.Site.ID,
                                   //Page = bannerRun.Banner.Page.Name,
                                   //PageID = bannerRun.Banner.PageID,
                                   //BannerID = bannerRun.BannerID,
                                   //Checksum = bannerRun.Banner.Checksum,
                                   Parent = string.Empty,
                                   IsChecked = true,
                               })
                               .Distinct()
                               .OrderBy(b => b.Advertiser).ThenBy(b => b.Brand).ThenBy(b => b.Campaign).ThenBy(b => b.Site)
                               .ToList();
                }

                // Reconstruct the hierarchy
                var advertiser = new PlanBannerItem();
                var brand = new PlanBannerItem();
                var campaign = new PlanBannerItem();
                var site = 0L;
                for (var i = 0; i < banners.Count(); )
                {
                    if (advertiser.AdvertiserID != banners[i].AdvertiserID)
                    {
                        // Begin a new advertiser
                        banners.Insert(i, new PlanBannerItem()
                        {
                            ID = banners[i].AdvertiserID.ToString(),
                            Advertiser = banners[i].Advertiser,
                            AdvertiserID = banners[i].AdvertiserID,
                            Brand = string.Empty,
                            Campaign = string.Empty,
                            //CampaignDate = banners[i].CampaignDate,
                            Site = string.Empty,
                            Parent = string.Empty
                        });

                        // Reset
                        advertiser = banners[i];
                        brand = new PlanBannerItem();
                        campaign = new PlanBannerItem();
                        site = 0;
                    }
                    else if (brand.BrandID != banners[i].BrandID)
                    {
                        // Begin a new brand
                        banners.Insert(i, new PlanBannerItem()
                        {
                            ID = string.Format("{0}_{1}", advertiser.ID, banners[i].BrandID),
                            Advertiser = string.Empty,
                            Brand = banners[i].Brand,
                            BrandID = banners[i].BrandID,
                            Campaign = string.Empty,
                            //CampaignDate = banners[i].CampaignDate,
                            Site = string.Empty,
                            Parent = advertiser.ID
                        });

                        // Reset
                        brand = banners[i];
                        campaign = new PlanBannerItem();
                        site = 0;
                    }
                    else if (campaign.CampaignID != banners[i].CampaignID)
                    {
                        // Begin a new campaign
                        banners.Insert(i, new PlanBannerItem()
                        {
                            ID = string.Format("{0}_{1}_{2}", advertiser.ID, brand.ID, banners[i].CampaignID),
                            Advertiser = string.Empty,
                            Brand = string.Empty,
                            Campaign = banners[i].Campaign,
                            CampaignID = banners[i].CampaignID,
                            //CampaignDate = banners[i].CampaignDate,
                            Site = string.Empty,
                            Parent = string.Format("{0}_{1}", advertiser.ID, banners[i].BrandID)
                        });

                        // Reset
                        campaign = banners[i];
                        site = 0;
                    }
                    else
                    {
                        if (site != banners[i].SiteID)
                        {
                            banners[i].ID = string.Format("{0}_{1}_{2}_{3}", advertiser.ID, brand.ID, banners[i].CampaignID, banners[i].SiteID);
                            banners[i].Advertiser = string.Empty;
                            banners[i].Brand = string.Empty;
                            banners[i].Campaign = string.Empty;
                            banners[i].Parent = string.Format("{0}_{1}_{2}", advertiser.ID, brand.ID, banners[i].CampaignID);
                            site = banners[i].SiteID;
                        }
                        else
                        {
                            // Remove banners in same site
                            banners.RemoveAt(i);
                            --i;
                        }
                    }

                    ++i;
                }

                var oldBanners = treeList.DataSource as List<PlanBannerItem>;
                if (oldBanners != null)
                {
                    var isOldValue = false;
                    if (advertiserID > 0)
                    {
                        // Add by Advertiser
                        if (oldBanners.Any(b => b.AdvertiserID == advertiserID))
                        {
                            isOldValue = true;
                        }
                    }
                    else
                    {
                        // Add by Brand
                        if (oldBanners.Any(b => b.Brand.ToLower() == brandName.ToLower()))
                        {
                            isOldValue = true;
                        }
                    }

                    if (!isOldValue)
                    {
                        // Pre-pend old banners
                        banners.InsertRange(0, oldBanners);
                    }
                }

                CacheManager.AddCache(CacheManager.GetCacheName(CacheManager.PLAN_REPORT_CAMPAIGN_SELECTION, CacheManager.LIST, Request["prefix"]), banners, CacheScope.Session);
            }

            treeList.DataSource = banners;
            treeList.DataBind();

            // Update selection fron cache to list
            //var selection = CacheManager.GetValue(CacheManager.GetCacheName(CacheManager.PLAN_REPORT_CAMPAIGN_SELECTION, "Selection", Request["prefix"], CacheScope.Session)) ??
            //                string.Empty;
            //var checkedItems = selection.ToString().Split(new char[]
            //                                                  {
            //                                                      ';'
            //                                                  }, StringSplitOptions.RemoveEmptyEntries);
            //foreach (var item in checkedItems)
            //{
            //    var banner = banners.FirstOrDefault(b => b.ID == item);
            //    if (banner != null)
            //    {
            //        banner.IsChecked = true;
            //    }
            //}

            if (forceRefresh)
            {
                treeList.ExpandAll();
            }

            btnSeePlanReport.Enabled = treeList.Nodes.Count > 0;
            UpdateTime.Visible = treeList.Nodes.Count > 0;
        }

        protected void btnSeePlanReport_Click(object sender, EventArgs e)
        {
            if (cbxVND.Checked == false && cbxUSD.Checked == false)
            {
                return;
            }

            SavedInformation.Set("ReportLoaded", true);
            GeneratePivot(true);

            PlanReportUpdatePanel.Update();
            ScriptManager.RegisterStartupScript(this, this.GetType(), "hideConfigurationPane", "<script type='text/javascript'>hideConfiguration();</script>", false);
        }

        protected void Export(bool saveAs)
        {
            if (listExportFormat.SelectedItem == null || listExportFormat.SelectedItem.Value == null)
            {
                return;
            }
            
            PlanReportPivot.Fields.Remove(fieldCreative);

            var dataSource = PlanReportPivot.DataSource as List<PlanBannerItem>;

            var fileName = "PlanReport";

            var printingSystem = new PrintingSystem();

            var printableGrid = new PrintableComponentLink
                                    {
                                        Component = PivotGridReportExporter,
                                        PrintingSystem = printingSystem
                                    };

            var compositeLink = new CompositeLink();
            compositeLink.Links.AddRange(new object[] { printableGrid });
            compositeLink.PrintingSystem = printingSystem;

            var emptyLink = new Link();
            emptyLink.CreateDetailArea += (sender, args) =>
                                          {
                                              args.Graph.DrawString("", new RectangleF(0, 0, 0, 30));
                                          };

            var textLink = new Link(printingSystem);
            textLink.CreateDetailArea += (sender, args) =>
                                         {
                                             args.Graph.Font = new Font("Tahoma", 8);
                                             var size = args.Graph.MeasureString("Exchange rates");
                                             args.Graph.DrawString("Exchange rates", Color.Black, new RectangleF(0, 0, size.Width * 2, 20), BorderSide.None);
                                         };
            compositeLink.Links.AddRange(new object[] { emptyLink, textLink });

            var minDate = dataSource.Min(b => b.Date).GetValueOrDefault();
            var maxDate = dataSource.Max(b => b.Date).GetValueOrDefault();
            var context = new AdMonitorDataContext();
            var exchangeRates = context.Rates.Where(r => r.DateModify >= minDate && r.DateModify <= maxDate);
            foreach (var rate in exchangeRates.GroupBy(r => new
            {
                r.DateModify.GetValueOrDefault().Month,
                r.DateModify.GetValueOrDefault().Year
            }).OrderBy(r => r.Key.Year).ThenBy(r => r.Key.Month))
            {
                var rateLink = new Link(printingSystem);
                rateLink.CreateDetailArea += (sender, args) =>
                {
                    args.Graph.Font = new Font("Tahoma", 7);
                    var size = args.Graph.MeasureString(string.Format("{0:00}-{1:0000}", rate.Key.Month, rate.Key.Year));
                    args.Graph.DrawString(string.Format("{0:00}-{1:0000}", rate.Key.Month, rate.Key.Year), Color.Black, new RectangleF(0, 0, size.Width * 2, 20), BorderSide.None);
                    var size2 = args.Graph.MeasureString(string.Format("{0:##,###} VNĐ / 1 USD", Math.Round(1 / rate.Average(r => r.ExchangeRate).GetValueOrDefault(), 0)));
                    args.Graph.DrawString(string.Format("{0:##,###} VNĐ / 1 USD", Math.Round(1 / rate.Average(r => r.ExchangeRate).GetValueOrDefault(), 0)), Color.Black, new RectangleF(size.Width * 2, 0, size2.Width * 2, 20), BorderSide.None);
                };
                compositeLink.Links.Add(rateLink);
            }

            compositeLink.Images.Add(new Bitmap(Image.FromFile(Server.MapPath("~/Content/images/report_header.jpg")), 750, 26));
            compositeLink.Images.Add(new Bitmap(Image.FromFile(Server.MapPath("~/Content/images/report_footer.jpg")), 750, 98));
            var headerArea = new PageHeaderArea();
            headerArea.Content.AddRange(new string[] { "[Image 0]", "", "" });
            var footerArea = new PageFooterArea();
            footerArea.Content.AddRange(new string[] { "[Image 1]", "", "" });

            compositeLink.PageHeaderFooter = new PageHeaderFooter(headerArea, footerArea);

            compositeLink.CreateDocument();

            using (var stream = new MemoryStream())
            {
                Response.Clear();
                Response.Buffer = false;

                switch (listExportFormat.SelectedItem.Value.ToString())
                {
                    case "0":
                        compositeLink.PrintingSystem.ExportOptions.Pdf.DocumentOptions.Author = "VietDev Corporation";
                        compositeLink.PrintingSystem.ExportToPdf(stream);

                        Response.AppendHeader("Content-Type", "application/pdf");
                        Response.AppendHeader("Content-Transfer-Encoding", "binary");
                        Response.AppendHeader("Content-Disposition", string.Format("attachment; filename={0}.pdf", fileName));
                        break;
                    case "1":
                        compositeLink.PrintingSystem.ExportOptions.Xls.SheetName = "Plan Report";
                        compositeLink.PrintingSystem.ExportOptions.Xlsx.SheetName = "Plan Report";
                        compositeLink.PrintingSystem.ExportToXls(stream);

                        Response.AppendHeader("Content-Type", "application/vnd.ms-excel");
                        Response.AppendHeader("Content-Transfer-Encoding", "binary");
                        Response.AppendHeader("Content-Disposition", string.Format("attachment; filename={0}.xls", fileName));
                        break;
                    case "2":
                        PivotGridReportExporter.ExportMhtToResponse(fileName, "utf-8", "Plan Report", true, saveAs);
                        break;
                    case "3":
                        compositeLink.PrintingSystem.ExportToRtf(stream);

                        Response.AppendHeader("Content-Type", "text/rtf");
                        Response.AppendHeader("Content-Transfer-Encoding", "binary");
                        Response.AppendHeader("Content-Disposition", string.Format("attachment; filename={0}.rtf", fileName));
                        break;
                    case "4":
                        PivotGridReportExporter.ExportTextToResponse(fileName, saveAs);
                        break;
                    case "5":
                        compositeLink.PrintingSystem.ExportOptions.Html.CharacterSet = "utf-8";
                        compositeLink.PrintingSystem.ExportOptions.Html.EmbedImagesInHTML = true;
                        compositeLink.PrintingSystem.ExportOptions.Html.Title = "Plan Report";
                        compositeLink.PrintingSystem.ExportToHtml(stream);

                        Response.AppendHeader("Content-Type", "text/html");
                        Response.AppendHeader("Content-Transfer-Encoding", "binary");
                        Response.AppendHeader("Content-Disposition", string.Format("attachment; filename={0}.html", fileName));
                        break;
                    default:
                        break;
                }

                Response.BinaryWrite(stream.GetBuffer());
                Response.End();
            }
            printingSystem.Dispose();
        }

        protected void buttonSaveAs_Click(object sender, EventArgs e)
        {
            Export(true);
        }

        protected void buttonOpen_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "openFile", string.Format("<script type='text/javascript'>window.open('{0}&action=export')</script>", this.Request.Url), false);
        }

        protected void GeneratePivot(bool forceReload = false)
        {
            if (!SavedInformation.Contains("ReportLoaded") || (bool)SavedInformation.Get("ReportLoaded") != true)
            {
                return;
            }

            if (!forceReload && CacheManager.HasValue(CacheManager.GetCacheName(CacheManager.PLAN_REPORT, CacheManager.SINGLE, Request["prefix"], CacheScope.Session)))
            {
                PlanReportPivot.DataSource = CacheManager.GetValue(CacheManager.GetCacheName(CacheManager.PLAN_REPORT, CacheManager.SINGLE, Request["prefix"], CacheScope.Session));
            }
            else
            {
                // Get all banners of selected Campaigns
                var dataSource = treeList.DataSource as List<PlanBannerItem>;
                if (dataSource == null)
                {
                    return;
                }

                var startTime = new DateTime(1970, 1, 1);
                var endTime = DateTime.Now.AddDays(1);
                if (Period.SelectedItem == null)
                {
                    return;
                }

                if (Period.SelectedItem.Value.ToString() == "0")
                {
                    if (dateFrom.Value == null || dateTo.Value == null || dateFrom.Date > dateTo.Date)
                    {
                        return;
                    }

                    // Date range
                    startTime = dateFrom.Date;
                    endTime = dateTo.Date;
                }
                else
                {
                    endTime = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
                    startTime = endTime.AddMonths(-int.Parse(Period.SelectedItem.Value.ToString()));
                }

                UpdateSelection(dataSource);

                var context = new AdMonitorDataContext();
                var banners = (from bannerRun in context.DateBannerRuns
                               where bannerRun.Date >= startTime && bannerRun.Date <= endTime
                                 && bannerRun.Banner.IsDeleted != true
                                 && bannerRun.Banner.Campaign.IsDeleted != true
                                 && bannerRun.Banner.Campaign.Model.IsDeleted != true
                                 && bannerRun.Banner.Campaign.Model.Brand.IsDeleted != true
                                 && bannerRun.Banner.Campaign.Model.Brand.Product.IsDeleted != true
                                 && bannerRun.Banner.Campaign.Model.Brand.Product.Group.IsDeleted != true
                                 && bannerRun.Banner.Campaign.Model.Brand.Product.Group.Sector.IsDeleted != true
                                 && bannerRun.Banner.Campaign.Model.Brand.Advertiser.IsDeleted != true
                                 && bannerRun.Banner.Page.IsDeleted != true
                                 && bannerRun.Banner.Page.TypePage.IsDeleted != true
                                 && bannerRun.Banner.Page.TypePage.Site.IsDeleted != true
                                 && bannerRun.Banner.Page.TypePage.Site.Publisher.IsDeleted != true
                                 && bannerRun.Banner.Position.IsDeleted != true
                               select new PlanBannerItem()
                               {
                                   Advertiser = bannerRun.Banner.Campaign.Model.Brand.Advertiser.Name,
                                   AdvertiserID = bannerRun.Banner.Campaign.Model.Brand.Advertiser.ID,
                                   BannerID = bannerRun.Banner.ID,
                                   Brand = bannerRun.Banner.Campaign.Model.Brand.Name,
                                   BrandID = bannerRun.Banner.Campaign.Model.Brand.ID,
                                   Campaign = bannerRun.Banner.Campaign.Name,
                                   CampaignID = bannerRun.Banner.Campaign.ID,
                                   CampaignDate = bannerRun.Banner.Campaign.StartDate,
                                   Site = bannerRun.Banner.Page.TypePage.Site.Name,
                                   SiteID = bannerRun.Banner.Page.TypePage.Site.ID,
                                   Page = bannerRun.Banner.Page.Name,
                                   PageID = bannerRun.Banner.Page.ID,
                                   //Checksum = bannerRun.Banner.Checksum,
                                   Parent = string.Empty,
                                   Price = bannerRun.Banner.Position.PositionPrices.OrderByDescending(p => p.DateModify).FirstOrDefault(p => p.DateModify < bannerRun.Date && p.IsDeleted != true).Price,
                                   PriceUSD = bannerRun.Banner.Position.PositionPrices.OrderByDescending(p => p.DateModify).FirstOrDefault(p => p.DateModify < bannerRun.Date && p.IsDeleted != true).Price
                                             * context.Rates.Where(r => r.IsDeleted != true).OrderByDescending(r => r.DateModify).FirstOrDefault(r => r.DateModify < bannerRun.Date).ExchangeRate * 1000,
                                   Date = bannerRun.Date,
                                   CreativeID = bannerRun.Banner.CampaignID.ToString() + "_" + bannerRun.Banner.Page.TypePage.SiteID.ToString()
                               });

                var selectedSites = dataSource.Where(b => b.IsChecked && b.SiteID > 0);

                var predicate = PredicateBuilder.False<PlanBannerItem>();
                predicate = selectedSites.Aggregate(predicate, (current, site) => current.Or(b => b.CampaignID == site.CampaignID && b.SiteID == site.SiteID));

                banners = banners.Where(predicate);

                var tmpBanners = banners.ToList();
                if (tmpBanners.Count > 0)
                {
                    var dateList = new List<PlanBannerItem>();
                    var minDate = tmpBanners.Where(t => t.Date.HasValue).Min(t => t.Date).Value;
                    var maxDate = tmpBanners.Where(t => t.Date.HasValue).Max(t => t.Date).Value;
                    for (var date = minDate; date <= maxDate; date = date.AddDays(1))
                    {
                        dateList.Add(new PlanBannerItem()
                        {
                            Date = date
                        });
                    }

                    tmpBanners.AddRange(dateList);

                    CacheManager.AddCache(CacheManager.GetCacheName(CacheManager.PLAN_REPORT, CacheManager.SINGLE, Request["prefix"]), tmpBanners, CacheScope.Session);
                    PlanReportPivot.DataSource = tmpBanners;
                }
            }

            PlanReportPivot.DataBind();

            if (rdbDay.Checked)
            {
                if (!PlanReportPivot.Fields.Contains(fieldDateWeek))
                {
                    PlanReportPivot.Fields.Add(fieldDateWeek);
                    PlanReportPivot.Groups[1].Add(fieldDateWeek);
                }
                if (!PlanReportPivot.Fields.Contains(fieldDateDay))
                {
                    PlanReportPivot.Fields.Add(fieldDateDay);
                    PlanReportPivot.Groups[1].Add(fieldDateDay);
                }
            }
            else if (rdbWeek.Checked)
            {
                // Hide Day field
                PlanReportPivot.Fields.Remove(fieldDateDay);
                if (!PlanReportPivot.Fields.Contains(fieldDateWeek))
                {
                    PlanReportPivot.Fields.Add(fieldDateWeek);
                    PlanReportPivot.Groups[1].Add(fieldDateWeek);
                }
            }
            else if (rdbMonth.Checked)
            {
                // Hide Day field and Week field
                PlanReportPivot.Fields.Remove(fieldDateDay);
                PlanReportPivot.Fields.Remove(fieldDateWeek);
            }

            if (cbxVND.Checked)
            {
                if (!PlanReportPivot.Fields.Contains(fieldPrice))
                {
                    PlanReportPivot.Fields.Add(fieldPrice);
                }
            }
            else
            {
                PlanReportPivot.Fields.Remove(fieldPrice);
            }

            if (cbxUSD.Checked)
            {
                if (!PlanReportPivot.Fields.Contains(fieldPriceUSD))
                {
                    PlanReportPivot.Fields.Add(fieldPriceUSD);
                }
            }
            else
            {
                PlanReportPivot.Fields.Remove(fieldPriceUSD);
            }
        }

        protected void UpdateSelection(List<PlanBannerItem> dataSource)
        {
            dataSource.ForEach(a => a.IsChecked = false);

            foreach (var node in treeList.GetSelectedNodes())
            {
                var item = dataSource.FirstOrDefault(i => i.ID.ToString() == node.Key);
                if (item != null)
                {
                    item.IsChecked = node.Selected;
                }
            }
        }

        protected void PlanReportPivot_CustomCellStyle(object sender, DevExpress.Web.ASPxPivotGrid.PivotCustomCellStyleEventArgs e)
        {
            if (e.Value != null && e.Value.ToString() != string.Empty && e.ColumnValueType == DevExpress.XtraPivotGrid.PivotGridValueType.Value && e.RowValueType == DevExpress.XtraPivotGrid.PivotGridValueType.Value)
            {
                e.CellStyle.BackColor = System.Drawing.Color.FromArgb(61, 153, 206);
                e.CellStyle.ForeColor = System.Drawing.Color.Transparent;
            }
        }

        protected void PlanReportPivot_CustomFieldValueCells(object sender, DevExpress.Web.ASPxPivotGrid.PivotCustomFieldValueCellsEventArgs e)
        {
            for (var i = e.GetCellCount(false) - 1; i >= 0; i--)
            {
                var cell = e.GetCell(false, i);
                if (cell == null)
                {
                    continue;
                }

                if (cell.Value == null && cell.ValueType == DevExpress.XtraPivotGrid.PivotGridValueType.Value)
                {
                    e.Remove(cell);
                }
            }

            for (var i = e.GetCellCount(true) - 1; i >= 0; i--)
            {
                var cell = e.GetCell(true, i);
                if (cell == null || cell.Field == null)
                {
                    continue;
                }

                if (cell.Field == fieldPriceUSD && cell.ValueType == DevExpress.XtraPivotGrid.PivotGridValueType.Value)
                {
                    if (cbxVND.Checked == true && cbxUSD.Checked == true)
                    {
                        // Keep only VND cell if both are enabled
                        e.Remove(cell);
                    }
                }
            }
        }

        protected void PlanReportPivot_CustomCellDisplayText(object sender, DevExpress.Web.ASPxPivotGrid.PivotCellDisplayTextEventArgs e)
        {
            if (e.ColumnValueType == DevExpress.XtraPivotGrid.PivotGridValueType.Value)
            {
                e.DisplayText = string.Empty;
            }
        }

        protected void PivotGridReportExporter_CustomExportCell(object sender, DevExpress.Web.ASPxPivotGrid.Export.WebCustomExportCellEventArgs e)
        {
            if (e.DataField != null && e.DataField.Area == DevExpress.XtraPivotGrid.PivotArea.DataArea)
            {
                if (e.DataField == fieldPrice && e.Value != null && e.Value.ToString() != string.Empty)
                {
                    e.Appearance.BackColor = System.Drawing.Color.FromArgb(61, 153, 206);
                    e.Brick.TextValue = string.Empty;
                }

                if (e.ColumnValue.ValueType == DevExpress.XtraPivotGrid.PivotGridValueType.GrandTotal || e.RowValue.ValueType == DevExpress.XtraPivotGrid.PivotGridValueType.GrandTotal)
                {
                    // This is grand total
                    e.Appearance.BackColor = System.Drawing.Color.FromArgb(87, 176, 227);
                    if (e.ColumnField == fieldPrice)
                    {
                        e.Brick.TextValue = (Convert.ToInt64(e.Value) * 1000).ToString("##,#đ");
                    }
                    else if (e.ColumnField == fieldPriceUSD)
                    {
                        e.Brick.TextValue = Convert.ToDouble(e.Value).ToString("$##,#.00");
                    }
                }
            }
        }

        protected void PivotGridReportExporter_CustomExportHeader(object sender, DevExpress.Web.ASPxPivotGrid.Export.WebCustomExportHeaderEventArgs e)
        {
            e.Appearance.BackColor = System.Drawing.Color.FromArgb(87, 176, 227);
        }

        protected void PivotGridReportExporter_CustomExportFieldValue(object sender, DevExpress.Web.ASPxPivotGrid.Export.WebCustomExportFieldValueEventArgs e)
        {
            if (e.ValueType == DevExpress.XtraPivotGrid.PivotGridValueType.Total)
            {
                e.Appearance.BackColor = System.Drawing.Color.FromArgb(135, 199, 235);
            }
            else if (e.ValueType == DevExpress.XtraPivotGrid.PivotGridValueType.GrandTotal)
            {
                e.Appearance.BackColor = System.Drawing.Color.FromArgb(87, 176, 227);
            }
            else if (e.ValueType == DevExpress.XtraPivotGrid.PivotGridValueType.Value)
            {
                e.Appearance.BackColor = System.Drawing.Color.FromArgb(165, 221, 236);
                if (e.Field.GroupInterval == DevExpress.XtraPivotGrid.PivotGroupInterval.DateMonth)
                {
                    e.Brick.TextValue = new DateTime(DateTime.Now.Year, (int)e.Value, 1).ToString("MMMM");
                }
                else if (e.Field.GroupInterval == PivotGroupInterval.DateWeekOfYear)
                {
                    e.Brick.TextValue = string.Format("Week {0}", e.Value);
                }

                if (e.Field == fieldPrice || e.Field == fieldPriceUSD)
                {
                    e.Brick.TextValue = string.Empty;
                }
            }
        }

        protected void PlanReportPivot_FieldValueDisplayText(object sender, PivotFieldDisplayTextEventArgs e)
        {
            if ((e.Field == fieldPrice || e.Field == fieldPriceUSD) && e.ValueType == PivotGridValueType.Value)
            {
                e.DisplayText = string.Empty;
            }
        }

        protected void PlanReportPivot_HtmlCellPrepared(object sender, DevExpress.Web.ASPxPivotGrid.PivotHtmlCellPreparedEventArgs e)
        {
            if (e.RowValueType != PivotGridValueType.GrandTotal)
            {
                // Set content of tooltip
                var result = string.Empty;
                result = string.Format("<label>Advertiser</label><strong>{0}</strong><br />",
                                       e.GetFieldValue(fieldAdvertiser));
                result += string.Format("<label>Brand</label><strong>{0}</strong><br />", e.GetFieldValue(fieldBrand));
                result += string.Format("<label>Campaign</label><strong>{0}</strong><br />",
                                        e.GetFieldValue(fieldCampaign));
                result += string.Format("<label>Site</label><strong>{0}</strong><br />", e.GetFieldValue(fieldSite));
                if (e.GetFieldValue(fieldDateDay) != null && e.GetFieldValue(fieldDateMonth) != null && e.GetFieldValue(fieldDateYear) != null)
                {
                    result += string.Format("<label>Time</label><strong>{0:00}/{1:00}/{2:0000}</strong><br />",
                                            e.GetFieldValue(fieldDateDay), e.GetFieldValue(fieldDateMonth),
                                            e.GetFieldValue(fieldDateYear));
                }
                e.Cell.Attributes.Add("tooltip", result);
            }
        }
    }
}