using System;
using System.Linq;
using System.Collections.Generic;
using System.ComponentModel;


namespace AdMonitorData.Data
{
    public class SectorCollection : List<Sector>
    {
        private IOrderedQueryable<Data.Sector> query;

        public SectorCollection()
        { }
        public SectorCollection(IEnumerable<Sector> list)
            : base(list)
        { }

    }

    public partial class Sector
    {
        partial void OnCreated()
        { }

    }


    [DataObject]
    public static class SectorDA
    {

        public static SectorCollection SelectAll()
        {


            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                var query = from item in context.Sectors
                            where item.IsDeleted != true
                            orderby item.ID descending
                            select item;
                return new SectorCollection((IEnumerable<Sector>)query);
            }

        }


        public static Sector SelectByID(long id)
        {

            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                context.DeferredLoadingEnabled = false;
                var query = (from item in context.Sectors
                             where item.ID == id
                             select item).FirstOrDefault();
                return query;
            }
        }

        public static Sector SelectByName(string name)
        {

            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                context.DeferredLoadingEnabled = false;
                var query = (from item in context.Sectors
                             where item.Name == name && item.IsDeleted != true
                             select item).FirstOrDefault();
                return query;
            }

        }

        public static SectorCollection SelectPaging(int page, int pagesize)
        {

            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                var query = from item in context.Sectors
                            select item;

                return new SectorCollection(query.Skip((page - 1) * pagesize).Take(pagesize));

            }
        }

        public static long DeleteSectorByID(int ID)
        {

            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                Sector Sector = new Sector();
                Sector = SelectByID(ID);
                context.Sectors.Attach(Sector, SelectByID(ID));
                context.Sectors.DeleteOnSubmit(Sector);
                context.SubmitChanges();
                return Sector.ID;
            }

        }

        public static long Insert(Sector Sector)
        {
            //try
            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                context.Sectors.InsertOnSubmit(Sector);
                context.SubmitChanges();
                return Sector.ID;
            }


        }
        public static long Update(Sector Sector)
        {
            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                Sector original = SelectByID(Sector.ID);

                context.Sectors.Attach(Sector, original);
                context.SubmitChanges();
                return Sector.ID;
            }

        }
        public static long Delete(Sector Sector)
        {

            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                context.Sectors.Attach(Sector, SelectByID(Sector.ID));
                context.Sectors.DeleteOnSubmit(Sector);
                context.SubmitChanges();
                return Sector.ID;
            }
        }


        public static int CountAll()
        {

            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                return (from o in context.Sectors
                        select o).Count();
            }
        }

        public static SectorCollection SelectAllOfText(string q)
        {
            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                var query = from item in context.Sectors
                            where item.Name.Contains(q) && item.IsDeleted != true
                            orderby item.ID descending
                            select item;
                return new SectorCollection((IEnumerable<Sector>)query);
            }
        }
    }
}