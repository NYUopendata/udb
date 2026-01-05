using Infrastructure.Helper.Log;
using IP_Web.DataAccess.Repository.DbContextFactory;
using OpenData.App_Start;
//自訂參考
using OpenData.Controllers;
using OpenData.Helpers;
using OpenData.Models;
using OpenData.Models.ViewEngine;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Helpers;
using System.Web.Http;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;

namespace OpenData
{
    public class MvcApplication : System.Web.HttpApplication
    {
        private WriteLog writeLog;
        protected void Application_Start()
        {
            // 啟用 TLS 1.2 或更高版本以支援現代加密協議 
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;
            ///fixed ASP.NET MVC version disclosure
            MvcHandler.DisableMvcResponseHeader = true;
            AreaRegistration.RegisterAllAreas();
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.UdataRegisterRoutes(RouteTable.Routes);
            //RouteConfig.RegisterRoutes(RouteTable.Routes);
            UnityConfig.RegisterComponents();
            //WebApiConfig.Register(GlobalConfiguration.Configuration);
            BundleConfig.RegisterBundles(BundleTable.Bundles);

            var cache = ConfigurationManager.AppSettings["ReportCache"];
            //ReportCacheConfig.RegisterReportCache(bool.Parse(cache));

            ViewEngines.Engines.Clear();// 全部清除
            var customEngine = new ReportBaseViewEngine();
            ViewEngines.Engines.Add(new ReportBaseViewEngine());
            // 只保留 RazorViewEngine 可以提昇執行速度
            //本系統並無WebForm
            ViewEngines.Engines.Add(new RazorViewEngine()); // 加入 預設RazorViewEngine
            ValueProviderFactories.Factories.Add(new JsonValueProviderFactory());
            //準備一個HandleErrorAttribute
            var handleError = new HandleErrorAttribute();
            // 指定HandleError導向的頁面，要指定值  但會吃config的頁面
            handleError.View = "/Error/Index";
            // 設定HandleError啟用
            handleError.Order = 0;
            //加到全域的filter中
            GlobalFilters.Filters.Add(handleError);

            //CSRF防範
            AntiForgeryConfig.AdditionalDataProvider = new CSRFHelper();
        }

        protected void Application_BeginRequest(object sender, EventArgs e)
        {
            var path = Request.Url.AbsolutePath.ToLower().TrimEnd('/');
            
            // 只處理 /udata (沒有後綴的情況)
            // 導向到 /udata/index
            if (path == "/udata")
            {
                Response.Redirect("~/udata/index", true);
                return;
            }
        }

        //public class ReportBaseViewEngine : RazorViewEngine
        //{
        //    private static readonly string[] NewPartialViewFormats =
        //    {
        //        "~/Views/ReportBase//{1}/{0}.cshtml",
        //        "~/Views/ReportBase/Shared/{0}.cshtml",
        //        "~/Views/System//{1}/{0}.cshtml",
        //        "~/Views/System/Shared/{0}.cshtml",
        //        "~/Views/Verification//{1}/{0}.cshtml",
        //        "~/Views/Verification/Shared/{0}.cshtml"
        //    };

        //    public ReportBaseViewEngine()
        //    {
        //        base.PartialViewLocationFormats = base.PartialViewLocationFormats.Union(NewPartialViewFormats).ToArray();
        //        base.AreaPartialViewLocationFormats = base.AreaPartialViewLocationFormats.Union(NewPartialViewFormats).ToArray();
        //        base.AreaViewLocationFormats = base.AreaViewLocationFormats.Union(NewPartialViewFormats).ToArray();
        //        base.AreaMasterLocationFormats = base.AreaMasterLocationFormats.Union(NewPartialViewFormats).ToArray();
        //        base.ViewLocationFormats = base.ViewLocationFormats.Union(NewPartialViewFormats).ToArray();
        //    }

        //}
        protected void Application_Error(object sender, EventArgs e)
        {
            writeLog = new WriteLog();
            var exception = Server.GetLastError();
            writeLog.Log($"error：{exception.Message}；trace:{exception.StackTrace}");
            var httpContext = ((HttpApplication)sender).Context;
            httpContext.Response.Clear();
            httpContext.ClearError();
            ExecuteErrorController(httpContext, exception);
            Server.ClearError();
        }

        private void ExecuteErrorController(HttpContext httpContext, Exception exception)
        {
            var routeData = new RouteData();
            routeData.Values["controller"] = "Error";
            routeData.Values["action"] = "ErrorPage";
            routeData.Values["status"] = 10; //this is your error code. Can this be retrieved from your error controller instead?
            routeData.Values["error"] = exception;
            httpContext.Response.ContentType = "text/html";
            //using (Controller controller = new ErrorController())
            //{
            //    ((IController)controller).Execute(new RequestContext(new HttpContextWrapper(httpContext), routeData));
            //}
        }

        protected void Application_PreSendRequestHeaders()
        {
            Response.Headers.Remove("Server");
            Response.Headers.Remove("X-AspNet-Version");
            Response.Headers.Remove("X-AspNetMvc-Version");
        }

        protected void Application_EndRequest(object sender, EventArgs e)
        {
            //當Action執行時, 發生錯誤時, 會進到此Function
            if (Context.Response.StatusCode == 401)
            { // this is important, because the 401 is not an error by default!!!
                //throw new HttpException(401, "You are not authorised");
            }
            if (Context.Response.StatusCode == 404)
            { // this is important, because the 401 is not an error by default!!!
                //Context.Response.TrySkipIisCustomErrors = true;
                //throw new HttpException(404, "Http 404 not Found");
            }
            if (Context.Response.StatusCode != 200 && Context.Response.StatusCode != 304)
            {
                //int statusCode = Context.Response.StatusCode;
                //string status = Context.Response.Status;
                //throw new HttpException(Context.Response.StatusCode, Context.Response.Status);
                //throw new HttpException(401, "You are not authorised");
            }
            else
            {
                //throw new HttpException(Context.Response.StatusCode, Context.Response.Status);
            }
        }
    }
}