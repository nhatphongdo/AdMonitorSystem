using System;
using System.Linq;
using System.Collections.Generic;
using System.ComponentModel;
using AdMonitor;

using System.Data.Linq;


namespace AdMonitor
{
	public class PageCollection : List<Page>
	{
		private IOrderedQueryable<Page> query;

		public PageCollection()
		{
		}
		public PageCollection(IEnumerable<Page> list)
			: base(list)
		{
		}

	}

	public partial class Page
	{
		partial void OnCreated()
		{
		}

		public Site WebSite
		{
			get;
			set;
		}
	}


	[DataObject]
	public static class PageDA
	{

		public static PageCollection SelectAll()
		{


			using (AdMonitorDataContext context = new AdMonitorDataContext())
			{

				var query = from item in context.Pages
							where item.IsDeleted != true
							//orderby item.ID descending
							select item;
				return new PageCollection((IEnumerable<Page>)query);
			}

		}


		public static Page SelectByID(long id)
		{

			using (AdMonitorDataContext context = new AdMonitorDataContext())
			{

				var query = (from item in context.Pages
							 where item.ID == id
							 select item).FirstOrDefault();
				return query;
			}

		}

		public static PageCollection SelectPaging(int page, int pagesize)
		{

			using (AdMonitorDataContext context = new AdMonitorDataContext())
			{
				var query = from item in context.Pages
							select item;

				return new PageCollection(query.Skip((page - 1) * pagesize).Take(pagesize));

			}
		}

		public static long DeletePageByID(int ID)
		{

			using (AdMonitorDataContext context = new AdMonitorDataContext())
			{
				Page Page = new Page();
				Page = SelectByID(ID);
				context.Pages.Attach(Page, SelectByID(ID));
				context.Pages.DeleteOnSubmit(Page);
				context.SubmitChanges();
				return Page.ID;
			}

		}

		public static long Insert(Page Page)
		{
			//try
			using (AdMonitorDataContext context = new AdMonitorDataContext())
			{
				context.Pages.InsertOnSubmit(Page);
				context.SubmitChanges();
				return Page.ID;
			}


		}
		public static long Update(Page Page)
		{
			using (AdMonitorDataContext context = new AdMonitorDataContext())
			{
				Page original = SelectByID(Page.ID);

				context.Pages.Attach(Page, original);
				context.SubmitChanges();
				return Page.ID;
			}

		}
		public static long Delete(Page Page)
		{

			using (AdMonitorDataContext context = new AdMonitorDataContext())
			{
				context.Pages.Attach(Page, SelectByID(Page.ID));
				context.Pages.DeleteOnSubmit(Page);
				context.SubmitChanges();
				return Page.ID;
			}
		}


		public static int CountAll()
		{

			using (AdMonitorDataContext context = new AdMonitorDataContext())
			{
				return (from o in context.Pages
						select o).Count();
			}
		}


		internal static PageCollection SelectBySiteID(int siteID)
		{
			using (AdMonitorDataContext context = new AdMonitorDataContext())
			{
				var query = from item in context.Pages
							where item.SiteID == siteID && item.IsDeleted != true
							select item;
				return new PageCollection(query);
			}
		}

		internal static PageCollection SelectByName(string p)
		{
			using (var context = new AdMonitorDataContext())
			{
				var query = from item in context.Pages
							where item.Name.Contains(p)
							select item;
				return new PageCollection(query);
			}
		}

		internal static Page SelectByLink(string _link)
		{
			using (var context = new AdMonitorDataContext())
			{
				var query = (from item in context.Pages
							 where item.Link.ToLower() == _link.ToLower()
							 select item).FirstOrDefault();
				return query;
			}
		}
	}
}