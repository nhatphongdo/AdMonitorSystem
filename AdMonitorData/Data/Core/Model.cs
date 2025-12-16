using System;
using System.Linq;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.Linq;


namespace AdMonitorData.Data
{
    public class ModelCollection : List<Model>
    {
        private IOrderedQueryable<Data.Model> query;

        public ModelCollection()
        { }
        public ModelCollection(IEnumerable<Model> list)
            : base(list)
        { }

    }

    public partial class Model
    {
        partial void OnCreated()
        { }

    }


    [DataObject]
    public static class ModelDA
    {

        public static ModelCollection SelectAll()
        {
            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                var option = new DataLoadOptions();
                option.LoadWith((Model m) => m.Brand);
                context.LoadOptions = option;
                var query = from item in context.Models
                            orderby item.ID descending
                            where item.IsDeleted != true
                            select item;
                return new ModelCollection((IEnumerable<Model>)query);
            }
        }

        public static ModelCollection SelectByCreateDate(int year)
        {
            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                var option = new DataLoadOptions();
                option.LoadWith((Model m) => m.Brand);
                context.LoadOptions = option;
                var query = from item in context.Models
                            orderby item.ID descending
                            where item.IsDeleted != true && item.CreateDate.Value.Year == year
                            select item;
                return new ModelCollection((IEnumerable<Model>)query);
            }
        }

        public static Model SelectByID(long id)
        {
            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                var option = new DataLoadOptions();
                option.LoadWith((Model m) => m.Brand);
                context.LoadOptions = option;
                context.DeferredLoadingEnabled = false;
                var query = (from item in context.Models
                             where item.ID == id
                             select item).FirstOrDefault();
                return query;
            }
        }

        public static ModelCollection SelectByProductID(long id)
        {
            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                var query = from brandItem in context.Brands 
                             join modelItem in context.Models on brandItem.ID equals modelItem.BrandID
                             where brandItem.ProductID == id && brandItem.IsDeleted != true && modelItem.IsDeleted != true
                             orderby modelItem.ID descending
                             select modelItem;
                             
                return new ModelCollection((IEnumerable<Model>)query);;
            }
        }

        public static ModelCollection SelectByBrandID(long brandID)
        {
            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                var query = from brandItem in context.Brands
                            join modelItem in context.Models on brandItem.ID equals modelItem.BrandID
                            where modelItem.BrandID == brandID && brandItem.IsDeleted != true && modelItem.IsDeleted != true
                            orderby modelItem.ID descending
                            select modelItem;

                return new ModelCollection((IEnumerable<Model>)query); ;
            }
        }

        public static ModelCollection SelectPaging(int page, int pagesize)
        {

            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                var query = from item in context.Models
                            select item;

                return new ModelCollection(query.Skip((page - 1) * pagesize).Take(pagesize));

            }
        }

        public static long DeleteModelByID(int ID)
        {

            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                Model Model = new Model();
                Model = SelectByID(ID);
                context.Models.Attach(Model, SelectByID(ID));
                context.Models.DeleteOnSubmit(Model);
                context.SubmitChanges();
                return Model.ID;
            }

        }

        public static long Insert(Model Model)
        {
            //try
            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                context.Models.InsertOnSubmit(Model);
                context.SubmitChanges();
                return Model.ID;
            }

        }
        public static long Update(Model Model)
        {
            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                Model original = SelectByID(Model.ID);

                context.Models.Attach(Model, original);
                context.SubmitChanges();
                return Model.ID;
            }

        }
        public static long Delete(Model Model)
        {

            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                context.Models.Attach(Model, SelectByID(Model.ID));
                context.Models.DeleteOnSubmit(Model);
                context.SubmitChanges();
                return Model.ID;
            }
        }


        public static int CountAll()
        {

            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                return (from o in context.Models
                        select o).Count();
            }
        }

        public static ModelCollection SelectAllOfText(string q)
        {
            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                var query = from item in context.Models
                            where item.Name.Contains(q)
                            orderby item.ID descending
                            select item;
                return new ModelCollection((IEnumerable<Model>)query);
            }
        }

        public static ModelCollection SelectAllOfText(string q, int productID)
        {
            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                var query = from itembrand in context.Brands 
                            join itemmodel in context.Models on itembrand.ID equals itemmodel.BrandID
                            where itembrand.ProductID == productID && itemmodel.IsDeleted != true
                            orderby itemmodel.ID descending
                            select itemmodel;
                return new ModelCollection((IEnumerable<Model>)query);
            }
        }


        internal static Model SelectByNameAndBrandID(string name, int brandID)
        {
            using (var context = new AdMonitorDataContext())
            {
                var query = (from item in context.Models
                             where item.Name == name && item.BrandID == brandID
                             select item).FirstOrDefault();
                return query;
            }
        }
    }
}