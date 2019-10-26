using Infrastructure.WebExtension.Form;
using Infrastructure.WebExtension.Form.DataRequest.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace Infrastructure.WebExtension.ActionFilter
{
    public class PagingAttribute : ActionFilterAttribute
    {
        private IDictionary<string, object> _parameters;

        private readonly string _parameterName;

        public override void OnResultExecuting(ResultExecutingContext filterContext)
        {
            var controller = filterContext.Controller as Controller;

            base.OnResultExecuting(filterContext);
        }

        public override void OnActionExecuted(ActionExecutedContext filterContext)
        {
            base.OnActionExecuted(filterContext);
        }

        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            ///Custom Form Model
            ///Search filterContext Parameter put value in custom model
            ///return Set Model Parameters

            var controller = filterContext.Controller as Controller;
            IFormDataRequest dataRequest = new FormDataRequest();
            if (filterContext.ActionParameters.ContainsKey("Parameter"))
            {
                dataRequest = (IFormDataRequest)filterContext.ActionParameters["Parameter"];
                controller.ViewData["PageNumber"] = dataRequest.PageNumber;
                controller.ViewData["PageSize"] = dataRequest.PageSize;
            }
            //if (filterContext.ActionParameters.ContainsKey("parameters"))
            //{
            //    dataRequest.FilterParameters = (ParameterRequest)filterContext.ActionParameters["parameters"];
            //    controller.ViewData["PageNumber"] = dataRequest.PageNumber;
            //    controller.ViewData["PageSize"] = dataRequest.PageSize;
            //}
            ///Set FormModel  Paging Parameter

            _parameters = filterContext.ActionParameters;
            base.OnActionExecuting(filterContext);
        }
    }
}