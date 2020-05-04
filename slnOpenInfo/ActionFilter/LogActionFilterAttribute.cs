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
			UserIP = HttpContext.Current.Request.UserHostAddress;
			
			var controller = filterContext.Controller as Controller;
			var controllerName =controller.ControllerContext.Controller.ToString().Replace("OpenData.Controllers","");
			
			var RptName = controller.ViewData["fileName"].ToString();		

			DownloadLogService downloadService =new DownloadLogService();

			downloadService.AddtDownloadlog(UserID, UserIP, RptName, controllerName);
			downloadService.GetDownloadList();
		}	

	}
	
}