using IP_Web.Models;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using Microsoft.AspNet.Identity.Owin;
using Microsoft.Owin;
using System.Threading.Tasks;

namespace IP_Web
{
    // Configure the application user manager used in this application. UserManager is defined in ASP.NET Identity and is used by the application.

    public class ApplicationUserManager : UserManager<ApplicationUser>
    {
        public ApplicationUserManager(IUserStore<ApplicationUser> store)
            : base(store)
        {
        }

        public static ApplicationUserManager Create(IdentityFactoryOptions<ApplicationUserManager> options, IOwinContext context)
        {
            var manager = new ApplicationUserManager(new UserStore<ApplicationUser>(context.Get<ApplicationDbContext>()));
            // Configure validation logic for usernames
            manager.UserValidator = new UserValidator<ApplicationUser>(manager)
            {
                AllowOnlyAlphanumericUserNames = false,
                RequireUniqueEmail = true
            };
            // Configure validation logic for passwords
            manager.PasswordValidator = new PasswordValidator
            {
                RequiredLength = 6,
                RequireNonLetterOrDigit = true,
                RequireDigit = true,
                RequireLowercase = true,
                RequireUppercase = true,
            };
            // Register two factor authentication providers. This application uses Phone and Emails as a step of receiving a code for verifying the user
            // You can write your own provider and plug in here.
            manager.RegisterTwoFactorProvider("PhoneCode", new PhoneNumberTokenProvider<ApplicationUser>
            {
                MessageFormat = "Your security code is: {0}"
            });
            manager.RegisterTwoFactorProvider("EmailCode", new EmailTokenProvider<ApplicationUser>
            {
                Subject = "Security Code",
                BodyFormat = "Your security code is: {0}"
            });
            manager.EmailService = new EmailService();
            manager.SmsService = new SmsService();
            var dataProtectionProvider = options.DataProtectionProvider;
            if (dataProtectionProvider != null)
            {
                manager.UserTokenProvider = new DataProtectorTokenProvider<ApplicationUser>(dataProtectionProvider.Create("ASP.NET Identity"));
            }
            return manager;
        }
    }

    public class EmailService : IIdentityMessageService
    {
        public Task SendAsync(IdentityMessage message)
        {
            // Plug in your email service here to send an email.
            return Task.FromResult(0);
        }
    }

    public class SmsService : IIdentityMessageService
    {
        public Task SendAsync(IdentityMessage message)
        {
            // Plug in your sms service here to send a text message.
            return Task.FromResult(0);
        }
    }

    public class IPUserManager : UserManager<IPUser>
    {
        public IPUserManager(IUserStore<IPUser> store)
            : base(store)
        {
        }

        public static IPUserManager Create()
        {
            var manager = new IPUserManager(new IPUserStore());
            return manager;
        }

        public override async Task<IPUser> FindAsync(string id, string password)
        {
            var user = await FindByIdAsync(id);
            if (user == null)
            {
                return null;
            }
            return await CheckPasswordAsync(user, password) ? user : null;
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

    //public class HeipSignInManager : SignInManager<HeipUser, string>
    //{
    //    public HeipSignInManager(HeipUserManager userManager, IAuthenticationManager authenticationManager)
    //        : base(userManager, authenticationManager)
    //    {
    //        userManager.PasswordHasher = new HeipPasswordHasher();
    //    }

    //    public static HeipSignInManager Create(IdentityFactoryOptions<HeipSignInManager> options, IOwinContext context)
    //    {
    //        return new HeipSignInManager(context.GetUserManager<HeipUserManager>(), context.Authentication);
    //    }

    //    private async Task<SignInStatus> SignInOrTwoFactor(HeipUser user, bool isPersistent)
    //    {
    //        var id = Convert.ToString(user.Id);

    //        if (UserManager.SupportsUserTwoFactor
    //            && await UserManager.GetTwoFactorEnabledAsync(user.Id)
    //            && (await UserManager.GetValidTwoFactorProvidersAsync(user.Id)).Count > 0
    //                && !await AuthenticationManager.TwoFactorBrowserRememberedAsync(id))
    //        {
    //            var identity = new ClaimsIdentity(
    //                DefaultAuthenticationTypes.TwoFactorCookie);

    //            identity.AddClaim(new Claim(ClaimTypes.NameIdentifier, id));

    //            AuthenticationManager.SignIn(identity);

    //            return SignInStatus.RequiresVerification;
    //        }
    //        await SignInAsync(user, isPersistent, false);
    //        return SignInStatus.Success;
    //    }

    //    public override async Task<SignInStatus> PasswordSignInAsync(
    //    string userid,
    //    string password,
    //    bool isPersistent,
    //    bool shouldLockout)
    //    {
    //        if (UserManager == null)
    //        {
    //            return SignInStatus.Failure;
    //        }

    //        var user = await UserManager.FindByIdAsync(userid);
    //        if (user == null)
    //        {
    //            return SignInStatus.Failure;
    //        }

    //        if (UserManager.SupportsUserLockout
    //            && await UserManager.IsLockedOutAsync(user.Id))
    //        {
    //            return SignInStatus.LockedOut;
    //        }

    //        if (await UserManager.CheckPasswordAsync(user, password))
    //        {
    //            return await SignInOrTwoFactor(user, isPersistent);
    //        }
    //        if (shouldLockout && UserManager.SupportsUserLockout)
    //        {
    //            // If lockout is requested, increment access failed count
    //            // which might lock out the user
    //            await UserManager.AccessFailedAsync(user.Id);
    //            if (await UserManager.IsLockedOutAsync(user.Id))
    //            {
    //                return SignInStatus.LockedOut;
    //            }
    //        }
    //        return SignInStatus.Failure;
    //    }

    //    public Task<bool> GetTwoFactorEnabledAsync(HeipUser user)
    //    {
    //        return Task.FromResult(false);
    //    }

    //    public Task SetTwoFactorEnabledAsync(HeipUser user, bool enabled)
    //    {
    //        throw new NotImplementedException();
    //    }

    //    public async static Task<HeipUser> FindAsync(string id, string password)
    //    {
    //        ProjectEntities db = new ProjectEntities();
    //        SYS_RPT_USER dbUser = await db.User.Where(p => p.USER_ID.Equals(id)).FirstOrDefaultAsync();
    //        HeipUser user = new HeipUser();
    //        user.USER_KEY = dbUser.USER_KEY;
    //        user.Id = dbUser.USER_ID;
    //        user.UserName = dbUser.USER_NAME;
    //        user.PasswordHash = dbUser.PASSWORD;
    //        user.SecurityStamp = Guid.NewGuid().ToString();
    //        string GroupKey = db.GroupList.Where(G => G.USER_KEY == user.USER_KEY).FirstOrDefault().USER_GROUP_KEY;
    //        user.GROUP_ID = db.UserGroup.Where(G => G.USER_GROUP_KEY == GroupKey).FirstOrDefault().USER_GROUP_ID;
    //        return user;
    //    }
    //}
}