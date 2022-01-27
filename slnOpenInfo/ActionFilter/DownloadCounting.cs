using Infrastructure.Helper.Log;
using IP_Web.DataAccess.Heip;
using IP_Web.Service.System.ViewModel;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Web;

namespace OpenData.ActionFilter
{
    public static  class DownloadCounting
    {        
        public static int count = 0;
        private static readonly TaskCompletionSource<object> tcs =
            new TaskCompletionSource<object>();
        private static HEIPEntities db = new HEIPEntities();
        private static List<DownloadLogViewModel> LogList = new List<DownloadLogViewModel>();


        public static void Increment()
        {
            Interlocked.Increment(ref count);
        }

        public static void Decrement()
        {
            if (Interlocked.Decrement(ref count) != 0)
            {
                tcs.TrySetCanceled();
                count = 0;
            }        
        }

        public static void QueueImport(DownloadLogViewModel downloadLog)
        {         
            Increment();
            var count = 3;
            int counting = DownloadCounting.count;

            Stopwatch sw = new Stopwatch();
            sw.Reset();
            sw.Start();

            LogList.Add(downloadLog);

            if (counting > count)
            {               
                new SqlBulkWrite().Import(LogList);
                LogList.Clear();
                Decrement();                
            }
            sw.Stop();
         
            Debug.WriteLine(sw.ElapsedMilliseconds.ToString());

        }

        public static Task Task { get { return tcs.Task; } }



       

    }
}