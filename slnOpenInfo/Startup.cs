using Antlr.Runtime.Misc;
using OpenData.Models;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.Owin;
using Microsoft.Owin;
using Microsoft.Owin.Security;
using Microsoft.Owin.Security.Cookies;
using Owin;
using System;

[assembly: OwinStartupAttribute(typeof(OpenData.Startup))]
namespace OpenData
{
    public partial class Startup
    {
        //public static Func<UserManager<HeipUser>> UserManagerFactory { get; private set; }

        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);
            //app.CreatePerOwinContext<ApplicationUserManager>(ApplicationUserManager.Create);
            //app.CreatePerOwinContext<ApplicationSignInManager>(ApplicationSignInManager.Create);

            //// Add our custom managers
            //app.CreatePerOwinContext<HeipUserManager>(HeipUserManager.Create);
            //app.CreatePerOwinContext<HeipSignInManager>(HeipSignInManager.Create);
            //app.UseExternalSignInCookie(DefaultAuthenticationTypes.ExternalCookie);
            //app.UseCookieAuthentication(new CookieAuthenticationOptions
            //{

            //    AuthenticationType = DefaultAuthenticationTypes.ApplicationCookie,
            //    LoginPath = new PathString("/AcCount/Login"),
            //    LogoutPath = new PathString("/AcCount/Logout"),
            //    AuthenticationMode = AuthenticationMode.Passive,
            //    Provider = new CookieAuthenticationProvider
            //    {
            //        OnValidateIdentity = SecurityStampValidator.OnValidateIdentity<HeipUserManager, HeipUser>(
            //         validateInterval: TimeSpan.FromMinutes(1),
            //         regenerateIdentity: (manager, user) => user.GenerateUserIdentityAsync(manager)),

            //        //**** This what I did ***//
            //        OnException = (context =>
            //        {
            //            throw context.Exception;
            //        })
            //    }
            //});
            //app.SetDefaultSignInAsAuthenticationType("External");
            //app.UseCookieAuthentication(new CookieAuthenticationOptions
            //{
            //    AuthenticationType = "External",
            //    AuthenticationMode = AuthenticationMode.Passive,
            //    CookieName = CookieAuthenticationDefaults.CookiePrefix + "External",
            //    ExpireTimeSpan = TimeSpan.FromMinutes(0.1),
            //});
        }
    }
}
