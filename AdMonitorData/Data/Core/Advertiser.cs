using System;
using System.Linq;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;

namespace AdMonitorData.Data
{
    public class AdvertiserCollection : List<Advertiser>
    {
        private IOrderedQueryable<Data.Advertiser> query;

        public AdvertiserCollection()
        { }
        public AdvertiserCollection(IEnumerable<Advertiser> list)
            : base(list)
        { }

    }

    public partial class Advertiser
    {
        partial void OnCreated()
        { }

    }


    [DataObject]
    public static class AdvertiserDA
    {

        public static AdvertiserCollection SelectAll()
        {


            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                var query = from item in context.Advertisers
                            orderby item.ID descending
                            select item;
                return new AdvertiserCollection((IEnumerable<Advertiser>)query);
            }

        }


        public static Advertiser SelectByID(long id)
        {

            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                context.DeferredLoadingEnabled = false;
                var query = (from item in context.Advertisers
                             where item.ID == id
                             select item).FirstOrDefault();
                return query;
            }

        }

        public static AdvertiserCollection SelectPaging(int page, int pagesize)
        {

            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                var query = from item in context.Advertisers
                            select item;

                return new AdvertiserCollection(query.Skip((page - 1) * pagesize).Take(pagesize));

            }
        }

        public static long DeleteAdvertiserByID(int ID)
        {

            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                Advertiser Advertiser = new Advertiser();
                Advertiser = SelectByID(ID);
                context.Advertisers.Attach(Advertiser, SelectByID(ID));
                context.Advertisers.DeleteOnSubmit(Advertiser);
                context.SubmitChanges();
                return Advertiser.ID;
            }

        }

        public static long Insert(Advertiser Advertiser)
        {
            //try
            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                context.Advertisers.InsertOnSubmit(Advertiser);
                context.SubmitChanges();
                return Advertiser.ID;
            }


        }
        public static long Update(Advertiser Advertiser)
        {
            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                Advertiser original = SelectByID(Advertiser.ID);

                context.Advertisers.Attach(Advertiser, original);
                context.SubmitChanges();
                return Advertiser.ID;
            }

        }
        public static long Delete(Advertiser Advertiser)
        {

            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                context.Advertisers.Attach(Advertiser, SelectByID(Advertiser.ID));
                context.Advertisers.DeleteOnSubmit(Advertiser);
                context.SubmitChanges();
                return Advertiser.ID;
            }
        }


        public static int CountAll()
        {

            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                return (from o in context.Advertisers
                        select o).Count();
            }
        }


        public static AdvertiserCollection SelectAllOfText(string q)
        {
            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                var query = from item in context.Advertisers
                            where item.Name.Contains(q) && item.IsDeleted != true
                            orderby item.ID descending
                            select item;
                return new AdvertiserCollection((IEnumerable<Advertiser>)query);
            }
        }



        internal static Advertiser SelectByName(string name)
        {
            using (var context = new AdMonitorDataContext())
            {
                var query = (from item in context.Advertisers
                             where item.Name == name
                             select item).FirstOrDefault();
                return query;
            }
        }
    }
}