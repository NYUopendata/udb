using IP_Web.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;
using System.Web.Security;

namespace IP_Web
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);

            //Bootstrapper.Initialise();
        }

        private ICurrentUserMgr _userManager;
        private IAuthenticationService _authenticationService;
        private ICurrentUserCookieMgr _cookieManager;

        protected void Application_AuthenticateRequest(Object sender, EventArgs e)
        {
            HttpCookie authCookie = Request.Cookies[FormsAuthentication.FormsCookieName];
            if (authCookie != null)
            {
                //FormsAuthenticationTicket authTicket = FormsAuthentication.Decrypt(authCookie.Value);

                FormsIdentity id = (FormsIdentity)HttpContext.Current.User.Identity;
                FormsAuthenticationTicket ticket = id.Ticket;
                string userId = id.Ticket.Name;
                string[] data = ticket.UserData.Split(',');
                UserData Currentdata = new UserData(data[0], data[1], data[2], data[3]);
                UPrincipal currentUser = new UPrincipal(data[0], Currentdata);
                //CustomPrincipal newUser = new CustomPrincipal(authTicket.Name);
                //newUser.UserId = serializeModel.UserId;
                //newUser.WebSiteType = serializeModel.WebSiteType;
                //newUser.UserName = serializeModel.UserName;
                HttpContext.Current.User = currentUser;
            }
        }

        //protected void Application_Error()
        //{
        //    var ex = Server.GetLastError().GetBaseException();

        //    Server.ClearError();
        //    var routeData = new RouteData();
        //    routeData.Values.Add("controller", "Errors");
        //    routeData.Values.Add("action", "Index");

        //    if (ex.GetType() == typeof(HttpException))
        //    {
        //        var httpException = (HttpException)ex;
        //        var code = httpException.GetHttpCode();
        //        routeData.Values.Add("status", code);
        //    }
        //    else
        //    {
        //        routeData.Values.Add("status", 500);
        //    }

        //    routeData.Values.Add("error", ex);

        //    IController errorController = new IP_Web.Controllers.ErrorsController();
        //    errorController.Execute(new RequestContext(new HttpContextWrapper(Context), routeData));
        //}

        protected void Application_EndRequest(object sender, EventArgs e)
        {
            if (Context.Response.StatusCode == 401)
            { // this is important, because the 401 is not an error by default!!!
                throw new HttpException(401, "You are not authorised");
            }
        }
    }
}
