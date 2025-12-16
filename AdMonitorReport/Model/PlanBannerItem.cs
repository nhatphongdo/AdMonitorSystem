using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace AdMonitorReport.Model
{
	public class PlanBannerItem
	{
		public string ID
		{
			get;
			set;
		}

		public bool IsChecked
		{
			get;
			set;
		}

		public string Advertiser
		{
			get;
			set;
		}

		public long AdvertiserID
		{
			get;
			set;
		}

		public string Brand
		{
			get;
			set;
		}

		public long BrandID
		{
			get;
			set;
		}

		public string Campaign
		{
			get;
			set;
		}

		public long CampaignID
		{
			get;
			set;
		}

		public string Site
		{
			get;
			set;
		}

		public long SiteID
		{
			get;
			set;
		}

		public string Page
		{
			get;
			set;
		}

		public int? PageID
		{
			get;
			set;
		}

		public DateTime? CampaignDate
		{
			get;
			set;
		}

		public string Parent
		{
			get;
			set;
		}

		public long? BannerID
		{
			get;
			set;
		}

		public List<DateTime?> RunDates
		{
			get;
			set;
		}

		public DateTime? Date
		{
			get;
			set;
		}

		public long? Price
		{
			get;
			set;
		}

		public double? PriceUSD
		{
			get;
			set;
		}

		public string CreativeID
		{
			get;
			set;
		}
		public string Checksum
		{
			get;
			set;
		}

        public PlanBannerItem()
        {
            CreativeID = string.Empty;
        }
	}
}