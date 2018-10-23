using System;
using System.Configuration;
using System.Web;
using System.Web.Mvc;

namespace IP_Web.Models
{
    public class SSLAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            if (!filterContext.HttpContext.Request.IsSecureConnection)
            {
                filterContext.Result = new RedirectResult("https://" + filterContext.HttpContext.Request.Url.Authority + filterContext.HttpContext.Request.Url.PathAndQuery);
            }
        }

        public override void OnActionExecuted(ActionExecutedContext filterContext)
        {
        }

        public override void OnResultExecuting(ResultExecutingContext filterContext)
        {
        }

        public override void OnResultExecuted(ResultExecutedContext filterContext)
        {
        }
    }

    public class RequiresSSL : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            HttpRequestBase req = filterContext.HttpContext.Request;
            HttpResponseBase res = filterContext.HttpContext.Response;

            //Check if we're secure or not and if we're on the local box
            if (!req.IsSecureConnection && !req.IsLocal)
            {
                string url = req.Url.ToString().ToLower().Replace("http:", "https:");
                res.Redirect(url);
            }
            base.OnActionExecuting(filterContext);
        }
    }

    public class MyRequireSslAttribute : RequireHttpsAttribute
    {
        private const string EnableSslKey = "EnableSSL";

        public override void OnAuthorization(AuthorizationContext filterContext)
        {
            if (filterContext == null)
                throw new ArgumentException("filterContext");

            if (!IsHttpContextNull(filterContext) && !IsEnableSsl())
            {
                HttpRequestBase req = filterContext.HttpContext.Request;
                HttpResponseBase res = filterContext.HttpContext.Response;
                if (!req.IsLocal && !req.IsSecureConnection)
                {
                    var ub = new UriBuilder(req.Url);
                    ub.Scheme = Uri.UriSchemeHttps;
                    ub.Port = -1; // use default port for scheme
                    res.Redirect(ub.Uri.ToString(), true);
                    return;
                }
            }

            BaseOnAuthorization(filterContext);
        }

        protected virtual void BaseOnAuthorization(AuthorizationContext filterContext)
        {
            base.OnAuthorization(filterContext);
        }

        protected virtual bool IsHttpContextNull(AuthorizationContext filterContext)
        {
            return filterContext.HttpContext == null;
        }

        protected virtual bool IsEnableSsl()
        {
            var enableSsl = HttpRuntime.Cache.Get(EnableSslKey);

            if (enableSsl == null)
            {
                var configEnableSsl = ConfigurationManager.AppSettings[EnableSslKey] ?? string.Empty;

                if (string.IsNullOrEmpty(configEnableSsl))
                {
                    HttpRuntime.Cache.Insert(EnableSslKey, false);
                    return false;
                }

                if (configEnableSsl.ToLower() != "true")
                {
                    HttpRuntime.Cache.Insert(EnableSslKey, false);
                    return false;
                }

                HttpRuntime.Cache.Insert(EnableSslKey, true);
                return true;
            }

            var isEnableSsl = false;
            bool.TryParse(enableSsl.ToString(), out isEnableSsl);

            return isEnableSsl;
        }
    }

    public sealed class SwitchSsl : FilterAttribute, IAuthorizationFilter
    {
        public void OnAuthorization(AuthorizationContext filterContext)
        {
            if (!Enable)
                return;

            if (filterContext == null)
            {
                throw new ArgumentNullException("filterContext");
            }
            if (!filterContext.HttpContext.Request.IsSecureConnection && Mode == Protocol.https)
            {
                if (!this.Redirect)
                {
                    throw new HttpException(0x193, "Must use SSL");
                }
                RedirectUrl(Protocol.https, filterContext);
            }
            else if (filterContext.HttpContext.Request.IsSecureConnection && Mode == Protocol.http)
            {
                RedirectUrl(Protocol.http, filterContext);
            }
        }

        public bool Redirect { get; set; }

        public Protocol Mode { get; set; }

        public bool Enable
        {
            get
            {
                return Convert.ToBoolean(ConfigurationManager.AppSettings.Get("EnableSsl"));
            }
        }

        private void RedirectUrl(Protocol scheme, AuthorizationContext filterContext)
        {
            UriBuilder builder2 = new UriBuilder();
            builder2.Scheme = scheme.ToString();
            builder2.Host = filterContext.HttpContext.Request.Url.Host;
            builder2.Path = filterContext.HttpContext.Request.RawUrl;
            UriBuilder builder = builder2;
            filterContext.Result = new RedirectResult(builder.ToString());
        }

        public enum Protocol
        {
            http,
            https
        }
    }
}