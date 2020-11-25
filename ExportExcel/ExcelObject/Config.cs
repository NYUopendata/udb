using Infrastructure.Helper.Log;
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
        private static List<int> ThreadList;
        public static void CreateZipFile(string zipPath, string zipName)
        {
            var path = ConfigurationSettings.AppSettings["ExportPath"];
            //var path = zipPath + @"\zip\";

            path = path + $@"\Zip\";
            var zipfile = $"{path + @"\" + zipName}.zip";

            if (!Directory.Exists(path))
                Directory.CreateDirectory(path);

            if (File.Exists(zipfile))
                File.Delete(zipfile);

          ZipFile.CreateFromDirectory(zipPath, zipfile, CompressionLevel.Fastest, true);

            //using (FileStream zipToOpen = new FileStream(zipfile, FileMode.OpenOrCreate))
            //{
            //    using (ZipArchive archive = new ZipArchive(zipToOpen, ZipArchiveMode.Update))
            //    {
            //        ZipArchiveEntry readmeEntry;

                   
            //        readmeEntry = archive.CreateEntryFromFile(zipPath, zipfile + "/" + Path.GetFileName(zipPath));
                

                   
            //    }
            
            //}


            System.Threading.Thread.Sleep(500);

        }

        public static void ProcessingThread(Thread thread)
        {
            WriteLog writeLog = new WriteLog();
           // writeLog.Log($"開啟執行緒...id:{thread.ManagedThreadId}");
            ThreadList = new List<int>();
            ThreadList.Add(thread.ManagedThreadId);
            if (thread.IsAlive)
                writeLog.Log($"執行緒已存在：{thread.ManagedThreadId}");
            else
            {
                thread.Start();
                //writeLog.Log($"執行緒：{thread.ManagedThreadId} 開始執行");                
            }
              
            

            //isThreadActive = true;
            //Thread.Sleep(5000);


            //while (!isThreadActive)
            //{
            //    AbrotThread(thread);
            //}
        }

        public static void AbrotThread(Thread thread)
        {
            foreach (var threadId in ThreadList)
            {
                //writeLog.Log($"線程  {Thread.CurrentThread.ManagedThreadId.ToString()}開始執行", path);
                Console.WriteLine("線程" + Thread.CurrentThread.ManagedThreadId.ToString() + "開始執行");
                //Thread.Sleep(2000);
                //writeLog.Log($"線程  {Thread.CurrentThread.ManagedThreadId.ToString()}執行完畢", path);
               // semLim.Release();
            }
            thread.Abort();
        }
    }
}
