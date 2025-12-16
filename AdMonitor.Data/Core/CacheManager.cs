using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;

namespace AdMonitor.Data.Core
{
	public enum CacheScope
	{
		Global,
		Session,
		User
	}

	public class CacheItem
	{
		public string Name
		{
			get;
			set;
		}

		public DateTime CreatedOn
		{
			get;
			set;
		}

		public DateTime? ExpiredOn
		{
			get;
			set;
		}

		private bool _isExpired;
		public bool IsExpired
		{
			get
			{
				if (ExpiredOn.HasValue && DateTime.Now > ExpiredOn.Value)
				{
					_isExpired = true;
				}

				return _isExpired;
			}
			set
			{
				_isExpired = value;
			}
		}

		public string CacheObject
		{
			get;
			set;
		}

		public object Value
		{
			get;
			set;
		}

		public string User
		{
			get;
			set;
		}

		public CacheScope Scope
		{
			get;
			set;
		}
	}

	public static class CacheManager
	{
		// Objects
		public const string SECTOR = "Sector";
		public const string SITE = "Site";
		public const string BANNER = "Banner";
		public const string ADVERTISER = "Advertiser";
		public const string CAMPAIGN = "Campaign";
		public const string BRAND = "Brand";
		public const string TREND = "Trend";
		public const string GROUP = "Group";
		public const string MODEL = "Model";
		public const string PAGE = "Page";
		public const string POSITION = "Position";
		public const string PRODUCT = "Product";
		public const string CROSSTAB_REPORT = "CrosstabReport";
		public const string PLAN_REPORT = "PlanReport";
		public const string PLAN_REPORT_CAMPAIGN_SELECTION = "PlanReport_CampaignSelection";

		// Type
		public const string LIST = "List";
		public const string TOP = "Top";
		public const string SINGLE = "";


		public static bool Enabled
		{
			get;
			set;
		}


		public static Dictionary<string, CacheItem> Caches;

		static CacheManager()
		{
			Caches = new Dictionary<string, CacheItem>();
			Enabled = true;
		}

		/// <summary>
		///     Add an object to cache
		/// </summary>
		public static string AddCache(string name, object value, CacheScope scope = CacheScope.User, int duration = 0)
		{
			var username = System.Web.HttpContext.Current.User.Identity.Name;
			if (scope == CacheScope.User && string.IsNullOrEmpty(username))
			{
				scope = CacheScope.Session;
			}

			if (scope == CacheScope.User)
			{
				name += "_" + username;
			}
			else if (scope == CacheScope.Session)
			{
				name += "_" + System.Web.HttpContext.Current.Session.SessionID;
			}

			// Find old cache
			var cacheItem = new CacheItem();
			if (!Caches.TryGetValue(name.ToUpper(), out cacheItem) || cacheItem.IsExpired)
			{
				// Create new one
				cacheItem = new CacheItem();
				cacheItem.Name = name;
				cacheItem.CreatedOn = DateTime.Now;
				if (duration > 0)
				{
					cacheItem.ExpiredOn = cacheItem.CreatedOn.AddMinutes(duration);
				}
				else
				{
					cacheItem.ExpiredOn = null;
				}
			}

			cacheItem.Value = value;
			cacheItem.CacheObject = GetObjectName(name);
			cacheItem.User = username;
			cacheItem.Scope = scope;

			if (!Caches.ContainsKey(name.ToUpper()))
			{
				Caches.Add(name.ToUpper(), cacheItem);
			}
			else
			{
			    Caches[name.ToUpper()] = cacheItem;
			}

			return cacheItem.Name;
		}

		/// <summary>
		///     Get value of cache
		/// </summary>
		public static object GetValue(string name)
		{
			if (Enabled && Caches.ContainsKey(name.ToUpper()))
			{
				return Caches[name.ToUpper()].Value;
			}

			return null;
		}

		/// <summary>
		///     Check cache existence
		/// </summary>
		public static bool HasValue(string name)
		{
			return (Enabled && Caches.ContainsKey(name.ToUpper()));
		}

		/// <summary>
		///     Clear a specific cache item
		/// </summary>
		public static bool ClearCache(string name)
		{
			if (Caches.ContainsKey(name.ToUpper()))
			{
				Caches.Remove(name.ToUpper());
				return true;
			}

			return false;
		}

		/// <summary>
		///     Clear all cache items
		/// </summary>
		public static bool ClearCache()
		{
			Caches.Clear();
			return true;
		}

		public static string GetCacheName(string objectName, string objectType = "", CacheScope scope = CacheScope.Global)
		{
			return GetCacheName(objectName, objectType, string.Empty, scope);
		}

		public static string GetCacheName(string objectName, string objectType, long objectID, CacheScope scope = CacheScope.Global)
		{
			if (objectID > 0)
			{
				return GetCacheName(objectName, objectType, objectID.ToString(), scope);
			}
			else
			{
				return GetCacheName(objectName, objectType, string.Empty, scope);
			}
		}

		public static string GetCacheName(string objectName, string objectType, string objectParam, CacheScope scope = CacheScope.Global)
		{
			var name = "Cache_" + objectName;

			if (string.IsNullOrEmpty(objectType) && !string.IsNullOrEmpty(objectParam))
			{
				name = string.Format("{0}_{1}", objectParam, objectName);
			}
			else if (!string.IsNullOrEmpty(objectType))
			{
				if (!string.IsNullOrEmpty(objectParam))
				{
					name = string.Format("{0}{2}_{1}", objectType, objectName, objectParam);
				}
				else
				{
					name = string.Format("{0}_{1}", objectType, objectName);
				}
			}

			if (scope == CacheScope.User)
			{
				var username = System.Web.HttpContext.Current.User.Identity.Name;
				name += "_" + username;
			}
			else if (scope == CacheScope.Session)
			{
				name += "_" + System.Web.HttpContext.Current.Session.SessionID;
			}

			return name;
		}

		public static string GetObjectName(string cacheName)
		{
			var parts = cacheName.Split(new char[] { '_' }, StringSplitOptions.RemoveEmptyEntries);
			if (parts.Length == 1)
			{
				return parts[0];
			}
			else
			{
				long id;
				if (long.TryParse(parts[1], out id))
				{
					return parts[0];
				}
				else
				{
					return parts[1];
				}
			}

			return cacheName;
		}
	}
}
