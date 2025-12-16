using System;
using System.Linq;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.Linq;
using System.Data;


namespace AdMonitorData.Data
{
    public class ProductCollection : List<Product>
    {
        private IOrderedQueryable<Data.Product> query;

        public ProductCollection()
        { }
        public ProductCollection(IEnumerable<Product> list)
            : base(list)
        { }
    }

    public partial class Product
    {

    }

    [DataObject]
    public static class ProductDA
    {

        public static ProductCollection SelectAll()
        {
            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                var options = new DataLoadOptions();
                options.LoadWith((Product p1) => p1.Group);
                context.LoadOptions = options;
                var query = (from item in context.Products
                             where item.IsDeleted != true
                             orderby item.Name ascending
                             select item);
                //select new {ID = item.ID, Name = item.Name, IsDeleted = item.IsDeleted, GroupID = item.GroupID, GroupName = g.Name}
                //select item ;
                return new ProductCollection(query);
            }
        }

        public static ProductCollection SelectAll123()
        {
            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                var options = new DataLoadOptions();
                options.LoadWith((Product p1) => p1.Group);
                //options.LoadWith((Group g) => g.Sector);
                context.LoadOptions = options;
                var query = (from item in context.Products
                             where item.IsDeleted != true
                             orderby item.Name ascending
                             select item);
                //select new {ID = item.ID, Name = item.Name, IsDeleted = item.IsDeleted, GroupID = item.GroupID, GroupName = g.Name}
                //select item ;
                return new ProductCollection(query);
            }
        }

        public static DataTable SelectAllByBrandAvertiser()
        {
            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                var options = new DataLoadOptions();
                context.LoadOptions = options;
                var query = (from item in context.Products
                             join brand in context.Brands on item.ID equals brand.ProductID into tb1
                             from tb2 in tb1.DefaultIfEmpty()
                             join advertiser in context.Advertisers on tb2.AdvertiserID equals advertiser.ID into tb3
                             from tb4 in tb3.DefaultIfEmpty()
                             orderby item.ID descending, tb2.ID descending
                             where item.IsDeleted != true && item.CreateDate == null
                             select new
                             {
                                 item.ID,
                                 item.Name,
                                 brandname = tb2 == null ? "(No brand)" : tb2.Name,
                                 //brandname= brand.Name,
                                 advertisernam = tb4 == null ? "(No advertiser)" : tb4.Name,
                             });
                DataTable dtl = new DataTable();
                DataColumn ID = new DataColumn("ID");
                ID.DataType = System.Type.GetType("System.Int32");
                dtl.Columns.Add(ID);

                DataColumn Name = new DataColumn("Name");
                Name.DataType = System.Type.GetType("System.String");
                dtl.Columns.Add(Name);
                DataColumn BrandName = new DataColumn("BrandName");
                BrandName.DataType = System.Type.GetType("System.String");
                dtl.Columns.Add(BrandName);
                DataColumn AdvertiserName = new DataColumn("AdvertiserName");
                AdvertiserName.DataType = System.Type.GetType("System.String");
                dtl.Columns.Add(AdvertiserName);
                foreach (var item in query)
                {
                    DataRow row = dtl.NewRow();
                    row["ID"] = item.ID;
                    row["Name"] = item.Name;
                    row["BrandName"] = item.brandname;
                    row["AdvertiserName"] = item.advertisernam;
                    dtl.Rows.Add(row);
                }
                return dtl;
            }
        }

        public static ProductCollection SelectAllPaging(int page, int pageSize)
        {
            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                var options = new DataLoadOptions();
                options.LoadWith((Product p1) => p1.Group);
                context.LoadOptions = options;
                var query = (from item in context.Products
                             orderby item.ID descending
                             select item).Skip((page - 1) * pageSize).Take(pageSize);
                //select new {ID = item.ID, Name = item.Name, IsDeleted = item.IsDeleted, GroupID = item.GroupID, GroupName = g.Name}
                //select item ;
                return new ProductCollection(query);
            }
        }

        public static ProductCollection SelectByAdvertiser(int advertiserID)
        {
            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                var options = new DataLoadOptions();
                options.LoadWith((Product p1) => p1.Group);
                context.LoadOptions = options;

                var query = from advertiserproduct in context.AdvertiserProducts
                            join product in context.Products on advertiserproduct.ProductID equals product.ID
                            //orderby pr descending
                            where advertiserproduct.AdvertiserID == advertiserID
                            select product;
                return new ProductCollection(query);
            }
        }

        public static Product SelectByID(long id)
        {

            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                context.DeferredLoadingEnabled = false;
                var query = (from item in context.Products
                             where item.ID == id && item.IsDeleted != true
                             select item).FirstOrDefault();
                return query;
            }
        }


        public static ProductCollection SelectPaging(int page, int pagesize)
        {

            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                var query = from item in context.Products
                            select item;

                return new ProductCollection(query.Skip((page - 1) * pagesize).Take(pagesize));

            }
        }

        public static long DeleteProductByID(int ID)
        {

            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                Product Product = new Product();
                Product = SelectByID(ID);
                context.Products.Attach(Product, SelectByID(ID));
                context.Products.DeleteOnSubmit(Product);
                context.SubmitChanges();
                return Product.ID;
            }

        }

        public static long Insert(Product Product)
        {
            //try
            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                context.Products.InsertOnSubmit(Product);
                context.SubmitChanges();
                return Product.ID;
            }


        }
        public static long Update(Product Product)
        {
            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                Product original = SelectByID(Product.ID);

                context.Products.Attach(Product, original);
                context.SubmitChanges();
                return Product.ID;
            }

        }
        public static long Delete(Product Product)
        {

            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                context.Products.Attach(Product, SelectByID(Product.ID));
                context.Products.DeleteOnSubmit(Product);
                context.SubmitChanges();
                return Product.ID;
            }
        }


        public static int CountAll()
        {

            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                return (from o in context.Products
                        select o).Count();
            }
        }


        internal static ProductCollection SelectByAdvertiserID(int adid)
        {
            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                var options = new DataLoadOptions();
                options.LoadWith((Product p1) => p1.Group);
                context.LoadOptions = options;

                var query = from item in context.Products
                            join adpr in context.AdvertiserProducts on item.ID equals adpr.ProductID
                            where adpr.AdvertiserID == adid
                            //orderby item.ID descending
                            select item;
                return new ProductCollection((IEnumerable<Product>)query);
            }
        }

        internal static ProductCollection SelectByGroupID(int groupID)
        {
            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                var options = new DataLoadOptions();
                options.LoadWith((Product p1) => p1.Group);
                context.LoadOptions = options;
                var query = from item in context.Products
                            where item.GroupID == groupID && item.IsDeleted != true
                            select item;
                return new ProductCollection(query);
            }
        }


        public static ProductCollection SelectAllOfText(string q)
        {
            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                var option = new  DataLoadOptions();
                option.LoadWith((Product p) => p.Group);
                context.LoadOptions = option;
                var query = from item in context.Products
                            where item.Name.Contains(q) && item.IsDeleted !=true
                            orderby item.ID descending
                            select item;
                return new ProductCollection((IEnumerable<Product>)query);
            }
        }

        public static Product SelectByCampaignID(long campaignID)
        {

            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                context.DeferredLoadingEnabled = false;
                var query = (from productItem in context.Products
                             join brandItem in context.Brands on productItem.ID equals brandItem.ProductID
                             join modelItem in context.Models on brandItem.ID equals modelItem.BrandID
                             join campaignItem in context.Campaigns on modelItem.ID equals campaignItem.ModelID
                             where campaignItem.ID == campaignID
                             select productItem).FirstOrDefault();
                return query;
            }
        }
        

        internal static Product SelectByName(string name)
        {
            using (var context = new AdMonitorDataContext())
            {
                var query = (from item in context.Products
                             where item.Name.Equals(name) && item.IsDeleted !=true
                             select item).FirstOrDefault();
                return query;
            }
        }

        internal static ProductCollection SelectByNameCollect(string name)
        {
            using (var context = new AdMonitorDataContext())
            {
                var query = from item in context.Products
                             where item.Name.Equals(name) && item.IsDeleted != true
                             orderby item.ID descending
                             select item;
                return new ProductCollection((IEnumerable<Product>)query);
            }
        }
    }
}