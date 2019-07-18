using OpenData.Models.ViewEngine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;

namespace MediaLiteracyBackend
{
	public class MvcApplication : System.Web.HttpApplication
	{
		protected void Application_Start()
		{
			AreaRegistration.RegisterAllAreas();
			FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
			RouteConfig.RegisterRoutes(RouteTable.Routes);
			BundleConfig.RegisterBundles(BundleTable.Bundles);


			ViewEngines.Engines.Clear();// 全部清除
			var customEngine = new ReportBaseViewEngine();
			ViewEngines.Engines.Add(new ReportBaseViewEngine());

		}
	}
}
