using System;
using System.Linq;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.Linq;


namespace AdMonitorData.Data
{
    public class PositionCollection : List<Position>
    {
        private IOrderedQueryable<Data.Position> query;

        public PositionCollection()
        { }
        public PositionCollection(IEnumerable<Position> list)
            : base(list)
        { }

    }

    public partial class Position
    {
        partial void OnCreated()
        { }

    }

    [DataObject]
    public static class PositionDA
    {

        public static PositionCollection SelectAll()
        {
            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                var option = new DataLoadOptions();
                option.LoadWith((Position p) => p.TypePage);
                option.LoadWith((Position p1) => p1.PositionPrices);
                context.LoadOptions = option;
                var query = from item in context.Positions
                            where item.IsDeleted != true
                            //  orderby item.ID descending
                            select item;
                return new PositionCollection(query);
            }

        }

        public static PositionCollection SelectBySiteIDAndTypePageID(int siteID, int typePageID)
        {
            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                var query = from item in context.Positions
                            where item.IsDeleted != true && item.SiteID == siteID && item.TypePageID == typePageID
                            orderby item.ID descending
                            select item;
                return new PositionCollection(query);
            }

        }

        public static PositionCollection SelectByPageID(int pageID)
        {
            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                var query = (from page in context.Pages
                             join typepage in context.TypePages on page.TypePageID equals typepage.ID
                             join position in context.Positions on typepage.ID equals position.TypePageID
                             join posPrice in context.PositionPrices on position.ID equals posPrice.PositionID
                             where page.ID == pageID && position.IsDeleted != true && posPrice.IsDeleted != true && position.Share != null
                             select position).Distinct();
                return new PositionCollection(query);
            }

        }
        public static PositionCollection SelectBySiteID(int siteID)
        {
            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                var option = new DataLoadOptions();
                option.LoadWith((Position p) => p.TypePage);
                option.LoadWith((Position p1) => p1.PositionPrices);
                context.LoadOptions = option;
                var query = from item in context.Positions
                            where item.SiteID == siteID
                            orderby item.ID descending
                            select item;
                return new PositionCollection(query);
            }

        }
        public static Position SelectByID(long id)
        {
            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                context.DeferredLoadingEnabled = false;
                var query = (from item in context.Positions
                             where item.ID == id && item.IsDeleted != true
                             select item).FirstOrDefault();
                return query;
            }
        }

        public static Position SelectByName(string name, long siteID, long typePageID)
        {
            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                context.DeferredLoadingEnabled = false;
                var query = (from item in context.Positions
                             where item.Name == name && item.SiteID == siteID && item.TypePageID == typePageID && item.IsDeleted != true
                             select item).FirstOrDefault();
                return query;
            }
        }

        public static PositionPriceCollection SelectByName(string name)
        {
            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                context.DeferredLoadingEnabled = false;
                var option = new DataLoadOptions();
                option.LoadWith((PositionPrice p) => p.Position);
                option.LoadWith((Position pos) => pos.Site);
                //option.LoadWith((Site site)=> site.)
                context.LoadOptions = option;
                var query = from item in context.PositionPrices
                            join pos in context.Positions on item.PositionID equals pos.ID
                             where pos.Name==name && item.IsDeleted != true && pos.IsDeleted !=true
                             select item;
                return new PositionPriceCollection((IEnumerable<PositionPrice>)query);
            }
        }

        public static PositionCollection SelectPaging(int page, int pagesize)
        {

            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                var query = from item in context.Positions
                            select item;

                return new PositionCollection(query.Skip((page - 1) * pagesize).Take(pagesize));

            }
        }

        public static long DeletePositionByID(int ID)
        {

            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                Position position = new Position();
                position = SelectByID(ID);
                context.Positions.Attach(position, SelectByID(ID));
                context.Positions.DeleteOnSubmit(position);
                context.SubmitChanges();
                return position.ID;
            }

        }

        public static long Insert(Position position)
        {
            //try
            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                context.Positions.InsertOnSubmit(position);
                context.SubmitChanges();
                return position.ID;
            }
        }

        public static long Update(Position position)
        {
            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                Position original = SelectByID(position.ID);

                context.Positions.Attach(position, original);
                context.SubmitChanges();
                return position.ID;
            }

        }
        public static long Delete(Position position)
        {

            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                context.Positions.Attach(position, SelectByID(position.ID));
                context.Positions.DeleteOnSubmit(position);
                context.SubmitChanges();
                return position.ID;
            }
        }


        public static int CountAll()
        {

            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                return (from o in context.Positions
                        select o).Count();
            }
        }

        internal static object SelectByTypePageID(int typePageID)
        {
            using (var context = new AdMonitorDataContext())
            {
                var option = new DataLoadOptions();
                option.LoadWith((Position p) => p.TypePage);
                option.LoadWith((Position p1) => p1.PositionPrices);
                context.LoadOptions = option;

                var qry = (from positionprice in context.PositionPrices
                           // where positionprice.IsDeleted != true

                           group positionprice by positionprice.PositionID into dbr
                           select new
                           {
                               positionID = dbr.Key,
                               max = dbr.Max(r => r.DateModify)
                           });

                var query = (from item in context.Positions
                             join itemPositionPrice in qry on item.ID equals itemPositionPrice.positionID
                             join itemTypePage in context.TypePages on item.TypePageID equals itemTypePage.ID
                             where item.TypePageID == typePageID && item.Share != null && item.IsDeleted != true 
                             //orderby item.ID descending
                             select new
                             {
                                 ID = item.ID,
                                 Name = item.Name,
                                 Share = item.Share,
                                 Size = item.Size,
                                 DateModify= ((from i in context.PositionPrices where i.PositionID == item.ID orderby i.DateModify descending select i).First()).DateModify,
                                 Price = ((from i in context.PositionPrices where i.PositionID == item.ID orderby i.DateModify descending select i).First()).Price,
                                 NameTypePage = itemTypePage.Name
                             });
                return query.ToList();
            }
        }
    }
}