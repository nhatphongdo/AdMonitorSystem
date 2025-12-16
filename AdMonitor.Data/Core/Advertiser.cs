using System;
using System.Linq;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Collections;

namespace AdMonitor.Data
{
	public class AdvertiserCollection : List<Advertiser>
	{
		private IOrderedQueryable<Data.Advertiser> query;

		public AdvertiserCollection()
		{
		}
		public AdvertiserCollection(IEnumerable<Advertiser> list)
			: base(list)
		{
		}

	}

	public partial class Advertiser
	{
		public CampaignCollection GetCampaign()
		{
			return CampaignDA.GetCampaignByAdvertiserID(this.ID);
		}
	}


	[DataObject]
	public static class AdvertiserDA
	{
		public static AdvertiserCollection SelectAll()
		{
			using (AdMonitorDataContext context = new AdMonitorDataContext())
			{
				var query = from item in context.Advertisers
							where item.IsDeleted != true
							orderby item.ID descending
							select item;
				return new AdvertiserCollection((IEnumerable<Advertiser>)query);
			}
		}



		public static Advertiser SelectByID(long id)
		{
			using (AdMonitorDataContext context = new AdMonitorDataContext())
			{
				context.DeferredLoadingEnabled = false;
				var query = (from item in context.Advertisers
							 where item.ID == id
							 select item).FirstOrDefault();
				return query;
			}
		}

		public static void GetAttributePlanReport(long advID, long brandID, ref DataTable dt)
		{
			//ArrayList arrData = new ArrayList();
			using (AdMonitorDataContext context = new AdMonitorDataContext())
			{
				if (brandID == 0)
				{
					var query = from banneritem in context.Banners
								join pageitem in context.Pages on banneritem.PageID equals pageitem.ID
								join siteitem in context.Sites on pageitem.SiteID equals siteitem.ID
								join campaignitem in context.Campaigns on banneritem.CampaignID equals campaignitem.ID
								join modelitem in context.Models on campaignitem.ModelID equals modelitem.ID
								join branditem in context.Brands on modelitem.BrandID equals branditem.ID
								join advertiseritem in context.Advertisers on branditem.AdvertiserID equals advertiseritem.ID
								where advertiseritem.ID == advID
								&& banneritem.IsDeleted != true
								&& pageitem.IsDeleted != true
								&& siteitem.IsDeleted != true
								&& campaignitem.IsDeleted != true
								&& modelitem.IsDeleted != true
								&& branditem.IsDeleted != true
								&& advertiseritem.IsDeleted != true
								orderby advertiseritem.ID, branditem.ID, campaignitem.ID, siteitem.ID
								select new
								{
									AdvetiserID = advertiseritem.ID,
									AdvertiserName = advertiseritem.Name,
									BrandID = branditem.ID,
									BrandName = branditem.Name,
									CampaignID = campaignitem.ID,
									CampaignName = campaignitem.Name,
									SiteID = siteitem.ID,
									SiteName = siteitem.Name
								};

					if (query.Count() > 0)
					{
						// DataTable dt = new DataTable();

						DataRow row = dt.NewRow();
						row["AdvertiserID"] = query.ToList().ElementAt(0).AdvetiserID;
						row["BrandID"] = query.ToList().ElementAt(0).BrandID;
						row["CampaignID"] = query.ToList().ElementAt(0).CampaignID;
						row["SiteID"] = query.ToList().ElementAt(0).SiteID;
						row["AdvertiserName"] = query.ToList().ElementAt(0).AdvertiserName;
						row["BrandName"] = query.ToList().ElementAt(0).BrandName;
						row["CampaignName"] = query.ToList().ElementAt(0).CampaignName;
						row["SiteName"] = query.ToList().ElementAt(0).SiteName;
						row["IsChecked"] = true;
						dt.Rows.Add(row);
						var itemFirst = query.ToList().ElementAt(0);
						for (int i = 1; i < query.Count(); ++i)
						{
							var item = query.ToList().ElementAt(i);
							if (item.AdvetiserID != itemFirst.AdvetiserID || item.BrandID != itemFirst.BrandID || item.CampaignID != itemFirst.CampaignID || item.SiteID != itemFirst.SiteID)
							{
								row = dt.NewRow();
								row["AdvertiserID"] = query.ToList().ElementAt(i).AdvetiserID;
								row["BrandID"] = query.ToList().ElementAt(i).BrandID;
								row["CampaignID"] = query.ToList().ElementAt(i).CampaignID;
								row["SiteID"] = query.ToList().ElementAt(i).SiteID;
								row["AdvertiserName"] = query.ToList().ElementAt(i).AdvertiserName;
								row["BrandName"] = query.ToList().ElementAt(i).BrandName;
								row["CampaignName"] = query.ToList().ElementAt(i).CampaignName;
								row["SiteName"] = query.ToList().ElementAt(i).SiteName;
								row["IsChecked"] = true;
								dt.Rows.Add(row);
								itemFirst = item;
							}
						}
					}
				}
				else
				{
					var query = from banneritem in context.Banners
								join pageitem in context.Pages on banneritem.PageID equals pageitem.ID
								join siteitem in context.Sites on pageitem.SiteID equals siteitem.ID
								join campaignitem in context.Campaigns on banneritem.CampaignID equals campaignitem.ID
								join modelitem in context.Models on campaignitem.ModelID equals modelitem.ID
								join branditem in context.Brands on modelitem.BrandID equals branditem.ID
								join advertiseritem in context.Advertisers on branditem.AdvertiserID equals advertiseritem.ID
								where banneritem.IsDeleted != true
								&& pageitem.IsDeleted != true
								&& siteitem.IsDeleted != true
								&& campaignitem.IsDeleted != true
								&& modelitem.IsDeleted != true
								&& branditem.IsDeleted != true
								&& advertiseritem.IsDeleted != true
								&& branditem.ID == brandID
								orderby advertiseritem.ID, branditem.ID, campaignitem.ID, siteitem.ID
								select new
								{
									AdvetiserID = advertiseritem.ID,
									AdvertiserName = advertiseritem.Name,
									BrandID = branditem.ID,
									BrandName = branditem.Name,
									CampaignID = campaignitem.ID,
									CampaignName = campaignitem.Name,
									SiteID = siteitem.ID,
									SiteName = siteitem.Name
								};

					if (query.Count() > 0)
					{
						// DataTable dt = new DataTable();

						DataRow row = dt.NewRow();
						row["AdvertiserID"] = query.ToList().ElementAt(0).AdvetiserID;
						row["BrandID"] = query.ToList().ElementAt(0).BrandID;
						row["CampaignID"] = query.ToList().ElementAt(0).CampaignID;
						row["SiteID"] = query.ToList().ElementAt(0).SiteID;
						row["AdvertiserName"] = query.ToList().ElementAt(0).AdvertiserName;
						row["BrandName"] = query.ToList().ElementAt(0).BrandName;
						row["CampaignName"] = query.ToList().ElementAt(0).CampaignName;
						row["SiteName"] = query.ToList().ElementAt(0).SiteName;
						row["IsChecked"] = true;
						dt.Rows.Add(row);
						var itemFirst = query.ToList().ElementAt(0);
						for (int i = 1; i < query.Count(); ++i)
						{
							var item = query.ToList().ElementAt(i);
							if (item.AdvetiserID != itemFirst.AdvetiserID || item.BrandID != itemFirst.BrandID || item.CampaignID != itemFirst.CampaignID || item.SiteID != itemFirst.SiteID)
							{
								row = dt.NewRow();
								row["AdvertiserID"] = query.ToList().ElementAt(i).AdvetiserID;
								row["BrandID"] = query.ToList().ElementAt(i).BrandID;
								row["CampaignID"] = query.ToList().ElementAt(i).CampaignID;
								row["SiteID"] = query.ToList().ElementAt(i).SiteID;
								row["AdvertiserName"] = query.ToList().ElementAt(i).AdvertiserName;
								row["BrandName"] = query.ToList().ElementAt(i).BrandName;
								row["CampaignName"] = query.ToList().ElementAt(i).CampaignName;
								row["SiteName"] = query.ToList().ElementAt(i).SiteName;
								row["IsChecked"] = true;
								dt.Rows.Add(row);
								itemFirst = item;
							}
						}
					}
				}
			}
		}

		public static AdvertiserCollection SelectPaging(int page, int pagesize)
		{

			using (AdMonitorDataContext context = new AdMonitorDataContext())
			{
				var query = from item in context.Advertisers
							select item;

				return new AdvertiserCollection(query.Skip((page - 1) * pagesize).Take(pagesize));

			}
		}

		public static long DeleteAdvertiserByID(int ID)
		{

			using (AdMonitorDataContext context = new AdMonitorDataContext())
			{
				Advertiser Advertiser = new Advertiser();
				Advertiser = SelectByID(ID);
				context.Advertisers.Attach(Advertiser, SelectByID(ID));
				context.Advertisers.DeleteOnSubmit(Advertiser);
				context.SubmitChanges();
				return Advertiser.ID;
			}

		}

		public static long Insert(Advertiser Advertiser)
		{
			//try
			using (AdMonitorDataContext context = new AdMonitorDataContext())
			{
				context.Advertisers.InsertOnSubmit(Advertiser);
				context.SubmitChanges();
				return Advertiser.ID;
			}


		}
		public static long Update(Advertiser Advertiser)
		{
			using (AdMonitorDataContext context = new AdMonitorDataContext())
			{
				Advertiser original = SelectByID(Advertiser.ID);

				context.Advertisers.Attach(Advertiser, original);
				context.SubmitChanges();
				return Advertiser.ID;
			}

		}
		public static long Delete(Advertiser Advertiser)
		{

			using (AdMonitorDataContext context = new AdMonitorDataContext())
			{
				context.Advertisers.Attach(Advertiser, SelectByID(Advertiser.ID));
				context.Advertisers.DeleteOnSubmit(Advertiser);
				context.SubmitChanges();
				return Advertiser.ID;
			}
		}


		public static int CountAll()
		{

			using (AdMonitorDataContext context = new AdMonitorDataContext())
			{
				return (from o in context.Advertisers
						select o).Count();
			}
		}


		public static AdvertiserCollection SelectAllOfText(string q)
		{
			using (AdMonitorDataContext context = new AdMonitorDataContext())
			{
				var query = from item in context.Advertisers
							where item.Name.Contains(q) && item.IsDeleted != true
							orderby item.ID descending
							select item;
				return new AdvertiserCollection((IEnumerable<Advertiser>)query);
			}
		}



		internal static Advertiser SelectByName(string name)
		{
			using (var context = new AdMonitorDataContext())
			{
				var query = (from item in context.Advertisers
							 where item.Name == name
							 select item).FirstOrDefault();
				return query;
			}
		}
	}
}