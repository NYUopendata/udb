using AutoMapper;
using C1MvcQueryCheck.Models;
using IP_Web.DataAccess.IP;
using IP_Web.DataAccess.Repository.DbContextFactory;
using IP_Web.DataAccess.Repository.Interface;
using IP_Web.DataAccess.Repository.Repository;
using IP_Web.Domain.System;
using IP_Web.Extension.UI.MenuList;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using Microsoft.AspNet.Identity.Owin;
using Microsoft.Owin;
using Microsoft.Owin.Security;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace C1MvcQueryCheck
{
    public class EmailService : IIdentityMessageService
    {
        public Task SendAsync(IdentityMessage message)
        {
            // 將您的電子郵件服務外掛到這裡以傳送電子郵件。
            return Task.FromResult(0);
        }
    }

    public class SmsService : IIdentityMessageService
    {
        public Task SendAsync(IdentityMessage message)
        {
            // 將您的 SMS 服務外掛到這裡以傳送簡訊。
            return Task.FromResult(0);
        }
    }

    // 設定此應用程式中使用的應用程式使用者管理員。UserManager 在 ASP.NET Identity 中定義且由應用程式中使用。
    public class ApplicationUserManager : UserManager<ApplicationUser>
    {
        public ApplicationUserManager(IUserStore<ApplicationUser> store)
            : base(store)
        {
        }

        public static ApplicationUserManager Create(IdentityFactoryOptions<ApplicationUserManager> options, IOwinContext context)
        {
            var manager = new ApplicationUserManager((new UserStore<ApplicationUser>(context.Get<ApplicationDbContext>())));
            // 設定使用者名稱的驗證邏輯
            manager.UserValidator = new UserValidator<ApplicationUser>(manager)
            {
                AllowOnlyAlphanumericUserNames = false,
                RequireUniqueEmail = true
            };

            // 設定密碼的驗證邏輯
            manager.PasswordValidator = new PasswordValidator
            {
                RequiredLength = 6,
                RequireNonLetterOrDigit = true,
                RequireDigit = true,
                RequireLowercase = true,
                RequireUppercase = true,
            };

            // 設定使用者鎖定詳細資料
            manager.UserLockoutEnabledByDefault = true;
            manager.DefaultAccountLockoutTimeSpan = TimeSpan.FromMinutes(5);
            manager.MaxFailedAccessAttemptsBeforeLockout = 5;

            // 註冊雙因素驗證提供者。此應用程式使用手機和電子郵件接收驗證碼以驗證使用者
            // 您可以撰寫專屬提供者，並將它外掛到這裡。
            manager.RegisterTwoFactorProvider("電話代碼", new PhoneNumberTokenProvider<ApplicationUser>
            {
                MessageFormat = "您的安全碼為 {0}"
            });
            manager.RegisterTwoFactorProvider("電子郵件代碼", new EmailTokenProvider<ApplicationUser>
            {
                Subject = "安全碼",
                BodyFormat = "您的安全碼為 {0}"
            });
            manager.EmailService = new EmailService();
            manager.SmsService = new SmsService();
            var dataProtectionProvider = options.DataProtectionProvider;
            if (dataProtectionProvider != null)
            {
                manager.UserTokenProvider =
                    new DataProtectorTokenProvider<ApplicationUser>(dataProtectionProvider.Create("ASP.NET Identity"));
            }
            return manager;
        }
    }

    // 設定在此應用程式中使用的應用程式登入管理員。
    public class ApplicationSignInManager : SignInManager<ApplicationUser, string>
    {
        public ApplicationSignInManager(ApplicationUserManager userManager, IAuthenticationManager authenticationManager)
            : base(userManager, authenticationManager)
        {
        }

        public override Task<ClaimsIdentity> CreateUserIdentityAsync(ApplicationUser user)
        {
            return user.GenerateUserIdentityAsync((ApplicationUserManager)UserManager);
        }

        public static ApplicationSignInManager Create(IdentityFactoryOptions<ApplicationSignInManager> options, IOwinContext context)
        {
            return new ApplicationSignInManager(context.GetUserManager<ApplicationUserManager>(), context.Authentication);
        }

        public async Task<SignInStatus> CheckPasswordSignInAsync(string userName, string password, bool isPersistent, bool shouldLockout)
        {
            //var userTable = ContextManager.GetObjectSet(new SYS_B_USER(), typeof(SYS_B_USER).Name).Where(x => x.USER_ID.Equals(userName) && x.PASSWORD.Equals(password)).AsNoTracking().SingleOrDefaultAsync();
            SYS_B_USER user = await ContextManager.GetObjectSet(new SYS_B_USER(), typeof(SYS_B_USER).Name).Where(x => x.USER_ID.Equals(userName) && x.PASSWORD.Equals(password)).AsNoTracking().SingleOrDefaultAsync();
            if (user != null)
            {
                return SignInStatus.Success;
            }
            else
            {
                return SignInStatus.Failure;
            }
        }
    }

    public class HeipUserManager : UserManager<HeipUser>
    {
        public HeipUserManager(IUserStore<HeipUser> store)
            : base(store)
        {
        }

        public static HeipUserManager Create()
        {
            var manager = new HeipUserManager(new HeipUserStore());
            return manager;
        }
    }

    public class HeipPasswordHasher : IPasswordHasher
    {
        public string HashPassword(string password)
        {
            return password; //return password as is
        }

        public PasswordVerificationResult VerifyHashedPassword(string hashedPassword, string providedPassword)
        {
            if (hashedPassword.Equals(providedPassword))
            {
                return PasswordVerificationResult.Success;
            }
            return PasswordVerificationResult.Failed;
        }
    }

    public class HeipSignInManager : SignInManager<HeipUser, string>
    {
        public HeipSignInManager(HeipUserManager userManager, IAuthenticationManager authenticationManager)
            : base(userManager, authenticationManager)
        {
            userManager.PasswordHasher = new HeipPasswordHasher();
        }

        public static HeipSignInManager Create(IdentityFactoryOptions<HeipSignInManager> options, IOwinContext context)
        {
            return new HeipSignInManager(context.GetUserManager<HeipUserManager>(), context.Authentication);
        }

        private async Task<SignInStatus> SignInOrTwoFactor(HeipUser user, bool isPersistent)
        {
            var id = Convert.ToString(user.Id);

            if (UserManager.SupportsUserTwoFactor
                && await UserManager.GetTwoFactorEnabledAsync(user.Id)
                && (await UserManager.GetValidTwoFactorProvidersAsync(user.Id)).Count > 0
                    && !await AuthenticationManager.TwoFactorBrowserRememberedAsync(id))
            {
                var identity = new ClaimsIdentity(
                    DefaultAuthenticationTypes.TwoFactorCookie);

                identity.AddClaim(new Claim(ClaimTypes.NameIdentifier, id));

                AuthenticationManager.SignIn(identity);

                return SignInStatus.RequiresVerification;
            }
            await SignInAsync(user, isPersistent, false);
            return SignInStatus.Success;
        }

        public override async Task<SignInStatus> PasswordSignInAsync(
        string userid,
        string password,
        bool isPersistent,
        bool shouldLockout)
        {
            if (UserManager == null)
            {
                return SignInStatus.Failure;
            }

            var user = await UserManager.FindByIdAsync(userid);
            if (user == null)
            {
                return SignInStatus.Failure;
            }

            if (UserManager.SupportsUserLockout
                && await UserManager.IsLockedOutAsync(user.Id))
            {
                return SignInStatus.LockedOut;
            }

            if (await UserManager.CheckPasswordAsync(user, password))
            {
                return await SignInOrTwoFactor(user, isPersistent);
            }
            if (shouldLockout && UserManager.SupportsUserLockout)
            {
                // If lockout is requested, increment access failed count
                // which might lock out the user
                await UserManager.AccessFailedAsync(user.Id);
                if (await UserManager.IsLockedOutAsync(user.Id))
                {
                    return SignInStatus.LockedOut;
                }
            }
            return SignInStatus.Failure;
        }

        public Task<bool> GetTwoFactorEnabledAsync(HeipUser user)
        {
            return Task.FromResult(false);
        }

        public Task SetTwoFactorEnabledAsync(HeipUser user, bool enabled)
        {
            throw new NotImplementedException();
        }

        public async static Task<HeipUser> FindAsync(string id, string password)
        {
            
            SysUser sysUser = new SysUser();
            SysUserGroupMatch userGroupMatch = new SysUserGroupMatch();
            SysUserGroup userGroup = new SysUserGroup();
            SysUserGroupFunction userGroupFunction = new SysUserGroupFunction();
            SysFunction function = new SysFunction();

            var userData = await (from userTable in sysUser.GetQueryable().Where(x => x.ACTIVE.Equals("Y")).AsNoTracking()
                              join userGroupMatchTable in userGroupMatch.GetQueryable().Where(x => x.ACTIVE.Equals("Y")).AsNoTracking() on userTable.USER_KEY equals userGroupMatchTable.USER_KEY
                              join userGroupTable in userGroup.GetQueryable().Where(x => x.ACTIVE.Equals("Y")).AsNoTracking() on userGroupMatchTable.USER_GROUP_KEY equals userGroupTable.USER_GROUP_KEY
                             join userGroupFunctionTable in userGroupFunction.GetQueryable().Where(x => x.ACTIVE.Equals("Y")).AsNoTracking() on userGroupTable.USER_GROUP_KEY equals userGroupFunctionTable.USER_GROUP_KEY
                             join functionTable in function.GetQueryable().Where(x => x.ACTIVE.Equals("Y")).AsNoTracking() on userGroupFunctionTable.FUNCTION_KEY equals functionTable.FUNCTION_KEY
                                  where userTable.USER_ID.Equals(id) && userTable.PASSWORD.Equals(password)
                              select new UserFunction
                              {
                                  USER_KEY = userTable.USER_KEY,
                                  USER_ID = userTable.USER_ID,
                                  USER_NAME = userTable.USER_NAME,
                                  JOB_TITLE = userTable.JOB_TITLE,
                                  E_MAIL = userTable.E_MAIL,
                                  PASSWORD = userTable.PASSWORD,
                                  IP_ADR = userTable.IP_ADR,
                                  USER_GROUP_KEY = userGroupTable.USER_GROUP_KEY,
                                  USER_GROUP_ID = userGroupTable.USER_GROUP_ID,
                                  USER_GROUP_NAME = userGroupTable.USER_GROUP_NAME,
                                  FUNCTION_KEY= functionTable.FUNCTION_KEY,
                                  FUNCTION_ID = functionTable.FUNCTION_ID,
                                  FUNCTION_NAME = functionTable.FUNCTION_NAME,
                                  ROOT_TYPE = functionTable.ROOT_TYPE,
                                  FATHER_FUNCTION_KEY = functionTable.FATHER_FUNCTION_KEY,
                                  SUB_ITEM = functionTable.SUB_ITEM,
                                  CONTROLLER = functionTable.CONTROLLER,
                                  ACTION = functionTable.ACTION,
                                  SEQUENCE = functionTable.SEQUENCE
                              }).ToListAsync();


            //foreach (var item in userData)
            //{
            //    if(item.ROOT_TYPE.Equals("Root") && item.FATHER_FUNCTION_KEY.Equals("N"))
            //    {
            //        menuList.MenuItem.Text = item.FUNCTION_NAME;
            //        menuList.MenuItem.Role = item.USER_GROUP_ID;
            //        menuList.MenuItem.ControllerName = item.CONTROLLER;
            //        menuList.MenuItem.ActionName = item.ACTION;
            //        if(userData.Where(x=>x.FATHER_FUNCTION_KEY.Equals(item.FUNCTION_KEY)).Count()>0)
            //        {
            //            foreach(var subitem in userData.Where(x => x.FATHER_FUNCTION_KEY.Equals(item.FUNCTION_KEY)))
            //            {
            //                MvcMenuItem Menuitem = new MvcMenuItem();
            //                Menuitem.Text = item.FUNCTION_NAME;
            //                Menuitem.Role = item.USER_GROUP_ID;
            //                Menuitem.ControllerName = item.CONTROLLER;
            //                Menuitem.ActionName = item.ACTION;
            //            }

            //        }
            //    }

            //}
            
            HeipUser user;
            if (userData.Count>0)
            {
                user = new HeipUser();
                user.USER_KEY = userData.FirstOrDefault().USER_KEY;
                user.Id = userData.FirstOrDefault().USER_ID;
                user.UserName = userData.FirstOrDefault().USER_NAME;
                user.PasswordHash = userData.FirstOrDefault().PASSWORD;
                user.SecurityStamp = Guid.NewGuid().ToString();
                user.GROUP_ID = userData.FirstOrDefault().USER_GROUP_ID;
                return user;
            }
            else
                return null;
        }

        public static List<MenuList> CreatMenu(List<UserFunction> functionList)
        {
            
            List<UserFunction> queryList = functionList;
            List<MenuList> menuList = new List<MenuList>();
            foreach (var item in functionList.Where(x=>x.ROOT_TYPE.Equals("Root")&& x.FATHER_FUNCTION_KEY.Equals("N")).OrderBy(x=>x.SEQUENCE))
            {
                MenuList rootItem = new MenuList();
                rootItem.MenuItem = CreateMenuItem(item, queryList.Where(x=>x.FATHER_FUNCTION_KEY !="N").OrderBy(x => x.SEQUENCE).ToList());
                menuList.Add(rootItem);
            }
            return menuList;
        }

        private static MvcMenuItem CreateMenuItem(UserFunction item, List<UserFunction> functionList)
        {
            MvcMenuItem menu = new MvcMenuItem();
            menu.Text = item.FUNCTION_NAME;
            menu.Role = item.USER_GROUP_ID;
            menu.ControllerName = item.CONTROLLER;
            menu.ActionName = item.ACTION;
            IEnumerable<UserFunction> subItemList = functionList.Where(x => x.FATHER_FUNCTION_KEY.Equals(item.FUNCTION_KEY)).OrderBy(x=>x.SEQUENCE);
            if (subItemList.Count() > 0)
            {
                foreach(var subitem in subItemList)
                {
                    menu.ChildList.Add(CreateMenuItem(subitem, functionList));
                }
            }
            return menu;
        }

        public class UserFunction
        {
            public string USER_KEY { get; set; }

            public string USER_ID { get; set; }

            public string USER_NAME { get; set; }

            public string JOB_TITLE { get; set; }

            public string E_MAIL { get; set; }

            public string PASSWORD { get; set; }

            public string IP_ADR { get; set; }

            public string USER_GROUP_KEY { get; set; }

            public string USER_GROUP_ID { get; set; }
            public string USER_GROUP_NAME { get; set; }

            public string FUNCTION_KEY { get; set; }

            public string FUNCTION_ID { get; set; }

            public string FUNCTION_NAME { get; set; }

            public string ROOT_TYPE { get; set; }
            public string FATHER_FUNCTION_KEY { get; set; }

            public string SUB_ITEM { get; set; }

            public string CONTROLLER { get; set; }

            public string ACTION { get; set; }

            public int? SEQUENCE { get; set; }

        }
    }
}