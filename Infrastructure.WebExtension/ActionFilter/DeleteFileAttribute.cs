using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace Infrastructure.WebExtension.ActionFilter
{
    public class DeleteFileAttribute : ActionFilterAttribute
    {
        public async override void OnResultExecuted(ResultExecutedContext filterContext)
        {        
            string storagepath = ConfigurationSettings.AppSettings["exportGuidFile"];
                                   
            DirectoryInfo dyInfo = new DirectoryInfo(storagepath);
           


            foreach (var directoryInfo in dyInfo.EnumerateDirectories())
            {
                if (directoryInfo.CreationTime < DateTime.Today)
                    directoryInfo.Delete(true);
            }

            ////取得下載檔案位置
            //filterContext.HttpContext.Response.Flush();
            
            //string filePath = (filterContext.Result as FilePathResult).FileName;

            ////刪除Temp檔
            //System.IO.File.Delete(filePath);
        }
    }
}