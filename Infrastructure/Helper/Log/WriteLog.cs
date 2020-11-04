using Microsoft.DotNet.PlatformAbstractions;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Helper.Log
{
    public class WriteLog
    {
        public bool isWrite { get; set; }
        public bool isWriteTime { get; set; }

        public string ExportPath;

        public WriteLog()
        {
            isWrite = Convert.ToBoolean(ConfigurationSettings.AppSettings["WriteLog"]);
            ExportPath = ConfigurationSettings.AppSettings["ExportPath"];
        }
        // private bool isWrite =Convert.ToBoolean( ConfigurationSettings.AppSettings["WriteLog"]);
        public void Log(string message, string path)
        {          
            if (isWrite)
            {
                var lockLog = "";
                DateTime date = DateTime.Now;
                string todaytime = date.ToString("yyyy/MM/dd HH:mm:ss");
                string today = date.ToString("yyy-MM-dd");
                //static object lockLog = new object();
                path = path + @"\Log\";

                if (!Directory.Exists(path))
                {
                    Directory.CreateDirectory(path);
                }


                //DownloadCout();


                lock (lockLog)
                {
                    if (isWriteTime)
                    {
                        System.IO.File.AppendAllText(path + @"\" + today + ".txt", $"\r\n  {todaytime} : {message}");
                    }
                    else
                    {
                        System.IO.File.AppendAllText(path + @"\" + today + ".txt", $"\r\n  {todaytime} : {message}");
                    }
                    //File.AppendAllText(@"H:\Log\" + "1" + ".txt", "\r\n" + todaytime + ":" + " " + " 下載:" + downloadcount);
                   
                }
            }     

        }

        public void Log(string message)
        {  
            if (isWrite)
            {
                //static object lockLog = new object();
                var lockLog = "";
                DateTime date = DateTime.Now;
                //string webpath = Server.MapPath("~/Temp");

                string contentRootPath = contentRootPath = AppDomain.CurrentDomain.BaseDirectory;
                string todaytime = date.ToString("yyyy/MM/dd HH:mm:ss");
                string today = date.ToString("yyy-MM-dd");
                string path = ExportPath + @"\Log\";

                if (ExportPath == null)
                    path = contentRootPath + @"\Log\";     

                if (!Directory.Exists(path))
                {
                    Directory.CreateDirectory(path);
                }
                //DownloadCout();           

                lock (lockLog)
                {
                    //File.AppendAllText(@"H:\Log\" + "1" + ".txt", "\r\n" + todaytime + ":" + " " + " 下載:" + downloadcount);
                    System.IO.File.AppendAllText(path + @"\" + today + ".txt", $"\r\n  {todaytime} : {message}");
                }
            }
            
        }

    
    }
}
