using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Infrastructure.Helper.Log
{
    public class StopWatch
    {
        Stopwatch stopWatch = new Stopwatch();
        WriteLog writeLog = new WriteLog();
        string message = "";
       
        public void Start(string project)
        {           
            stopWatch.Start();
            Thread.Sleep(10000);
           
            TimeSpan ts = stopWatch.Elapsed;
            string elapsedTime = String.Format("{0:00}:{1:00}:{2:00}.{3:00}",
           ts.Hours, ts.Minutes, ts.Seconds,
           ts.Milliseconds / 10);

            message = elapsedTime;
           writeLog.Log(string.Format("{0} Start：{1}", project, message));
        }

        public void Stop(string project)
        {
            stopWatch.Stop();
            writeLog.Log(string.Format("{0}：{1}", project, message));
        }
        
    }
}
