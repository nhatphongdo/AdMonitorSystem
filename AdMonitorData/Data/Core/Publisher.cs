using System;
using System.Linq;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.Linq;


namespace AdMonitorData.Data
{
    public class PublisherCollection : List<Publisher>
    {
        private IOrderedQueryable<Data.Publisher> query;

        public PublisherCollection()
        { }
        public PublisherCollection(IEnumerable<Publisher> list)
            : base(list)
        { }

    }

    public partial class Publisher
    {
        partial void OnCreated()
        { }

    }


    [DataObject]
    public static class PublisherDA
    {

        public static PublisherCollection SelectAll()
        {


            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                var query = from item in context.Publishers
                            orderby item.ID descending
                            select item;
                return new PublisherCollection((IEnumerable<Publisher>)query);
            }

        }


        public static Publisher SelectByID(long id)
        {

            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                context.DeferredLoadingEnabled = false;
                var query = (from item in context.Publishers
                             where item.ID == id
                             select item).FirstOrDefault();
                return query;
            }

        }

        public static PublisherCollection SelectPaging(int page, int pagesize)
        {

            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                var query = from item in context.Publishers
                            select item;

                return new PublisherCollection(query.Skip((page - 1) * pagesize).Take(pagesize));

            }
        }

        public static long DeletePublisherByID(int ID)
        {

            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                Publisher Publisher = new Publisher();
                Publisher = SelectByID(ID);
                context.Publishers.Attach(Publisher, SelectByID(ID));
                context.Publishers.DeleteOnSubmit(Publisher);
                context.SubmitChanges();
                return Publisher.ID;
            }

        }

        public static long Insert(Publisher Publisher)
        {
            //try
            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                context.Publishers.InsertOnSubmit(Publisher);
                context.SubmitChanges();
                return Publisher.ID;
            }


        }
        public static long Update(Publisher Publisher)
        {
            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                Publisher original = SelectByID(Publisher.ID);

                context.Publishers.Attach(Publisher, original);
                context.SubmitChanges();
                return Publisher.ID;
            }

        }
        public static long Delete(Publisher Publisher)
        {

            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                context.Publishers.Attach(Publisher, SelectByID(Publisher.ID));
                context.Publishers.DeleteOnSubmit(Publisher);
                context.SubmitChanges();
                return Publisher.ID;
            }
        }


        public static int CountAll()
        {

            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                return (from o in context.Publishers
                        select o).Count();
            }
        }

    }
}