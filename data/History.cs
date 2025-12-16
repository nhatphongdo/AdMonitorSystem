using System;
using System.Linq;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.Linq;
using AdMonitor;


namespace AdMonitor
{
    public class HistoryCollection : List<History>
    {
        private IOrderedQueryable<History> query;

        public HistoryCollection()
        { }
        public HistoryCollection(IEnumerable<History> list)
            : base(list)
        { }

    }

    public partial class History
    {
        partial void OnCreated()
        { }

    }


    [DataObject]
    public static class HistoryDA
    {

        public static HistoryCollection SelectAll()
        {


            using (var context = new AdMonitorDataContext())
            {
                var query = from item in context.Histories
                            orderby item.ID descending
                            select item;
                return new HistoryCollection((IEnumerable<History>)query);
            }

        }


        public static History SelectByID(long id)
        {

            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                context.DeferredLoadingEnabled = false;
                var query = (from item in context.Histories
                             where item.ID == id
                             select item).FirstOrDefault();
                return query;
            }

        }

        public static HistoryCollection SelectPaging(int page, int pagesize)
        {

            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                var query = from item in context.Histories
                            select item;

                return new HistoryCollection(query.Skip((page - 1) * pagesize).Take(pagesize));

            }
        }

        public static long DeleteHistoryByID(int ID)
        {

            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                History History = new History();
                History = SelectByID(ID);
                context.Histories.Attach(History, SelectByID(ID));
                context.Histories.DeleteOnSubmit(History);
                context.SubmitChanges();
                return History.ID;
            }

        }

        public static long Insert(History History)
        {
            //try
            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                context.Histories.InsertOnSubmit(History);
                context.SubmitChanges();
                return History.ID;
            }


        }
        public static long Update(History History)
        {
            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                History original = SelectByID(History.ID);

                context.Histories.Attach(History, original);
                context.SubmitChanges();
                return History.ID;
            }

        }
        public static long Delete(History History)
        {

            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                context.Histories.Attach(History, SelectByID(History.ID));
                context.Histories.DeleteOnSubmit(History);
                context.SubmitChanges();
                return History.ID;
            }
        }


        public static int CountAll()
        {

            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                return (from o in context.Histories
                        select o).Count();
            }
        }


    }
}