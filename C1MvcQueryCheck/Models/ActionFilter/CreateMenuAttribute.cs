using C1MvcQueryCheck.Models.IAuthorzation;
using C1MvcQueryCheck.Models.MenuModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Web;
using System.Web.Mvc;

namespace C1MvcQueryCheck.Models.ActionFilter
{
    public class CreateMenuAttribute:ActionFilterAttribute
    {
        public CreateMenuAttribute()
        {
        }

        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            if (filterContext.Controller is Controller)
            {
                var objController = filterContext.Controller as Controller;
                var claim = ((ClaimsIdentity)objController.User.Identity).FindFirst(ClaimTypes.GroupSid);
                if(objController.User.Identity.IsAuthenticated)
                {
                    objController.ViewData["MenuData"] = CreateMenuModel.CreateMenuListModel(claim.Value);
                }
                    
            }
            base.OnActionExecuting(filterContext);

        }
    }
}