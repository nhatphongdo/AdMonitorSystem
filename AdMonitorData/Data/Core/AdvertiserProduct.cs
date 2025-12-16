using System;
using System.Linq;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.Linq;


namespace AdMonitorData.Data
{
    public class AdvertiserProductCollection : List<AdvertiserProduct>
    {
        private IOrderedQueryable<Data.AdvertiserProduct> query;

        public AdvertiserProductCollection()
        { }
        public AdvertiserProductCollection(IEnumerable<AdvertiserProduct> list)
            : base(list)
        { }

    }

    public partial class AdvertiserProduct
    {
        partial void OnCreated()
        { }

    }


    [DataObject]
    public static class AdvertiserProductDA
    {

        public static AdvertiserProductCollection SelectAll()
        {


            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                var query = from item in context.AdvertiserProducts
                            orderby item.ID descending
                            select item;
                return new AdvertiserProductCollection((IEnumerable<AdvertiserProduct>)query);
            }

        }


        public static AdvertiserProduct SelectByID(long id)
        {

            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                context.DeferredLoadingEnabled = false;
                var query = (from item in context.AdvertiserProducts
                             where item.ID == id
                             select item).FirstOrDefault();
                return query;
            }

        }

        public static AdvertiserProductCollection SelectPaging(int page, int pagesize)
        {

            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                var query = from item in context.AdvertiserProducts
                            select item;

                return new AdvertiserProductCollection(query.Skip((page - 1) * pagesize).Take(pagesize));

            }
        }

        public static long DeleteAdvertiserProductByID(int ID)
        {

            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                AdvertiserProduct AdvertiserProduct = new AdvertiserProduct();
                AdvertiserProduct = SelectByID(ID);
                context.AdvertiserProducts.Attach(AdvertiserProduct, SelectByID(ID));
                context.AdvertiserProducts.DeleteOnSubmit(AdvertiserProduct);
                context.SubmitChanges();
                return AdvertiserProduct.ID;
            }

        }

        public static long Insert(AdvertiserProduct AdvertiserProduct)
        {
            //try
            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                context.AdvertiserProducts.InsertOnSubmit(AdvertiserProduct);
                context.SubmitChanges();
                return AdvertiserProduct.ID;
            }


        }
        public static long Update(AdvertiserProduct AdvertiserProduct)
        {
            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                AdvertiserProduct original = SelectByID(AdvertiserProduct.ID);

                context.AdvertiserProducts.Attach(AdvertiserProduct, original);
                context.SubmitChanges();
                return AdvertiserProduct.ID;
            }

        }


        public static long Delete(AdvertiserProduct AdvertiserProduct)
        {

            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                context.AdvertiserProducts.Attach(AdvertiserProduct, SelectByID(AdvertiserProduct.ID));
                context.AdvertiserProducts.DeleteOnSubmit(AdvertiserProduct);
                context.SubmitChanges();
                return AdvertiserProduct.ID;
            }
        }


        public static int CountAll()
        {

            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                return (from o in context.AdvertiserProducts
                        select o).Count();
            }
        }

        internal static AdvertiserProductCollection SelectByAdvertiserID(int adid)
        {
            using (var context = new AdMonitorDataContext())
            {
                var options = new DataLoadOptions();
                options.LoadWith((AdvertiserProduct p1) => p1.Product);
                options.LoadWith((AdvertiserProduct p2) => p2.Advertiser);
                context.LoadOptions = options;
                var query = from item in context.AdvertiserProducts
                            where item.AdvertiserID == adid
                            select item;
                return new AdvertiserProductCollection(query);
            }
        }

        internal static AdvertiserProduct SelectByAdvIDAndProID(int advertiserID, int productID)
        {
            using (var context = new AdMonitorDataContext())
            {
                var query = (from item in context.AdvertiserProducts
                             where item.ProductID == productID && item.AdvertiserID == advertiserID
                             select item).FirstOrDefault();
                return query;
            }
        }
    }
}