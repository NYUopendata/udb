using System.Linq;
using System.Web.Http;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;

namespace C1MvcQueryCheck
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            UnityConfig.GetConfiguredContainer();
            ViewEngines.Engines.Clear();// 全部清除
            var customEngine = new ReportBaseViewEngine();
            ViewEngines.Engines.Add(new ReportBaseViewEngine());
            // 只保留 RazorViewEngine 可以提昇執行速度
            ViewEngines.Engines.Add(new RazorViewEngine()); // 加入 預設RazorViewEngine
            AreaRegistration.RegisterAllAreas();
            GlobalConfiguration.Configure(WebApiConfig.Register);
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);
            GlobalConfiguration.Configuration.Formatters.XmlFormatter.SupportedMediaTypes.Clear();
        }

        public class ReportBaseViewEngine : RazorViewEngine
        {
            private static readonly string[] NewPartialViewFormats =
            {
                "~/Views/ReportBase//{1}/{0}.cshtml",
                "~/Views/ReportBase/Shared/{0}.cshtml",
                "~/Views/System//{1}/{0}.cshtml",
                "~/Views/System/Shared/{0}.cshtml",
                "~/Views/Verification//{1}/{0}.cshtml",
                "~/Views/Verification/Shared/{0}.cshtml"
            };

            public ReportBaseViewEngine()
            {
                base.PartialViewLocationFormats = base.PartialViewLocationFormats.Union(NewPartialViewFormats).ToArray();
                base.AreaPartialViewLocationFormats = base.AreaPartialViewLocationFormats.Union(NewPartialViewFormats).ToArray();
                base.AreaViewLocationFormats = base.AreaViewLocationFormats.Union(NewPartialViewFormats).ToArray();
                base.AreaMasterLocationFormats = base.AreaMasterLocationFormats.Union(NewPartialViewFormats).ToArray();
                base.ViewLocationFormats = base.ViewLocationFormats.Union(NewPartialViewFormats).ToArray();
            }

        }
    }
}