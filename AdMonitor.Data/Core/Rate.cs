using System;
using System.Linq;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.Linq;
using System.Data;


namespace AdMonitor.Data
{
    public class RateCollection : List<Rate>
    {
        private IOrderedQueryable<Data.Rate> query;

        public RateCollection()
        { }
        public RateCollection(IEnumerable<Rate> list)
            : base(list)
        { }

    }

    public partial class Rate
    {
        partial void OnCreated()
        { }

    }


    [DataObject]
    public static class RateDA
    {
        public static RateCollection SelectAll()
        {
            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                var query = from item in context.Rates
                            where item.IsDeleted != true
                            orderby item.ID descending
                            select item;
                return new RateCollection(query);
            }
        }

        public static Rate SelectByID(long id)
        {

            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                context.DeferredLoadingEnabled = false;
                var query = (from item in context.Rates
                             where item.ID == id
                             select item).FirstOrDefault();
                return query;
            }
        }

        public static Rate SelectRateByMonth(int month)
        {
            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                context.DeferredLoadingEnabled = false;
                var query = (from item in context.Rates
                             where item.DateModify.Value.Month == month && item.IsDeleted != true
                             select item).FirstOrDefault();
                return query;
            }
        }

        public static long DeleteRateByID(int ID)
        {

            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                Rate Rate = new Rate();
                Rate = SelectByID(ID);
                context.Rates.Attach(Rate, SelectByID(ID));
                context.Rates.DeleteOnSubmit(Rate);
                context.SubmitChanges();
                return Rate.ID;
            }

        }

        public static long Insert(Rate Rate)
        {
            //try
            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                context.Rates.InsertOnSubmit(Rate);
                context.SubmitChanges();
                return Rate.ID;
            }


        }
        public static long Update(Rate Rate)
        {
            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                Rate original = SelectByID(Rate.ID);

                context.Rates.Attach(Rate, original);
                context.SubmitChanges();
                return Rate.ID;
            }

        }
        public static long Delete(Rate Rate)
        {

            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                context.Rates.Attach(Rate, SelectByID(Rate.ID));
                context.Rates.DeleteOnSubmit(Rate);
                context.SubmitChanges();
                return Rate.ID;
            }
        }


        public static int CountAll()
        {

            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                return (from o in context.Rates
                        select o).Count();
            }
        }
    }
}