using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace Infrastructure.WebExtension.ActionFilter
{
    public class RequireRequestValueAttribute : ActionMethodSelectorAttribute
    {
        public RequireRequestValueAttribute(string valueName)
        {
            ValueName = valueName;
        }

        public override bool IsValidForRequest(ControllerContext controllerContext, MethodInfo methodInfo)
        {
            bool ChildAction = false;
            if (controllerContext.RouteData.Values[ValueName] != null || controllerContext.HttpContext.Request[ValueName] != null)
                ChildAction = true;

            return ChildAction;
        }

        public string ValueName { get; private set; }
    }
}