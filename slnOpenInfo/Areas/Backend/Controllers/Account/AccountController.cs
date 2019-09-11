using IP_Web.Domain.Helper.Result;
using IP_Web.Domain.Helper.Result.Interface;
using IP_Web.Service.System;
using IP_Web.Service.System.ViewModel;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.Owin;
using Microsoft.Owin.Security;
using OpenData.ActionFilter;
using OpenData.Models;
using System.Security.Claims;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace OpenData.Areas.Backend.Controllers.Account
{
    public class AccountController : Controller
    {
        private HeipSignInManager _signInManager;

        private HeipUserManager _userManager;

        private IAuthenticationManager _authenticationManager;

        //public HeipSignInManager SignInManager
        //{
        //    get
        //    {
        //        return _signInManager ?? HttpContext.GetOwinContext().Get<HeipSignInManager>();
        //    }
        //    private set { _signInManager = value; }
        //}

        //public HeipUserManager UserManager
        //{
        //    get
        //    {
        //        return _userManager ?? HttpContext.GetOwinContext().GetUserManager<HeipUserManager>();
        //    }
        //    private set
        //    {
        //        _userManager = value;
        //    }
        //}

        //private IAuthenticationManager AuthenticationManager
        //{
        //    get
        //    {
        //        return HttpContext.GetOwinContext().Authentication;
        //    }
        //}

        //public static partial class Constants
        //{
        //    public class Security
        //    {
        //    }
        //}

        public AccountController()
        {
        }

        public AccountController(HeipUserManager userManager, HeipSignInManager signInManager, IAuthenticationManager authenticationManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _authenticationManager = authenticationManager;
        }

        // GET: /Account/Login
        [AllowAnonymous]
        public ActionResult Login(string returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;
            return View();
            //return View();
        }

        private async Task SignInAsync(HeipUser user, bool isPersistent)
        {
            _authenticationManager.SignOut(DefaultAuthenticationTypes.ExternalCookie);
            var identity = await _userManager.CreateIdentityAsync(user, DefaultAuthenticationTypes.ApplicationCookie);
            identity.AddClaim(new Claim(ClaimTypes.GroupSid, user.GROUP_ID)); //This is what I added
            //identity.AddClaim(new Claim(ClaimTypes.Role, user.GROUP_NAME)); //This is what I added
            identity.AddClaim(new Claim(ClaimTypes.PrimarySid, user.USER_KEY));
            _authenticationManager.SignIn(new AuthenticationProperties() { IsPersistent = isPersistent }, identity);
        }

        //
        // POST: /Account/Login
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Login(LoginViewModel model, string returnUrl)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            HeipUser user = await HeipSignInManager.FindAsync(model.Email, model.Password);
            if (user != null)
            {
                await SignInAsync(user, model.RememberMe);
                return RedirectToLocal(returnUrl);
            }
            else
            {
                ModelState.AddModelError("", "帳號密碼不符，請確認是否輸入正確");
                return View(model);
            }

            //這不會計算為帳戶鎖定的登入失敗
            //若要啟用密碼失敗來觸發帳戶鎖定，請變更為 shouldLockout: true
            //var result = await SignInManager.PasswordSignInAsync(model.Email, model.Password, model.RememberMe, shouldLockout: false);
            //switch (result)
            //{
            //    case SignInStatus.Success:
            //        return RedirectToLocal(returnUrl);
            //    case SignInStatus.LockedOut:
            //        return View("Lockout");
            //    case SignInStatus.RequiresVerification:
            //        return RedirectToAction("SendCode", new { ReturnUrl = returnUrl, RememberMe = model.RememberMe });
            //    case SignInStatus.Failure:
            //    default:
            //        ModelState.AddModelError("", "登入嘗試失試。");
            //        return View(model);
            //}
        }

        [SessionExpireFilter]
        [CreateMenu]
        [Authorize]
        public ActionResult ChangePassWord()
        {
            string UserKey = User.GetUserKey();
            SysUserService userService = new SysUserService();
            SysUserViewModel objuser = userService.GetSingle(x => x.USER_KEY.Equals(UserKey));
            return View("_ChangePassWord", objuser);
        }

        [HttpPost]
        [SessionExpireFilter]
        [CreateMenu]
        [Authorize]
        public ActionResult ChangePassWord(string UserId, string OldPassword, string NewPassword, string ConfirmPassWord)
        {
            SysUserService userService = new SysUserService();
            Result InfoList = userService.ChangePassword(UserId, OldPassword, NewPassword, ConfirmPassWord);
            if (InfoList.InnerResults.Count > 0)
            {
                TempData["Restult"] = InfoList;
                string messageUrl = Url.Action("_MessageBox", "Account", new { Result = InfoList });
                return Json(new { success = false, target = string.Format("{0}{1}", "", "replacetarget"), messageUrl = messageUrl });
            }
            string UserKey = User.GetUserKey();
            SysUserViewModel Modifyuser = userService.GetSingle(x => x.USER_KEY.Equals(UserKey));
            return View("_ChangePassWord", Modifyuser);
        }

        public virtual PartialViewResult _MessageBox(IResult Result)
        {
            Result = TempData["Restult"] as Result;
            return PartialView(Result);
        }

        private ActionResult RedirectToLocal(string returnUrl)
        {
            if (Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }
            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult LogOff()
        {
            var ctx = Request.GetOwinContext();
            var authenticationManager = ctx.Authentication;
            authenticationManager.SignOut(DefaultAuthenticationTypes.ApplicationCookie);
            return RedirectToAction("Login", "Account", new { area = "Backend" });
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (_userManager != null)
                {
                    _userManager.Dispose();
                    _userManager = null;
                }

                if (_signInManager != null)
                {
                    _signInManager.Dispose();
                    _signInManager = null;
                }
            }

            base.Dispose(disposing);
        }
    }
}