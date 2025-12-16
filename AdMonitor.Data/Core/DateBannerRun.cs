using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel;
using System.Data;
using System.Data.Linq;
using System.Collections;

namespace AdMonitor.Data
{
	public class DateBannerRunCollection : List<DateBannerRun>
	{

		public DateBannerRunCollection()
		{
		}
		public DateBannerRunCollection(IEnumerable<DateBannerRun> list)
			: base(list)
		{
		}

	}

	public partial class DateBannerRun
	{

	}

	[DataObject]
	public static class DateBannerRunDA
	{
		public static DateBannerRunCollection SelectAll()
		{
			using (AdMonitorDataContext context = new AdMonitorDataContext())
			{
				var query = from item in context.DateBannerRuns
							orderby item.ID descending
							select item;
				return new DateBannerRunCollection((IEnumerable<DateBannerRun>)query);
			}
		}
		public static DateBannerRun SelectDateNew()
		{

			using (AdMonitorDataContext context = new AdMonitorDataContext())
			{
				context.DeferredLoadingEnabled = false;
				var query = (from item in context.DateBannerRuns
							 orderby item.Date descending
							 select item).FirstOrDefault();
				return query;
			}
		}

		public static DateBannerRun SelectByID(long id)
		{

			using (AdMonitorDataContext context = new AdMonitorDataContext())
			{
				context.DeferredLoadingEnabled = false;
				var query = (from item in context.DateBannerRuns
							 where item.ID == id
							 select item).FirstOrDefault();
				return query;
			}

		}

		public static DateBannerRun SelectOldestByBannerID(long bannerID)
		{
			using (AdMonitorDataContext context = new AdMonitorDataContext())
			{

				var query = (from item in context.DateBannerRuns
							 where item.BannerID == bannerID
							 orderby item.Date
							 select item).FirstOrDefault();
				return query;
			}
		}

		public static DateBannerRunCollection SelectByPlanReport(long advid, long brandid, long campaignid, long siteid, DateTime startDate, DateTime endDate)
		{
			using (AdMonitorDataContext context = new AdMonitorDataContext())
			{
				DateTime dtm = new DateTime();
				var option = new DataLoadOptions();
				option.LoadWith((DateBannerRun bnr) => bnr.Banner);
				option.LoadWith((Banner b1) => b1.Campaign);
				option.LoadWith((Banner b2) => b2.Page);
				option.LoadWith((Banner b3) => b3.Position);
				option.LoadWith((Page p) => p.Site);
				option.LoadWith((Campaign c) => c.Model);
				option.LoadWith((Model m) => m.Brand);
				option.LoadWith((Brand br) => br.Advertiser);
				context.LoadOptions = option;
				if (startDate != dtm && endDate != dtm)
				{
					var query = from item in context.DateBannerRuns
								join banneritem in context.Banners on item.BannerID equals banneritem.ID
								join pageitem in context.Pages on banneritem.PageID equals pageitem.ID
								join siteitem in context.Sites on pageitem.SiteID equals siteitem.ID
								join positionitem in context.Positions on banneritem.PositionID equals positionitem.ID
								join campaignitem in context.Campaigns on banneritem.CampaignID equals campaignitem.ID
								join modelitem in context.Models on campaignitem.ModelID equals modelitem.ID
								join branditem in context.Brands on modelitem.BrandID equals branditem.ID
								join advertiseritem in context.Advertisers on branditem.AdvertiserID equals advertiseritem.ID
								where banneritem.CampaignID == campaignid && item.Date > startDate && item.Date < endDate.AddDays(1)
								&& advertiseritem.ID == advid && branditem.ID == brandid && siteitem.ID == siteid
								&& banneritem.IsDeleted != true
								&& pageitem.IsDeleted != true
								&& siteitem.IsDeleted != true
								&& positionitem.IsDeleted != true
								&& campaignitem.IsDeleted != true
								&& modelitem.IsDeleted != true
								&& banneritem.IsDeleted != true
								&& advertiseritem.IsDeleted != true
								orderby item.Date ascending, banneritem.Page.SiteID ascending
								select item;
					return new DateBannerRunCollection(query);
				}
				else if (startDate != dtm && endDate == dtm)
				{
					var query = from item in context.DateBannerRuns
								join banneritem in context.Banners on item.BannerID equals banneritem.ID
								join pageitem in context.Pages on banneritem.PageID equals pageitem.ID
								join siteitem in context.Sites on pageitem.SiteID equals siteitem.ID
								join positionitem in context.Positions on banneritem.PositionID equals positionitem.ID
								join campaignitem in context.Campaigns on banneritem.CampaignID equals campaignitem.ID
								join modelitem in context.Models on campaignitem.ModelID equals modelitem.ID
								join branditem in context.Brands on modelitem.BrandID equals branditem.ID
								join advertiseritem in context.Advertisers on branditem.AdvertiserID equals advertiseritem.ID
								where banneritem.CampaignID == campaignid && item.Date > startDate
								&& advertiseritem.ID == advid && branditem.ID == brandid && siteitem.ID == siteid
								&& banneritem.IsDeleted != true
								&& pageitem.IsDeleted != true
								&& siteitem.IsDeleted != true
								&& positionitem.IsDeleted != true
								&& campaignitem.IsDeleted != true
								&& modelitem.IsDeleted != true
								&& banneritem.IsDeleted != true
								&& advertiseritem.IsDeleted != true
								orderby item.Date ascending, banneritem.Page.SiteID ascending
								select item;
					return new DateBannerRunCollection(query);
				}
				else if (startDate == dtm && endDate != dtm)
				{
					var query = from item in context.DateBannerRuns
								join banneritem in context.Banners on item.BannerID equals banneritem.ID
								join pageitem in context.Pages on banneritem.PageID equals pageitem.ID
								join siteitem in context.Sites on pageitem.SiteID equals siteitem.ID
								join positionitem in context.Positions on banneritem.PositionID equals positionitem.ID
								join campaignitem in context.Campaigns on banneritem.CampaignID equals campaignitem.ID
								join modelitem in context.Models on campaignitem.ModelID equals modelitem.ID
								join branditem in context.Brands on modelitem.BrandID equals branditem.ID
								join advertiseritem in context.Advertisers on branditem.AdvertiserID equals advertiseritem.ID
								where banneritem.CampaignID == campaignid && item.Date < endDate.AddDays(1)
								&& advertiseritem.ID == advid && branditem.ID == brandid && siteitem.ID == siteid
								&& banneritem.IsDeleted != true
								&& pageitem.IsDeleted != true
								&& siteitem.IsDeleted != true
								&& positionitem.IsDeleted != true
								&& campaignitem.IsDeleted != true
								&& modelitem.IsDeleted != true
								&& banneritem.IsDeleted != true
								&& advertiseritem.IsDeleted != true
								orderby item.Date ascending, banneritem.Page.SiteID ascending
								select item;
					return new DateBannerRunCollection(query);
				}
				else
				{
					var query = from item in context.DateBannerRuns
								join banneritem in context.Banners on item.BannerID equals banneritem.ID
								join pageitem in context.Pages on banneritem.PageID equals pageitem.ID
								join siteitem in context.Sites on pageitem.SiteID equals siteitem.ID
								join positionitem in context.Positions on banneritem.PositionID equals positionitem.ID
								join campaignitem in context.Campaigns on banneritem.CampaignID equals campaignitem.ID
								join modelitem in context.Models on campaignitem.ModelID equals modelitem.ID
								join branditem in context.Brands on modelitem.BrandID equals branditem.ID
								join advertiseritem in context.Advertisers on branditem.AdvertiserID equals advertiseritem.ID
								where banneritem.CampaignID == campaignid
								&& advertiseritem.ID == advid && branditem.ID == brandid && siteitem.ID == siteid
								&& banneritem.IsDeleted != true
								&& pageitem.IsDeleted != true
								&& siteitem.IsDeleted != true
								&& positionitem.IsDeleted != true
								&& campaignitem.IsDeleted != true
								&& modelitem.IsDeleted != true
								&& banneritem.IsDeleted != true
								&& advertiseritem.IsDeleted != true
								orderby item.Date ascending, banneritem.Page.SiteID ascending
								select item;
					return new DateBannerRunCollection(query);
				}
			}
		}

		public static DateBannerRunCollection SelectByCampaignID(long campaignid, DateTime startDate, DateTime endDate)
		{
			using (AdMonitorDataContext context = new AdMonitorDataContext())
			{
				DateTime dtm = new DateTime();
				var option = new DataLoadOptions();
				option.LoadWith((DateBannerRun bnr) => bnr.Banner);
				option.LoadWith((Banner b1) => b1.Campaign);
				option.LoadWith((Banner b2) => b2.Page);
				option.LoadWith((Banner b3) => b3.Position);
				option.LoadWith((Page p) => p.Site);
				option.LoadWith((Campaign c) => c.Model);
				option.LoadWith((Model m) => m.Brand);
				option.LoadWith((Brand br) => br.Advertiser);
				context.LoadOptions = option;
				if (startDate != dtm && endDate != dtm)
				{
					var query = from item in context.DateBannerRuns
								join banneritem in context.Banners on item.BannerID equals banneritem.ID
								join pageitem in context.Pages on banneritem.PageID equals pageitem.ID
								join siteitem in context.Sites on pageitem.SiteID equals siteitem.ID
								join positionitem in context.Positions on banneritem.PositionID equals positionitem.ID
								join campaignitem in context.Campaigns on banneritem.CampaignID equals campaignitem.ID
								join modelitem in context.Models on campaignitem.ModelID equals modelitem.ID
								join branditem in context.Brands on modelitem.BrandID equals branditem.ID
								join advertiseritem in context.Advertisers on branditem.AdvertiserID equals advertiseritem.ID
								where banneritem.CampaignID == campaignid && item.Date > startDate && item.Date < endDate.AddDays(1)
								&& banneritem.IsDeleted != true
								&& pageitem.IsDeleted != true
								&& siteitem.IsDeleted != true
								&& positionitem.IsDeleted != true
								&& campaignitem.IsDeleted != true
								&& modelitem.IsDeleted != true
								&& banneritem.IsDeleted != true
								&& advertiseritem.IsDeleted != true
								orderby item.Date ascending, banneritem.Page.SiteID ascending
								select item;
					return new DateBannerRunCollection(query);
				}
				else if (startDate != dtm && endDate == dtm)
				{
					var query = from item in context.DateBannerRuns
								join banneritem in context.Banners on item.BannerID equals banneritem.ID
								join pageitem in context.Pages on banneritem.PageID equals pageitem.ID
								join siteitem in context.Sites on pageitem.SiteID equals siteitem.ID
								join positionitem in context.Positions on banneritem.PositionID equals positionitem.ID
								join campaignitem in context.Campaigns on banneritem.CampaignID equals campaignitem.ID
								join modelitem in context.Models on campaignitem.ModelID equals modelitem.ID
								join branditem in context.Brands on modelitem.BrandID equals branditem.ID
								join advertiseritem in context.Advertisers on branditem.AdvertiserID equals advertiseritem.ID
								where banneritem.CampaignID == campaignid && item.Date > startDate
								&& banneritem.IsDeleted != true
								&& pageitem.IsDeleted != true
								&& siteitem.IsDeleted != true
								&& positionitem.IsDeleted != true
								&& campaignitem.IsDeleted != true
								&& modelitem.IsDeleted != true
								&& banneritem.IsDeleted != true
								&& advertiseritem.IsDeleted != true
								orderby item.Date ascending, banneritem.Page.SiteID ascending
								select item;
					return new DateBannerRunCollection(query);
				}
				else if (startDate == dtm && endDate != dtm)
				{
					var query = from item in context.DateBannerRuns
								join banneritem in context.Banners on item.BannerID equals banneritem.ID
								join pageitem in context.Pages on banneritem.PageID equals pageitem.ID
								join siteitem in context.Sites on pageitem.SiteID equals siteitem.ID
								join positionitem in context.Positions on banneritem.PositionID equals positionitem.ID
								join campaignitem in context.Campaigns on banneritem.CampaignID equals campaignitem.ID
								join modelitem in context.Models on campaignitem.ModelID equals modelitem.ID
								join branditem in context.Brands on modelitem.BrandID equals branditem.ID
								join advertiseritem in context.Advertisers on branditem.AdvertiserID equals advertiseritem.ID
								where banneritem.CampaignID == campaignid && item.Date < endDate.AddDays(1)
								&& banneritem.IsDeleted != true
								&& pageitem.IsDeleted != true
								&& siteitem.IsDeleted != true
								&& positionitem.IsDeleted != true
								&& campaignitem.IsDeleted != true
								&& modelitem.IsDeleted != true
								&& banneritem.IsDeleted != true
								&& advertiseritem.IsDeleted != true
								orderby item.Date ascending, banneritem.Page.SiteID ascending
								select item;
					return new DateBannerRunCollection(query);
				}
				else
				{
					var query = from item in context.DateBannerRuns
								join banneritem in context.Banners on item.BannerID equals banneritem.ID
								join pageitem in context.Pages on banneritem.PageID equals pageitem.ID
								join siteitem in context.Sites on pageitem.SiteID equals siteitem.ID
								join positionitem in context.Positions on banneritem.PositionID equals positionitem.ID
								join campaignitem in context.Campaigns on banneritem.CampaignID equals campaignitem.ID
								join modelitem in context.Models on campaignitem.ModelID equals modelitem.ID
								join branditem in context.Brands on modelitem.BrandID equals branditem.ID
								join advertiseritem in context.Advertisers on branditem.AdvertiserID equals advertiseritem.ID
								where banneritem.CampaignID == campaignid
								&& banneritem.IsDeleted != true
								&& pageitem.IsDeleted != true
								&& siteitem.IsDeleted != true
								&& positionitem.IsDeleted != true
								&& campaignitem.IsDeleted != true
								&& modelitem.IsDeleted != true
								&& banneritem.IsDeleted != true
								&& advertiseritem.IsDeleted != true
								orderby item.Date ascending, banneritem.Page.SiteID ascending
								select item;
					return new DateBannerRunCollection(query);
				}
				#region comment

				//select new
				//{
				//    PageID = pageitem.ID,
				//    PageName = pageitem.Name,
				//    SiteID = siteitem.ID,
				//    SiteName = siteitem.Name,
				//    CampaignID = campaignitem.ID,
				//    CampaignName = campaignitem.Name,
				//    CampaignStartDay = campaignitem.StartDate,
				//    CampaignEndDay = campaignitem.EndDate,
				//    DateBannerRunID = item.ID,
				//    DateBannerRun = item.Date,
				//    ModelID = modelitem.ID,
				//    ModelName = modelitem.Name,
				//    BrandID = branditem.ID,
				//    BrandName = branditem.Name,
				//    AdvertiserID = advertiseritem.ID,
				//    AdvertiserName = advertiseritem.Name,
				//    PositionID = positionitem.ID,
				//    PositionNam = positionitem.Name,
				//    PosPrice = ((from i in context.PositionPrices where i.PositionID == positionitem.ID && i.DateModify <= item.Date orderby i.DateModify descending select i).First()).Price,
				//};
				//ArrayList arl = new ArrayList();
				//ArrayList subarl;
				//foreach (var item in query)
				//{
				//    subarl = new ArrayList();
				//    int AdvertiserID = item.AdvertiserID;
				//    subarl.Add(AdvertiserID);
				//    string Advertiser = item.AdvertiserName;
				//    subarl.Add(Advertiser);
				//    long CampaignID = item.CampaignID;
				//    subarl.Add(CampaignID);
				//    string Campaign = item.CampaignName;
				//    subarl.Add(Campaign);
				//    int SiteID = item.SiteID;
				//    subarl.Add(SiteID);
				//    string Site = item.SiteName;
				//    subarl.Add(Site);
				//    int PageID = item.PageID;
				//    subarl.Add(PageID);
				//    string Page = item.PageName;
				//    subarl.Add(Page);
				//    int PositionID = item.PositionID;
				//    subarl.Add(PositionID);
				//    string Position = item.PositionNam;
				//    subarl.Add(Position);
				//    int BrandID = item.BrandID;
				//    subarl.Add(BrandID);
				//    string Brand = item.BrandName;
				//    subarl.Add(Brand);
				//    long ModelID = item.ModelID;
				//    subarl.Add(ModelID);
				//    string Model = item.ModelName;
				//    subarl.Add(Model);
				//    long DateBannerRunID = item.DateBannerRunID;
				//    subarl.Add(DateBannerRunID);
				//    string DateBannerRun = item.DateBannerRun.Value.ToShortDateString();
				//    subarl.Add(DateBannerRun);
				//    string CampaignStarttingDay = item.CampaignStartDay.Value.ToShortDateString();
				//    subarl.Add(CampaignStarttingDay);
				//    string CampaignEndDay = item.CampaignEndDay.Value.ToShortDateString();
				//    subarl.Add(CampaignEndDay);
				//    long Price= item.PosPrice.Value;
				//    subarl.Add(Price);
				//    arl.Add(subarl);
				//}
				//return arl;
				//#region Define DataTable
				//DataTable tbl = new DataTable();
				//DataColumn brandname = new DataColumn("Brand");
				//brandname.DataType = System.Type.GetType("System.String");
				//tbl.Columns.Add(brandname);

				//DataColumn ModelName = new DataColumn("Site");
				//ModelName.DataType = System.Type.GetType("System.String");
				//tbl.Columns.Add(ModelName);

				//DataColumn Page = new DataColumn("Page");
				//Page.DataType = System.Type.GetType("System.String");
				//tbl.Columns.Add(Page);

				//DataColumn CampaignName = new DataColumn("Campaign");
				//CampaignName.DataType = System.Type.GetType("System.String");
				//tbl.Columns.Add(CampaignName);

				//DataColumn CampaignStartDay = new DataColumn("Campaign Startting Day");
				//CampaignStartDay.DataType = System.Type.GetType("System.DateTime");
				//tbl.Columns.Add(CampaignStartDay);

				//DataColumn CampaignEndDay = new DataColumn("Campaign End Day");
				//CampaignEndDay.DataType = System.Type.GetType("System.DateTime");
				//tbl.Columns.Add(CampaignEndDay);

				//DataColumn DayBannerRun = new DataColumn("DayBannerRun");
				//DayBannerRun.DataType = System.Type.GetType("System.DateTime");
				//tbl.Columns.Add(DayBannerRun);

				//DataColumn Model = new DataColumn("Model");
				//Model.DataType = System.Type.GetType("System.String");
				//tbl.Columns.Add(Model);

				//DataColumn Advertiser = new DataColumn("Advertiser");
				//Advertiser.DataType = System.Type.GetType("System.String");
				//tbl.Columns.Add(Advertiser);

				//DataColumn Position = new DataColumn("Position");
				//Position.DataType = System.Type.GetType("System.String");
				//tbl.Columns.Add(Position);

				//DataColumn Price = new DataColumn("Price");
				//Price.DataType = System.Type.GetType("System.Int32");
				//tbl.Columns.Add(Price);
				//#endregion
				//foreach (var item in query)
				//{
				//    DataRow row = tbl.NewRow();
				//    row["Brand"] = item.BrandName;
				//    row["Model"] = item.ModelName;
				//    row["Campaign"] = item.CampaignName;
				//    row["Campaign Startting Day"] = item.CampaignStartDay;
				//    row["Campaign End Day"] = item.CampaignEndDay;
				//    row["Site"] = item.SiteName;
				//    row["Page"] = item.PageName;
				//    row["DayBannerRun"] = item.DayBannerRun;
				//    row["Advertiser"] = item.AdvertiserName;
				//    row["Position"] = item.PositionNam;
				//    row["Price"] = Convert.ToInt32(item.PosPrice);
				//    tbl.Rows.Add(row);
				//}
				//return tbl;
				#endregion
			}
			//           return null;
		}

		public static DateBannerRunCollection SelectByCampaignID(long campaignid)
		{
			using (AdMonitorDataContext context = new AdMonitorDataContext())
			{
				var option = new DataLoadOptions();
				option.LoadWith((DateBannerRun bnr) => bnr.Banner);
				option.LoadWith((Banner b1) => b1.Campaign);
				option.LoadWith((Banner b2) => b2.Page);
				//option.LoadWith((Banner b3) => b3.Position);
				//option.LoadWith((Page p) => p.Site);
				//option.LoadWith((Campaign c) => c.Model);
				//option.LoadWith((Model m) => m.Brand);
				//option.LoadWith((Brand br) => br.Advertiser);
				context.LoadOptions = option;
				var query = from item in context.DateBannerRuns
							join banneritem in context.Banners on item.BannerID equals banneritem.ID
							//join pageitem in context.Pages on banneritem.PageID equals pageitem.ID
							//join siteitem in context.Sites on pageitem.SiteID equals siteitem.ID
							//join positionitem in context.Positions on banneritem.PositionID equals positionitem.ID
							join campaignitem in context.Campaigns on banneritem.CampaignID equals campaignitem.ID
							//join modelitem in context.Models on campaignitem.ModelID equals modelitem.ID
							//join branditem in context.Brands on modelitem.BrandID equals branditem.ID
							//join advertiseritem in context.Advertisers on branditem.AdvertiserID equals advertiseritem.ID
							where banneritem.CampaignID == campaignid
							&& banneritem.IsDeleted != true
								//&& pageitem.IsDeleted != true
								//&& siteitem.IsDeleted != true
								//&& positionitem.IsDeleted != true
							&& campaignitem.IsDeleted != true
								//&& modelitem.IsDeleted != true
							&& banneritem.IsDeleted != true
							//&& advertiseritem.IsDeleted != true
							orderby item.Date ascending//, banneritem.Page.SiteID ascending
							select item;
				return new DateBannerRunCollection(query);
			}
		}

		public static DateBannerRunCollection SelectForAjax(long campaignid, long siteid, DateTime daterun)
		{
			using (AdMonitorDataContext context = new AdMonitorDataContext())
			{
				var option = new DataLoadOptions();
				option.LoadWith((DateBannerRun bnr) => bnr.Banner);
				option.LoadWith((Banner b1) => b1.Campaign);
				option.LoadWith((Banner b2) => b2.Page);
				option.LoadWith((Banner b3) => b3.Position);
				option.LoadWith((Page p) => p.Site);
				option.LoadWith((Campaign c) => c.Model);
				option.LoadWith((Model m) => m.Brand);
				option.LoadWith((Brand br) => br.Advertiser);
				context.LoadOptions = option;
				var query = from item in context.DateBannerRuns
							join banneritem in context.Banners on item.BannerID equals banneritem.ID
							join pageitem in context.Pages on banneritem.PageID equals pageitem.ID
							join siteitem in context.Sites on pageitem.SiteID equals siteitem.ID
							join positionitem in context.Positions on banneritem.PositionID equals positionitem.ID
							join campaignitem in context.Campaigns on banneritem.CampaignID equals campaignitem.ID
							join modelitem in context.Models on campaignitem.ModelID equals modelitem.ID
							join branditem in context.Brands on modelitem.BrandID equals branditem.ID
							join advertiseritem in context.Advertisers on branditem.AdvertiserID equals advertiseritem.ID
							where banneritem.CampaignID == campaignid && item.Date >= daterun && item.Date < daterun.AddDays(1)
							&& siteitem.ID == siteid
							&& banneritem.IsDeleted != true
							&& pageitem.IsDeleted != true
							&& siteitem.IsDeleted != true
							&& positionitem.IsDeleted != true
							&& campaignitem.IsDeleted != true
							&& modelitem.IsDeleted != true
							&& banneritem.IsDeleted != true
							&& advertiseritem.IsDeleted != true
							orderby banneritem.PageID ascending
							select item;
				return new DateBannerRunCollection(query);
			}
		}

		public static DateBannerRunCollection SelectPaging(int page, int pagesize)
		{

			using (AdMonitorDataContext context = new AdMonitorDataContext())
			{
				var query = from item in context.DateBannerRuns
							select item;
				return new DateBannerRunCollection(query.Skip((page - 1) * pagesize).Take(pagesize));
			}
		}

		public static long DeleteDateBannerRunByID(int ID)
		{
			using (AdMonitorDataContext context = new AdMonitorDataContext())
			{
				DateBannerRun DateBannerRun = new DateBannerRun();
				DateBannerRun = SelectByID(ID);
				context.DateBannerRuns.Attach(DateBannerRun, SelectByID(ID));
				context.DateBannerRuns.DeleteOnSubmit(DateBannerRun);
				context.SubmitChanges();
				return DateBannerRun.ID;
			}
		}

		public static long Insert(DateBannerRun DateBannerRun)
		{
			//try
			using (AdMonitorDataContext context = new AdMonitorDataContext())
			{
				context.DateBannerRuns.InsertOnSubmit(DateBannerRun);
				context.SubmitChanges();
				return DateBannerRun.ID;
			}
		}

		public static long Update(DateBannerRun DateBannerRun)
		{
			using (AdMonitorDataContext context = new AdMonitorDataContext())
			{
				DateBannerRun original = SelectByID(DateBannerRun.ID);

				context.DateBannerRuns.Attach(DateBannerRun, original);
				context.SubmitChanges();
				return DateBannerRun.ID;
			}

		}
		public static long Delete(DateBannerRun DateBannerRun)
		{

			using (AdMonitorDataContext context = new AdMonitorDataContext())
			{
				context.DateBannerRuns.Attach(DateBannerRun, SelectByID(DateBannerRun.ID));
				context.DateBannerRuns.DeleteOnSubmit(DateBannerRun);
				context.SubmitChanges();
				return DateBannerRun.ID;
			}
		}

		public static int CountAll()
		{

			using (AdMonitorDataContext context = new AdMonitorDataContext())
			{
				return (from o in context.Sites
						select o).Count();
			}
		}

		internal static DateBannerRun SelectLastestByBannerID(long bannerID)
		{
			using (AdMonitorDataContext context = new AdMonitorDataContext())
			{
				var query = (from item in context.DateBannerRuns
							 where item.BannerID == bannerID
							 orderby item.Date descending
							 select item).FirstOrDefault();
				return query;
			}
		}

		public static DateBannerRun GetStartDayCampaignOfBanner(int campaignID)
		{
			using (AdMonitorDataContext context = new AdMonitorDataContext())
			{
				var queryStartDate = (from item in context.Campaigns
									  join itembanner in context.Banners on item.ID equals itembanner.CampaignID
									  join itemdatebannerrun in context.DateBannerRuns on itembanner.ID equals itemdatebannerrun.BannerID
									  where item.ID == campaignID && item.IsDeleted != true
									  orderby itemdatebannerrun.Date ascending
									  select itemdatebannerrun).First();
				return queryStartDate;
				// Campaign campaignTemp = CampaignDA.SelectByID(campaignID);
				// campaignTemp.StartDate = queryStartDate.Date;
				// CampaignDA.Update(campaignTemp);
			}
		}

		public static DateBannerRun GetEndDayCampaignOfBanner(int campaignID)
		{
			using (AdMonitorDataContext context = new AdMonitorDataContext())
			{
				var queryEndDate = (from item in context.Campaigns
									join itembanner in context.Banners on item.ID equals itembanner.CampaignID
									join itemdatebannerrun in context.DateBannerRuns on itembanner.ID equals itemdatebannerrun.BannerID
									where item.ID == campaignID && item.IsDeleted != true
									orderby itemdatebannerrun.Date descending
									select itemdatebannerrun).First();
				return queryEndDate;
			}
		}
		public static int CountDateRunBanner(int bannerID)
		{
			using (AdMonitorDataContext context = new AdMonitorDataContext())
			{
				var query = (from item in context.DateBannerRuns
							 where item.BannerID == bannerID
							 select item).Count();
				return query;
			}
		}

		public static DateBannerRun GetEndDateRunBanner(long bannerID)
		{
			using (AdMonitorDataContext context = new AdMonitorDataContext())
			{
				var query = (from item in context.DateBannerRuns
							 where item.BannerID == bannerID
							 orderby item.Date descending
							 select item).First();
				return query;
			}
		}

		public static void GetStartEndDateRunBanner(long bannerID, out DateBannerRun startDate, out DateBannerRun endDate, out long count)
		{
			using (AdMonitorDataContext context = new AdMonitorDataContext())
			{
				var query = (from item in context.DateBannerRuns
							 where item.BannerID == bannerID
							 orderby item.Date ascending
							 select item);
				if (query.Count() > 0)
				{
					startDate = query.FirstOrDefault();
					endDate = query.Skip(query.Count() - 1).Take(1).FirstOrDefault();
					count = query.Count();
				}
				else
				{
					startDate = new DateBannerRun();
					endDate = new DateBannerRun();
					count = 0;
				}
			}
		}

		public static DateBannerRunCollection SelectByAdvertiserID(long advid)
		{
			using (AdMonitorDataContext context = new AdMonitorDataContext())
			{
				var option = new DataLoadOptions();
				option.LoadWith((DateBannerRun bnr) => bnr.Banner);
				option.LoadWith((Banner b1) => b1.Campaign);
				option.LoadWith((Banner b2) => b2.Page);
				option.LoadWith((Banner b3) => b3.Position);
				option.LoadWith((Page p) => p.Site);
				option.LoadWith((Campaign c) => c.Model);
				option.LoadWith((Model m) => m.Brand);
				option.LoadWith((Brand br) => br.Advertiser);
				context.LoadOptions = option;
				var query = from item in context.DateBannerRuns
							join banneritem in context.Banners on item.BannerID equals banneritem.ID
							join pageitem in context.Pages on banneritem.PageID equals pageitem.ID
							join siteitem in context.Sites on pageitem.SiteID equals siteitem.ID
							join positionitem in context.Positions on banneritem.PositionID equals positionitem.ID
							join campaignitem in context.Campaigns on banneritem.CampaignID equals campaignitem.ID
							join modelitem in context.Models on campaignitem.ModelID equals modelitem.ID
							join branditem in context.Brands on modelitem.BrandID equals branditem.ID
							join advertiseritem in context.Advertisers on branditem.AdvertiserID equals advertiseritem.ID
							where advertiseritem.ID == advid
							&& banneritem.IsDeleted != true
							&& pageitem.IsDeleted != true
							&& siteitem.IsDeleted != true
							&& positionitem.IsDeleted != true
							&& campaignitem.IsDeleted != true
							&& modelitem.IsDeleted != true
							&& banneritem.IsDeleted != true
							&& advertiseritem.IsDeleted != true
							//orderby item.Date ascending, banneritem.Page.SiteID ascending
							select item;
				return new DateBannerRunCollection(query);
			}
		}
	}
}