using IP_Web.DataAccess.IP;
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
	public class LogActionDebugAttribute: ActionFilterAttribute
	{
		public string UserID { get; set; }
		public string RptController { get; set; }
				
		public void GetTblName(string user_id, string name)
		{
			UserID = user_id;
			RptController = name;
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
			string UserIP= HttpContext.Current.Request.UserHostAddress;
			
			var controller = filterContext.Controller as Controller;
			
			var RptLog = controller.ViewData["Log"].ToString();		
					
		}
		

	}


}