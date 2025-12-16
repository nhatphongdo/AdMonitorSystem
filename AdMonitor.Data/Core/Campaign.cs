using System;
using System.Linq;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.Linq;
using System.Data;
using System.Collections;

namespace AdMonitor.Data
{
    public class CampaignCollection : List<Campaign>
    {
        private IOrderedQueryable<Data.Campaign> query;

        public CampaignCollection()
        { }
        public CampaignCollection(IEnumerable<Campaign> list)
            : base(list)
        { }

    }

    public partial class Campaign
    {

    }


    [DataObject]
    public static class CampaignDA
    {

        public static CampaignCollection SelectAll()
        {
            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                var query = from item in context.Campaigns
                            where item.IsDeleted != true
                            orderby item.ID descending
                            select item;
                return new CampaignCollection((IEnumerable<Campaign>)query);
            }

        }

        public static long GetCostByCampaignID(long campaignid)
        {
            long cost = 0;
            DateBannerRunCollection datebannerrunCollect = DateBannerRunDA.SelectByCampaignID(campaignid);
            if (datebannerrunCollect.Count > 0)
            {
                foreach (DateBannerRun datebannerrun in datebannerrunCollect)
                {
                    long positionid = datebannerrun.Banner.PositionID.Value;
                    PositionPrice positionPrice = PositionPriceDA.SelectByPositionIDAndDate(positionid, datebannerrun.Date.Value);
                    cost += positionPrice.Price.Value;
                }
            }
            return cost;
        }

        public static CampaignCollection GetCampaignByModelID(long modelid)
        {
            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                var query = from item in context.Campaigns
                            where item.ModelID == modelid
                            && item.IsDeleted != true
                            select item;
                return new CampaignCollection(query);
            }
        }

        public static CampaignCollection GetCampaignByBrandID(long brandid)
        {
            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                var query = from item in context.Campaigns
                            join modelitem in context.Models on item.ModelID equals modelitem.ID
                            where modelitem.BrandID == brandid
                            && item.IsDeleted != true
                            && modelitem.IsDeleted != true
                            select item;
                return new CampaignCollection(query);
            }
        }

        public static CampaignCollection GetCampaignByAdvertiserID(long advertiserid)
        {
            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                var query = from item in context.Campaigns
                            join modelitem in context.Models on item.ModelID equals modelitem.ID
                            join branditem in context.Brands on modelitem.BrandID equals branditem.ID
                            join advertiseritem in context.Advertisers on branditem.AdvertiserID equals advertiseritem.ID
                            where advertiseritem.ID == advertiserid
                            && advertiseritem.IsDeleted != true
                            && branditem.IsDeleted != true
                            && modelitem.IsDeleted != true
                            && item.IsDeleted != true
                            select item;
                return new CampaignCollection(query);
            }
        }

        public static CampaignCollection GetCampaignByProductID(long productid)
        {
            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                var query = from item in context.Campaigns
                            join modelitem in context.Models on item.ModelID equals modelitem.ID
                            join branditem in context.Brands on modelitem.BrandID equals branditem.ID
                            where branditem.ProductID == productid
                            && item.IsDeleted != true
                            && modelitem.IsDeleted != true
                            && branditem.IsDeleted != true
                            select item;
                return new CampaignCollection(query);
            }
        }

        public static CampaignCollection GetCampaignByAdver_Pro(long advid, long proid)
        {
            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                var query = from item in context.Campaigns
                            join modelitem in context.Models on item.ModelID equals modelitem.ID
                            join branditem in context.Brands on modelitem.BrandID equals branditem.ID
                            where branditem.AdvertiserID == advid
                            && branditem.ProductID == proid
                            && item.IsDeleted != true
                            && modelitem.IsDeleted != true
                            && branditem.IsDeleted != true
                            select item;
                return new CampaignCollection(query);
            }
        }

        public static CampaignCollection GetCampaignByGroupID(long groupid)
        {
            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                var query = from item in context.Campaigns
                            join modelitem in context.Models on item.ModelID equals modelitem.ID
                            join branditem in context.Brands on modelitem.BrandID equals branditem.ID
                            join productitem in context.Products on branditem.ProductID equals productitem.ID
                            where productitem.GroupID == groupid
                            && item.IsDeleted != true
                            && modelitem.IsDeleted != true
                            && branditem.IsDeleted != true
                            && productitem.IsDeleted != true
                            select item;
                return new CampaignCollection(query);
            }
        }

        public static CampaignCollection GetCampaignBySectorID(long sectorid)
        {
            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                var query = from item in context.Campaigns
                            join modelitem in context.Models on item.ModelID equals modelitem.ID
                            join branditem in context.Brands on modelitem.BrandID equals branditem.ID
                            join productitem in context.Products on branditem.ProductID equals productitem.ID
                            join groupitem in context.Groups on productitem.GroupID equals groupitem.ID
                            where groupitem.SectorID == sectorid
                            && item.IsDeleted != true
                            && modelitem.IsDeleted != true
                            && branditem.IsDeleted != true
                            && productitem.IsDeleted != true
                            && groupitem.IsDeleted != true
                            select item;
                return new CampaignCollection(query);
            }
        }

        public static CampaignCollection GetCampaignByPageID(long paqgeid)
        {
            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                var query = from item in context.Banners
                            join campaignitem in context.Campaigns on item.CampaignID equals campaignitem.ID
                            where item.PageID == paqgeid
                            && item.IsDeleted != true
                            && campaignitem.IsDeleted != true
                            select campaignitem;
                return new CampaignCollection(query);
            }
        }

        public static CampaignCollection GetCampaignBySiteID(long siteid)
        {
            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                var query = from item in context.Banners
                            join campaignitem in context.Campaigns on item.CampaignID equals campaignitem.ID
                            join pageitem in context.Pages on item.PageID equals pageitem.ID
                            where pageitem.SiteID == siteid
                            && item.IsDeleted != true
                            && pageitem.IsDeleted != true
                            && campaignitem.IsDeleted != true
                            select campaignitem;
                return new CampaignCollection(query);
            }
        }

        public static CampaignCollection GetCampaigByPositionID(long positionid)
        {
            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                var query = from item in context.Banners
                            join campaignitem in context.Campaigns on item.CampaignID equals campaignitem.ID
                            where item.PositionID == positionid
                            && item.IsDeleted != true
                            && campaignitem.IsDeleted != true
                            select campaignitem;
                return new CampaignCollection(query);
            }
        }

        public static DataTable GetData(ArrayList crosstabRows, ArrayList crosstabColumns)
        {
            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                var query = from banneritem in context.Banners
                            join pageitem in context.Pages on banneritem.PageID equals pageitem.ID
                            join siteitem in context.Sites on pageitem.SiteID equals siteitem.ID
                            join positionitem in context.Positions on banneritem.PositionID equals positionitem.ID
                            join campaignitem in context.Campaigns on banneritem.CampaignID equals campaignitem.ID
                            join modelitem in context.Models on campaignitem.ModelID equals modelitem.ID
                            join branditem in context.Brands on modelitem.BrandID equals branditem.ID
                            join advertiseritem in context.Advertisers on branditem.AdvertiserID equals advertiseritem.ID
                            join productitem in context.Products on branditem.ProductID equals productitem.ID
                            join groupitem in context.Groups on productitem.GroupID equals groupitem.ID
                            join sectoritem in context.Sectors on groupitem.SectorID equals sectoritem.ID
                            where banneritem.IsDeleted != true
                            && pageitem.IsDeleted != true
                            && siteitem.IsDeleted != true
                            && positionitem.IsDeleted != true
                            && campaignitem.IsDeleted != true
                            && modelitem.IsDeleted != true
                            && branditem.IsDeleted != true
                            && advertiseritem.IsDeleted != true
                            && productitem.IsDeleted != true
                            && groupitem.IsDeleted != true
                            && sectoritem.IsDeleted != true
                            select new
                            {
                                Page = pageitem,
                                Site = siteitem,
                                Position = positionitem,
                                Campaign = campaignitem,
                                Model = modelitem,
                                Brand = branditem,
                                Advertiser = advertiseritem,
                                Product = productitem,
                                Group = groupitem,
                                Sector = sectoritem
                            };

                DataTable datatable = new DataTable();
                DataColumn column = new DataColumn();

                #region  Tao columns
                for (int col = 0; col < crosstabColumns.Count; ++col)
                {
                    string columnCrosstab = crosstabColumns[col].ToString();
                    if (columnCrosstab.Equals("Sector"))
                    {
                        foreach (var item in query)
                        {
                            column = new DataColumn();
                            column.ColumnName = item.Sector.Name;
                            column.DataType = System.Type.GetType("System.String");
                            datatable.Columns.Add(column);

                            column = new DataColumn();
                            column.ColumnName = item.Sector.ID.ToString();
                            column.DataType = System.Type.GetType("System.Int64");
                            datatable.Columns.Add(column);
                        }
                    }
                    else if (columnCrosstab.Equals("Group"))
                    {
                        foreach (var item in query)
                        {
                            column = new DataColumn();
                            column.ColumnName = item.Group.Name;
                            column.DataType = System.Type.GetType("System.String");
                            datatable.Columns.Add(column);

                            column = new DataColumn();
                            column.ColumnName = item.Group.ID.ToString();
                            column.DataType = System.Type.GetType("System.Int64");
                            datatable.Columns.Add(column);
                        }
                    }
                    else if (columnCrosstab.Equals("Product"))
                    {
                        foreach (var item in query)
                        {
                            column = new DataColumn();
                            column.ColumnName = item.Product.Name;
                            column.DataType = System.Type.GetType("System.String");
                            datatable.Columns.Add(column);

                            column = new DataColumn();
                            column.ColumnName = item.Product.ID.ToString();
                            column.DataType = System.Type.GetType("System.Int64");
                            datatable.Columns.Add(column);
                        }
                    }
                    else if (columnCrosstab.Equals("Advertiser"))
                    {
                        foreach (var item in query)
                        {
                            column = new DataColumn();
                            column.ColumnName = item.Advertiser.Name;
                            column.DataType = System.Type.GetType("System.String");
                            datatable.Columns.Add(column);

                            column = new DataColumn();
                            column.ColumnName = item.Advertiser.ID.ToString();
                            column.DataType = System.Type.GetType("System.Int64");
                            datatable.Columns.Add(column);
                        }
                    }
                    else if (columnCrosstab.Equals("Brand"))
                    {
                        foreach (var item in query)
                        {
                            column = new DataColumn();
                            column.ColumnName = item.Brand.Name;
                            column.DataType = System.Type.GetType("System.String");
                            datatable.Columns.Add(column);

                            column = new DataColumn();
                            column.ColumnName = item.Brand.ID.ToString();
                            column.DataType = System.Type.GetType("System.Int64");
                            datatable.Columns.Add(column);
                        }
                    }
                    else if (columnCrosstab.Equals("Model"))
                    {
                        foreach (var item in query)
                        {
                            column = new DataColumn();
                            column.ColumnName = item.Model.Name;
                            column.DataType = System.Type.GetType("System.String");
                            datatable.Columns.Add(column);

                            column = new DataColumn();
                            column.ColumnName = item.Model.ID.ToString();
                            column.DataType = System.Type.GetType("System.Int64");
                            datatable.Columns.Add(column);
                        }
                    }
                    else if (columnCrosstab.Equals("Campaign"))
                    {
                        foreach (var item in query)
                        {
                            column = new DataColumn();
                            column.ColumnName = item.Campaign.Name;
                            column.DataType = System.Type.GetType("System.String");
                            datatable.Columns.Add(column);

                            column = new DataColumn();
                            column.ColumnName = item.Campaign.ID.ToString();
                            column.DataType = System.Type.GetType("System.Int64");
                            datatable.Columns.Add(column);
                        }
                    }
                    else if (columnCrosstab.Equals("Position"))
                    {
                        foreach (var item in query)
                        {
                            column = new DataColumn();
                            column.ColumnName = item.Position.Name;
                            column.DataType = System.Type.GetType("System.String");
                            datatable.Columns.Add(column);

                            column = new DataColumn();
                            column.ColumnName = item.Position.ID.ToString();
                            column.DataType = System.Type.GetType("System.Int64");
                            datatable.Columns.Add(column);
                        }
                    }
                    else if (columnCrosstab.Equals("Site"))
                    {
                        foreach (var item in query)
                        {
                            column = new DataColumn();
                            column.ColumnName = item.Site.Name;
                            column.DataType = System.Type.GetType("System.String");
                            datatable.Columns.Add(column);

                            column = new DataColumn();
                            column.ColumnName = item.Site.ID.ToString();
                            column.DataType = System.Type.GetType("System.Int64");
                            datatable.Columns.Add(column);
                        }
                    }
                    else if (columnCrosstab.Equals("Page"))
                    {
                        foreach (var item in query)
                        {
                            column = new DataColumn();
                            column.ColumnName = item.Page.Name;
                            column.DataType = System.Type.GetType("System.String");
                            datatable.Columns.Add(column);

                            column = new DataColumn();
                            column.ColumnName = item.Page.ID.ToString();
                            column.DataType = System.Type.GetType("System.Int64");
                            datatable.Columns.Add(column);
                        }
                    }
                }
                #endregion

                //Duyet Row
                for (int i = 0; i < crosstabRows.Count; ++i)
                {
                    DataRow dataRow = datatable.NewRow();
                    string rowcrosstab = crosstabRows[i].ToString();
                    string columnCrosstab = crosstabColumns[0].ToString();
                    if (rowcrosstab.Equals("Sector"))
                    {
                        if (columnCrosstab.Equals("Sector"))
                        {
                            for (int k = 0; k < datatable.Columns.Count; k += 2)
                            {
                                foreach (var item in query)
                                {

                                }
                            }
                        }
                        else if (columnCrosstab.Equals("Group"))
                        {

                        }
                        else if (columnCrosstab.Equals("Product"))
                        {

                        }
                        else if (columnCrosstab.Equals("Advertiser"))
                        {

                        }
                        else if (columnCrosstab.Equals("Brand"))
                        {

                        }
                        else if (columnCrosstab.Equals("Model"))
                        {

                        }
                        else if (columnCrosstab.Equals("Campaign"))
                        {

                        }
                        else if (columnCrosstab.Equals("Position"))
                        {

                        }
                        else if (columnCrosstab.Equals("Site"))
                        {

                        }
                        else if (columnCrosstab.Equals("Page"))
                        {

                        }


                    }
                    else if (rowcrosstab.Equals("Group"))
                    {
                        foreach (var item in query)
                        {
                            column = new DataColumn();
                            column.ColumnName = item.Group.Name;
                            column.DataType = System.Type.GetType("System.String");
                            datatable.Columns.Add(column);

                            column = new DataColumn();
                            column.ColumnName = item.Group.ID.ToString();
                            column.DataType = System.Type.GetType("System.Int64");
                            datatable.Columns.Add(column);
                        }
                    }
                    else if (rowcrosstab.Equals("Product"))
                    {
                        foreach (var item in query)
                        {
                            column = new DataColumn();
                            column.ColumnName = item.Product.Name;
                            column.DataType = System.Type.GetType("System.String");
                            datatable.Columns.Add(column);

                            column = new DataColumn();
                            column.ColumnName = item.Product.ID.ToString();
                            column.DataType = System.Type.GetType("System.Int64");
                            datatable.Columns.Add(column);
                        }
                    }
                    else if (rowcrosstab.Equals("Advertiser"))
                    {
                        foreach (var item in query)
                        {
                            column = new DataColumn();
                            column.ColumnName = item.Advertiser.Name;
                            column.DataType = System.Type.GetType("System.String");
                            datatable.Columns.Add(column);

                            column = new DataColumn();
                            column.ColumnName = item.Advertiser.ID.ToString();
                            column.DataType = System.Type.GetType("System.Int64");
                            datatable.Columns.Add(column);
                        }
                    }
                    else if (rowcrosstab.Equals("Brand"))
                    {
                        foreach (var item in query)
                        {
                            column = new DataColumn();
                            column.ColumnName = item.Brand.Name;
                            column.DataType = System.Type.GetType("System.String");
                            datatable.Columns.Add(column);

                            column = new DataColumn();
                            column.ColumnName = item.Brand.ID.ToString();
                            column.DataType = System.Type.GetType("System.Int64");
                            datatable.Columns.Add(column);
                        }
                    }
                    else if (rowcrosstab.Equals("Model"))
                    {
                        foreach (var item in query)
                        {
                            column = new DataColumn();
                            column.ColumnName = item.Model.Name;
                            column.DataType = System.Type.GetType("System.String");
                            datatable.Columns.Add(column);

                            column = new DataColumn();
                            column.ColumnName = item.Model.ID.ToString();
                            column.DataType = System.Type.GetType("System.Int64");
                            datatable.Columns.Add(column);
                        }
                    }
                    else if (rowcrosstab.Equals("Campaign"))
                    {
                        foreach (var item in query)
                        {
                            column = new DataColumn();
                            column.ColumnName = item.Campaign.Name;
                            column.DataType = System.Type.GetType("System.String");
                            datatable.Columns.Add(column);

                            column = new DataColumn();
                            column.ColumnName = item.Campaign.ID.ToString();
                            column.DataType = System.Type.GetType("System.Int64");
                            datatable.Columns.Add(column);
                        }
                    }
                    else if (rowcrosstab.Equals("Position"))
                    {
                        foreach (var item in query)
                        {
                            column = new DataColumn();
                            column.ColumnName = item.Position.Name;
                            column.DataType = System.Type.GetType("System.String");
                            datatable.Columns.Add(column);

                            column = new DataColumn();
                            column.ColumnName = item.Position.ID.ToString();
                            column.DataType = System.Type.GetType("System.Int64");
                            datatable.Columns.Add(column);
                        }
                    }
                    else if (rowcrosstab.Equals("Site"))
                    {
                        foreach (var item in query)
                        {
                            column = new DataColumn();
                            column.ColumnName = item.Site.Name;
                            column.DataType = System.Type.GetType("System.String");
                            datatable.Columns.Add(column);

                            column = new DataColumn();
                            column.ColumnName = item.Site.ID.ToString();
                            column.DataType = System.Type.GetType("System.Int64");
                            datatable.Columns.Add(column);
                        }
                    }
                    else if (rowcrosstab.Equals("Page"))
                    {
                        foreach (var item in query)
                        {
                            column = new DataColumn();
                            column.ColumnName = item.Page.Name;
                            column.DataType = System.Type.GetType("System.String");
                            datatable.Columns.Add(column);

                            column = new DataColumn();
                            column.ColumnName = item.Page.ID.ToString();
                            column.DataType = System.Type.GetType("System.Int64");
                            datatable.Columns.Add(column);
                        }
                    }
                }

                //dc.ColumnName = "Brand";

                //dc.DataType = System.Type.GetType("System.Int64");
                //tb.Columns.Add(dc);
                //dc = new DataColumn();
                //dc.ColumnName = "Model";
                //dc.DataType = System.Type.GetType("System.String");
                //tb.Columns.Add(dc);
                //foreach (var i in t)
                //{
                //    DataRow td = tb.NewRow();
                //    if ("Brand" == "Brand")
                //    {
                //        td["Brand"] = i.Brand.Name;
                //    }
                //}
                return datatable;
            }
        }

        public static CampaignCollection SelectByName(string name)
        {
            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                var query = from item in context.Campaigns
                            where item.Name == name
                            orderby item.ID ascending
                            select item;
                return new CampaignCollection((IEnumerable<Campaign>)query);
            }
        }

        public static Campaign SelectByID(long id)
        {
            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                var option = new DataLoadOptions();
                option.LoadWith((Campaign c) => c.Model);
                option.LoadWith((Model m) => m.Brand);
                context.LoadOptions = option;
                context.DeferredLoadingEnabled = false;
                var query = (from item in context.Campaigns
                             where item.ID == id && item.IsDeleted != true
                             select item).FirstOrDefault();
                return query;
            }

        }

        public static CampaignCollection SelectByBrandID(long brandid)
        {
            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                var option = new DataLoadOptions();
                option.LoadWith((Campaign c) => c.Model);
                //option.LoadWith((Model m) => m.Brand);
                context.LoadOptions = option;
                var query = from item in context.Campaigns
                            where item.Model.BrandID == brandid && item.IsDeleted != true
                            select item;
                return new CampaignCollection(query);
            }
        }

        public static CampaignCollection SelectPaging(int page, int pagesize)
        {

            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                var query = from item in context.Campaigns
                            select item;

                return new CampaignCollection(query.Skip((page - 1) * pagesize).Take(pagesize));

            }
        }

        public static long DeleteCampaignByID(int ID)
        {

            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                Campaign Campaign = new Campaign();
                Campaign = SelectByID(ID);
                context.Campaigns.Attach(Campaign, SelectByID(ID));
                context.Campaigns.DeleteOnSubmit(Campaign);
                context.SubmitChanges();
                return Campaign.ID;
            }
        }

        public static long Insert(Campaign Campaign)
        {
            //try
            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                context.Campaigns.InsertOnSubmit(Campaign);
                context.SubmitChanges();
                return Campaign.ID;
            }
        }
        public static long Update(Campaign Campaign)
        {
            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                Campaign original = SelectByID(Campaign.ID);

                context.Campaigns.Attach(Campaign, original);
                context.SubmitChanges();
                return Campaign.ID;
            }

        }
        public static long Delete(Campaign Campaign)
        {

            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                context.Campaigns.Attach(Campaign, SelectByID(Campaign.ID));
                context.Campaigns.DeleteOnSubmit(Campaign);
                context.SubmitChanges();
                return Campaign.ID;
            }
        }


        public static int CountAll()
        {

            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                return (from o in context.Campaigns
                        select o).Count();
            }
        }

        public static int CountNewCampaignToDay()
        {
            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                DateTime date = DateTime.Now;
                date = date.Date;
                return (from campaign in context.Campaigns
                        where campaign.DateMonitor >= date && campaign.DateMonitor < date.AddDays(1) && campaign.IsDeleted != true
                        select campaign).Count();
            }
        }


    }
}