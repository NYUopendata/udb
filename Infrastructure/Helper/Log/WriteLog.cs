using Microsoft.DotNet.PlatformAbstractions;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Helper.Log
{
    public class WriteLog
    {
        public void Log(string message, string path)
        {
            //static object lockLog = new object();
            var lockLog = "";

            DateTime date = DateTime.Now;

            string todaytime = date.ToString("yyyy/MM/dd HH:mm:ss");
            string today = date.ToString("yyy-MM-dd");

            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }


            //DownloadCout();
           
         
            lock (lockLog)
            {
                //File.AppendAllText(@"H:\Log\" + "1" + ".txt", "\r\n" + todaytime + ":" + " " + " 下載:" + downloadcount);
                System.IO.File.AppendAllText(path + @"\" + today + ".txt", "\r\n" + todaytime + ":" + message);
            }
        }

        public void Log(string message)
        {
            //static object lockLog = new object();
            var lockLog = "";

            DateTime date = DateTime.Now;
            string contentRootPath = ApplicationEnvironment.ApplicationBasePath;         
            string todaytime = date.ToString("yyyy/MM/dd HH:mm:ss");
            string today = date.ToString("yyy-MM-dd");
            string path = contentRootPath + @"Log\";

            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }


            //DownloadCout();           

            lock (lockLog)
            {
                //File.AppendAllText(@"H:\Log\" + "1" + ".txt", "\r\n" + todaytime + ":" + " " + " 下載:" + downloadcount);
                System.IO.File.AppendAllText(path + @"\" + today + ".txt", "\r\n" + todaytime + ":" + message);
            }
        }
    }
}
