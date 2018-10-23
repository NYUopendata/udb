using System.Web.Mvc;
using System.Web.Routing;

namespace C1MvcQueryCheck
{
    public class RouteConfig
    {
        public static void RegisterRoutes(RouteCollection routes)
        {
            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");

            //routes.MapRoute(
            //    name: "FilterIndex",
            //    url: "Filter/{ViewName}/{Model}",
            //    defaults: new { controller = "Filter", action = "Index", ViewName = UrlParameter.Optional, Model = UrlParameter.Optional }
            //);

            routes.MapRoute(
                name: "FilterRead",
                url: "Filter/{ViewName}/{Model}/{Parameter}",
                defaults: new { controller = "Filter", action = "Index", ViewName = UrlParameter.Optional, Model = UrlParameter.Optional, Parameter = UrlParameter.Optional }
            );

            routes.MapRoute(
                name: "Default",
                url: "{controller}/{action}/{id}",
                defaults: new { controller = "Ulist", action = "Index", id = UrlParameter.Optional }
            );
        }
    }
}