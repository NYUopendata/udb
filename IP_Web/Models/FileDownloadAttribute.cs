using System;
using System.Web;
using System.Web.Mvc;

//using System.Text;

namespace IP_Web.Models
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = true, AllowMultiple = false)]
    public class FileDownloadAttribute : ActionFilterAttribute
    {
        public FileDownloadAttribute()
        {
        }

        private void CheckAndHandleFileResult(ActionExecutedContext filterContext)
        {
            var httpContext = filterContext.HttpContext;
            var response = httpContext.Response;

            if (!(filterContext.Result is DownloadResult))
            {
                //ensure that the cookie is removed in case someone did a file download without using jquery.fileDownload
                if (httpContext.Request.Cookies["fileDownload"] != null)
                {
                    response.AppendCookie(new HttpCookie("fileDownload", "true") { Expires = DateTime.Now.AddYears(-1), Path = "/" });
                }
                else if (filterContext.Result is EmptyDownloadResult)
                {
                    response.SetCookie(new System.Web.HttpCookie("failureReason", Microsoft.JScript.GlobalObject.escape("匯出的檔案為空…請更改查詢條件！")) { Path = "/" });

                    filterContext.HttpContext.Response.StatusCode = 500;

                    ContentResult res = new ContentResult();
                    res.Content = "error";
                    filterContext.Result = res;
                    filterContext.ExceptionHandled = true;
                }
                else
                {
                    response.SetCookie(new System.Web.HttpCookie("failureReason", Microsoft.JScript.GlobalObject.escape("檔案下載失敗…請重新整理頁面！")) { Path = "/" });

                    filterContext.HttpContext.Response.StatusCode = 500;

                    ContentResult res = new ContentResult();
                    res.Content = "error";
                    filterContext.Result = res;
                    filterContext.ExceptionHandled = true;
                }
            }
        }

        public override void OnActionExecuted(ActionExecutedContext filterContext)
        {
            CheckAndHandleFileResult(filterContext);
            base.OnActionExecuted(filterContext);
        }
    }
}