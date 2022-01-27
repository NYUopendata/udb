using IP_Web.DataAccess.Heip;
using IP_Web.Service.System.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace OpenData.ActionFilter
{	
	public class LogDownloadFilterAttribute: ActionFilterAttribute
    {
		public string UserID { get; set; }
		public string RptName { get; set; }
		public string UserIP { get; set; }
		private HEIPEntities db = new HEIPEntities();
	
		public override void OnResultExecuting(ResultExecutingContext filterContext)
		{
		}
		public override void OnActionExecuted(ActionExecutedContext filterContext)
		{
			base.OnActionExecuted(filterContext);
		}
		public override void OnResultExecuted(ResultExecutedContext filterContext)
		{
			var host_ip = HttpContext.Current.Request.ServerVariables.Get("HTTP_HOST");
			var event_id = filterContext.HttpContext.Request.Url.LocalPath.ToString();			
			var fileName = filterContext.Controller.ViewData["fileName"].ToString();
			UserIP = HttpContext.Current.Request.UserHostAddress;			
			
			DownloadLogViewModel downloadLog = new DownloadLogViewModel();

			downloadLog.TRX_DATE = HEIPEntities.GetSysDateTime();
			downloadLog.DOWNLOAD_LOG_KEY = HEIPEntities.GetsysKey("SEQ_RPT");
			downloadLog.USER_ID = UserID;
			downloadLog.IP_ADR = UserIP;
			downloadLog.EVENT_NAME = fileName;
			downloadLog.EVENT_ID = event_id;
			downloadLog.SYSTEM_NAME = "OpenInfo";
			downloadLog.DOWNLOAD_LOG_SERIAL_KEY = 1;
			downloadLog.ACTION = "StaticDL";
			downloadLog.TRX_USER_KEY = "AP";
			downloadLog.TRX_USER_SERIAL_KEY = 1;
			downloadLog.ACTIVE = "Y";
			downloadLog.HOST_IP = host_ip;

			DownloadCounting.QueueImport(downloadLog);
		}

	}
}