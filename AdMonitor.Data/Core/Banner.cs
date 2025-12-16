using System;
using System.Linq;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.Linq;
using System.Data;

namespace AdMonitor.Data
{
	public class BannerCollection : List<Banner>
	{
		private IOrderedQueryable<Data.Banner> query;

		public BannerCollection()
		{
		}
		public BannerCollection(IEnumerable<Banner> list)
			: base(list)
		{
		}

	}

	public partial class Banner
	{
	}


	[DataObject]
	public static class BannerDA
	{

		public static BannerCollection SelectAll()
		{


			using (AdMonitorDataContext context = new AdMonitorDataContext())
			{
				var query = from item in context.Banners
							orderby item.ID descending
							where item.IsDeleted != true
							select item;
				return new BannerCollection((IEnumerable<Banner>)query);
			}

		}


		public static Banner SelectByID(long id)
		{

			using (AdMonitorDataContext context = new AdMonitorDataContext())
			{
				context.DeferredLoadingEnabled = false;
				var query = (from item in context.Banners
							 where item.ID == id && item.IsDeleted != true
							 select item).FirstOrDefault();
				return query;
			}

		}

		public static BannerCollection SelectPaging(int page, int pagesize)
		{

			using (AdMonitorDataContext context = new AdMonitorDataContext())
			{
				var query = from item in context.Banners
							select item;

				return new BannerCollection(query.Skip((page - 1) * pagesize).Take(pagesize));

			}
		}
		internal static BannerCollection SelectCreative(long advID, long brandID, long campID, long siteID)
		{
			using (AdMonitorDataContext context = new AdMonitorDataContext())
			{
				var option = new DataLoadOptions();
				option.LoadWith((Banner b) => b.Page);
				option.LoadWith((Page p) => p.Site);
				option.LoadWith((Banner b1) => b1.Position);
				context.LoadOptions = option;
				context.DeferredLoadingEnabled = false;
				var query = from item in context.Banners
							join pageitem in context.Pages on item.PageID equals pageitem.ID
							join campaignitem in context.Campaigns on item.CampaignID equals campaignitem.ID
							join modelitem in context.Models on campaignitem.ModelID equals modelitem.ID
							join branditem in context.Brands on modelitem.BrandID equals branditem.ID
							where item.CampaignID == campID && pageitem.SiteID == siteID && item.PositionID != null
							&& branditem.AdvertiserID == advID && branditem.ID == brandID
							&& item.IsDeleted != true
							&& campaignitem.IsDeleted != true
							&& modelitem.IsDeleted != true
							&& branditem.IsDeleted != true
							orderby item.Checksum
							select item;
				return new BannerCollection(query);
			}
		}
		public static long DeleteBannerByID(int ID)
		{

			using (AdMonitorDataContext context = new AdMonitorDataContext())
			{
				Banner Banner = new Banner();
				Banner = SelectByID(ID);
				context.Banners.Attach(Banner, SelectByID(ID));
				context.Banners.DeleteOnSubmit(Banner);
				context.SubmitChanges();
				return Banner.ID;
			}

		}

		public static long Insert(Banner Banner)
		{
			//try
			using (AdMonitorDataContext context = new AdMonitorDataContext())
			{
				context.Banners.InsertOnSubmit(Banner);
				context.SubmitChanges();
				return Banner.ID;
			}


		}
		public static long Update(Banner Banner)
		{
			using (AdMonitorDataContext context = new AdMonitorDataContext())
			{
				Banner original = SelectByID(Banner.ID);

				context.Banners.Attach(Banner, original);
				context.SubmitChanges();
				return Banner.ID;
			}

		}
		public static long Delete(Banner Banner)
		{

			using (AdMonitorDataContext context = new AdMonitorDataContext())
			{
				context.Banners.Attach(Banner, SelectByID(Banner.ID));
				context.Banners.DeleteOnSubmit(Banner);
				context.SubmitChanges();
				return Banner.ID;
			}
		}


		public static int CountAll()
		{

			using (AdMonitorDataContext context = new AdMonitorDataContext())
			{
				return (from o in context.Banners
						select o).Count();
			}
		}

		public static int CountNewBannerToday()
		{
			int count = 0;
			//using (var context = new AdMonitorDataContext())
			//{
			//    var option = new DataLoadOptions();
			//    option.LoadWith((Banner b) => b.Page);
			//    option.LoadWith((Page p) => p.Site);
			//    option.LoadWith((Banner b1) => b1.Position);
			//    context.LoadOptions = option;
			//    var query = from item in context.Banners
			//                where item.CampaignID == campaignid && item.IsDeleted != true
			//                orderby item.ModifyDate descending
			//                select item;
			return count;
			// }
		}

		public static int CountBannerNotAddCampaign()
		{

			using (AdMonitorDataContext context = new AdMonitorDataContext())
			{
				return (from o in context.Banners
						where (o.CampaignID == null || o.PositionID == null) && o.IsDeleted != true
						select o).Count();
			}
		}

		public static int CountBannerAddCampaignToDay()
		{
			using (AdMonitorDataContext context = new AdMonitorDataContext())
			{
				DateTime date = DateTime.Now;
				date = date.Date;
				return (from banner in context.Banners
						where banner.CampaignID != null && banner.ModifyDate >= date && banner.ModifyDate < date.AddDays(1) && banner.IsDeleted != true
						select banner).Count();
			}
		}

		public static int CountBannerAddCampaign_Yesterday()
		{
			using (AdMonitorDataContext context = new AdMonitorDataContext())
			{
				DateTime date = DateTime.Today.AddDays(-1);
				date = date.Date;
				return (from banner in context.Banners
						where banner.CampaignID != null && banner.ModifyDate >= date && banner.ModifyDate < DateTime.Today && banner.IsDeleted != true
						select banner).Count();
			}
		}

		public static int CountBannerAddCampaign_ThisWeek()
		{
			DateTime date = DateTime.Now;
			DateTime dateNow = DateTime.Now;
			for (int i = 0; i < 8; ++i)
			{
				if (date.DayOfWeek != DayOfWeek.Monday)
				{
					date = date.AddDays(-1);
				}
				else
					break;
			}
			using (AdMonitorDataContext context = new AdMonitorDataContext())
			{
				date = date.Date;
				return (from banner in context.Banners
						where banner.CampaignID != null && banner.ModifyDate >= date && banner.ModifyDate < dateNow.AddDays(1) && banner.IsDeleted != true
						select banner).Count();
			}
		}

		public static int CountBannerAddCampaignByWeek(int week)
		{
			DateTime date = DateTime.Now;
			DateTime dateNow = DateTime.Now;
			for (int i = 0; i < 8; ++i)
			{
				if (date.DayOfWeek != DayOfWeek.Monday)
				{
					date = date.AddDays(-1);
				}
				else
					break;
			}
			date = date.AddDays(-1);
			dateNow = date.AddDays((week - 1) * (-7));
			date = dateNow.AddDays(-7);
			using (AdMonitorDataContext context = new AdMonitorDataContext())
			{
				date = date.Date;
				var query = from item in context.DateBannerRuns
							where item.Date > date && item.Date < dateNow
							group item by item.BannerID into g
							select new
							{
								BannerID = g.Key
							};
				return (from banner in context.Banners
						//join k in query on banner.ID equals k.BannerID
						where banner.CampaignID != null && banner.PositionID != null && banner.IsDeleted != true && banner.ModifyDate > date && banner.ModifyDate < dateNow
						select banner).Count();
			}
		}

		public static int CountAllBannerByWeek(int week)
		{
			DateTime date = DateTime.Now;
			DateTime dateNow = DateTime.Now;
			for (int i = 0; i < 8; ++i)
			{
				if (date.DayOfWeek != DayOfWeek.Monday)
				{
					date = date.AddDays(-1);
				}
				else
					break;
			}
			date = date.AddDays(-1);
			dateNow = date.AddDays((week - 1) * (-7));
			date = dateNow.AddDays(-7);
			using (AdMonitorDataContext context = new AdMonitorDataContext())
			{
				date = date.Date;
				//var query = (from item in context.DateBannerRuns
				//             where item.Date > date && item.Date < dateNow
				//             group item by item.BannerID into g
				//             select new { BannerID = g.Key });
				return (from item in context.Banners
						//join k in query on item.ID equals k.BannerID
						where item.IsDeleted != true
						//group item by item.BannerID into g
						//select new { BannerID = g.Key }).Count();
						select item).Count();
			}
		}

		public static int CountBannerAddCampaign_ThisMonth()
		{
			int month = DateTime.Now.Month;
			using (AdMonitorDataContext context = new AdMonitorDataContext())
			{

				return (from banner in context.Banners
						where banner.CampaignID != null && banner.ModifyDate.Value.Month == month && banner.IsDeleted != true
						select banner).Count();
			}
		}

		public static int CountBannerAddCampaign_LastMonth()
		{
			int lastMonth = DateTime.Now.Month - 1;
			using (AdMonitorDataContext context = new AdMonitorDataContext())
			{

				return (from banner in context.Banners
						where banner.CampaignID != null && banner.ModifyDate.Value.Month == lastMonth && banner.IsDeleted != true
						select banner).Count();
			}
		}

		public static int CountBannerAddCampaign_Last3Month()
		{
			int thismonth = DateTime.Now.Month;
			int last3Month = thismonth - 4;
			using (AdMonitorDataContext context = new AdMonitorDataContext())
			{

				return (from banner in context.Banners
						where banner.CampaignID != null && banner.ModifyDate.Value.Month >= last3Month && banner.ModifyDate.Value.Month < thismonth && banner.IsDeleted != true
						select banner).Count();
			}
		}

		internal static BannerCollection SelectByPageID(int pageID)
		{
			using (var context = new AdMonitorDataContext())
			{
				var option = new DataLoadOptions();
				option.LoadWith((Banner b) => b.Position);
				option.LoadWith((Banner b) => b.Campaign);
				context.LoadOptions = option;
				var query = from item in context.Banners
							where item.PageID == pageID && item.IsDeleted != true
							orderby item.ID descending
							select item;
				return new BannerCollection(query);
			}
		}


		internal static BannerCollection SelectByPageIDNewDateNotCampaignOrPosition(int pageID)
		{
			using (var context = new AdMonitorDataContext())
			{
				var option = new DataLoadOptions();
				option.LoadWith((Banner b) => b.Position);
				option.LoadWith((Banner b) => b.Campaign);
				context.LoadOptions = option;
				var query = from banner in context.Banners
							where banner.PageID == pageID && (banner.CampaignID == null || banner.PositionID == null) && banner.IsDeleted != true
							orderby banner.CampaignID ascending, banner.X descending
							select banner;
				return new BannerCollection(query);
			}
		}

		internal static BannerCollection SelectByPageIDAndPositionID(int pageID, int positionID)
		{
			using (var context = new AdMonitorDataContext())
			{
				var option = new DataLoadOptions();
				option.LoadWith((Banner b) => b.Position);
				option.LoadWith((Banner b) => b.Campaign);
				context.LoadOptions = option;
				if (positionID == 0)
				{
					var query = from banner in context.Banners
								where banner.PageID == pageID && banner.IsDeleted != true
								orderby banner.CampaignID ascending, banner.X descending
								select banner;
					return new BannerCollection(query);
				}
				else
				{
					var query = from banner in context.Banners
								where banner.PageID == pageID && banner.PositionID == positionID && banner.IsDeleted != true
								orderby banner.CampaignID ascending, banner.X descending
								select banner;
					return new BannerCollection(query);
				}

			}
		}

		internal static BannerCollection SelectByPageIDNewDateNotCampaign()
		{
			using (var context = new AdMonitorDataContext())
			{
				var option = new DataLoadOptions();
				option.LoadWith((Banner b) => b.Position);
				option.LoadWith((Banner b) => b.Campaign);

				context.LoadOptions = option;
				var query = from banner in context.Banners
							where (banner.CampaignID == null || banner.PositionID == null) && banner.IsDeleted != true
							orderby banner.X descending, banner.ID descending
							select banner;
				if (query.Count() == 0)
				{
					query = from banner in context.Banners
							where banner.IsDeleted != true
							orderby banner.X descending, banner.ID descending
							select banner;
				}
				return new BannerCollection(query);
			}
		}

		internal static BannerCollection SelectByBannerAddedToday(int pageid)
		{
			DateTime today = DateTime.Now;
			today = today.Date;
			using (var context = new AdMonitorDataContext())
			{
				var option = new DataLoadOptions();
				option.LoadWith((Banner b) => b.Position);
				option.LoadWith((Banner b) => b.Campaign);
				context.LoadOptions = option;
				if (pageid == 0)
				{
					var query = from banner in context.Banners
								where banner.CampaignID != null && banner.ModifyDate.Value.Date >= today && banner.IsDeleted != true
								orderby banner.ID
								select banner;
					return new BannerCollection(query);
				}
				else
				{
					var query = from banner in context.Banners
								where banner.CampaignID != null && banner.ModifyDate.Value.Date >= today && banner.PageID == pageid && banner.IsDeleted != true
								orderby banner.ID
								select banner;
					return new BannerCollection(query);
				}
			}
		}

		internal static BannerCollection SelectByChecksum(string checksum)
		{
			using (var context = new AdMonitorDataContext())
			{
				var option = new DataLoadOptions();
				option.LoadWith((Banner b) => b.Position);
				option.LoadWith((Banner b) => b.Campaign);
				context.LoadOptions = option;
				var query = from banner in context.Banners
							where banner.Checksum == checksum && (banner.CampaignID == null || banner.PositionID == null) && banner.IsDeleted != true
							orderby banner.CampaignID descending
							select banner;
				return new BannerCollection(query);
			}
		}

		internal static BannerCollection SelectByCampaignID(long campaignid)
		{
			using (var context = new AdMonitorDataContext())
			{
				var option = new DataLoadOptions();
				option.LoadWith((Banner b) => b.Page);
				option.LoadWith((Page p) => p.Site);
				option.LoadWith((Banner b1) => b1.Position);
				context.LoadOptions = option;
				var query = from item in context.Banners
							where item.CampaignID == campaignid && item.IsDeleted != true
							orderby item.ModifyDate descending
							select item;
				return new BannerCollection(query);
			}
		}

		internal static BannerCollection SelectByPageIDWithDay(int pageID, DateTime date)
		{
			date = date.Date;

			using (var context = new AdMonitorDataContext())
			{
				var option = new DataLoadOptions();
				option.LoadWith((Banner b) => b.Position);
				option.LoadWith((Banner b) => b.Campaign);

				context.LoadOptions = option;
				var query = from dateRun in context.DateBannerRuns
							join banner in context.Banners on dateRun.BannerID equals banner.ID
							where banner.PageID == pageID && dateRun.Date >= date && dateRun.Date < date.AddDays(1) && banner.IsDeleted != true
							select banner;
				return new BannerCollection(query);
			}
		}

		internal static BannerCollection SelectByPageIDWithAllBanner(int pageID)
		{
			using (var context = new AdMonitorDataContext())
			{
				var option = new DataLoadOptions();
				option.LoadWith((Banner b) => b.Position);
				option.LoadWith((Banner b) => b.Campaign);
				context.LoadOptions = option;
				if (pageID > 0)
				{
					//var query = from dateRun in context.DateBannerRuns
					//            join banner in context.Banners on dateRun.BannerID equals banner.ID
					//            where banner.PageID == pageID && banner.IsDeleted != true
					//            select banner;
					//return new BannerCollection(query);
					var query = from banner in context.Banners
								where banner.PageID == pageID && banner.IsDeleted != true
								select banner;
					return new BannerCollection(query);
				}
				else
				{
					var query = from banner in context.Banners
								where banner.IsDeleted != true
								select banner;
					return new BannerCollection(query);
				}

			}
		}

		public static Banner SelectByCampaignID1(long id)
		{

			using (AdMonitorDataContext context = new AdMonitorDataContext())
			{
				context.DeferredLoadingEnabled = false;
				var query = (from item in context.Banners
							 where item.CampaignID == id
							 select item).FirstOrDefault();
				return query;
			}

		}


		internal static BannerCollection SelectBySourceNotCampaignAndID(string source, long id, int pageid)
		{
			using (var context = new AdMonitorDataContext())
			{
				context.DeferredLoadingEnabled = false;
				var query = from item in context.Banners
							where item.Source == source && item.CampaignID == null && item.ID != id && item.PageID == pageid
							select item;
				return new BannerCollection(query);
			}
		}

		//internal static BannerCollection SelectByBanner3105(int index)
		//{
		//    using (var context = new AdMonitorDataContext())
		//    {
		//        var option = new DataLoadOptions();
		//        option.LoadWith((Banner b) => b.Position);
		//        option.LoadWith((Banner b1) => b1.Campaign);
		//        option.LoadWith((Banner b3) => b3.DateBannerRuns);
		//        context.LoadOptions = option;
		//        var qry = (from datebannerrun in context.DateBannerRuns
		//                   // where datebannerrun.Date.Value.Month > 5 
		//                   group datebannerrun by datebannerrun.BannerID into dbr
		//                   select new
		//                   {
		//                       bannerid = dbr.Key,
		//                       max = dbr.Max(r => r.Date)
		//                   }).OrderByDescending(r => r.max);
		//        if (index == 0)
		//        {


		//            var query = (from banner in context.Banners
		//                         join temp in qry on banner.ID equals temp.bannerid
		//                         where (banner.CampaignID == null || banner.PositionID == null) && banner.IsDeleted != true && temp.max.Value.Month > 5
		//                         orderby banner.X descending, banner.ID descending
		//                         select banner);

		//            return new BannerCollection(query);
		//        }
		//        else
		//        {
		//            //var qry = from datebannerrun in context.DateBannerRuns
		//            //          where datebannerrun.Date.Value.Month <= 5
		//            //          group datebannerrun by datebannerrun.BannerID into dbr
		//            //          where dbr.Max(r => r.Date).Value.Month <= 5
		//            //          select new
		//            //          {
		//            //              bannerid = dbr.Key
		//            //          };

		//            var query = from banner in context.Banners
		//                        join temp in qry on banner.ID equals temp.bannerid
		//                        where (banner.CampaignID == null || banner.PositionID == null) && banner.IsDeleted != true && temp.max.Value.Month <= 5
		//                        orderby banner.X descending, banner.ID descending
		//                        select banner;
		//            return new BannerCollection(query);
		//        }

		//    }
		//}

		//internal static BannerCollection SelectByBannerByTimes(int pageID, int index)
		//{
		//    DateTime today = DateTime.Now;
		//    today = today.Date;
		//    using (var context = new AdMonitorDataContext())
		//    {
		//        var option = new DataLoadOptions();
		//        option.LoadWith((Banner b) => b.Position);
		//        option.LoadWith((Banner b) => b.Campaign);
		//        context.LoadOptions = option;
		//        var qry = (from datebannerrun in context.DateBannerRuns
		//                   // where datebannerrun.Date.Value.Month > 5 
		//                   group datebannerrun by datebannerrun.BannerID into dbr
		//                   select new
		//                   {
		//                       bannerid = dbr.Key,
		//                       max = dbr.Max(r => r.Date)
		//                   }).OrderByDescending(r => r.max);
		//        if (index == 0)
		//        {
		//            var query = (from banner in context.Banners
		//                         join temp in qry on banner.ID equals temp.bannerid
		//                         where (banner.CampaignID == null || banner.PositionID == null) && banner.PageID == pageID && banner.IsDeleted != true && temp.max.Value.Month > 5
		//                         orderby banner.X descending, banner.ID descending
		//                         select banner);

		//            return new BannerCollection(query);
		//        }
		//        else
		//        {
		//            var query = (from banner in context.Banners
		//                         join temp in qry on banner.ID equals temp.bannerid
		//                         where (banner.CampaignID == null || banner.PositionID == null) && banner.PageID == pageID && banner.IsDeleted != true && temp.max.Value.Month <= 5
		//                         orderby banner.X descending, banner.ID descending
		//                         select banner);

		//            return new BannerCollection(query);
		//        }
		//    }
		//}

		internal static BannerCollection SelectByNewBannerYesterday()
		{
			using (var context = new AdMonitorDataContext())
			{
				DateTime today = DateTime.Now.Date;
				DateTime s = new DateTime();
				var option = new DataLoadOptions();
				option.LoadWith((Banner b) => b.Position);
				option.LoadWith((Banner b1) => b1.Campaign);
				option.LoadWith((Banner b3) => b3.DateBannerRuns);
				context.LoadOptions = option;
				var query = from banner in context.Banners
							join temp in context.DateBannerRuns on banner.ID equals temp.BannerID
							where banner.CampaignID == null && banner.IsDeleted != true && temp.Date >= today.AddDays(-1) && temp.Date < today
							orderby banner.X descending, banner.ID descending
							select banner;

				return new BannerCollection(query);
			}
		}
		internal static BannerCollection SelectByBannerWithPage_Yesterday(int pageID)
		{
			using (var context = new AdMonitorDataContext())
			{
				DateTime today = DateTime.Now.Date;
				DateTime d = today.AddDays(-1);
				var option = new DataLoadOptions();
				option.LoadWith((Banner b) => b.Position);
				option.LoadWith((Banner b1) => b1.Campaign);
				option.LoadWith((Banner b3) => b3.DateBannerRuns);
				context.LoadOptions = option;
				//var qry = (from datebannerrun in context.DateBannerRuns
				//           where datebannerrun.Date >= today.AddDays(-1) && datebannerrun.Date < today
				//           group datebannerrun by datebannerrun.BannerID into dbr
				//           select new
				//           {
				//               bannerid = dbr.Key,
				//                min = dbr.Min(r => r.Date)
				//           });
				//var query = from banner in context.Banners
				//            join temp in qry on banner.ID equals temp.bannerid
				//            where (banner.CampaignID == null) && banner.PageID == pageID && banner.IsDeleted != true && temp.min != today.AddDays(-1) 
				//            orderby banner.X descending, banner.ID descending
				//            select banner;
				if (pageID > 0)
				{
					var query = from banner in context.Banners
								join temp in context.DateBannerRuns on banner.ID equals temp.BannerID
								where banner.CampaignID == null && banner.IsDeleted != true && banner.PageID == pageID && temp.Date >= today.AddDays(-1) && temp.Date < today
								orderby banner.X descending, banner.ID descending
								select banner;
					return new BannerCollection(query);
				}
				else
				{
					var query = from banner in context.Banners
								join temp in context.DateBannerRuns on banner.ID equals temp.BannerID
								where banner.CampaignID == null && banner.IsDeleted != true && temp.Date >= today.AddDays(-1) && temp.Date < today
								orderby banner.X descending, banner.ID descending
								select banner;
					return new BannerCollection(query);
				}
			}
		}
		public static String SelectNameStatusByID(int id)
		{
			using (AdMonitorDataContext context = new AdMonitorDataContext())
			{
				context.DeferredLoadingEnabled = false;
				var query = (from item in context.Banners
							 where item.ID == id && item.IsDeleted != true
							 select item).FirstOrDefault();
				if (query.Status == 1)
					return "Free cost";
				else if (query.Status == 2)
					return "NO BRAND";
				else if (query.Status == 3)
					return "UNSPECIFIED";
				else if (query.Status == 4)
					return "MISCELLANEOUS";
				else
					return "";
			}

		}
	}
}