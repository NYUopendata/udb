using IP_Web.DataAccess;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using System;
using System.Data.Entity;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace IP_Web.Models
{
    // You can add profile data for the user by adding more properties to your ApplicationUser class, please visit http://go.microsoft.com/fwlink/?LinkID=317594 to learn more.
    public class ApplicationUser : IdentityUser
    {
        public async Task<ClaimsIdentity> GenerateUserIdentityAsync(UserManager<ApplicationUser> manager)
        {
            // Note the authenticationType must match the one defined in CookieAuthenticationOptions.AuthenticationType
            var userIdentity = await manager.CreateIdentityAsync(this, DefaultAuthenticationTypes.ApplicationCookie);
            // Add custom user claims here
            return userIdentity;
        }
    }

    public class ApplicationDbContext : IdentityDbContext<IPUser>
    {
        public ApplicationDbContext()
            : base("IPEntities", throwIfV1Schema: false)
        {
        }

        public static ApplicationDbContext Create()
        {
            return new ApplicationDbContext();
        }

        public DbSet<SYS_RPT_USER> User { get; set; }
    }

    public class IPUser : IdentityUser
    {
        public string USER_NAME { get; set; }
        public string GROUP_ID { get; set; }
        public string USER_KEY { get; set; }

        public async Task<ClaimsIdentity> GenerateUserIdentityAsync(UserManager<IPUser> manager)
        {
            // Note the authenticationType must match the one
            // defined in CookieAuthenticationOptions.AuthenticationType
            var userIdentity =
                await manager.CreateIdentityAsync(this,
                    DefaultAuthenticationTypes.ApplicationCookie);
            // Add custom user claims here
            userIdentity.AddClaim(new Claim(Id, USER_KEY));
            //userIdentity.AddClaim(new Claim("EmployeeId", "My employee id"));
            return userIdentity;
        }
    }

    public class IPUserStore : IUserStore<IPUser>, IUserPasswordStore<IPUser>, IUserSecurityStampStore<IPUser>
    {
        private readonly IPEntities db;
        private UserStore<IdentityUser> userStore = new UserStore<IdentityUser>(new ApplicationDbContext());

        public IPUserStore()
        {
            db = new IPEntities();
        }

        public void Dispose()
        {
            this.db.Dispose();
        }

        public Task CreateAsync(IPUser user)
        {
            // TODO
            throw new NotImplementedException();
        }

        public Task UpdateAsync(IPUser user)
        {
            // TODO
            SYS_RPT_USER person = db.SYS_RPT_USER
                        .Where(p => p.USER_ID == user.Id)
                        .SingleOrDefault();
            person.PASSWORD = user.PasswordHash;
            db.Entry(person).State = EntityState.Modified;
            db.SaveChanges();

            return Task.FromResult(true);
        }

        public Task DeleteAsync(IPUser user)
        {
            // TODO
            throw new NotImplementedException();
        }

        public async Task<IPUser> FindByIdAsync(string USER_ID)
        {
            var context = userStore.Context as ApplicationDbContext;

            SYS_RPT_USER dbUser = await context.User.Where(u => u.USER_ID.ToLower() == USER_ID.ToLower()).FirstOrDefaultAsync();
            //SYS_RPT_USER dbUser = await db.User.Where(p => p.USER_ID.Equals(USER_ID)).FirstOrDefaultAsync();
            IPUser user = new IPUser(); ;
            user.Id = dbUser.USER_ID;
            user.UserName = dbUser.USER_NAME;
            user.PasswordHash = dbUser.PASSWORD;
            user.SecurityStamp = Guid.NewGuid().ToString();
            return user;
        }

        public async Task<IPUser> FindByNameAsync(string USER_NAME)
        {
            var context = userStore.Context as ApplicationDbContext;

            SYS_RPT_USER dbUser = await context.User.Where(u => u.USER_ID.ToLower() == USER_NAME.ToLower()).FirstOrDefaultAsync();
            //SYS_RPT_USER dbUser = await db.User.Where(c => c.USER_ID == USER_NAME).FirstOrDefaultAsync();
            IPUser user = new IPUser(); ;
            if (dbUser != null)
            {
                user.Id = dbUser.USER_ID;
                user.UserName = dbUser.USER_NAME;
                user.PasswordHash = dbUser.PASSWORD;
                user.SecurityStamp = Guid.NewGuid().ToString();
                return user;
            }
            return user;
        }

        public Task<string> GetPasswordHashAsync(IPUser user)
        {
            var identityUser = ToIdentityUser(user);
            var task = userStore.GetPasswordHashAsync(identityUser);
            SetApplicationUser(user, identityUser);
            return task;
        }

        public Task<bool> HasPasswordAsync(IPUser user)
        {
            var identityUser = ToIdentityUser(user);
            var task = userStore.HasPasswordAsync(identityUser);
            SetApplicationUser(user, identityUser);
            return task;
        }

        public Task SetPasswordHashAsync(IPUser user, string passwordHash)
        {
            var identityUser = ToIdentityUser(user);
            var task = userStore.SetPasswordHashAsync(identityUser, passwordHash);
            SetApplicationUser(user, identityUser);
            return task;
        }

        public Task<string> GetSecurityStampAsync(IPUser user)
        {
            var identityUser = ToIdentityUser(user);
            var task = userStore.GetSecurityStampAsync(identityUser);
            SetApplicationUser(user, identityUser);
            return task;
        }

        public Task SetSecurityStampAsync(IPUser user, string stamp)
        {
            var identityUser = ToIdentityUser(user);
            var task = userStore.SetSecurityStampAsync(identityUser, stamp);
            SetApplicationUser(user, identityUser);
            return task;
        }

        private static void SetApplicationUser(IPUser user, IdentityUser identityUser)
        {
            user.PasswordHash = identityUser.PasswordHash;
            user.SecurityStamp = identityUser.SecurityStamp;
            user.Id = identityUser.Id;
            user.UserName = identityUser.UserName;
        }

        private IdentityUser ToIdentityUser(IPUser user)
        {
            return new IdentityUser
            {
                Id = user.Id,
                PasswordHash = user.PasswordHash,
                SecurityStamp = user.SecurityStamp,
                UserName = user.UserName
            };
        }
    }
}