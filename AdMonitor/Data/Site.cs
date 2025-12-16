using System;
using System.Linq;
using System.Collections.Generic;
using System.ComponentModel;


namespace AdMonitor
{
    public class SiteCollection : List<Site>
    {
        private IOrderedQueryable<Site> query;

        public SiteCollection()
        { }
        public SiteCollection(IEnumerable<Site> list)
            : base(list)
        { }

    }

    public partial class Site
    {
        partial void OnCreated()
        { }

    }


    [DataObject]
    public static class SiteDA
    {

        public static SiteCollection SelectAll()
        {


            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                var query = from item in context.Sites
                            where item.IsDeleted != true && item.Parser != ""
                            //orderby item.ID descending
                            select item;
                return new SiteCollection(query);
            }

        }


        public static Site SelectByID(long id)
        {

            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                context.DeferredLoadingEnabled = false;
                var query = (from item in context.Sites
                             where item.ID == id
                             select item).FirstOrDefault();
                return query;
            }

        }

        public static Site SelectByName(string name)
        {
            using (var context = new AdMonitorDataContext())
            {
                var query = (from item in context.Sites
                             where item.Name.Contains(name)
                             select item).FirstOrDefault();
                return query;
            }
        }

        public static SiteCollection SelectPaging(int page, int pagesize)
        {

            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                var query = from item in context.Sites
                            select item;

                return new SiteCollection(query.Skip((page - 1) * pagesize).Take(pagesize));

            }
        }

        public static long DeleteSiteByID(int ID)
        {

            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                Site site = new Site();
                site = SelectByID(ID);
                context.Sites.Attach(site, SelectByID(ID));
                context.Sites.DeleteOnSubmit(site);
                context.SubmitChanges();
                return site.ID;
            }

        }

        public static long Insert(Site Site)
        {
            //try
            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                context.Sites.InsertOnSubmit(Site);
                context.SubmitChanges();
                return Site.ID;
            }


        }
        public static long Update(Site Site)
        {
            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                Site original = SelectByID(Site.ID);

                context.Sites.Attach(Site, original);
                context.SubmitChanges();
                return Site.ID;
            }

        }
        public static long Delete(Site Site)
        {

            using (var context = new AdMonitorDataContext())
            {
                context.Sites.Attach(Site, SelectByID(Site.ID));
                context.Sites.DeleteOnSubmit(Site);
                context.SubmitChanges();
                return Site.ID;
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

    }
}