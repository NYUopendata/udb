using System;
using System.Web;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;
using WijmoMvcQuery.Models;

namespace WijmoMvcQuery
{
    // Note: For instructions on enabling IIS6 or IIS7 classic mode,
    // visit http://go.microsoft.com/?LinkId=9394801

    public class WijmoMvcApplication : System.Web.HttpApplication
    {
        public QueryEntities db = new QueryEntities();

        protected void Application_Start()
        {
            MvcHandler.DisableMvcResponseHeader = true;
            //ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            AreaRegistration.RegisterAllAreas();
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);
            //var displayModes = DisplayModeProvider.Instance.Modes;
            //DisplayModeProvider.Instance.Modes.Insert(0, new DefaultDisplayMode("iPad")
            //{
            //    ContextCondition = (context => context.GetOverriddenUserAgent().IndexOf
            //    ("iPad", StringComparison.OrdinalIgnoreCase) >= 0)
            //});
            //HttpContext.Current.Cache.Insert("SYS_RPT_TEACHER_QUERY", db.Teacher.SqlQuery(string.Format("SELECT * FROM SYS_RPT_TEACHER_QUERY ", "")).AsNoTracking().AsParallel().ToList());
        }

        protected void Application_PreSendRequestHeaders()
        {
            Response.Headers.Remove("Server");
            Response.Headers.Remove("X-AspNet-Version");
            Response.Headers.Remove("X-AspNetMvc-Version");
        }

        protected void Application_Error()
        {
            var ex = Server.GetLastError().GetBaseException();

            Server.ClearError();
            var routeData = new RouteData();
            routeData.Values.Add("controller", "Error");
            routeData.Values.Add("action", "Index");

            if (ex.GetType() == typeof(HttpException))
            {
                var httpException = (HttpException)ex;
                var code = httpException.GetHttpCode();
                routeData.Values.Add("status", code);
            }
            else
            {
                routeData.Values.Add("status", 500);
            }

            routeData.Values.Add("error", ex);

            IController errorController = new WijmoMvcQuery.Controllers.ErrorController();
            errorController.Execute(new RequestContext(new HttpContextWrapper(Context), routeData));
        }

        protected void Application_EndRequest(object sender, EventArgs e)
        {
            if (Context.Response.StatusCode == 401)
            { // this is important, because the 401 is not an error by default!!!
                throw new HttpException(401, "You are not authorised");
            }
        }
    }
}