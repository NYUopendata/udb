using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.IO;

namespace IP_Web.Models
{    
    public class DownloadResult : ActionResult
    {
        public DownloadResult()
        {
        }

        public DownloadResult(string virtualPath)
        {
            this.VirtualPath = virtualPath;
        }
        public MemoryStream Ms { get; set; }
        public string VirtualPath
        {
            get;
            set;
        }

        public string FileDownloadName
        {
            get;
            set;
        }

        public override void ExecuteResult(ControllerContext context) 
        {
            context.HttpContext.Response.Buffer = true;
            context.HttpContext.Response.ClearHeaders();
            context.HttpContext.Response.Clear();
            context.HttpContext.Response.ClearContent();
            if (!String.IsNullOrEmpty(FileDownloadName)) {

                //context.HttpContext.Response.AddHeader("Pragma", "no-cache");
                //context.HttpContext.Response.AddHeader("Cache-Control", "no-store, no-cache,max-age=0");
                context.HttpContext.Response.AddHeader("content-disposition", "attachment; filename=" + this.FileDownloadName);
                //指定cookie給jquery.fileDownload外掛
                context.HttpContext.Response.AppendCookie(new HttpCookie("fileDownload", "true") { Path = "/" });
            }
           
            //context.HttpContext.Response.AppendHeader("Cache-Control", "no-cache");
            //context.HttpContext.Response.AppendHeader("max-age", "0");
            context.HttpContext.Response.ContentType = "application/ms-excel";
            context.HttpContext.Response.WriteFile(VirtualPath);
            //context.HttpContext.Response.BinaryWrite(Ms.ToArray());
            context.HttpContext.Response.Flush();
            System.IO.File.Delete(VirtualPath);
            context.HttpContext.Response.End();
        }       
    }
    //當excel匯出資料為空時
    public class EmptyDownloadResult : ActionResult
    {        
        public EmptyDownloadResult()
        {
            this.ErrorMessage = "匯出的檔案為空…請更改查詢條件！";
        }
        
        public string ErrorMessage
        {
            get;
            set;
        }

        public override void ExecuteResult(ControllerContext context)
        {
            
        }
    }

    public class DownloadZipResult : ActionResult
    {
        public DownloadZipResult()
        {
        }

        public DownloadZipResult(string virtualPath)
        {
            this.VirtualPath = virtualPath;
        }

        public string VirtualPath
        {
            get;
            set;
        }

        public string FileDownloadName
        {
            get;
            set;
        }

        public override void ExecuteResult(ControllerContext context)
        {
            context.HttpContext.Response.Buffer = true;
            context.HttpContext.Response.Clear();
            if (!String.IsNullOrEmpty(FileDownloadName))
            {
                context.HttpContext.Response.AddHeader("content-disposition", "attachment; filename=" + this.FileDownloadName);
            }
            context.HttpContext.Response.ContentType = "application/zip";
            context.HttpContext.Response.WriteFile(VirtualPath);
            context.HttpContext.Response.Flush();
            System.IO.File.Delete(VirtualPath);
            context.HttpContext.Response.End();
        }


    }

    public class ExcelResult : ActionResult
    {
        public string FileName { get; set; }
        public string Path { get; set; }

        public override void ExecuteResult(ControllerContext context)
        {
            context.HttpContext.Response.Buffer = true;
            context.HttpContext.Response.Clear();
            context.HttpContext.Response.AddHeader("content-disposition", "attachment; filename=" + FileName);
            context.HttpContext.Response.ContentType = "application/vnd.ms-excel";
            context.HttpContext.Response.WriteFile(AppDomain.CurrentDomain.BaseDirectory+Path);
        }
    }

    public class TestResult : ActionResult
    {
        public MemoryStream Ms { get; set; }
        public string FileName { get; set; }
        public override void ExecuteResult(ControllerContext context)
        {
            context.HttpContext.Response.Buffer = true;
            context.HttpContext.Response.ClearHeaders();
            context.HttpContext.Response.Clear();
            context.HttpContext.Response.ClearContent();
            if (!String.IsNullOrEmpty(FileName))
            {

                context.HttpContext.Response.AddHeader("Pragma", "no-cache");
                context.HttpContext.Response.AddHeader("Cache-Control", "no-store, no-cache,max-age=0");
                context.HttpContext.Response.AddHeader("content-disposition", "attachment; filename=" + this.FileName);

            }

            //context.HttpContext.Response.AppendHeader("Cache-Control", "no-cache");
            //context.HttpContext.Response.AppendHeader("max-age", "0");

            context.HttpContext.Response.ContentType = "application/ms-excel";
            context.HttpContext.Response.BinaryWrite(Ms.ToArray());
            Ms.Close();
            Ms.Dispose();
            context.HttpContext.Response.Flush();
            context.HttpContext.Response.End();
        }
    }

    public class BinaryContentResult : ActionResult
    {
        private string ContentType;
        private byte[] ContentBytes;

        public BinaryContentResult(byte[] contentBytes, string contentType)
        {
            this.ContentBytes = contentBytes;
            this.ContentType = contentType;
        }

        public override void ExecuteResult(ControllerContext context)
        {
            var response = context.HttpContext.Response;
            response.Clear();
            response.Cache.SetCacheability(HttpCacheability.NoCache);
            response.ContentType = this.ContentType;

            var stream = new MemoryStream(this.ContentBytes);
            stream.WriteTo(response.OutputStream);
            stream.Dispose();
        }
    }

    [HandleError]
    public abstract class BaseController : Controller
    {
        protected virtual new UPrincipal User
        {
            get { return HttpContext.User as UPrincipal; }
        }

        protected void Success()
        {
            ViewData["success"] = "";
        }

        protected ViewResult Success<TModel>(TModel viewModel)
        {
            Success();
            return View(viewModel);
        }

    }
    public class CreateMenuAttribute : ActionFilterAttribute
    {
        public CreateMenuAttribute()
        {
        }

        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            if (filterContext.Controller is BaseController)
            {
                var b = filterContext.Controller as BaseController;
                UPrincipal User = b.User as UPrincipal;
                if (User == null)
                {
                    //刪除cookie                    
                    if (b.Request.Cookies["ASP.NET_SessionId"] != null)
                    {
                        HttpCookie hc = b.Request.Cookies["ASP.NET_SessionId"];
                        hc.Expires = DateTime.Now.AddDays(-1);
                        b.Response.AppendCookie(hc);
                    }

                    filterContext.Result = new RedirectResult("http://heip.moe.edu.tw/");
                }
                else
                    b.ViewData["MenuData"] = MenuModel.ActiveucMenu.CreateMenu(User.UserData.ID);
            }
            base.OnActionExecuting(filterContext);

        }
    }
    //public class RssActionResult : ActionResult
    //{
    //    public SyndicationFeed Feed { get; set; }

    //    public override void ExecuteResult(ControllerContext context)
    //    {
    //        context.HttpContext.Response.ContentType = "application/rss+xml";

    //        Rss20FeedFormatter rssFormatter = new Rss20FeedFormatter(Feed);
    //        using (XmlWriter writer = XmlWriter.Create(context.HttpContext.Response.Output))
    //        {
    //            rssFormatter.WriteTo(writer);
    //        }
    //    }
    //}
}