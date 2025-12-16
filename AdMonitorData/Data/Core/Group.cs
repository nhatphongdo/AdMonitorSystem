using System;
using System.Linq;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.Linq;
using System.Data.SqlClient;


namespace AdMonitorData.Data
{
    public class GroupCollection : List<Group>
    {
        private IOrderedQueryable<Data.Group> query;

        public GroupCollection()
        { }
        public GroupCollection(IEnumerable<Group> list)
            : base(list)
        { }

    }

    public partial class Group
    {
        partial void OnCreated()
        { }

    }


    [DataObject]
    public static class GroupDA
    {

        public static GroupCollection SelectAll()
        {


            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                var option = new DataLoadOptions();
                option.LoadWith((Group b) => b.Sector);
                context.LoadOptions = option;
                var query = from item in context.Groups
                            where item.IsDeleted != true
                            orderby item.Name 

                            select item;
                return new GroupCollection((IEnumerable<Group>)query);
            }

        }


        public static Group SelectByID(long id)
        {

            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                context.DeferredLoadingEnabled = false;
                var query = (from item in context.Groups
                             where item.ID == id
                             select item).FirstOrDefault();
                return query;
            }

        }

        public static Group SelectByName(string name)
        {

            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                context.DeferredLoadingEnabled = false;
                var query = (from item in context.Groups
                             where item.Name == name
                             select item).FirstOrDefault();
                return query;
            }
        }

        public static Group SelectByName(string groupname,string sectorName)
        {

            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                context.DeferredLoadingEnabled = false;
                var query = (from item in context.Groups
                             from sectore in context.Sectors
                             where item.SectorID == sectore.ID && item.Name == groupname && sectore.Name == sectorName
                             
                             select item).FirstOrDefault();
                return query;
            }
        }

        public static GroupCollection SelectPaging(int page, int pagesize)
        {

            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                var query = from item in context.Groups
                            select item;

                return new GroupCollection(query.Skip((page - 1) * pagesize).Take(pagesize));

            }
        }

        
        public static object SelectAllSector()
        {
            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                var query = from item in context.Groups
                            join etem in context.Sectors on item.SectorID equals etem.ID
                            where item.IsDeleted == false
                            select new
                            {
                                ID = item.ID,
                                Name = item.Name,
                                SectorName = etem.Name
                            };
                return query;
            }
        }

        public static long DeleteGroupByID(int ID)
        {

            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                Group Group = new Group();
                Group = SelectByID(ID);
                context.Groups.Attach(Group, SelectByID(ID));
                context.Groups.DeleteOnSubmit(Group);
                context.SubmitChanges();
                return Group.ID;
            }

        }

        public static long Insert(Group Group)
        {
            //try
            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                context.Groups.InsertOnSubmit(Group);
                context.SubmitChanges();
                return Group.ID;
            }


        }
        public static long Update(Group Group)
        {
            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                Group original = SelectByID(Group.ID);

                context.Groups.Attach(Group, original);
                context.SubmitChanges();
                return Group.ID;
            }
            

        }
        public static long Delete(Group Group)
        {

            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                context.Groups.Attach(Group, SelectByID(Group.ID));
                context.Groups.DeleteOnSubmit(Group);
                context.SubmitChanges();
                return Group.ID;
            }
        }


        public static int CountAll()
        {

            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                return (from o in context.Groups
                        select o).Count();
            }
        }

        public static GroupCollection SelectAllOfText(string q)
        {
            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                var query = from item in context.Groups
                            where item.Name.Contains(q) && item.IsDeleted != true
                            orderby item.ID descending
                            select item;
                return new GroupCollection((IEnumerable<Group>)query);
            }
        }
    }
}