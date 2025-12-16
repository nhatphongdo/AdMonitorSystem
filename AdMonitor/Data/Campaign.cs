using System;
using System.Linq;
using System.Collections.Generic;
using System.ComponentModel;


namespace AdMonitor
{
    public class CampaignCollection : List<Campaign>
    {
        private IOrderedQueryable<Campaign> query;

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
                            //orderby item.ID descending
                            select item;
                return new CampaignCollection((IEnumerable<Campaign>)query);
            }

        }


        public static Campaign SelectByID(long id)
        {

            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                context.DeferredLoadingEnabled = false;
                var query = (from item in context.Campaigns
                             where item.ID == id
                             select item).FirstOrDefault();
                return query;
            }

        }

        public static Campaign SelectByName(string name)
        {
            using (var context = new AdMonitorDataContext())
            {
                var query = (from item in context.Campaigns
                             where item.Name.Contains(name)
                             select item).FirstOrDefault();
                return query;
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

            using (var context = new AdMonitorDataContext())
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

    }
}