using System;
using System.Web;

namespace IP_Web.Models
{
    internal interface ICacheService
    {
        T Get<T>(string Sql, string cacheID, Func<T> getItemCallback) where T : class;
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
                HttpContext.Current.Cache.Insert(cacheID, item);
            }
            return item;
        }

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
            return item;
        }
    }
}