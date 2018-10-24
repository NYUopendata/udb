using IP_Web.DataAccess.IP;
using IP_Web.DataAccess.Repository.DbContextFactory;
using IP_Web.Service.System;
using IP_Web.Service.System.Interface;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Security.Claims;
using System.Security.Principal;
using System.Web;

namespace OpenData.Models
{
    public static class UserExtended
    {
        public static string GetGroupID(this IPrincipal user)
        {
            var claim = ((ClaimsIdentity)user.Identity).FindFirst(ClaimTypes.GroupSid);
            return claim == null ? "" : claim.Value;
        }

        public static string GetUserKey(this IPrincipal user)
        {
            var claim = ((ClaimsIdentity)user.Identity).FindFirst(ClaimTypes.PrimarySid);
            return claim == null ? "" : claim.Value;
        }

        public static string GetUserGroupUniversity(this IPrincipal user)
        {

            var userkey = ((ClaimsIdentity)user.Identity).FindFirst(ClaimTypes.PrimarySid);
            ISysUserService userService = new SysUserService();
            return userService.GetUserGroupUniversity(userkey.Value);
        }

        public static bool IsUniversity(this IPrincipal user)
        {
            var userkey = ((ClaimsIdentity)user.Identity).FindFirst(ClaimTypes.PrimarySid);
            ISysUserService userService = new SysUserService();
            return userService.IsUniversity(userkey.Value);
        }

    }
}