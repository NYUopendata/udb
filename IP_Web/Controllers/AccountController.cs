using IP_Web.Models;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;
using System.Web.Security;
using System.Xml.Linq;

namespace IP_Web.Controllers
{
    [MyRequireSsl]
    [SwitchSsl(Redirect = true, Mode = SwitchSsl.Protocol.https)]
    public class AccountController : BaseController
    {
        private IAuthenticator authenticator;
        public IFormsAuthenticationService FormsService { get; set; }
        public IMembershipService MembershipService { get; set; }

        public AccountController()
        {
            ViewData["SiteTitle"] = SiteBase.HEIP;
        }

        protected override void Initialize(RequestContext requestContext)
        {
            if (FormsService == null) { FormsService = new FormsAuthenticationService(); }
            if (MembershipService == null) { MembershipService = new AccountMembershipService(); }

            base.Initialize(requestContext);
        }

        // **************************************
        // URL: /Account/LogOn
        // **************************************
        [AllowAnonymous]
        [Throttle(TimeUnit = TimeUnit.Minute, Count = 10)]
        //[Throttle(TimeUnit = TimeUnit.Hour, Count = 20)]
        //[Throttle(TimeUnit = TimeUnit.Day, Count = 100)]        
        public ActionResult Login(string returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        [HttpPost]
        [Throttle(TimeUnit = TimeUnit.Minute, Count = 10)]
        //[Throttle(TimeUnit = TimeUnit.Hour, Count = 20)]
        //[Throttle(TimeUnit = TimeUnit.Day, Count = 100)]
        [ValidateAntiForgeryToken]
        public ActionResult Login(LoginViewModel model, string returnUrl)
        {
            uUser u = new uUser();
            model.AccountID = ReplaceName(model.AccountID);

            RptUser obj = u.GetUserObjByUserName(model.AccountID);
            //if (ModelState.IsValid)
            //{
            //    if (MembershipService.ValidateUser(model.AccountID, model.Password))
            //    {
            //        FormsService.SignIn(obj.USER_NAME, model.RememberMe);
            //        if (Url.IsLocalUrl(returnUrl))
            //        {
            //            return Redirect(returnUrl);
            //        }
            //        else
            //        {
            //            return RedirectToAction("HEIPindex", "Home");
            //        }
            //    }
            //    else
            //    {
            //        ModelState.AddModelError("", "帳號密碼輸入錯誤");
            //    }
            //}
            if (ModelState.IsValid)
            {                
                if (MembershipService.ValidateUser(model.AccountID, model.Password))
                {
                    string remoteIpAddress = Request.UserHostAddress;
                    if (!string.IsNullOrEmpty(obj.IP_ADR))
                    {
                        if (IPAddress.ValidateIPAddress(remoteIpAddress))
                        {
                            bool Include = false;
                            ArrayList Regionlist = new ArrayList();
                            Regionlist.Add(IPRegion);
                            Regionlist.Add(IPRegion1);
                            Regionlist.Add(IPRegion2);
                            foreach (string[] Regions in Regionlist)
                            {
                                Include = IPAddress.IsInclude(Regions, remoteIpAddress);
                                if (Include)
                                    break;
                            }
                            if (!Include)
                            {
                                ModelState.AddModelError("", "您所在的電腦無法登入");
                                ViewData["Message"] = "您所在的電腦無法登入";
                                //model.EduPosts = GetPosts();
                                //model.Notice = GetNotice();

                                //記錄登入情形
                                SigninLog(model.AccountID, "登入失敗");

                                return View(model);
                            }
                        }
                        else
                        {
                        }
                    }
                    UserData Currentdata = new UserData(obj.USER_ID, obj.USER_NAME, obj.E_MAIL, obj.USER_GROUP_NAME);
                    UPrincipal currentUser = new UPrincipal(obj.USER_NAME, Currentdata);

                    FormsAuthenticationTicket authTicket = new FormsAuthenticationTicket(
                             1,
                             obj.USER_NAME,
                             DateTime.Now,
                             DateTime.Now.AddMinutes(60),
                             false,
                             Currentdata.ToString());

                    string encTicket = FormsAuthentication.Encrypt(authTicket);
                    HttpCookie faCookie = new HttpCookie(FormsAuthentication.FormsCookieName, encTicket);

                    //清除cookies
                    if (Request.Cookies["ASP.NET_SessionId"] != null)
                    {
                        HttpCookie hc = Request.Cookies["ASP.NET_SessionId"];
                        hc.Expires = DateTime.Now.AddDays(-1);
                        Response.AppendCookie(hc);
                    }

                    Response.Cookies.Add(faCookie);
                    //記錄登入情形
                    SigninLog(model.AccountID, "登入成功");

                    if (obj.FIRST_TIME == "Y")
                        return RedirectToAction("ChangePassword", "Account");
                    else
                        return RedirectToAction("HEIPindex", "Home");
                }
                else
                {
                    ModelState.AddModelError("", "帳號密碼輸入錯誤");
                    ViewData["Message"] = "帳號密碼輸入錯誤";
                    //記錄登入情形
                    SigninLog(model.AccountID, "登入失敗");
                }
            }
            // If we got this far, something failed, redisplay form
            //return View("HEIPindex");
            return RedirectToAction("HEIPindex", "Home");
        }

        // **************************************
        // URL: /Account/LogOff
        // **************************************

        public ActionResult LogOff()
        {
            FormsService.SignOut();
            Response.Cookies.Clear();

            return RedirectToAction("Login", "Account");
        }

        // **************************************
        // URL: /Account/Register
        // **************************************

        public ActionResult Register()
        {
            ViewBag.PasswordLength = MembershipService.MinPasswordLength;
            return View();
        }

        [HttpPost]
        public ActionResult Register(RegisterModel model)
        {
            if (ModelState.IsValid)
            {
                // Attempt to register the user
                MembershipCreateStatus createStatus = MembershipService.CreateUser(model.UserName, model.Password, model.Email);

                if (createStatus == MembershipCreateStatus.Success)
                {
                    FormsService.SignIn(model.UserName, false /* createPersistentCookie */);
                    return RedirectToAction("HEIPindex", "Home");
                }
                else
                {
                    ModelState.AddModelError("", AccountValidation.ErrorCodeToString(createStatus));
                }
            }

            // If we got this far, something failed, redisplay form
            ViewBag.PasswordLength = MembershipService.MinPasswordLength;
            return View(model);
        }

        // **************************************
        // URL: /Account/ChangePassword
        // **************************************

        [Authorize]
        [CreateUserExist]
        [Throttle(TimeUnit = TimeUnit.Minute, Count = 10)]
        public ActionResult ChangePassword()
        {
            //ViewBag.PasswordLength = MembershipService.MinPasswordLength;
            return View();
        }

        public string CheckOldPwd(string UPwp)
        {
            string UserID = User.UserData.ID;
            string strSql = string.Format(@"SELECT PASSWORD FROM SYS_RPT_USER WHERE USER_ID = '{0}'", UserID);
            DataTable ds = Client.ActiveucClient.GetDataReader(strSql, "ConfirmUserID");
            var DPwd = ds.Rows[0].ItemArray[0];
            if (UPwp == DPwd.ToString())
            {
                return "";
            }
            else
                return "舊密碼錯誤";
        }

        public string CheckOldEmail(string UEmail)
        {
            string UserID = User.UserData.ID;
            string strSql = string.Format(@"SELECT E_MAIL FROM SYS_RPT_USER WHERE USER_ID = '{0}'", UserID);
            DataTable ds = Client.ActiveucClient.GetDataReader(strSql, "ConfirmUserEmail");
            var DEmail = ds.Rows[0].ItemArray[0];
            if (UEmail == DEmail.ToString())
            {
                return "";
            }
            else
                return "信箱錯誤";
        }

        public string ChangeOldPwd(string UPwp, string UEmail)
        {
            string UserID = User.UserData.ID;
            string strSql = string.Format(@"UPDATE SYS_RPT_USER SET PASSWORD = '{0}',FIRST_TIME='N' WHERE USER_ID = '{1}' ", UPwp, UserID);

            Client.ActiveucClient.SQLExec(strSql);
            return "資料修改成功";
        }

        //忘記密碼
        //[CreateUserExist]
        public ActionResult ReCoverPassword()
        {
            return View();
        }

        public string CheckUser(string UUser)
        {
            UUser = ReplaceName(UUser);
            string strSql = string.Format(@"SELECT USER_ID FROM SYS_RPT_USER WHERE USER_ID = '{0}'", UUser);
            DataTable ds = Client.ActiveucClient.GetDataReader(strSql, "ConfirmUser");
            if (ds.Rows.Count != 0)
            {
                var User = ds.Rows[0].ItemArray[0];
                if (UUser == User.ToString())
                {
                    return "";
                }
                else
                    return "帳號錯誤";
            }
            else
                return "帳號錯誤";
        }

        public string CheckEmail(string UEmail, string UUser)
        {
            UUser = ReplaceName(UUser);
            string strSql = string.Format(@"SELECT E_MAIL FROM SYS_RPT_USER WHERE USER_ID = '{0}'", UUser);
            DataTable ds = Client.ActiveucClient.GetDataReader(strSql, "ConfirmUserEmail");
            var DEmail = ds.Rows[0].ItemArray[0];
            if (UEmail == DEmail.ToString())
            {
                return "";
            }
            else
                return "信箱錯誤";
        }

        public string GetNewPwd(string UUser, string UEmail)
        {
            string newPwd = string.Empty;
            RandomPassword PassWord = new RandomPassword();
            newPwd = PassWord.GetRandomPassword(8);
            string strSql = string.Format(@"UPDATE SYS_RPT_USER SET PASSWORD = '" + newPwd + "',FIRST_TIME='N' WHERE USER_ID = '{0}' AND E_MAIL = '{1}'", UUser, UEmail);
            string User = string.Format(@"SELECT * FROM SYS_RPT_USER WHERE USER_ID = '{0}'", UUser);
            DataTable ds = Client.ActiveucClient.GetDataReader(User, "User");
            Client.ActiveucClient.SQLExec(strSql);
            ContactUs view = new ContactUs();
            view.Name = ds.Rows[0]["USER_NAME"].ToString().Substring(1, 2);
            view.JobTitle = ds.Rows[0]["USER_NAME"].ToString().Substring(0, 1) + ds.Rows[0]["JOB_TITLE"].ToString();
            view.Subject = "如何重設你的高等教育校務資訊整合平台密碼";
            view.Account = UUser;
            view.PassWord = newPwd;
            view.Email = UEmail;
            string ErrorMessage = string.Empty;
            try
            {
                INotificationService notificationService = new EmailNotificationService(new EmailNotification(view));
                ErrorMessage =notificationService.Send("Reg");
                //return ErrorMessage;
                //return "密碼寄出成功";
            }
            catch (NotificationException ex)
            {
                
                //return "密碼寄出失敗(錯誤訊息：" + ex.StackTrace + ", " + ex.InnerException + ")";
            }
            return ErrorMessage;
        }

        //[Authorize]
        //[HttpPost]
        //public ActionResult ChangePassword(ChangePasswordModel model)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        if (MembershipService.ChangePassword(User.Identity.Name, model.OldPassword, model.NewPassword))
        //        {
        //            return RedirectToAction("ChangePasswordSuccess");
        //        }
        //        else
        //        {
        //            ModelState.AddModelError("", "The current password is incorrect or the new password is invalid.");
        //        }
        //    }

        //    // If we got this far, something failed, redisplay form
        //    ViewBag.PasswordLength = MembershipService.MinPasswordLength;
        //    return View(model);
        //}

        // **************************************
        // URL: /Account/ChangePasswordSuccess
        // **************************************

        //public ActionResult ChangePasswordSuccess()
        //{
        //    return View();
        //}
        public IEnumerable<RssFeedItemModel> GetPosts()
        {
            List<RssFeedItemModel> rssList = new List<RssFeedItemModel>();

            //int RssCount = 5 - rssList.Count;
            try
            {
                XDocument feedXml = XDocument.Load("http://www.edu.tw/rss_news.aspx");
                IEnumerable<XElement> elements = feedXml.Descendants("item").Skip(0).Take(100);
                foreach (XElement element in elements)
                {
                    RssFeedItemModel Rss = new RssFeedItemModel();
                    Rss.Type = "[最新消息]";
                    Rss.title = string.Format(@"{0}", element.Element("title").Value);
                    Rss.link = element.Element("link").Value;
                    Rss.pubDate = DateTime.Parse(element.Element("pubDate").Value).ToString("yyyy/MM/dd");
                    rssList.Add(Rss);
                }
            }
            catch (Exception ex)
            {
            }
            var OrderBy = rssList.AsQueryable(); ;
            OrderBy = (from x in OrderBy orderby x.pubDate descending select x);
            OrderBy = OrderBy.Skip(0).Take(10);
            rssList = OrderBy.ToList();
            return rssList;
        }

        public IEnumerable<RssFeedItemModel> GetNotice()
        {
            List<RssFeedItemModel> NoticeList = new List<RssFeedItemModel>();
            string Sql = @"
SELECT CONVERT(VARCHAR(10) , TRX_DATE, 111 ) AS TRX_DATE
,NOTICE_KEY,NOTICE_SERIAL_KEY,
NOTICE_TITLE,NOTICE_CONTENT
,NOTICE_GROUP,ACTIVE
,TRX_USER_KEY
,TRX_USER_SERIAL_KEY
 FROM SYS_NOTICE_BORAD
WHERE ACTIVE='Y'";
            DataTable dt = Client.ActiveucClient.GetDataReader(Sql, "");
            List<Notice> noticeList = QueryModelHelper<Notice>.GetModel(new Notice(), dt);
            IEnumerable<Notice> notices = noticeList;
            foreach (Notice n in notices)
            {
                RssFeedItemModel Rss = new RssFeedItemModel();
                Rss.Type = "[系統公告]";
                Rss.title = string.Format(@"{0}", n.NOTICE_TITLE);
                Rss.link = n.NOTICE_KEY;
                Rss.pubDate = DateTime.Parse(n.TRX_DATE).ToString("yyyy/MM/dd");
                NoticeList.Add(Rss);
            }
            var OrderBy = NoticeList.AsQueryable(); ;
            OrderBy = (from x in OrderBy orderby x.pubDate descending select x);
            OrderBy = OrderBy.Skip(0).Take(25);
            NoticeList = OrderBy.ToList();
            return NoticeList;
        }

        public ActionResult FileDownload(string FileName)
        {
            return new ExcelResult { Path = "FileDownload\\register.doc", FileName = "register.doc" };
        }

        public ActionResult Signin()
        {
            LogOnModel model = new LogOnModel();
            model.EduPosts = GetPosts();
            model.Notice = GetNotice();
            return View(model);
        }

        private string[] IPRegion = { "140.125.0.0", "140.125.255.255" };
        private string[] IPRegion1 = { "140.111.0.0", "140.111.255.255" };
        private string[] IPRegion2 = { "127.0.0.1", "127.0.0.1" };

        //[HttpPost]
        [Throttle(TimeUnit = TimeUnit.Minute, Count = 10)]
        [Throttle(TimeUnit = TimeUnit.Hour, Count = 20)]
        [Throttle(TimeUnit = TimeUnit.Day, Count = 100)]
        [HttpPost, ActionName("Signin")]
        //[RequireHttps, HttpPost, ValidateAntiForgeryToken(), ActionName("Signin")]
        //[ValidateAntiForgeryToken(Salt = "heipuser_Yuntech_AC105_heip5375")]
        //暫不使用
        public ActionResult Signin(LogOnModel model, string returnUrl)
        {
            uUser u = new uUser();
            //防堵sql inj
            model.UserName = ReplaceName(model.UserName);
            RptUser obj = u.GetUserObjByUserName(model.UserName);

            if (ModelState.IsValid)
            {
                if (MembershipService.ValidateUser(model.UserName, model.Password))
                {
                    string remoteIpAddress = Request.UserHostAddress;
                    if (!string.IsNullOrEmpty(obj.IP_ADR))
                    {
                        if (IPAddress.ValidateIPAddress(remoteIpAddress))
                        {
                            bool Include = false;
                            ArrayList Regionlist = new ArrayList();
                            Regionlist.Add(IPRegion);
                            Regionlist.Add(IPRegion1);
                            Regionlist.Add(IPRegion2);
                            foreach (string[] Regions in Regionlist)
                            {
                                Include = IPAddress.IsInclude(Regions, remoteIpAddress);
                                if (Include)
                                    break;
                            }
                            if (!Include)
                            {
                                ModelState.AddModelError("", "您所在的電腦無法登入");
                                ViewData["Message"] = "您所在的電腦無法登入";
                                model.EduPosts = GetPosts();
                                model.Notice = GetNotice();

                                //記錄登入情形
                                SigninLog(model.UserName, "登入失敗");

                                return View(model);
                            }
                        }
                        else
                        {
                        }
                    }
                    UserData Currentdata = new UserData(obj.USER_ID, obj.USER_NAME, obj.E_MAIL, obj.USER_GROUP_NAME);
                    UPrincipal currentUser = new UPrincipal(obj.USER_NAME, Currentdata);

                    FormsAuthenticationTicket authTicket = new FormsAuthenticationTicket(
                             1,
                             obj.USER_NAME,
                             DateTime.Now,
                             DateTime.Now.AddMinutes(60),
                             false,
                             Currentdata.ToString());

                    string encTicket = FormsAuthentication.Encrypt(authTicket);
                    HttpCookie faCookie = new HttpCookie(FormsAuthentication.FormsCookieName, encTicket);
                    Response.Cookies.Add(faCookie);

                    //記錄登入情形
                    SigninLog(model.UserName, "登入成功");

                    if (obj.FIRST_TIME == "Y")
                        return RedirectToAction("ChangePassword", "Account");
                    else
                        return RedirectToAction("HEIPindex", "Home");
                }
                else
                {
                    ModelState.AddModelError("", "帳號密碼輸入錯誤");
                    ViewData["Message"] = "帳號密碼輸入錯誤";
                    //記錄登入情形
                    SigninLog(model.UserName, "登入失敗");
                }
            }
            model.EduPosts = GetPosts();
            model.Notice = GetNotice();
            // If we got this far, something failed, redisplay form
            return View(model);
        }

        private void SigninLog(string UserID, string RptName)
        {
            ConnDB objConn = new ConnDB();
            string Download_Key = objConn.GetKey("SEQ_RPT");
            string strSql = string.Format(@"INSERT INTO SYS_DOWNLOAD_LOG (DOWNLOAD_LOG_KEY, DOWNLOAD_LOG_SERIAL_KEY, USER_ID, IP_ADR, RPT_NAME, ACTIVE, TRX_DATE, TRX_USER_KEY, TRX_USER_SERIAL_KEY)
                                                                 VALUES ('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}')", Download_Key, 1, UserID, Request.UserHostAddress, RptName, "Y", DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), "AP", 1);
            Client.ActiveucClient.SQLExec(strSql);
        }

        public bool CheckUserRegistered(string UserID)
        {
            UserID = ReplaceName(UserID);
            string Registered = string.Empty;
            string Sql = string.Format(@"SELECT * FROM SYS_RPT_USER WHERE USER_ID='{0}'", UserID);
            DataTable dt = Client.ActiveucClient.GetDataReader(Sql, "");
            if (dt.Rows.Count > 0)
                Registered = dt.Rows[0]["FIRST_TIME"].ToString();
            if (Registered == "Y")
                return true;
            else
                return false;
        }

        [HttpPost]
        public ActionResult GetNotice(string key)
        {
            DataTable dt = Client.ActiveucClient.GetDataReader("SELECT NOTICE_KEY,NOTICE_TITLE,NOTICE_CONTENT,CUSTOM_CONTENT FROM SYS_NOTICE_BORAD");
            IQueryable<NOTICE_BORAD> dtAsLinq = QueryModelHelper<NOTICE_BORAD>.GetQueryable(new NOTICE_BORAD(), dt);

            var getNews = from news in dtAsLinq
                          where news.NOTICE_KEY == key
                          select news;

            dt = getNews.AsDataTable();

            RssFeedItemModel obj = new RssFeedItemModel();

            if (dt.Rows.Count > 0)
            {
                obj.title = dt.Rows[0]["NOTICE_TITLE"].ToString();
                obj.comments = dt.Rows[0]["NOTICE_CONTENT"].ToString();
                obj.CustomContent = dt.Rows[0]["CUSTOM_CONTENT"].ToString();
            }
            if (Request.IsAjaxRequest())
            {
                return PartialView("GetNotice", obj);
            }

            return View();
        }

        //預防SQL Injection
        private string ReplaceName(string param)
        {
            if (param != null)
            {
                param = param.Replace("'", "''");
                param = param.Replace("--", "''");
                param = param.Replace("=", "''");
                param = param.ToString().ToLower().Replace("and", "''");
            }

            return param;
        }
    }

    public class CheckSessionFilterAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            HttpContext httpcontext = HttpContext.Current;
            // 確認目前要求的HttpSessionState
            if (httpcontext.Session != null)
            {
                //確認Session是否為新建立
                if (httpcontext.Session.IsNewSession)
                {
                    //確認是否已存在cookies
                    String sessioncookie = httpcontext.Request.Headers["Cookie"];
                    if (sessioncookie == null)
                        Logon(filterContext);
                    if ((sessioncookie != null) && (sessioncookie.IndexOf("ASP.NET_SessionId") >= 0))
                    {
                        Logon(filterContext);
                    }
                }
            }
            base.OnActionExecuting(filterContext);
        }

        private void Logon(ActionExecutingContext filterContext)
        {
            RouteValueDictionary dictionary = new RouteValueDictionary
                (new
                {
                    controller = "Account",
                    action = "Login",
                    returnUrl = filterContext.HttpContext.Request.RawUrl
                });
            filterContext.Result = new RedirectResult("http://heip.moe.edu.tw/");
        }
    }

    public class CreateUserExist : ActionFilterAttribute
    {
        public CreateUserExist()
        {
        }

        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            if (filterContext.Controller is BaseController)
            {
                var b = filterContext.Controller as BaseController;
                UPrincipal User = b.User as UPrincipal;
                if (User == null)
                {
                    FormsAuthentication.SignOut();
                    //Session.RemoveAll();
                    //// 建立一個同名的 Cookie 來覆蓋原本的 Cookie
                    //HttpCookie cookie1 = new HttpCookie(FormsAuthentication.FormsCookieName, "");
                    //cookie1.Expires = DateTime.Now.AddYears(-1);
                    //Response.Cookies.Add(cookie1);
                    //HttpCookie cookie2 = new HttpCookie("ASP.NET_SessionId", "");
                    //cookie2.Expires = DateTime.Now.AddYears(-1);
                    //Response.Cookies.Add(cookie2);
                    filterContext.Result = new RedirectResult("http://heip.moe.edu.tw/");
                }
            }
            base.OnActionExecuting(filterContext);
        }
    }
}