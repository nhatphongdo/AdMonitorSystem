using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Web.UI;
using AdMonitor.Data;
using DevExpress.Web.ASPxPivotGrid;
using AdMonitor.Data.Core;
using DevExpress.XtraPrinting;
using DevExpress.XtraPrintingLinks;
using XtraPivotGrid = DevExpress.XtraPivotGrid;

namespace AdMonitorReport.Report
{
    public partial class CrosstabReport : System.Web.UI.Page
    {
        private ReportProcessor _reportProcessor;
        private bool bounded;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(Request["action"]) && Request["action"].ToLower() == "export")
            {
                SavedInformation.Set("ReportLoaded", true);
                ReloadReport();
                Export(false);
                return;
            }

            if (!IsPostBack)
            {
                ChooseAttributesButton.ClientSideEvents.Click = string.Format(@"function(s,e) {{ showAttributePopup('{0}'); }}", Request["prefix"]);

                FieldName.Items.Clear();
                foreach (var item in ReportAttributes.Attributes.Keys)
                {
                    if (!string.IsNullOrEmpty(ReportAttributes.Attributes[item].DataType))
                    {
                        FieldName.Items.Add(item, string.Format("{0}_{1}", item, ReportAttributes.Attributes[item].DataType));
                    }
                }

                SavedInformation.Set("ReportLoaded", false);
                SavedInformation.Set("IsEditing", true);
            }

            // Reset information
            if (AttributesInformationHidden.Contains("Rows"))
            {
                RowsInformationLabel.Text = AttributesInformationHidden.Get("Rows").ToString().Replace(";", "\n");
            }
            if (AttributesInformationHidden.Contains("Columns"))
            {
                ColumnsInformationLabel.Text = AttributesInformationHidden.Get("Columns").ToString().Replace(";", "\n");
            }
            if (AttributesInformationHidden.Contains("Units"))
            {
                UnitsInformationLabel.Text = AttributesInformationHidden.Get("Units").ToString().Replace(";", "\n");
            }

            if (IsPostBack && Request["__EVENTTARGET"] == CrosstabUpdatePanel.ClientID)
            {
                if (Request["__EVENTARGUMENT"].ToLower() == "detailview")
                {
                    SavedInformation.Set("ShowDrillDown", true);
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "showDrilldown", "<script type='text/javascript'>ShowDrillDown();</script>", false);
                }
                else if (Request["__EVENTARGUMENT"].ToLower() == "export")
                {
                    BindGridView(SavedInformation.Get("ColumnIndex").ToString(), SavedInformation.Get("RowIndex").ToString());
                    DetailGridViewExporter.WriteXlsxToResponse("Crosstab Detail", true);
                }
            }

            if (!SavedInformation.Contains("IsEditing") || (bool)SavedInformation.Get("IsEditing") == false)
            {
                if (SavedInformation.Contains("ReportLoaded") && (bool)SavedInformation.Get("ReportLoaded") == true)
                {
                    // Regenerate report
                    ReloadReport();
                }

                if (SavedInformation.Contains("ShowDrillDown") && SavedInformation.Contains("ColumnIndex") && SavedInformation.Contains("RowIndex"))
                {
                    string columnIndexValue = SavedInformation.Get("ColumnIndex").ToString(), rowIndexValue = SavedInformation.Get("RowIndex").ToString();
                    if (!string.IsNullOrEmpty(columnIndexValue) && !string.IsNullOrEmpty(rowIndexValue))
                    {
                        BindGridView(columnIndexValue, rowIndexValue);
                    }
                }
            }

            // Register full post back requests
            ScriptManager.GetCurrent(this).RegisterPostBackControl(buttonSaveAs);
            ScriptManager.GetCurrent(this).RegisterPostBackControl(buttonOpen);
        }

        protected void Export(bool saveAs)
        {
            if (listExportFormat.SelectedItem == null || listExportFormat.SelectedItem.Value == null)
            {
                return;
            }

            var fileName = "Crosstab";

            var printingSystem = new PrintingSystem();

            var printableGrid = new PrintableComponentLink
            {
                Component = PivotGridReportExporter,
                PrintingSystem = printingSystem
            };

            var compositeLink = new CompositeLink();
            compositeLink.Links.AddRange(new object[] { printableGrid });
            compositeLink.PrintingSystem = printingSystem;

            var emptyLink = new Link(printingSystem);
            emptyLink.CreateDetailArea += (sender, args) =>
            {
                args.Graph.DrawString("", new RectangleF(0, 0, 0, 30));
            };

            //var textLink = new Link(printingSystem);
            //textLink.CreateDetailArea += (sender, args) =>
            //{
            //    args.Graph.Font = new Font("Tahoma", 8);
            //    var size = args.Graph.MeasureString("Exchange rates");
            //    args.Graph.DrawString("Exchange rates", Color.Black, new RectangleF(0, 0, size.Width * 2, 20), BorderSide.None);
            //};
            compositeLink.Links.AddRange(new object[] { emptyLink });

            //var minDate = dataSource.Min(b => b.Date).GetValueOrDefault();
            //var maxDate = dataSource.Max(b => b.Date).GetValueOrDefault();
            //var context = new AdMonitorDataContext();
            //var exchangeRates = context.Rates.Where(r => r.DateModify >= minDate && r.DateModify <= maxDate);
            //foreach (var rate in exchangeRates.GroupBy(r => new
            //{
            //    r.DateModify.GetValueOrDefault().Month,
            //    r.DateModify.GetValueOrDefault().Year
            //}).OrderBy(r => r.Key.Year).ThenBy(r => r.Key.Month))
            //{
            //    var rateLink = new Link(printingSystem);
            //    rateLink.CreateDetailArea += (sender, args) =>
            //    {
            //        args.Graph.Font = new Font("Tahoma", 7);
            //        var size = args.Graph.MeasureString(string.Format("{0:00}-{1:0000}", rate.Key.Month, rate.Key.Year));
            //        args.Graph.DrawString(string.Format("{0:00}-{1:0000}", rate.Key.Month, rate.Key.Year), Color.Black, new RectangleF(0, 0, size.Width * 2, 20), BorderSide.None);
            //        var size2 = args.Graph.MeasureString(string.Format("{0:##,###} VNĐ / 1 USD", Math.Round(1 / rate.Average(r => r.ExchangeRate).GetValueOrDefault(), 0)));
            //        args.Graph.DrawString(string.Format("{0:##,###} VNĐ / 1 USD", Math.Round(1 / rate.Average(r => r.ExchangeRate).GetValueOrDefault(), 0)), Color.Black, new RectangleF(size.Width * 2, 0, size2.Width * 2, 20), BorderSide.None);
            //    };
            //    compositeLink.Links.Add(rateLink);
            //}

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
                        compositeLink.PrintingSystem.ExportOptions.Xls.SheetName = "Crosstab Report";
                        compositeLink.PrintingSystem.ExportOptions.Xlsx.SheetName = "Crosstab Report";
                        compositeLink.PrintingSystem.ExportToXls(stream);

                        Response.AppendHeader("Content-Type", "application/vnd.ms-excel");
                        Response.AppendHeader("Content-Transfer-Encoding", "binary");
                        Response.AppendHeader("Content-Disposition", string.Format("attachment; filename={0}.xls", fileName));
                        break;
                    case "2":
                        PivotGridReportExporter.ExportMhtToResponse(fileName, "utf-8", "Crosstab Report", true, saveAs);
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
                        compositeLink.PrintingSystem.ExportOptions.Html.Title = "Crosstab Report";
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

        protected void buttonOpen_Click(object sender, EventArgs e)
        {
            Export(false);
        }

        protected void buttonSaveAs_Click(object sender, EventArgs e)
        {
            Export(true);
        }

        protected void PivotGridReport_CustomCellDisplayText(object sender, DevExpress.Web.ASPxPivotGrid.PivotCellDisplayTextEventArgs e)
        {
            if (e.DataField == null)
            {
                return;
            }

            if (e.DataField.Area != DevExpress.XtraPivotGrid.PivotArea.DataArea)
            {
                return;
            }

            var fieldAttribute = ReportAttributes.Units.Values.FirstOrDefault(a => a.FieldName == e.DataField.FieldName);
            if (e.DataField.SummaryDisplayType == DevExpress.Data.PivotGrid.PivotSummaryDisplayType.Default && fieldAttribute != null && fieldAttribute.DisplayFormat == "C" && e.Value != null)
            {
                if (CurrencyTypeUSD.Checked)
                {
                    e.DisplayText = Convert.ToDouble(e.Value).ToString("$##,#.00");
                }
                else if (CurrencyTypeVND.Checked)
                {
                    e.DisplayText = (Convert.ToInt64(e.Value) * 1000).ToString("##,#đ");
                }
            }

            if (e.DataField.SummaryDisplayType != DevExpress.Data.PivotGrid.PivotSummaryDisplayType.Default)
            {
                if (e.Value.ToString() == "0")
                {
                    e.DisplayText = string.Empty;
                }
            }
        }

        protected void GenerateReport_Click(object sender, EventArgs e)
        {
            SavedInformation.Set("ReportLoaded", true);
            var reportContent = ReloadReport(true);

            if (reportContent != string.Empty)
            {
                using (var context = new AdMonitorDataContext())
                {
                    var report = new AdMonitor.Data.Report();
                    report.CreatedBy = Page.User.Identity.Name;
                    report.CreatedOn = DateTime.Now;
                    //report.Name = ReportNameTextbox.Text;
                    report.ReportContent = reportContent;
                    report.Type = 1;

                    context.Reports.InsertOnSubmit(report);
                    context.SubmitChanges();
                }
            }

            // Clear filter values
            FieldName.Value = null;
            TextFieldValue.Value = null;
            SpinFieldValue.Value = null;
            ListFieldValue.Value = null;
            ListFieldValue.Items.Clear();
            FromDateFieldValue.Value = null;
            ToDateFieldValue.Value = null;
            FilterConfigurations.ActiveViewIndex = -1;

            CrosstabUpdatePanel.Update();
            ScriptManager.RegisterStartupScript(this, this.GetType(), "hideConfigurationPane", "<script type='text/javascript'>hideConfiguration();</script>", false);
        }

        protected string ReloadReport(bool forceReload = false)
        {
            if (!SavedInformation.Contains("ReportLoaded") || (bool)SavedInformation.Get("ReportLoaded") != true)
            {
                return string.Empty;
            }

            if (!forceReload && CacheManager.HasValue(CacheManager.GetCacheName(CacheManager.CROSSTAB_REPORT, CacheManager.SINGLE, Request["prefix"], CacheScope.Session)))
            {
                _reportProcessor = (ReportProcessor)CacheManager.GetValue(CacheManager.GetCacheName(CacheManager.CROSSTAB_REPORT, CacheManager.SINGLE, Request["prefix"], CacheScope.Session));

                _reportProcessor.PivotGrid = null;
                _reportProcessor.PivotGrid = PivotGridReport;
                _reportProcessor.Currency = CurrencyTypeVND.Checked ? ReportProcessor.CurrencyType.VND : ReportProcessor.CurrencyType.USD;
                _reportProcessor.Generate();

                PivotGridReport.OptionsView.ShowHorizontalScrollBar = false;
                PivotGridReport.DataSource = _reportProcessor.DataSource;
                PivotGridReport.DataBind();

                return _reportProcessor.Criteria;
            }
            else
            {
                var reportContent = "[Row]:" + (AttributesInformationHidden.Contains("Rows") ? AttributesInformationHidden.Get("Rows") : string.Empty) +
                    "\n[Column]:" + (AttributesInformationHidden.Contains("Columns") ? AttributesInformationHidden.Get("Columns") : string.Empty) +
                    "\n[Unit]:" + (AttributesInformationHidden.Contains("Units") ? AttributesInformationHidden.Get("Units") : string.Empty);

                // Build filter expression
                var filter = string.Empty;
                foreach (var attr in ReportAttributes.Attributes.Keys)
                {
                    if (FilterInformationHidden.Contains(attr))
                    {
                        if (filter != string.Empty)
                        {
                            filter += " && ";
                        }

                        filter += "(";
                        var attribute = ReportAttributes.Attributes[attr];
                        var values = FilterInformationHidden.Get(attr).ToString().Split(new char[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
                        for (var i = 0; i < values.Length; i++)
                        {
                            switch (attribute.DataType.ToLower())
                            {
                                case "number":
                                    filter += string.Format("({0} == {1})", attribute.FieldName, values[i]);
                                    break;
                                case "datetime":
                                    var fieldName = attribute.FieldName;
                                    if (fieldName.Contains("(") && fieldName.Contains(")"))
                                    {
                                        // Get the "real" field name only
                                        fieldName = fieldName.Substring(fieldName.IndexOf("(") + 1,
                                                                        fieldName.IndexOf(")") - fieldName.IndexOf("(") - 1);
                                    }
                                    var dateStrings = values[i].Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                                    if (dateStrings.Length >= 2)
                                    {
                                        var date1 = new DateTime(1970, 1, 1).AddMilliseconds(long.Parse(dateStrings[0]));
                                        var date2 = new DateTime(1970, 1, 1).AddMilliseconds(long.Parse(dateStrings[1]));
                                        filter += string.Format("({0} >= Convert.ToDateTime(\"{1}\") && {0} <= Convert.ToDateTime(\"{2}\"))", fieldName,
                                            date1.ToString(), date2.ToString());
                                    }
                                    break;
                                case "comboxbox":
                                    filter += string.Format("({0} == \"{1}\")", attribute.FieldName, values[i].Replace("\"", "\\\""));
                                    break;
                                default:
                                    filter += string.Format("({0} == \"{1}\")", attribute.FieldName, values[i].Replace("\"", "\\\""));
                                    break;
                            }

                            if (i < values.Length - 1)
                            {
                                filter += " || ";
                            }
                        }
                        filter += ")";
                    }
                }
                reportContent += "\n[Filter]:" + filter;

                var startTime = new DateTime(1970, 1, 1);
                var endTime = DateTime.Now.AddDays(1);
                if (Period.SelectedItem == null)
                {
                    return reportContent;
                }

                if (Period.SelectedItem.Value.ToString() == "0")
                {
                    if (FromDate.Value == null || ToDate.Value == null || FromDate.Date > ToDate.Date)
                    {
                        return reportContent;
                    }

                    // Date range
                    startTime = FromDate.Date;
                    endTime = ToDate.Date;
                }
                else
                {
                    endTime = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
                    startTime = endTime.AddMonths(-int.Parse(Period.SelectedItem.Value.ToString()));
                }

                var context = new AdMonitorDataContext();
                var dataSource = from bannerRun in context.DateBannerRuns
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
                                 group bannerRun by new
                                 {
                                     AdvertiserName = bannerRun.Banner.Campaign.Model.Brand.Advertiser.Name,
                                     BrandName = bannerRun.Banner.Campaign.Model.Brand.Name,
                                     CampaignName = bannerRun.Banner.Campaign.Name,
                                     CampaignStartDate = bannerRun.Banner.Campaign.StartDate,
                                     CampaignEndDate = bannerRun.Banner.Campaign.EndDate,
                                     GroupName = bannerRun.Banner.Campaign.Model.Brand.Product.Group.Name,
                                     ModelName = bannerRun.Banner.Campaign.Model.Name,
                                     PageName = bannerRun.Banner.Page.Name,
                                     PositionName = bannerRun.Banner.Position.Name,
                                     ProductName = bannerRun.Banner.Campaign.Model.Brand.Product.Name,
                                     SectorName = bannerRun.Banner.Campaign.Model.Brand.Product.Group.Sector.Name,
                                     SiteName = bannerRun.Banner.Position.Site.Name,
                                     RunDay = bannerRun.Date.Value.Day,
                                     RunMonth = bannerRun.Date.Value.Month,
                                     RunYear = bannerRun.Date.Value.Year,
                                     Price = bannerRun.Banner.Position.PositionPrices.OrderByDescending(p => p.DateModify).FirstOrDefault(p => p.DateModify < bannerRun.Date && p.IsDeleted != true).Price,
                                     PriceUSD = bannerRun.Banner.Position.PositionPrices.OrderByDescending(p => p.DateModify).FirstOrDefault(p => p.DateModify < bannerRun.Date && p.IsDeleted != true).Price
                                                * context.Rates.Where(r => r.IsDeleted != true).OrderByDescending(r => r.DateModify).FirstOrDefault(r => r.DateModify < bannerRun.Date).ExchangeRate * 1000
                                 }
                                     into g
                                     select new
                                     {
                                         AdvertiserName = g.Key.AdvertiserName,
                                         BrandName = g.Key.BrandName,
                                         CampaignName = g.Key.CampaignName,
                                         CampaignStartDate = g.Key.CampaignStartDate,
                                         CampaignEndDate = g.Key.CampaignEndDate,
                                         GroupName = g.Key.GroupName,
                                         ModelName = g.Key.ModelName,
                                         PageName = g.Key.PageName,
                                         PositionName = g.Key.PositionName,
                                         ProductName = g.Key.ProductName,
                                         SectorName = g.Key.SectorName,
                                         SiteName = g.Key.SiteName,
                                         RunDate = new DateTime(g.Key.RunYear, g.Key.RunMonth, g.Key.RunDay),
                                         BannerCount = g.Count(),
                                         Price = g.Key.Price,
                                         PriceUSD = g.Key.PriceUSD
                                     };

                _reportProcessor = new ReportProcessor(reportContent, PivotGridReport, dataSource, CurrencyTypeVND.Checked ? ReportProcessor.CurrencyType.VND : ReportProcessor.CurrencyType.USD);

                PivotGridReport.OptionsView.ShowHorizontalScrollBar = false;
                PivotGridReport.DataSource = _reportProcessor.DataSource;
                PivotGridReport.DataBind();

                CacheManager.AddCache(CacheManager.GetCacheName(CacheManager.CROSSTAB_REPORT, CacheManager.SINGLE, Request["prefix"]), _reportProcessor, CacheScope.Session);

                return reportContent;
            }
        }

        protected void DetailGridView_CustomCallback(object sender, DevExpress.Web.ASPxGridView.ASPxGridViewCustomCallbackEventArgs e)
        {
            string[] param = e.Parameters.Split('|');
            if (param[0] != "D")
                return;
            BindGridView(SavedInformation.Get("ColumnIndex").ToString(), SavedInformation.Get("RowIndex").ToString());
            DetailGridView.PageIndex = 0;
        }

        protected void BindGridView(string columnIndex, string rowIndex)
        {
            if (string.IsNullOrEmpty(columnIndex) || string.IsNullOrEmpty(rowIndex))
            {
                return;
            }
            if (bounded)
            {
                return;
            }

            bounded = true;
            var dataSource = PivotGridReport.CreateDrillDownDataSource(int.Parse(columnIndex), int.Parse(rowIndex));
            if (CurrencyTypeUSD.Checked)
            {
                DetailGridView.Columns["PriceUSD"].Visible = true;
                DetailGridView.Columns["Price"].Visible = false;
            }
            else
            {
                DetailGridView.Columns["Price"].Visible = true;
                DetailGridView.Columns["PriceUSD"].Visible = false;
            }
            DetailGridView.DataSource = dataSource;
            DetailGridView.DataBind();
        }

        protected void FieldName_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (FieldName.SelectedItem == null)
            {
                return;
            }

            var context = new AdMonitorDataContext();

            // Load data source coressponding to field
            var attribute = ReportAttributes.Attributes[FieldName.SelectedItem.Text];
            switch (attribute.DataType.ToLower())
            {
                case "number":
                    FilterConfigurations.SetActiveView(FilterByNumber);
                    SpinFieldValue.Value = null;
                    SpinFieldValue.MinValue = attribute.MinValue;
                    SpinFieldValue.MaxValue = attribute.MaxValue;
                    break;
                case "datetime":
                    FilterConfigurations.SetActiveView(FilterByDate);
                    FromDateFieldValue.Value = null;
                    ToDateFieldValue.Value = null;
                    break;
                case "combobox":
                    FilterConfigurations.SetActiveView(FilterByList);
                    ListFieldValue.Value = null;
                    switch (attribute.FieldName.ToLower())
                    {
                        case "advertisername":
                            if (CacheManager.HasValue(CacheManager.GetCacheName(CacheManager.ADVERTISER, CacheManager.LIST, "Name")))
                            {
                                ListFieldValue.DataSource = CacheManager.GetValue(CacheManager.GetCacheName(CacheManager.ADVERTISER, CacheManager.LIST, "Name"));
                            }
                            else
                            {
                                var dataSource = context.Advertisers.Where(i => i.IsDeleted != true).Select(i => i.Name).Distinct().OrderBy(i => i);
                                ListFieldValue.DataSource = dataSource;
                                CacheManager.AddCache(CacheManager.GetCacheName(CacheManager.ADVERTISER, CacheManager.LIST, "Name"), dataSource, CacheScope.Session);
                            }
                            break;
                        case "brandname":
                            if (CacheManager.HasValue(CacheManager.GetCacheName(CacheManager.BRAND, CacheManager.LIST, "Name")))
                            {
                                ListFieldValue.DataSource = CacheManager.GetValue(CacheManager.GetCacheName(CacheManager.BRAND, CacheManager.LIST, "Name"));
                            }
                            else
                            {
                                var dataSource = context.Brands.Where(i => i.IsDeleted != true).Select(i => i.Name).Distinct().OrderBy(i => i);
                                ListFieldValue.DataSource = dataSource;
                                CacheManager.AddCache(CacheManager.GetCacheName(CacheManager.BRAND, CacheManager.LIST, "Name"), dataSource, CacheScope.Session);
                            }
                            break;
                        case "campaignname":
                            if (CacheManager.HasValue(CacheManager.GetCacheName(CacheManager.CAMPAIGN, CacheManager.LIST, "Name")))
                            {
                                ListFieldValue.DataSource = CacheManager.GetValue(CacheManager.GetCacheName(CacheManager.CAMPAIGN, CacheManager.LIST, "Name"));
                            }
                            else
                            {
                                var dataSource = context.Campaigns.Where(i => i.IsDeleted != true).Select(i => i.Name).Distinct().OrderBy(i => i);
                                ListFieldValue.DataSource = dataSource;
                                CacheManager.AddCache(CacheManager.GetCacheName(CacheManager.CAMPAIGN, CacheManager.LIST, "Name"), dataSource, CacheScope.Session);
                            }
                            break;
                        case "groupname":
                            if (CacheManager.HasValue(CacheManager.GetCacheName(CacheManager.GROUP, CacheManager.LIST, "Name")))
                            {
                                ListFieldValue.DataSource = CacheManager.GetValue(CacheManager.GetCacheName(CacheManager.GROUP, CacheManager.LIST, "Name"));
                            }
                            else
                            {
                                var dataSource = context.Groups.Where(i => i.IsDeleted != true).Select(i => i.Name).Distinct().OrderBy(i => i);
                                ListFieldValue.DataSource = dataSource;
                                CacheManager.AddCache(CacheManager.GetCacheName(CacheManager.GROUP, CacheManager.LIST, "Name"), dataSource, CacheScope.Session);
                            }
                            break;
                        case "modelname":
                            if (CacheManager.HasValue(CacheManager.GetCacheName(CacheManager.MODEL, CacheManager.LIST, "Name")))
                            {
                                ListFieldValue.DataSource = CacheManager.GetValue(CacheManager.GetCacheName(CacheManager.MODEL, CacheManager.LIST, "Name"));
                            }
                            else
                            {
                                var dataSource = context.Models.Where(i => i.IsDeleted != true).Select(i => i.Name).Distinct().OrderBy(i => i);
                                ListFieldValue.DataSource = dataSource;
                                CacheManager.AddCache(CacheManager.GetCacheName(CacheManager.MODEL, CacheManager.LIST, "Name"), dataSource, CacheScope.Session);
                            }
                            break;
                        case "pagename":
                            if (CacheManager.HasValue(CacheManager.GetCacheName(CacheManager.PAGE, CacheManager.LIST, "Name")))
                            {
                                ListFieldValue.DataSource = CacheManager.GetValue(CacheManager.GetCacheName(CacheManager.PAGE, CacheManager.LIST, "Name"));
                            }
                            else
                            {
                                var dataSource = context.Pages.Where(i => i.IsDeleted != true).Select(i => i.Name).Distinct().OrderBy(i => i);
                                ListFieldValue.DataSource = dataSource;
                                CacheManager.AddCache(CacheManager.GetCacheName(CacheManager.PAGE, CacheManager.LIST, "Name"), dataSource, CacheScope.Session);
                            }
                            break;
                        case "positionname":
                            if (CacheManager.HasValue(CacheManager.GetCacheName(CacheManager.POSITION, CacheManager.LIST, "Name")))
                            {
                                ListFieldValue.DataSource = CacheManager.GetValue(CacheManager.GetCacheName(CacheManager.POSITION, CacheManager.LIST, "Name"));
                            }
                            else
                            {
                                var dataSource = context.Positions.Where(i => i.IsDeleted != true).Select(i => i.Name).Distinct().OrderBy(i => i);
                                ListFieldValue.DataSource = dataSource;
                                CacheManager.AddCache(CacheManager.GetCacheName(CacheManager.POSITION, CacheManager.LIST, "Name"), dataSource, CacheScope.Session);
                            }
                            break;
                        case "productname":
                            if (CacheManager.HasValue(CacheManager.GetCacheName(CacheManager.PRODUCT, CacheManager.LIST, "Name")))
                            {
                                ListFieldValue.DataSource = CacheManager.GetValue(CacheManager.GetCacheName(CacheManager.PRODUCT, CacheManager.LIST, "Name"));
                            }
                            else
                            {
                                var dataSource = context.Products.Where(i => i.IsDeleted != true).Select(i => i.Name).Distinct().OrderBy(i => i);
                                ListFieldValue.DataSource = dataSource;
                                CacheManager.AddCache(CacheManager.GetCacheName(CacheManager.PRODUCT, CacheManager.LIST, "Name"), dataSource, CacheScope.Session);
                            }
                            break;
                        case "sectorname":
                            if (CacheManager.HasValue(CacheManager.GetCacheName(CacheManager.SECTOR, CacheManager.LIST, "Name")))
                            {
                                ListFieldValue.DataSource = CacheManager.GetValue(CacheManager.GetCacheName(CacheManager.SECTOR, CacheManager.LIST, "Name"));
                            }
                            else
                            {
                                var dataSource = context.Sectors.Where(i => i.IsDeleted != true).Select(i => i.Name).Distinct().OrderBy(i => i);
                                ListFieldValue.DataSource = dataSource;
                                CacheManager.AddCache(CacheManager.GetCacheName(CacheManager.SECTOR, CacheManager.LIST, "Name"), dataSource, CacheScope.Session);
                            }
                            break;
                        case "sitename":
                            if (CacheManager.HasValue(CacheManager.GetCacheName(CacheManager.SITE, CacheManager.LIST, "Name")))
                            {
                                ListFieldValue.DataSource = CacheManager.GetValue(CacheManager.GetCacheName(CacheManager.SITE, CacheManager.LIST, "Name"));
                            }
                            else
                            {
                                var dataSource = context.Sites.Where(i => i.IsDeleted != true).Select(i => i.Name).Distinct().OrderBy(i => i);
                                ListFieldValue.DataSource = dataSource;
                                CacheManager.AddCache(CacheManager.GetCacheName(CacheManager.SITE, CacheManager.LIST, "Name"), dataSource, CacheScope.Session);
                            }

                            break;
                        default:
                            if (attribute.DataList != null)
                            {
                                ListFieldValue.DataSource = attribute.DataList;
                            }
                            break;
                    }

                    ListFieldValue.DataBind();
                    break;
                default:
                    FilterConfigurations.SetActiveView(FilterByText);
                    TextFieldValue.Value = null;
                    break;
            }
        }

        protected void PivotGridReport_CustomCellStyle(object sender, PivotCustomCellStyleEventArgs e)
        {
            if (e.ColumnValueType != DevExpress.XtraPivotGrid.PivotGridValueType.Value || e.RowValueType != DevExpress.XtraPivotGrid.PivotGridValueType.Value)
            {
                e.CellStyle.Cursor = "default";
                return;
            }
            if (e.DataField.Area == DevExpress.XtraPivotGrid.PivotArea.DataArea && (e.Value == null || e.Value.ToString() == string.Empty || e.Value.ToString() == "0"))
            {
                e.CellStyle.Cursor = "default";
                return;
            }
        }

        protected void PivotGridReportExporter_CustomExportCell(object sender, DevExpress.Web.ASPxPivotGrid.Export.WebCustomExportCellEventArgs e)
        {
            if (e.DataField != null && e.DataField.Area == DevExpress.XtraPivotGrid.PivotArea.DataArea)
            {
                var fieldAttribute = ReportAttributes.Units.Values.FirstOrDefault(a => a.FieldName == e.DataField.FieldName);
                if (e.DataField.SummaryDisplayType == DevExpress.Data.PivotGrid.PivotSummaryDisplayType.Default && fieldAttribute != null && fieldAttribute.DisplayFormat == "C" && e.Value != null)
                {
                    if (CurrencyTypeUSD.Checked)
                    {
                        e.Brick.TextValue = Convert.ToDouble(e.Value).ToString("$##,#.00");
                    }
                    else if (CurrencyTypeVND.Checked)
                    {
                        e.Brick.TextValue = (Convert.ToInt64(e.Value) * 1000).ToString("##,#đ");
                    }
                }

                if (e.DataField.SummaryDisplayType != DevExpress.Data.PivotGrid.PivotSummaryDisplayType.Default)
                {
                    if (e.Value.ToString() == "0")
                    {
                        e.Brick.TextValue = string.Empty;
                    }
                }

                if (e.ColumnValue.ValueType == DevExpress.XtraPivotGrid.PivotGridValueType.Total || e.RowValue.ValueType == DevExpress.XtraPivotGrid.PivotGridValueType.Total)
                {
                    // This is total
                    e.Appearance.BackColor = System.Drawing.Color.FromArgb(135, 199, 235);
                }
                if (e.ColumnValue.ValueType == DevExpress.XtraPivotGrid.PivotGridValueType.GrandTotal || e.RowValue.ValueType == DevExpress.XtraPivotGrid.PivotGridValueType.GrandTotal)
                {
                    // This is grand total
                    e.Appearance.BackColor = System.Drawing.Color.FromArgb(87, 176, 227);
                }
            }
        }

        protected void PivotGridReportExporter_ExportFinished(object sender, EventArgs e)
        {
            ClientScript.RegisterStartupScript(this.GetType(), "hideContentLoadingForExporting", "<script type='text/javascript'>hideContentLoading();</script>", false);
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
            }
        }

        protected void PivotGridReportExporter_CustomExportHeader(object sender, DevExpress.Web.ASPxPivotGrid.Export.WebCustomExportHeaderEventArgs e)
        {
            e.Appearance.BackColor = System.Drawing.Color.FromArgb(87, 176, 227);
        }

        protected void PivotGridReport_HtmlCellPrepared(object sender, PivotHtmlCellPreparedEventArgs e)
        {
            if (e.RowValueType != XtraPivotGrid.PivotGridValueType.GrandTotal)
            {
                // Set content of tooltip
                var result = string.Empty;
                foreach (var item in PivotGridReport.Fields)
                {
                    var field = item as PivotGridField;
                    if (field == null || field.Area != XtraPivotGrid.PivotArea.RowArea)
                    {
                        continue;
                    }

                    result += string.Format("<label>{0}</label><strong>{1}</strong><br />", field.Caption, e.GetFieldValue(field));
                }
                foreach (var item in PivotGridReport.Fields)
                {
                    var field = item as PivotGridField;
                    if (field == null || field.Area != XtraPivotGrid.PivotArea.ColumnArea)
                    {
                        continue;
                    }

                    result += string.Format("<label>{0}</label><strong>{1}</strong><br />", field.Caption, e.GetFieldValue(field));
                }

                e.Cell.Attributes.Add("tooltip", result);
            }
        }
    }
}