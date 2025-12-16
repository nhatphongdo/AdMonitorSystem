using System;
using System.Linq;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.Linq;
using System.Data;

namespace AdMonitorData.Data.Core
{
    public class Report
    {

        //public DataTable ViewReports()
        //{
        //    using (AdMonitorDataContext context = new AdMonitorDataContext())
        //    {
                //var query = from publisher in context.Publishers
                //            join site in context.Sites on publisher.ID equals site.PublisherID into a_joined
                //            from psItem in a_joined.DefaultIfEmpty() 
                //            join page in context.Pages on psItem.ID equals page.SiteID into b_joined
                //            from ppsItem in b_joined.DefaultIfEmpty()
                //            join typepage in context.TypePages on ppsItem.TypePageID equals typepage.ID into c_joined
                //            from tpItem in c_joined.DefaultIfEmpty()
                //            join position in context.Positions on tpItem.ID equals position.TypePageID into d_joined
                //            from ptItem in d_joined.DefaultIfEmpty()
                //            join banner in context.Banners on ptItem.ID equals banner.PositionID
                //            join campaign in context.Campaigns on banner.CampaignID equals campaign.ID
                //            join banner in context.Banners on campaign.ID equals banner.CampaignID
        //        var query = from brand in context.Brands
        //                    from model in context.Models
        //                    from campaign in context.Campaigns
        //                    from banner in context.Banners
        //                    from site in context.Sites
        //                    from publisher in context.Publishers
        //                    from page in context.Pages
        //                    from typepage in context.TypePages
        //                    from sector in context.Sectors
        //                    from groub in context.Groups
        //                    from product in context.Products
        //                    from advertiser in context.Advertisers
        //                    //from avpro in context.AdvertiserProducts
        //                    from position in context.Positions
        //                    where brand.ProductID == product.ID && brand.AdvertiserID == advertiser.ID
        //                    && model.BrandID == brand.ID
        //                    && campaign.ModelID == model.ID
        //                    && banner.CampaignID == campaign.ID && banner.PageID == page.ID && banner.PositionID == position.ID
        //                    && position.SiteID == site.ID && position.TypePageID == typepage.ID
        //                    && typepage.SiteID == site.ID
        //                    && site.PublisherID == publisher.ID
        //                    && product.GroupID == groub.ID
        //                    && brand.AdvertiserID == advertiser.ID
        //                    //&& avpro.AdvertiserID == advertiser.ID && avpro.ProductID == product.ID
        //                    && page.SiteID == site.ID && page.TypePageID == typepage.ID
        //                    && groub.SectorID == sector.ID
        //                    select new
        //                    {
        //                        BrandName = brand.Name,
        //                        ModelName = model.Name,
        //                        CampaignName = campaign.Name,
        //                        CampaignStartDay= campaign.StartDate,
        //                        CampaignEndDay=campaign.EndDate,
        //                        SiteName = site.Name,
        //                        PageName = page.Name,
        //                        TypePageName = typepage.Name,
        //                        SectorName = sector.Name,
        //                        GroupName = groub.Name,
        //                        ProductName = product.Name,
        //                        Size = position.Size,
        //                        AdNewAtatus = campaign.AdNewStatus,
        //                        AdvertiserName = advertiser.Name,
        //                        PositionName = position.Name,
        //                        day = campaign.EndDate - campaign.StartDate,
        //                        price = position.Price, 
                                
        //                    };
        //        #region Define DataTable
        //        DataTable tbl = new DataTable();
        //        DataColumn brandname = new DataColumn("Brand");
        //        brandname.DataType = System.Type.GetType("System.String");
        //        tbl.Columns.Add(brandname);

        //        DataColumn ModelName = new DataColumn("Model");
        //        ModelName.DataType = System.Type.GetType("System.String");
        //        tbl.Columns.Add(ModelName);

        //        DataColumn CampaignName = new DataColumn("Campaign");
        //        CampaignName.DataType = System.Type.GetType("System.String");
        //        tbl.Columns.Add(CampaignName);

        //        DataColumn CampaignStartDay = new DataColumn("Campaign Startting Day");
        //        CampaignStartDay.DataType = System.Type.GetType("System.DateTime");
        //        tbl.Columns.Add(CampaignStartDay);

        //        DataColumn CampaignEndDay = new DataColumn("Campaign End Day");
        //        CampaignEndDay.DataType = System.Type.GetType("System.DateTime");
        //        tbl.Columns.Add(CampaignEndDay);

        //        DataColumn SiteName = new DataColumn("Site");
        //        SiteName.DataType = System.Type.GetType("System.String");
        //        tbl.Columns.Add(SiteName);

        //        DataColumn PageName = new DataColumn("Page");
        //        PageName.DataType = System.Type.GetType("System.String");
        //        tbl.Columns.Add(PageName);

        //        DataColumn TypePageName = new DataColumn("Type Page");
        //        TypePageName.DataType = System.Type.GetType("System.String");
        //        tbl.Columns.Add(TypePageName);

        //        DataColumn SectorName = new DataColumn("Sector");
        //        SectorName.DataType = System.Type.GetType("System.String");
        //        tbl.Columns.Add(SectorName);

        //        DataColumn GroupName = new DataColumn("Group");
        //        GroupName.DataType = System.Type.GetType("System.String");
        //        tbl.Columns.Add(GroupName);

        //        DataColumn ProductName = new DataColumn("Product");
        //        ProductName.DataType = System.Type.GetType("System.String");
        //        tbl.Columns.Add(ProductName);

        //        DataColumn Size = new DataColumn("Size");
        //        Size.DataType = System.Type.GetType("System.String");
        //        tbl.Columns.Add(Size);

        //        DataColumn AdNewAtatus = new DataColumn("AdNewAtatus");
        //        AdNewAtatus.DataType = System.Type.GetType("System.String");
        //        tbl.Columns.Add(AdNewAtatus);

        //        DataColumn AdvertiserName = new DataColumn("Advertiser");
        //        AdvertiserName.DataType = System.Type.GetType("System.String");
        //        tbl.Columns.Add(AdvertiserName);

        //        DataColumn PositionName = new DataColumn("Position");
        //        PositionName.DataType = System.Type.GetType("System.String");
        //        tbl.Columns.Add(PositionName);

        //        DataColumn day = new DataColumn("Day");
        //        day.DataType = System.Type.GetType("System.Int32");
        //        tbl.Columns.Add(day);

        //        DataColumn Spotcost = new DataColumn("Spot cost");
        //        Spotcost.DataType = System.Type.GetType("System.Int32");
        //        tbl.Columns.Add(Spotcost);

        //        #endregion
        //        //int sum = query.Count();
        //        foreach (var item in query)
        //        {
        //            DataRow row = tbl.NewRow();
        //            row["Brand"] = item.BrandName;     
        //            row["Model"] = item.ModelName;   
        //            row["Campaign"] = item.CampaignName;
        //            row["Campaign Startting Day"] = item.CampaignStartDay;
        //            row["Campaign End Day"] = item.CampaignEndDay;
        //            row["Site"] = item.SiteName;
        //            row["Page"] = item.PageName;
        //            row["Type Page"] = item.TypePageName;
        //            row["Sector"] = item.SectorName;
        //            row["Group"] = item.GroupName;
        //            row["Product"] = item.ProductName;
        //            row["Size"] = item.Size;
        //            row["AdNewAtatus"] = item.AdNewAtatus;
        //            row["Advertiser"] = item.AdvertiserName;
        //            row["Position"] = item.PositionName;
        //            row["Day"] = Convert.ToInt32(item.day.Value.Days); 
        //            int pri = Convert.ToInt32(item.price);
        //            int days = Convert.ToInt32(item.day.Value.Days);
        //            int spotcost = pri * days;
        //            row["Spot cost"] = spotcost;
        //            tbl.Rows.Add(row);
        //        }
        //        return tbl;
        //    }
        //}
    }
}