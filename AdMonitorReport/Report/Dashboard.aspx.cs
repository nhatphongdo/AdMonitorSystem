using System;
using System.Collections.Generic;
using System.Data.Objects.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using AdMonitor.Data;
using AdMonitor.Data.Core;
using AdMonitorReport.Model;

namespace AdMonitorReport.Report
{
	public partial class Dashboard : System.Web.UI.Page
	{
		private DateTime startDate;
		private DateTime endDate;

		protected void Page_Load(object sender, EventArgs e)
		{
			// Get date range
			if (string.IsNullOrEmpty(Request["from_date"]) || string.IsNullOrEmpty(Request["to_date"]))
			{
				return;
			}

			long startDateNumber, endDateNumber;

			if (!long.TryParse(Request["from_date"], out startDateNumber) || !long.TryParse(Request["to_date"], out endDateNumber))
			{
				return;
			}

			// Refresh controls
			startDate = new DateTime(startDateNumber);
			endDate = new DateTime(endDateNumber);
			RefreshCharts(startDate, endDate, 5, true);
		}

		protected void RefreshCharts(DateTime startTime, DateTime endTime, int type, bool forceReload = false)
		{
			var context = new AdMonitorDataContext();

			var byWeek = false;
			if ((endTime - startTime).TotalDays < 60)
			{
				byWeek = true;
			}

			// Load data
			if (type == 1 || type == 0)
			{
				if (!forceReload && CacheManager.HasValue(CacheManager.GetCacheName(CacheManager.SECTOR, CacheManager.TOP, 10)))
				{
					SectorChart.DataSource = CacheManager.GetValue(CacheManager.GetCacheName(CacheManager.SECTOR, CacheManager.TOP, 10));
				}
				else
				{
					var topSectors = (from bannerRun in context.DateBannerRuns
									  where bannerRun.Date >= startTime && bannerRun.Date < endTime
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
									  select new
									  {
										  SectorName = bannerRun.Banner.Campaign.Model.Brand.Product.Group.Sector.Name,
										  Cost = bannerRun.Banner.Position.PositionPrices.OrderByDescending(p => p.DateModify).FirstOrDefault(p => p.DateModify < bannerRun.Date && p.IsDeleted != true).Price
									  })
									  .GroupBy(b => b.SectorName)
									  .Select(b => new ChartModel()
									  {
										  ItemName = b.Key,
										  ItemValue = (double)b.Sum(i => i.Cost) / 1000000.0 // Calculate cost as billion
									  })
									  .OrderByDescending(i => i.ItemValue)
									  .Take(10)
									  .ToList<ChartModel>();

					if (topSectors.Count > 0)
					{
						SectorChart.DataSource = topSectors;
						CacheManager.AddCache(CacheManager.GetCacheName(CacheManager.SECTOR, CacheManager.TOP, 10), topSectors, CacheScope.Session);
					}
				}
				SectorChart.DataBind();
			}

			if (type == 2 || type == 0)
			{
				if (!forceReload && CacheManager.HasValue(CacheManager.GetCacheName(CacheManager.SITE, CacheManager.TOP, 10)))
				{
					SiteChart.DataSource = CacheManager.GetValue(CacheManager.GetCacheName(CacheManager.SITE, CacheManager.TOP, 10));
				}
				else
				{
					var topSites = (from bannerRun in context.DateBannerRuns
									where bannerRun.Date >= startTime && bannerRun.Date < endTime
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
									select new
									{
										SiteName = bannerRun.Banner.Page.TypePage.Site.Name,
										Cost = bannerRun.Banner.Position.PositionPrices.OrderByDescending(p => p.DateModify).FirstOrDefault(p => p.DateModify < bannerRun.Date && p.IsDeleted != true).Price
									})
									.GroupBy(b => b.SiteName)
									.Select(b => new ChartModel()
									{
										ItemName = b.Key,
										ItemValue = (double)b.Sum(i => i.Cost) / 1000000.0 // Calculate cost as billion
									})
									.OrderByDescending(i => i.ItemValue)
									.Take(10)
									.ToList<ChartModel>();

					if (topSites.Count > 0)
					{
						SiteChart.DataSource = topSites;
						CacheManager.AddCache(CacheManager.GetCacheName(CacheManager.SITE, CacheManager.TOP, 10), topSites, CacheScope.Session);
					}
				}
				SiteChart.DataBind();
			}

			if (type == 3 || type == 0)
			{
				if (!forceReload && CacheManager.HasValue(CacheManager.GetCacheName(CacheManager.ADVERTISER, CacheManager.TOP, 10)))
				{
					AdvertiserChart.DataSource = CacheManager.GetValue(CacheManager.GetCacheName(CacheManager.ADVERTISER, CacheManager.TOP, 10));
				}
				else
				{
					var topAdvertisers = (from bannerRun in context.DateBannerRuns
										  where bannerRun.Date >= startTime && bannerRun.Date < endTime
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
										  select new
										  {
											  AdvertiserName = bannerRun.Banner.Campaign.Model.Brand.Advertiser.Name,
											  Cost = bannerRun.Banner.Position.PositionPrices.OrderByDescending(p => p.DateModify).FirstOrDefault(p => p.DateModify < bannerRun.Date && p.IsDeleted != true).Price
										  })
										  .GroupBy(b => b.AdvertiserName)
										  .Select(b => new ChartModel()
										  {
											  ItemName = b.Key,
											  ItemValue = (double)b.Sum(i => i.Cost) / 1000000.0 // Calculate cost as billion
										  })
										  .OrderByDescending(i => i.ItemValue)
										  .Take(10)
										  .ToList<ChartModel>();

					if (topAdvertisers.Count > 0)
					{
						AdvertiserChart.DataSource = topAdvertisers;
						CacheManager.AddCache(CacheManager.GetCacheName(CacheManager.ADVERTISER, CacheManager.TOP, 10), topAdvertisers, CacheScope.Session);
					}
				}
				AdvertiserChart.DataBind();
			}

			if (type == 4 || type == 0)
			{
				if (!forceReload && CacheManager.HasValue(CacheManager.GetCacheName(CacheManager.BRAND, CacheManager.TOP, 10)))
				{
					BrandChart.DataSource = CacheManager.GetValue(CacheManager.GetCacheName(CacheManager.BRAND, CacheManager.TOP, 10));
				}
				else
				{
					var topBrands = (from bannerRun in context.DateBannerRuns
									 where bannerRun.Date >= startTime && bannerRun.Date < endTime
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
									 select new
									 {
										 BrandName = bannerRun.Banner.Campaign.Model.Brand.Name,
										 Cost = bannerRun.Banner.Position.PositionPrices.OrderByDescending(p => p.DateModify).FirstOrDefault(p => p.DateModify < bannerRun.Date && p.IsDeleted != true).Price
									 })
									 .GroupBy(b => b.BrandName)
									 .Select(b => new ChartModel()
									 {
										 ItemName = b.Key,
										 ItemValue = (double)b.Sum(i => i.Cost) / 1000000.0 // Calculate cost as billion
									 })
									 .OrderByDescending(i => i.ItemValue)
									 .Take(10)
									 .ToList<ChartModel>();

					if (topBrands.Count > 0)
					{
						BrandChart.DataSource = topBrands;
						CacheManager.AddCache(CacheManager.GetCacheName(CacheManager.BRAND, CacheManager.TOP, 10), topBrands, CacheScope.Session);
					}
				}
				BrandChart.DataBind();
			}

			if (type == 5 || type == 0)
			{
				var topCampaign = (from bannerRun in context.DateBannerRuns
								   where bannerRun.Date >= startTime && bannerRun.Date < endTime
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
								   select new
								   {
									   SourceLink = bannerRun.Banner.Source,
									   SourceWidth = bannerRun.Banner.Width,
									   SourceHeight = bannerRun.Banner.Height,
									   CampaignName = bannerRun.Banner.Campaign.Name,
									   BrandName = bannerRun.Banner.Campaign.Model.Brand.Name,
									   AdvertiserName = bannerRun.Banner.Campaign.Model.Brand.Advertiser.Name,
									   Cost = bannerRun.Banner.Position.PositionPrices.OrderByDescending(p => p.DateModify).FirstOrDefault(p => p.DateModify < bannerRun.Date && p.IsDeleted != true).Price
								   })
								   .GroupBy(b => b.CampaignName)
								   .Select(b => new
								   {
									   CampaignName = b.Key,
									   TotalCost = (double)b.Sum(i => i.Cost) / 1000000.0,
									   Banner = b.First()
								   })
								   .OrderByDescending(i => i.TotalCost)
								   .FirstOrDefault();

				if (topCampaign != null)
				{
					TopCampaignCreative.ObjectUrl = topCampaign.Banner.SourceLink;
					var width = topCampaign.Banner.SourceWidth.HasValue ? topCampaign.Banner.SourceWidth.Value : 0;
					var height = topCampaign.Banner.SourceHeight.HasValue ? topCampaign.Banner.SourceHeight.Value : 0;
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
						TopCampaignCreative.Height = Unit.Pixel(300);
					}
					else
					{
						if (width > 0)
						{
							TopCampaignCreative.Width = Unit.Pixel(width);
						}
						if (height > 0)
						{
							TopCampaignCreative.Height = Unit.Pixel(height);
						}
					}
					TopCampaignAdvertiser.Text = topCampaign.Banner.AdvertiserName;
					TopCampaignBrand.Text = topCampaign.Banner.BrandName;
				}
			}

			if (type == 6 || type == 0)
			{
				if (!forceReload && CacheManager.HasValue(CacheManager.GetCacheName(CacheManager.TREND, CacheManager.LIST)))
				{
					TrendChart.DataSource = CacheManager.GetValue(CacheManager.GetCacheName(CacheManager.TREND, CacheManager.LIST));
				}
				else
				{
					if (byWeek)
					{
						var costs = (from bannerRun in context.DateBannerRuns
									 where bannerRun.Date >= startTime && bannerRun.Date < endTime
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
									 select new
									 {
										 RunDate = bannerRun.Date,
										 Cost = bannerRun.Banner.Position.PositionPrices.OrderByDescending(p => p.DateModify).FirstOrDefault(p => p.DateModify < bannerRun.Date && p.IsDeleted != true).Price
									 })
									 .GroupBy(c => new
									 {
										 Week = c.RunDate.Value.DayOfYear / 7,
										 c.RunDate.Value.Year
									 })
									 .Select(c => new
									 {
										 Date = startTime > new DateTime(c.Key.Year, 1, 1).AddDays(c.Key.Week * 7) ? startTime : new DateTime(c.Key.Year, 1, 1).AddDays(c.Key.Week * 7),
										 TotalCost = (double)c.Sum(i => i.Cost) / 1000000.0
									 })
									 .OrderBy(c => c.Date)
									 .ToList<dynamic>();

						if (costs.Count > 0)
						{
							TrendChart.DataSource = costs;
							CacheManager.AddCache(CacheManager.GetCacheName(CacheManager.TREND, CacheManager.LIST), costs, CacheScope.Session);
						}
					}
					else
					{
						var costs = (from bannerRun in context.DateBannerRuns
									 where bannerRun.Date >= startTime && bannerRun.Date < endTime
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
									 select new
									 {
										 RunDate = bannerRun.Date,
										 Cost = bannerRun.Banner.Position.PositionPrices.OrderByDescending(p => p.DateModify).FirstOrDefault(p => p.DateModify < bannerRun.Date && p.IsDeleted != true).Price
									 })
									 .GroupBy(c => new
									 {
										 c.RunDate.Value.Month,
										 c.RunDate.Value.Year
									 })
									 .Select(c => new
									 {
										 Month = c.Key.Month,
										 Year = c.Key.Year,
										 Date = c.Key.Month.ToString() + "/" + c.Key.Year.ToString(),
										 TotalCost = (double)c.Sum(i => i.Cost) / 1000000.0
									 })
									 .OrderBy(c => c.Year).ThenBy(c => c.Month)
									 .ToList<dynamic>();

						if (costs.Count > 0)
						{
							TrendChart.DataSource = costs;
							CacheManager.AddCache(CacheManager.GetCacheName(CacheManager.TREND, CacheManager.LIST), costs, CacheScope.Session);
						}
					}
				}
				TrendChart.DataBind();
			}
		}

		protected void SectorChart_CustomCallback(object sender, DevExpress.XtraCharts.Web.CustomCallbackEventArgs e)
		{
			float width;
			if (float.TryParse(e.Parameter, out width) && width >= 480)
			{
				SectorChart.Width = Unit.Pixel((int)width);

				RefreshCharts(startDate, endDate, 1);
			}
		}

		protected void SiteChart_CustomCallback(object sender, DevExpress.XtraCharts.Web.CustomCallbackEventArgs e)
		{
			float width;
			if (float.TryParse(e.Parameter, out width) && width >= 480)
			{
				SiteChart.Width = Unit.Pixel((int)width);

				RefreshCharts(startDate, endDate, 2);
			}
		}

		protected void AdvertiserChart_CustomCallback(object sender, DevExpress.XtraCharts.Web.CustomCallbackEventArgs e)
		{
			float width;
			if (float.TryParse(e.Parameter, out width) && width >= 480)
			{
				AdvertiserChart.Width = Unit.Pixel((int)width);

				RefreshCharts(startDate, endDate, 3);
			}
		}

		protected void BrandChart_CustomCallback(object sender, DevExpress.XtraCharts.Web.CustomCallbackEventArgs e)
		{
			float width;
			if (float.TryParse(e.Parameter, out width) && width >= 480)
			{
				BrandChart.Width = Unit.Pixel((int)width);

				RefreshCharts(startDate, endDate, 4);
			}
		}

		protected void TrendChart_CustomCallback(object sender, DevExpress.XtraCharts.Web.CustomCallbackEventArgs e)
		{
			float width;
			if (float.TryParse(e.Parameter, out width) && width >= 480)
			{
				TrendChart.Width = Unit.Pixel((int)width);

				RefreshCharts(startDate, endDate, 6);
			}
		}

		protected void Chart_CustomDrawAxisLabel(object sender, DevExpress.XtraCharts.CustomDrawAxisLabelEventArgs e)
		{
			if (e.Item.Text.Contains(' '))
			{
				e.Item.Text = e.Item.Text.Substring(0, e.Item.Text.IndexOf(' ')) + "...";
			}
		}
	}
}