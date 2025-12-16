using System;
using System.Linq;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.Linq;
using AdMonitor;


namespace AdMonitor
{
    public class BannerCollection : List<Banner>
    {
        private IOrderedQueryable<Banner> query;

        public BannerCollection()
        { }
        public BannerCollection(IEnumerable<Banner> list)
            : base(list)
        { }

    }

    public partial class Banner
    {
        partial void OnCreated()
        { }

    }


    [DataObject]
    public static class BannerDA
    {

        public static BannerCollection SelectAll()
        {


            using (var context = new AdMonitorDataContext())
            {
                var query = from item in context.Banners
                            orderby item.ID descending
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
                             where item.ID == id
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




        internal static BannerCollection SelectByPageID(int pageID)
        {
            using (var context = new AdMonitorDataContext())
            {
                var option = new DataLoadOptions();
                option.LoadWith((Banner b) => b.Position);
                option.LoadWith((Banner b) => b.Campaign);
                context.LoadOptions = option;
                var query = from item in context.Banners
                            where item.PageID == pageID && item.CampaignID == null
                            select item;
                return new BannerCollection(query);
            }
        }

        internal static Banner SelectByLink(string filename)
        {
            using (var context = new AdMonitorDataContext())
            {
                var query = (from item in context.Banners
                             where item.FileName.ToLower() == filename.ToLower()
                             select item).FirstOrDefault();
                return query;

            }
        }

        internal static Banner  SelectBySource(string filename)
        {
            using (var context = new AdMonitorDataContext())
            {
                var query = (from item in context.Banners
                             where item.Source.Contains(filename)
                             select item).FirstOrDefault();
                return query;

            }
        }

        internal static Banner SelectBySourceAndPageID(string filename, int pageID)
        {
            using (var context = new AdMonitorDataContext())
            {
                var query = (from item in context.Banners
                             where item.Source.Contains(filename) && item.PageID == pageID
                             select item).FirstOrDefault();
                return query;

            }
        }

        internal static Banner SelectByCheckSumAndPageID(string checksum, int pageID)
        {
            using (var context = new AdMonitorDataContext())
            {
                var query = (from item in context.Banners
                             where item.Checksum == checksum && item.PageID == pageID
                             select item).FirstOrDefault();
                return query;

            }
        }
    }
}