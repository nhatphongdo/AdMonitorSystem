using System;
using System.Linq;
using System.Collections.Generic;
using System.ComponentModel;

namespace AdMonitorData.Data
{
    public class TypePageCollection : List<TypePage>
    {
        private IOrderedQueryable<Data.TypePage> query;

        public TypePageCollection()
        { }
        public TypePageCollection(IEnumerable<TypePage> list)
            : base(list)
        { }

    }

    public partial class TypePage
    {
        partial void OnCreated()
        { }

    }


    [DataObject]
    public static class TypePageDA
    {

        public static TypePageCollection SelectAll()
        {


            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                var query = from item in context.TypePages
                            where item.IsDeleted != true
                            //orderby item.ID descending
                            select item;
                return new TypePageCollection((IEnumerable<TypePage>)query);
            }

        }


        public static TypePage SelectByID(long id)
        {

            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                context.DeferredLoadingEnabled = false;
                var query = (from item in context.TypePages
                             where item.ID == id
                             select item).FirstOrDefault();
                return query;
            }
        }

        public static TypePageCollection SelectByTypePageID(int siteID)
        {
            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {

                var query = from item in context.TypePages
                            where item.SiteID == siteID && item.IsDeleted != true
                            orderby item.ID descending
                            select item;
                return new TypePageCollection(query);
            }
        }

        public static TypePageCollection SelectPaging(int page, int pagesize)
        {

            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                var query = from item in context.TypePages
                            select item;
                return new TypePageCollection(query.Skip((page - 1) * pagesize).Take(pagesize));
            }
        }

        public static long DeleteTypePageByID(int ID)
        {
            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                TypePage typepage = new TypePage();
                typepage = SelectByID(ID);
                context.TypePages.Attach(typepage, SelectByID(ID));
                context.TypePages.DeleteOnSubmit(typepage);
                context.SubmitChanges();
                return typepage.ID;
            }
        }

        public static long Insert(TypePage Typepage)
        {
            //try
            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                context.TypePages.InsertOnSubmit(Typepage);
                context.SubmitChanges();
                return Typepage.ID;
            }
        }

        public static long Update(TypePage TypePage)
        {
            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                TypePage original = SelectByID(TypePage.ID);

                context.TypePages.Attach(TypePage, original);
                context.SubmitChanges();
                return TypePage.ID;
            }

        }
        public static long Delete(TypePage TypePage)
        {

            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                context.TypePages.Attach(TypePage, SelectByID(TypePage.ID));
                context.TypePages.DeleteOnSubmit(TypePage);
                context.SubmitChanges();
                return TypePage.ID;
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