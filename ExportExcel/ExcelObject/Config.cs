using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ExportExcel.ExcelObject
{
    public static class Config
    {
        private static bool isThreadActive;
        public static void CreateZipFile(string zipPath, string zipName)
        {
            var path = ConfigurationSettings.AppSettings["ExportPath"];
            //var path = zipPath + @"\zip\";
            Directory.CreateDirectory(path);

            ZipFile.CreateFromDirectory(zipPath, $"{path + @"\" + zipName}.zip");

            System.Threading.Thread.Sleep(500);

        }

        public static void ProcessingThread(Thread thread)
        {
            thread.Start();
            isThreadActive = true;
            Thread.Sleep(5000);
            while (!isThreadActive)
            {               
                AbrotThread(thread);
            }
        }  
        
        public static void AbrotThread(Thread thread)
        {
            thread.Abort();
        }
    }
}
