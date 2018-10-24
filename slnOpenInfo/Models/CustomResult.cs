using System;
using System.Web.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace OpenData.Models
{
    public class ExcelResult : ActionResult
    {
        public string FileName { get; set; }
        public string Path { get; set; }

        public string ContentType { get; set; }

        public override void ExecuteResult(ControllerContext context)
        {
            context.HttpContext.Response.Buffer = true;
            context.HttpContext.Response.Clear();
            context.HttpContext.Response.AddHeader("content-disposition", "attachment; filename=" + FileName);

            switch(ContentType)
            {
                case "pdf":
                    ContentType = "application/pdf";
                    break;
                default:
                    ContentType = "application/vnd.ms-excel";
                    break;

            }
            context.HttpContext.Response.ContentType = ContentType;
            context.HttpContext.Response.WriteFile(AppDomain.CurrentDomain.BaseDirectory + Path);
        }
    }
}