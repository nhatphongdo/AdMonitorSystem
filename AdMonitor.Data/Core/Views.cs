using System;
using System.Collections.Generic;
using System.Linq;
using System.Data.Linq;
using System.Web;

namespace AdMonitor.Data
{
	public class Views
	{
		public Table<vw_Banner_Information> GetBannersInfo()
		{
			var context = new Data.AdMonitorDataContext();
			return context.vw_Banner_Informations;
		}

		public Table<vw_Campaign_Information> GetCampaigns()
		{
			var context = new Data.AdMonitorDataContext();
			return context.vw_Campaign_Informations;
		}

		public Table<vw_Banner_RunDate> GetBannersRunDate()
		{
			var context = new Data.AdMonitorDataContext();
			return context.vw_Banner_RunDates;
		}
	}
}