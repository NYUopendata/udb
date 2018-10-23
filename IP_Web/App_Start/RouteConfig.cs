using System.Web.Mvc;
using System.Web.Routing;

namespace IP_Web
{
    public class RouteConfig
    {
        public static void RegisterRoutes(RouteCollection routes)
        {
            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");
            routes.Ignore("ChartImg.axd/{*pathInfo}");
            routes.Ignore("{controller}/ChartImg.axd/{*pathInfo}");
            routes.Ignore("{controller}/{action}/ChartImg.axd/{*pathInfo}");
            //routes.MapRoute(
            //    name: "Default",
            //    url: "{controller}/{action}/{id}",
            //    defaults: new { controller = "Home", action = "HEIPIndex", id = UrlParameter.Optional }
            //);

            routes.MapRoute(
               "Default", // Route name
               "{controller}/{action}/{id}", // URL with parameters
               new { controller = "Account", action = "Login", id = UrlParameter.Optional } // Parameter defaults

           );
        }
    }
}