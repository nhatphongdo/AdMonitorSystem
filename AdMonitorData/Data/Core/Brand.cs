using System;
using System.Linq;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.Linq;

namespace AdMonitorData.Data
{
    public class BrandCollection : List<Brand>
    {
        private IOrderedQueryable<Data.Brand> query;

        public BrandCollection()
        { }
        public BrandCollection(IEnumerable<Brand> list)
            : base(list)
        { }

    }

    public partial class Brand
    {
        partial void OnCreated()
        { }

    }


    [DataObject]
    public static class BrandDA
    {

        public static BrandCollection SelectAll()
        {
            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                var option = new DataLoadOptions();
                option.LoadWith((Brand b1) => b1.Product);
                option.LoadWith((Brand b2) => b2.Advertiser);
                context.LoadOptions = option;
                context.DeferredLoadingEnabled = false;
                var query = from item in context.Brands
                            orderby item.ID descending
                            where item.IsDeleted != true
                            select item;
                return new BrandCollection((IEnumerable<Brand>)query);
            }
        }

        public static BrandCollection SelectByProductID(long id)
        {
            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                var option = new DataLoadOptions();
                option.LoadWith((Brand b1) => b1.Product);
                option.LoadWith((Brand b2) => b2.Advertiser);
                context.LoadOptions = option;
                context.DeferredLoadingEnabled = false;
                var query = from item in context.Brands
                            orderby item.ID descending
                            where item.IsDeleted != true && item.ProductID == id
                            select item;
                return new BrandCollection((IEnumerable<Brand>)query);
            }
        }

        public static BrandCollection SelectAllWithAdvertiserID(long adid)
        {
            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                var option = new DataLoadOptions();
                option.LoadWith((Brand b1) => b1.Product);
                option.LoadWith((Brand b2) => b2.Advertiser);
                context.LoadOptions = option;
                context.DeferredLoadingEnabled = false;
                var query = from item in context.Brands
                            orderby item.ID descending
                            where item.IsDeleted != true && item.AdvertiserID == adid
                            select item;
                return new BrandCollection((IEnumerable<Brand>)query);
            }
        }


        public static Brand SelectByID(long id)
        {
            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                var option = new DataLoadOptions();
                option.LoadWith((Brand b) => b.Product);
                option.LoadWith((Brand b) => b.Advertiser);
                context.LoadOptions = option;
                context.DeferredLoadingEnabled = false;
                var query = (from item in context.Brands
                             where item.ID == id
                             select item).FirstOrDefault();
                return query;
            }
        }

        public static Brand SelectSimpleByID(long id)
        {
            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                context.DeferredLoadingEnabled = false;
                var query = (from item in context.Brands
                             where item.ID == id
                             select item).FirstOrDefault();
                return query;
            }
        }

        //public static BrandCollection SelectByProductID(long productID)
        //{
        //    using (AdMonitorDataContext context = new AdMonitorDataContext())
        //    {
        //        var option = new DataLoadOptions();
        //        option.LoadWith((Brand b) => b.Advertiser);
        //        context.LoadOptions = option;
        //        context.DeferredLoadingEnabled = false;
        //        var query = from item in context.Brands
        //                     where item.ProductID == productID
        //                     select item;
        //        return new BrandCollection((IEnumerable<Brand>)query);
        //    }
        //}

        public static Brand SelectByName(string name)
        {
            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                var option = new DataLoadOptions();
                option.LoadWith((Brand b) => b.Product);
                option.LoadWith((Brand b) => b.Advertiser);
                context.LoadOptions = option;
                context.DeferredLoadingEnabled = false;
                var query = (from item in context.Brands
                             where item.Name.Equals(name) && item.IsDeleted != true
                             select item).FirstOrDefault();
                return query;
            }
        }

        public static BrandCollection SelectByName_Collecttion(string name)
        {
            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                var option = new DataLoadOptions();
                option.LoadWith((Brand b) => b.Product);
                option.LoadWith((Brand b) => b.Advertiser);
                context.LoadOptions = option;
                context.DeferredLoadingEnabled = false;
                var query = (from item in context.Brands
                             where item.Name.Equals(name) && item.IsDeleted != true
                             select item);
                return new BrandCollection(query);
            }
        }

        public static BrandCollection SelectByNameCollect(string name)
        {

            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                var option = new DataLoadOptions();
                option.LoadWith((Brand b) => b.Product);
                option.LoadWith((Brand b) => b.Advertiser);
                context.LoadOptions = option;
                context.DeferredLoadingEnabled = false;
                var query = from item in context.Brands
                             where string.Compare(item.Name.ToUpper(),name.ToUpper(),true)== 0 && item.IsDeleted != true
                             select item;
                return new BrandCollection((IEnumerable<Brand>)query);
            }

        }

        public static Brand SelectByIDNotLoadWith(long id)
        {

            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                context.DeferredLoadingEnabled = false;
                var query = (from item in context.Brands
                             where item.ID == id
                             select item).FirstOrDefault();
                return query;
            }

        }
        public static BrandCollection SelectPaging(int page, int pagesize)
        {

            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                var query = from item in context.Brands
                            where item.IsDeleted != true
                            select item;

                return new BrandCollection(query.Skip((page - 1) * pagesize).Take(pagesize));

            }
        }

        public static long DeleteBrandByID(int ID)
        {

            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                Brand Brand = new Brand();
                Brand = SelectByID(ID);
                context.Brands.Attach(Brand, SelectByID(ID));
                context.Brands.DeleteOnSubmit(Brand);
                context.SubmitChanges();
                return Brand.ID;
            }

        }

        public static long Insert(Brand Brand)
        {
            //try
            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                context.Brands.InsertOnSubmit(Brand);
                context.SubmitChanges();
                return Brand.ID;
            }


        }
        public static long Update(Brand Brand)
        {
            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                Brand original = SelectByID(Brand.ID);

                context.Brands.Attach(Brand, original);
                context.SubmitChanges();
                return Brand.ID;
            }

        }
        public static long Delete(Brand Brand)
        {

            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                context.Brands.Attach(Brand, SelectByID(Brand.ID));
                context.Brands.DeleteOnSubmit(Brand);
                context.SubmitChanges();
                return Brand.ID;
            }
        }


        public static int CountAll()
        {

            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                return (from o in context.Brands
                        select o).Count();
            }
        }


        public static BrandCollection SelectAllOfText(string q)
        {
            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                var option =new  DataLoadOptions();
                option.LoadWith((Brand b) => b.Product);
                context.LoadOptions = option;
                var query = from item in context.Brands
                            where item.Name.Contains(q) && item.IsDeleted != true
                            orderby item.ID descending
                            select item;
                return new BrandCollection((IEnumerable<Brand>)query);
            }
        }


        internal static Brand SelectByNameAndProIDAndAdvID(string name, int proID, int advertiserID)
        {
            using (var context = new AdMonitorDataContext())
            {
                var query = (from item in context.Brands
                             where item.Name == name && item.ProductID == proID && item.AdvertiserID == advertiserID
                             select item).FirstOrDefault();
                return query;
            }
        }
    }
}