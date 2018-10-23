using System.Data.Entity;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using System;
using Microsoft.Owin.Security;
using Microsoft.AspNet.Identity.Owin;
using System.Linq;
using System.Data;
using System.Data.Entity.Infrastructure;
using Microsoft.Owin;
using IP_Web.DataAccess.IP;
using IP_Web.Service.System;
using IP_Web.Service.System.ViewModel;
using IP_Web.DataAccess.Repository.DbContextFactory;
using IP_Web.Extension.UI.MenuList;
using System.Collections.Generic;
using IP_Web.DataAccess.Repository;

namespace C1MvcQueryCheck.Models
{
    // 您可以在 ApplicationUser 類別新增更多屬性，為使用者新增設定檔資料，請造訪 http://go.microsoft.com/fwlink/?LinkID=317594 以深入了解。
    public class ApplicationUser : IdentityUser
    {
        public async Task<ClaimsIdentity> GenerateUserIdentityAsync(UserManager<ApplicationUser> manager)
        {
            // 注意 authenticationType 必須符合 CookieAuthenticationOptions.AuthenticationType 中定義的項目
            var userIdentity = await manager.CreateIdentityAsync(this, DefaultAuthenticationTypes.ApplicationCookie);
            // 在這裡新增自訂使用者宣告
            return userIdentity;
        }
    }

    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext()
            : base("IPEntities", throwIfV1Schema: false)
        {
                // This is executed (each time the code enters)
                Database.Initialize(true);
        }

        public IDbSet<SYS_B_USER> User { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // do fluent API stuff below
        }

        public static ApplicationDbContext Create()
        {
            return new ApplicationDbContext();
        }
    }

    //public class HeipUser:IdentityUser
    //{
    //    public async Task<ClaimsIdentity> GenerateUserIdentityAsync(UserManager<HeipUser> manager)
    //    {
    //        // 注意 authenticationType 必須符合 CookieAuthenticationOptions.AuthenticationType 中定義的項目
    //        var userIdentity = await manager.CreateIdentityAsync(this, DefaultAuthenticationTypes.ApplicationCookie);
    //        // 在這裡新增自訂使用者宣告
    //        return userIdentity;
    //    }

    //    public virtual SYS_EMPIRE_USER UserInfo { get; set; }
    //}

    //public class HeipDbContext:IdentityDbContext<HeipUser>
    //{
    //    public HeipDbContext()
    //        : base("TEST")
    //    {
    //    }

    //     protected override void OnModelCreating(DbModelBuilder modelBuilder)
    //    {
    //        base.OnModelCreating(modelBuilder); 
    //         //modelBuilder.Entity<IdentityUser>().ToTable("SYS_EMPIRE_USER");
    //       modelBuilder.Entity<SYS_EMPIRE_USER>().ToTable("SYS_EMPIRE_USER");
    //    }

    //    public DbSet<SYS_EMPIRE_USER> MyUserInfo { get; set; }
    //}

    //public class HeipUserStore : IUserStore<HeipUser>
    //{
    //    private IDbSet<HeipUser> _users;
    //    private HeipDbContext _context;
    //    public HeipUserStore(HeipDbContext context)
    //    {
    //        _users = context.Users;
    //        _context = context;
    //    }
    //    public System.Threading.Tasks.Task CreateAsync(HeipUser user)
    //    {
    //        user.Id = Guid.NewGuid().ToString();
    //        _users.Add(user);
    //        return _context.SaveChangesAsync();
    //    }

    //    public System.Threading.Tasks.Task DeleteAsync(HeipUser user)
    //    {
    //        _users.Remove(user);
    //        return _context.SaveChangesAsync();
    //    }

    //    public System.Threading.Tasks.Task<HeipUser> FindByIdAsync(string userId)
    //    {
    //        return _users.FirstOrDefaultAsync(x => x.Id == userId);
    //    }

    //    public System.Threading.Tasks.Task<HeipUser> FindByNameAsync(string userName)
    //    {
    //        return _users.FirstOrDefaultAsync(x => x.UserName == userName);
    //    }

    //    public System.Threading.Tasks.Task UpdateAsync(HeipUser user)
    //    {
    //        var current = _users.Find(user.Id);
    //        _context.Entry<HeipUser>(current).CurrentValues.SetValues(user);
    //        return _context.SaveChangesAsync();
    //    }

    //    public void Dispose()
    //    {
    //        _users = null;
    //        _context.Dispose();
    //    }
    //}

    public class HeipUser : IdentityUser
    {
        public string USER_NAME { get; set; }
        public string GROUP_ID { get; set; }
        public string GROUP_NAME { get; set; }
        public string USER_KEY { get; set; }

        public List<MenuList> FunctionList { get; set; }

        public async Task<ClaimsIdentity> GenerateUserIdentityAsync(UserManager<HeipUser> manager)
        {
            // Note the authenticationType must match the one 
            // defined in CookieAuthenticationOptions.AuthenticationType
            var userIdentity =
                await manager.CreateIdentityAsync(this,
                    DefaultAuthenticationTypes.ApplicationCookie);
            // Add custom user claims here
            userIdentity.AddClaim(new Claim(Id,USER_KEY));
            //userIdentity.AddClaim(new Claim("EmployeeId", "My employee id"));
            return userIdentity;
        }

    }



    public class HeipUserStore : IUserStore<HeipUser>, IUserPasswordStore<HeipUser>,IUserSecurityStampStore<HeipUser>
    {
        private IPEntities db ;
        UserStore<IdentityUser> userStore = new UserStore<IdentityUser>(new IPEntities());

        public HeipUserStore()
        {
            db = new IPEntities();
        }

        public void Dispose()
        {
            this.db.Dispose();
        }

        public Task CreateAsync(HeipUser user)
        {
            // TODO
            throw new NotImplementedException();
        }

        public Task UpdateAsync(HeipUser user)
        {
            // TODO
            SysUserService userService = new SysUserService();

            SysUserViewModel userModel=userService.GetSingle(x => x.USER_ID.Equals(user.Id));
            //SYS_B_USER person = db.User
            //            .Where(p => p.USER_ID == user.Id)
            //            .SingleOrDefault();
            userModel.PASSWORD = user.PasswordHash;
            userService.Update(userModel);
            //person.PASSWORD = user.PasswordHash;
            //db.Entry(person).State = EntityState.Modified;
            //db.SaveChanges();

            return Task.FromResult(true);
        }

        public Task DeleteAsync(HeipUser user)
        {
            // TODO
            throw new NotImplementedException();
        }

        public async Task<HeipUser> FindByIdAsync(string USER_ID)
        {
            SYS_B_USER userModel = await ContextManager.GetObjectSet(new SYS_B_USER(),"IP.Web.DataAccess.IP")
                .Where(x => x.ACTIVE.Equals("Y") && x.USER_ID.Equals(USER_ID)).AsNoTracking().SingleOrDefaultAsync();
            //SysUserViewModel userModel = userService.GetSingle(x => x.USER_ID.Equals(USER_ID));
            //SYS_B_USER dbUser = await db.User.Where(p => p.USER_ID.Equals(USER_ID)).FirstOrDefaultAsync();
            HeipUser user = new HeipUser(); ;
            if (userModel != null)
            {
                user.Id = userModel.USER_ID;
                user.UserName = userModel.USER_NAME;
                user.PasswordHash = userModel.PASSWORD;
                user.SecurityStamp = Guid.NewGuid().ToString();
                return user;
            }
            else
                return null;
            
        }

        public async Task<HeipUser> FindByNameAsync(string USER_NAME)
        {
            SYS_B_USER userModel = await ContextManager.GetObjectSet(new SYS_B_USER(), "IP.Web.DataAccess.IP")
                .Where(x => x.ACTIVE.Equals("Y") && x.USER_NAME.Equals(USER_NAME)).AsNoTracking().SingleOrDefaultAsync();
            //SYS_B_USER dbUser = await db.User.Where(c => c.USER_NAME == USER_NAME).FirstOrDefaultAsync();
            HeipUser user = new HeipUser(); ;
            if (userModel != null)
            {
                user.Id = userModel.USER_ID;
                user.UserName = userModel.USER_NAME;
                user.PasswordHash = userModel.PASSWORD;
                user.SecurityStamp = Guid.NewGuid().ToString();
                return user;
            }
            else
                return null;
        }

        public  Task<string> GetPasswordHashAsync(HeipUser user)
        {
            var identityUser = ToIdentityUser(user);
            var task = userStore.GetPasswordHashAsync(identityUser);
            SetApplicationUser(user, identityUser);
            return task;
        }

        public Task<bool> HasPasswordAsync(HeipUser user)
        {
             var identityUser = ToIdentityUser(user);
            var task = userStore.HasPasswordAsync(identityUser);
            SetApplicationUser(user, identityUser);
            return task;

        }

        public Task SetPasswordHashAsync(HeipUser user, string passwordHash)
        {
            var identityUser = ToIdentityUser(user);
            var task = userStore.SetPasswordHashAsync(identityUser, passwordHash);
            SetApplicationUser(user, identityUser);
            return task;

        }

        public Task<string> GetSecurityStampAsync(HeipUser user)
        {
            var identityUser = ToIdentityUser(user);
            var task = userStore.GetSecurityStampAsync(identityUser);
            SetApplicationUser(user, identityUser);
            return task;

        }

        public Task SetSecurityStampAsync(HeipUser user, string stamp)
        {
            var identityUser = ToIdentityUser(user);
            var task = userStore.SetSecurityStampAsync(identityUser, stamp);
            SetApplicationUser(user, identityUser);
            return task;
        }
        private static void SetApplicationUser(HeipUser user, IdentityUser identityUser)
        {
            user.PasswordHash = identityUser.PasswordHash;
            user.SecurityStamp = identityUser.SecurityStamp;
            user.Id = identityUser.Id;
            user.UserName = identityUser.UserName;
        }

        private IdentityUser ToIdentityUser(HeipUser user)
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