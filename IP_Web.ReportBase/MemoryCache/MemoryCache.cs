using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace IP_Web.ReportBase.MemoryCache
{
    internal interface ICacheService
    {
        T Get<T>(string Sql, string cacheID, Func<T> getItemCallback) where T : class;

        T Get<T>( string cacheID, Func<T> getItemCallback) where T : class;
    }
    public sealed class MemoryCache : ICacheService
    {
        private static readonly MemoryCache _MemoryCache = new MemoryCache();

        static MemoryCache()
        {
        }

        public static MemoryCache Cache
        {
            get
            {
                return _MemoryCache;
            }
        }

        public T Set<T>(string cacheID, Func<T> getItemCallback) where T : class
        {
            T item = HttpRuntime.Cache.Get(cacheID) as T;
            if (item == null)
            {
                item = getItemCallback();
                HttpContext.Current.Cache.Insert(cacheID, item, null, System.Web.Caching.Cache.NoAbsoluteExpiration, TimeSpan.FromDays(1), System.Web.Caching.CacheItemPriority.High, null);
            }
            return item;
        }

        /// <summary>
        /// Sql指令
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="Sql"></param>
        /// <param name="cacheID"></param>
        /// <param name="getItemCallback"></param>
        /// <returns></returns>
        public T Get<T>(string Sql, string cacheID, Func<T> getItemCallback) where T : class
        {
            if (string.IsNullOrEmpty(Sql) && string.IsNullOrEmpty(cacheID))
                return getItemCallback();
            HttpContext.Current.ClearError();
            T item = HttpContext.Current.Cache.Get(cacheID) as T;
                if (item == null)
            {
                item = getItemCallback();
                HttpContext.Current.Cache.Insert(cacheID, item);
            }
            else
            {
                //HttpContext.Current.Cache.Remove(cacheID);
                //Set<T>(cacheID, getItemCallback);
            }
            return item;
        }

        /// <summary>
        /// 物件暫存
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="cacheID"></param>
        /// <param name="getItemCallback"></param>
        /// <returns></returns>
        public T Get<T>(string cacheID, Func<T> getItemCallback) where T : class
        {
            if ( string.IsNullOrEmpty(cacheID))
                return getItemCallback();
            HttpContext.Current.ClearError();
            T item = HttpContext.Current.Cache.Get(cacheID) as T;
            if (item == null)
            {
                item = getItemCallback();
                HttpContext.Current.Cache.Insert(cacheID, item,null, System.Web.Caching.Cache.NoAbsoluteExpiration, TimeSpan.FromDays(1), System.Web.Caching.CacheItemPriority.High,null);
            }
            else
            {
                //HttpContext.Current.Cache.Remove(cacheID);
                //Set<T>(cacheID, getItemCallback);
            }
            return item;
        }
    }
}
