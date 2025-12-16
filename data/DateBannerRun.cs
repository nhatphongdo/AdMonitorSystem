using System;
using System.Linq;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.Linq;
using AdMonitor;


namespace AdMonitor
{
    public class DateBannerRunCollection : List<DateBannerRun>
    {
        private IOrderedQueryable<DateBannerRun> query;

        public DateBannerRunCollection()
        { }
        public DateBannerRunCollection(IEnumerable<DateBannerRun> list)
            : base(list)
        { }

    }

    public partial class DateBannerRun
    {
        partial void OnCreated()
        { }

    }


    [DataObject]
    public static class DateBannerRunDA
    {

        public static DateBannerRunCollection SelectAll()
        {


            using (var context = new AdMonitorDataContext())
            {
                var query = from item in context.DateBannerRuns
                            orderby item.ID descending
                            select item;
                return new DateBannerRunCollection((IEnumerable<DateBannerRun>)query);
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
                return (from o in context.DateBannerRuns
                        select o).Count();
            }
        }


        internal static DateBannerRun SelectByBannerID(long p, DateTime date)
        {
            date = date.Date;
            DateTime enddate = date.AddDays(1) ;
            using (var context = new AdMonitorDataContext())
            {
                var query = (from item in context.DateBannerRuns
                             where item.BannerID == p && item.Date >= date && item.Date < enddate
                             select item).FirstOrDefault();
                return query;
            }
        }
    }
}