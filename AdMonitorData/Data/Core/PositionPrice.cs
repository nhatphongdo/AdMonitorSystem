using System;
using System.Linq;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.Linq;


namespace AdMonitorData.Data
{
    public class PositionPriceCollection : List<PositionPrice>
    {
        private IOrderedQueryable<Data.Position> query;

        public PositionPriceCollection()
        { }
        public PositionPriceCollection(IEnumerable<PositionPrice> list)
            : base(list)
        { }

    }

    public partial class PositionPrice
    {
        partial void OnCreated()
        { }

    }


    [DataObject]
    public static class PositionPriceDA
    {
        public static PositionPriceCollection SelectAll()
        {
            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                var query = from item in context.PositionPrices
                            where item.IsDeleted != true
                            orderby item.ID descending
                            select item;
                return new PositionPriceCollection(query);
            }
        }

        public static PositionPriceCollection SelectByPositionID(long positionID)
        {
            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                var query = from item in context.PositionPrices
                            where item.PositionID == positionID && item.IsDeleted != true
                            orderby item.ID descending
                            select item;
                return new PositionPriceCollection(query);
            }
        }

        public static PositionPrice SelectByPositionIDAndDate(int positionid, DateTime datestartcampaign)
        {
            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                // context.DeferredLoadingEnabled = false;
                var query = (from item in context.PositionPrices
                             where item.PositionID == positionid && item.DateModify <= datestartcampaign
                             orderby item.DateModify descending
                             select item).FirstOrDefault();
                return query;
            }
        }

        public static PositionPrice SelectByID(long id)
        {

            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                context.DeferredLoadingEnabled = false;
                var option = new DataLoadOptions();
                option.LoadWith((PositionPrice p) => p.Position);
                context.LoadOptions = option;
                var query = (from item in context.PositionPrices
                             where item.ID == id
                             select item).FirstOrDefault();
                return query;
            }
        }

        public static PositionPrice SelectByIDFixData(long id)
        {

            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                context.DeferredLoadingEnabled = false;
                var query = (from item in context.PositionPrices
                             where item.ID == id
                             select item).FirstOrDefault();
                return query;
            }
        }

        public static PositionPrice SelectByIDWithPrice(long id, long price)
        {

            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                context.DeferredLoadingEnabled = false;
                var option = new DataLoadOptions();
                option.LoadWith((PositionPrice p) => p.Position);
                context.LoadOptions = option;
                var query = (from item in context.PositionPrices
                             where item.ID == id && item.Price == price
                             select item).FirstOrDefault();
                return query;
            }
        }


        internal static PositionPriceCollection SelectByTypePageID(int typePageID)
        {

            using (var context = new AdMonitorDataContext())
            {
                var option = new DataLoadOptions();
                // option.LoadWith((PositionPrice p) => p.Position);
                option.LoadWith((PositionPrice price) => price.Position);
                context.LoadOptions = option;
                var query = from item in context.Positions
                            join itemPositionPrice in context.PositionPrices on item.ID equals itemPositionPrice.PositionID
                            where item.TypePageID == typePageID && itemPositionPrice.IsDeleted != true && item.Share != null
                            orderby itemPositionPrice.ID descending
                            select itemPositionPrice;
                return new PositionPriceCollection(query);
            }
        }

        public static PositionPriceCollection SelectPaging(int page, int pagesize)
        {

            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                var query = from item in context.PositionPrices
                            select item;
                return new PositionPriceCollection(query.Skip((page - 1) * pagesize).Take(pagesize));

            }
        }

        public static long DeletePositionPriceByID(int ID)
        {

            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                PositionPrice positionprice = new PositionPrice();
                positionprice = SelectByID(ID);
                context.PositionPrices.Attach(positionprice, SelectByID(ID));
                context.PositionPrices.DeleteOnSubmit(positionprice);
                context.SubmitChanges();
                return positionprice.ID;
            }

        }

        public static long Insert(PositionPrice positionprice)
        {
            //try
            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                context.PositionPrices.InsertOnSubmit(positionprice);
                context.SubmitChanges();
                return positionprice.ID;
            }


        }
        public static long Update(PositionPrice positionprice)
        {
            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                PositionPrice original = SelectByID(positionprice.ID);

                context.PositionPrices.Attach(positionprice, original);
                context.SubmitChanges();
                return positionprice.ID;
            }

        }
        public static long Delete(PositionPrice positionprice)
        {

            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                context.PositionPrices.Attach(positionprice, SelectByID(positionprice.ID));
                context.PositionPrices.DeleteOnSubmit(positionprice);
                context.SubmitChanges();
                return positionprice.ID;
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
    }
}