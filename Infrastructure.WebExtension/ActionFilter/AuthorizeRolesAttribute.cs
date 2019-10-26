using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Infrastructure.WebExtension.ActionFilter
{
    public class AuthorizeRolesAttribute : AuthorizeAttribute
    {
        private new List<string> Roles;

        public AuthorizeRolesAttribute(params string[] roles) : base()
        {
            Roles = roles.ToList();
        }

        public override void OnAuthorization(AuthorizationContext filterContext)
        {
            if (Roles == null)
                HandleUnauthorizedRequest(filterContext);
            else
            {
                ClaimsIdentity claimsIdentity = HttpContext.Current.User.Identity as ClaimsIdentity;
                string _role = claimsIdentity.FindFirst(ClaimTypes.GroupSid).Value;
                bool isAuthorize = Roles.Any(role => role == _role);

                if (!isAuthorize)
                    HandleUnauthorizedRequest(filterContext);
            }
            base.OnAuthorization(filterContext);
        }
    }
}