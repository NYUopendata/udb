using System;
using System.Collections;
using System.Web;

namespace Infrastructure.Helper.MemoryCache
{
    internal interface ICacheService
    {
        T Get<T>(string Sql, string cacheID, Func<T> getItemCallback) where T : class;

        T Get<T>(string cacheID, Func<T> getItemCallback) where T : class;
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

        public void Remove(string cacheID)
        {
            if (string.IsNullOrEmpty(cacheID))
                return;
            HttpContext.Current.ClearError();
            if (HttpContext.Current.Cache.Get(cacheID)!=null)
                HttpContext.Current.Cache.Remove(cacheID);
        }

        public void ClearAll()
        {
            HttpContext.Current.ClearError();
            var cache = HttpContext.Current.Cache;
            var keys = new System.Collections.Generic.List<string>();
            var enumerator = cache.GetEnumerator();
            while (enumerator.MoveNext())
            {
                var key = enumerator.Key as string;
                if (!string.IsNullOrEmpty(key))
                {
                    keys.Add(key);
                }
            }
            foreach (var key in keys)
            {
                cache.Remove(key);
            }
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
            if (!(HttpContext.Current.Cache.Get(cacheID) is T item))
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
            if (string.IsNullOrEmpty(cacheID))
                return getItemCallback();
            HttpContext.Current.ClearError();
            if (!(HttpContext.Current.Cache.Get(cacheID) is T item))
            {
                item = getItemCallback();
                Set<T>(cacheID, getItemCallback);
            }
            return item;
        }
    }
}