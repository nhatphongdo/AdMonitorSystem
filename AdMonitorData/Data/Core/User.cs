using System;
using System.Linq;
using System.Collections.Generic;
using System.ComponentModel;
using System.Security.Cryptography;

namespace AdMonitorData.Data
{
    public class UserCollection : List<User>
    {
        private IOrderedQueryable<Data.User> query;

        public UserCollection()
        { }
        public UserCollection(IEnumerable<User> list)
            : base(list)
        { }

    }

    public partial class User
    {
        partial void OnCreated()
        { }

    }


    [DataObject]
    public static class UserDA
    {

        public static UserCollection SelectAll()
        {

            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                var query = from item in context.Users
                            where item.IsDeleted != true
                            //orderby item.ID descending
                            select item;
                return new UserCollection((IEnumerable<User>)query);
            }

        }

        private static string EncodeMD5(string pass)
        {
            MD5CryptoServiceProvider md5 = new MD5CryptoServiceProvider();
            byte[] bs = System.Text.Encoding.UTF8.GetBytes(pass);
            bs = md5.ComputeHash(bs);
            System.Text.StringBuilder s = new System.Text.StringBuilder();
            foreach (byte b in bs)
            {
                s.Append(b.ToString("x1").ToLower());
            }
            pass = s.ToString();
            return pass;
        }

        public static User SelectUser(string username, string password)
        {

            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                context.DeferredLoadingEnabled = false;
                var query = (from item in context.Users
                             where item.UserName == username && item.Password == EncodeMD5(password) && item.IsDeleted != true
                             select item).FirstOrDefault();
                return query;
            }
        }

        public static User SelectUserByName(string username)
        {
            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                context.DeferredLoadingEnabled = false;
                var query = (from item in context.Users
                             where item.UserName == username && item.IsDeleted != true
                             select item).FirstOrDefault();
                return query;
            }
        }

        public static bool IsExistUserName(string username)
        {
            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                context.DeferredLoadingEnabled = false;
                var query = (from item in context.Users
                             where item.UserName == username && item.IsDeleted != true
                             select item).FirstOrDefault();
                if (query == null)
                {
                    return true;
                }
                return false;
            }
        }

        public static User SelectByID(long id)
        {

            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                context.DeferredLoadingEnabled = false;
                var query = (from item in context.Users
                             where item.ID == id
                             select item).FirstOrDefault();
                return query;
            }
        }

        public static UserCollection SelectByUserID(int userID)
        {
            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {

                var query = from item in context.Users
                            where item.ID == userID && item.IsDeleted != true
                            orderby item.ID descending
                            select item;
                return new UserCollection(query);
            }
        }

        public static long DeleteUserByID(int ID)
        {
            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                User User = new User();
                User = SelectByID(ID);
                context.Users.Attach(User, SelectByID(ID));
                context.Users.DeleteOnSubmit(User);
                context.SubmitChanges();
                return User.ID;
            }
        }

        public static long Insert(User User)
        {
            User.Password = EncodeMD5(User.Password);
            //try
            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                context.Users.InsertOnSubmit(User);
                context.SubmitChanges();
                return User.ID;
            }
        }

        public static long Update(User User)
        {
            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                User original = SelectByID(User.ID);

                context.Users.Attach(User, original);
                context.SubmitChanges();
                return User.ID;
            }

        }
        public static long Delete(User User)
        {

            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                context.Users.Attach(User, SelectByID(User.ID));
                context.Users.DeleteOnSubmit(User);
                context.SubmitChanges();
                return User.ID;
            }
        }

        public static int CountAll()
        {

            using (AdMonitorDataContext context = new AdMonitorDataContext())
            {
                return (from o in context.Users
                        select o).Count();
            }
        }

    }
}