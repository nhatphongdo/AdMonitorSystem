using System;
using System.Linq;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.Linq;


namespace AdMonitorData.Data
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
        partial void OnCreated()
        { }

    }


    [DataObject]
    public static class CampaignDA
    {

        public static CampaignCollection SelectAll()
        {
            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                var query = from item in context.Campaigns
                            where item.IsDeleted != true && (item.DateMonitor == null || item.DateMonitor > new DateTime(2011,12,31)) 
                            orderby item.ID descending
                            select item;
                return new CampaignCollection((IEnumerable<Campaign>)query);
            }
        }

        public static CampaignCollection SelectByName(string name)
        {
            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                var option = new DataLoadOptions();
                option.LoadWith((Campaign c) => c.Model);
                option.LoadWith((Model m) => m.Brand);
                option.LoadWith((Brand br) => br.Product);
                context.LoadOptions = option;
                var query = from item in context.Campaigns
                            where item.Name.Replace(" ","") == name.Replace(" ","") && item.IsDeleted != true
                            orderby item.ID ascending
                            select item;
                return new CampaignCollection((IEnumerable<Campaign>)query);
            }
        }

        //public static void select()
        //{
        //    using (AdMonitorDataContext context = new AdMonitorDataContext())
        //    {
        //        var query = from item in context.Campaigns
        //                    group item by item.Name into it
        //                    select new
        //                    {
        //                        it.Key, count = it.Count()
        //                    };
        //        foreach (var item in query)
        //        {
        //            if (item.count > 1)
        //            {
        //                var campaigncollect = SelectByName(item.Key);
        //                int campaignid = Convert.ToInt32(campaigncollect[0].ID);
        //                for (int i = 1; i < campaigncollect.Count(); i++)
        //                {
        //                    Campaign campaignitem = CampaignDA.SelectByID(campaigncollect[i].ID);
        //                    var bannercollect = BannerDA.SelectByCampaignID(Convert.ToInt32(campaignitem.ID));

        //                    for(int j = 0; j < bannercollect.Count; ++j)
        //                    {
        //                        //Banner banner = new Banner();
        //                       // banner = itembanner;
        //                        var banner = BannerDA.SelectByID(bannercollect[j].ID);
        //                        banner.CampaignID = campaignid;
        //                        BannerDA.Update(banner);
        //                    }
        //                    long temp = Delete(campaignitem);
        //                }
        //            } 
        //        }
        //    }
        //}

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


        public static Campaign SelectSimpleByID(long id)
        {
            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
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