using Infrastructure.Helper.Log;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using System.Linq;
using System.Web;
using System.Web.Http.Controllers;
using System.Web.Mvc;

namespace OpenData.ActionFilter
{
    public class ActionTimeAttribute: ActionFilterAttribute
    {
        private Stopwatch swAction;
        private Stopwatch swView;
        WriteLog writeLog = new WriteLog();
               
        public ActionTimeAttribute()
        {
            swAction = new Stopwatch();
            swView = new Stopwatch();
            writeLog.isWrite = Convert.ToBoolean(ConfigurationSettings.AppSettings["WriteLog"]);
        }

        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            swAction.Start();
            base.OnActionExecuting(filterContext);
        }


        public override void OnActionExecuted(ActionExecutedContext filterContext)
        {           
            var controllerName = (string)filterContext.RouteData.Values["controller"];
            var actionName = (string)filterContext.RouteData.Values["action"];
            var user = HttpContext.Current.User.Identity.Name;
            var ipAddress = HttpContext.Current.Request.UserHostAddress;
            var context = HttpContext.Current.Request;
            swAction.Stop();
            TimeSpan ts = swAction.Elapsed;
            swAction.Reset();

            //writeLog.Log($"ActionTimer: {ts.ToString()} from {controllerName}/{actionName}");

            if (HttpContext.Current.User.Identity.IsAuthenticated)
                
                writeLog.Log($"IP：{ipAddress}|| User：{user}|| Controller/Act： {controllerName}/{actionName}  || ActionTimer: {(Convert.ToDecimal(ts.Milliseconds)/1000)} s");
            else
                writeLog.Log($"IP：{ipAddress}|| Controller/Act： {controllerName}/{actionName} || ActionTimer:  {(Convert.ToDecimal(ts.Milliseconds) / 1000)} s");

            //var httpContext = filterContext.HttpContext;
            //var response = httpContext.Response;
            //response.AddHeader("X-Stopwatch", ts.ToString());          

            base.OnActionExecuted(filterContext);   
        }

        public override void OnResultExecuting(ResultExecutingContext filterContext)
        {
            swView.Start();
            base.OnResultExecuting(filterContext);
        }

        public override void OnResultExecuted(ResultExecutedContext filterContext)
        {
            var controllerName = (string)filterContext.RouteData.Values["controller"];
            var actionName = (string)filterContext.RouteData.Values["action"];
            var user = HttpContext.Current.User.Identity.Name;    
            var ipAddress = HttpContext.Current.Request.UserHostAddress;
                       

            swView.Start();
            TimeSpan ts = swView.Elapsed;
            if (HttpContext.Current.User.Identity.IsAuthenticated)
                writeLog.Log($"IP：{ipAddress}|| User：{user}|| Controller/Act： {controllerName}/{actionName}  || ViewTimer: {(Convert.ToDecimal(ts.Milliseconds) / 1000)} s");
                writeLog.Log($"IP：{ipAddress}|| Controller/Act： {controllerName}/{actionName}  || ViewTimer:{(Convert.ToDecimal(ts.Milliseconds) / 1000)} s");

            base.OnResultExecuted(filterContext);
        }


    }
}