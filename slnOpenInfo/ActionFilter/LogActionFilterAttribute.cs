using IP_Web.DataAccess.IP;
using IP_Web.Service.System;
using OpenData.Controllers.ReportBase;
using OpenData.Helpers;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Script.Serialization;

namespace OpenData.ActionFilter
{
	public class LogActionFilterAttribute: ActionFilterAttribute
	{
		public string UserID { get; set; }
		public string RptName { get; set; }
		public string UserIP { get; set; }
				
		public void GetTblName(string user_id, string system_name)
		{
			UserID = user_id;
			RptName = system_name;
		}			
	
		public override void OnResultExecuting(ResultExecutingContext filterContext)
		{		
			//File.AppendAllText(,"方法")
		}
		public override void OnActionExecuted(ActionExecutedContext filterContext)
		{
			base.OnActionExecuted(filterContext);
		}
		public override void OnResultExecuted(ResultExecutedContext filterContext)
		{

			var host_ip = HttpContext.Current.Request.ServerVariables.Get("HTTP_HOST");
			var event_id = filterContext.HttpContext.Request.Url.LocalPath.ToString();
			var event_name = filterContext.HttpContext.Request.Url.Query.ToString();
			
			UserIP = HttpContext.Current.Request.UserHostAddress;

			DownloadLogService downloadService = new DownloadLogService();

			if (event_id.Contains("Notice"))
					downloadService.AddEventlog(UserID, UserIP, host_ip, event_id, event_name);
			else
            {
				var controller = filterContext.Controller as Controller;
				var controllerName = controller.ControllerContext.Controller.ToString().Replace("OpenData.Controllers", "").ToString();

				var fileName = controller.ViewData["fileName"].ToString();
				downloadService.AddtDownloadlog(UserID, UserIP, host_ip,event_id, fileName);
			}
		
			downloadService.GetDownloadList();
		}	

	}
	
}