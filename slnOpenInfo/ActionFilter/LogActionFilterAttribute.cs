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
	public class LogActionFilterAttribute: ActionFilterAttribute
	{
		public string UserID { get; set; }
		public string RptName { get; set; }
				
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
			Bible b = new Bible();
						
			var GetData = IP_Web.DataAccess.Heip.HEIPEntities.GetSysDateTime();
			string Download_Key= IP_Web.DataAccess.Heip.HEIPEntities.GetsysKey("SEQ_RPT");
			string UserIP= HttpContext.Current.Request.UserHostAddress;
			string result = "";

			var controller = filterContext.Controller as Controller;
			

			//filterContext.HttpContext.Response.Flush();
			//RptName = (filterContext.Result as FilePathResult).FileName;

			//RptName = (filterContext.Controller as Controller).Response
			var RptName = controller.ViewData["fileName"].ToString();
			

			//filterContext.Result=
			//filterContext.Controller.
			//UserID = "Guest";

			//RptName = filterContext.Result;
						

			//寫入下載記錄
			string strSql = string.Format(@"INSERT INTO SYS_DOWNLOAD_LOG (DOWNLOAD_LOG_KEY, DOWNLOAD_LOG_SERIAL_KEY, USER_ID, IP_ADR, RPT_NAME, ACTIVE, TRX_DATE, TRX_USER_KEY, TRX_USER_SERIAL_KEY,SYSTEM_NAME)
                                                                 VALUES ('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}')"
							//, Download_Key, 1, UserID, UserIP, "查詢 " + RptName, "Y", DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), "AP", 1);
							, Download_Key, 1, UserID, UserIP, "下載 " + RptName, "Y", GetData, "AP", 1,"OpenInfo");

			b.funConnetDB("HEIP");			
			result =b.ExecuteQuery(strSql);			
		
		}
	

		
		

	}


}