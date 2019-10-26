using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace Infrastructure.WebExtension.ActionFilter
{
    public class DeleteFileAttribute : ActionFilterAttribute
    {
        public override void OnResultExecuted(ResultExecutedContext filterContext)
        {
            filterContext.HttpContext.Response.Flush();

            //取得下載檔案位置
            string filePath = (filterContext.Result as FilePathResult).FileName;

            //刪除Temp檔
            System.IO.File.Delete(filePath);
        }
    }
}