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

        private static string path= ConfigurationSettings.AppSettings["ExportPath"];       
     
        public static void CreateZipFile(string zipPath,string outPath, string zipName)
        {           
            var zipfile = $"{outPath + @"\" + zipName}.zip";

            if (!Directory.Exists(path))
                Directory.CreateDirectory(path);

            if (File.Exists(zipfile))
                File.Delete(zipfile);
          new WriteLog().Log($"{zipfile}壓縮打包..");
          ZipFile.CreateFromDirectory(zipPath, zipfile, CompressionLevel.Fastest, true);
          new WriteLog().Log($"{zipfile}壓縮完成..");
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


        public static void ZipFormDirectory(string path)
        {           
            var di= new DirectoryInfo(path);
            var outPath= path + $@"\Zip\";

            foreach (var dir in di.GetDirectories())
            {
                var zipPath = $@"{path}\{dir.Name}";
                if (!dir.Name.Equals("Log")& !dir.Name.Equals("Zip"))
                    Config.CreateZipFile(zipPath, outPath, dir.Name);
            }
        }

        public static void ZipFormDirectoryForSchool(string path)
        {
            var di = new DirectoryInfo(path);
            var outPath = path + $@"\Zip\";

            foreach (var dir in di.GetDirectories())
            {
                var zipPath = $@"{path}\{dir.Name}";
                if (!dir.Name.Equals("Log") & !dir.Name.Equals("Zip"))
                    Config.CreateZipFile(zipPath, outPath, dir.Name.Split('-')[1]);
            }
        }
    }
}
