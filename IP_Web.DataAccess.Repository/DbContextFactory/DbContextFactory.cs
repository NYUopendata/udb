using IP_Web.DataAccess.Repository.Interface;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Validation;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.DataAccess.Repository.DbContextFactory
{
    public class DbContextFactory : IDbContextFactory
    {
        private const string OBJECT_CONTEXT_KEY = "IP.Web.DataAccess.IP";
        private readonly string _ConnectionString = string.Empty;

        public DbContextFactory(string connectionString)
        {
            this._ConnectionString = connectionString;
        }

        private DbContext _dbContext;

        private DbContext dbContext
        {
            get
            {
                if (this._dbContext == null)
                {
                    Type t = typeof(DbContext);
                    this._dbContext =
                        (DbContext)Activator.CreateInstance(t, this._ConnectionString);
                }
                return _dbContext;
            }
        }

        public DbContext GetDbContext()
        {
            return this.dbContext;
        }

        public DbContext ObjectContext
        {
            get
            {
                return ContextManager.GetObjectContext(OBJECT_CONTEXT_KEY);
            }
        }

        public IDbSet<T> GetObjectSet<T>() where T : class
        {
            return ContextManager.GetObjectContext(OBJECT_CONTEXT_KEY).Set<T>();
        }

        public int SaveChanges()
        {
            return this.ObjectContext.SaveChanges();
        }

        public void Terminate()
        {
            ContextManager.SetRepositoryContext(null, OBJECT_CONTEXT_KEY);
        }

        public TDbContext CreateDbContext<TDbContext>() where TDbContext : DbContext
        {
            throw new NotImplementedException();
        }

        public int TransactionSaveChanges()
        {
            int success = 0;
            using (DbContext context = ObjectContext)
            {
                using (var transaction = context.Database.BeginTransaction())
                {
                    try
                    {
                        success = context.SaveChanges();
                        transaction.Commit();
                    }
                    catch (DbEntityValidationException ex)
                    {
                        transaction.Rollback();
                    }

                }
            }
            return success;
        }
    }

    public class IPContextFactory : IDbContextFactory,IDisposable
    {
        private const string OBJECT_CONTEXT_KEY = "IP.Web.DataAccess.IP";
        private readonly string _ConnectionString = "IPEntities";

        private DbContext _dbContext;

        private DbContext dbContext
        {
            get
            {
                if (this._dbContext == null)
                {
                    Type t = typeof(DbContext);
                    this._dbContext =
                        (DbContext)Activator.CreateInstance(t, this._ConnectionString);
                }
                return _dbContext;
            }
        }

        public DbContext ObjectContext
        {
            get
            {
                return IPContextManager.GetObjectContext(OBJECT_CONTEXT_KEY);
            }
        }

        public DbContext GetDbContext()
        {
            return dbContext;
        }

        public IDbSet<T> GetObjectSet<T>() where T : class
        {
            return IPContextManager.GetObjectContext(OBJECT_CONTEXT_KEY).Set<T>();
        }

        public int SaveChanges()
        {
            return this.ObjectContext.SaveChanges();
        }

        public  int TransactionSaveChanges()
        {
            int success = 0;
            using (DbContext context = GetDbContext())
            {
                using (var transaction = context.Database.BeginTransaction())
                {
                    try
                    {
                        success = context.SaveChanges();
                        transaction.Commit();
                    }
                    catch(DbEntityValidationException ex)
                    {
                        transaction.Rollback();
                    }
                   
                }
            }
            return success;
        }

        public void Terminate()
        {
            IPContextManager.SetRepositoryContext(null, OBJECT_CONTEXT_KEY);
        }

        public void Dispose()
        {
            this.Dispose();
        }

        public TDbContext CreateDbContext<TDbContext>() where TDbContext : DbContext
        {
            throw new NotImplementedException();
        }
    }

    public class HeipContextFactory : IDbContextFactory, IDisposable
    {
        private const string OBJECT_CONTEXT_KEY = "IP.Web.DataAccess.Heip";
        private readonly string _ConnectionString = "HEIPEntities";

        private DbContext _dbContext;

        private DbContext dbContext
        {
            get
            {
                if (this._dbContext == null)
                {
                    Type t = typeof(DbContext);
                    this._dbContext =
                        (DbContext)Activator.CreateInstance(t, this._ConnectionString);
                }
                return _dbContext;
            }
        }

        public DbContext ObjectContext
        {
            get
            {
                return ContextManager.GetObjectContext(OBJECT_CONTEXT_KEY);
            }
        }

        public DbContext GetDbContext()
        {
            return dbContext;
        }

        public IDbSet<T> GetObjectSet<T>() where T : class
        {
            return ContextManager.GetObjectContext(OBJECT_CONTEXT_KEY).Set<T>();
        }

        public int SaveChanges()
        {
            return this.ObjectContext.SaveChanges();
        }

        public int TransactionSaveChanges()
        {
            int success = 0;
            using (DbContext context = GetDbContext())
            {
                using (var transaction = context.Database.BeginTransaction())
                {
                    try
                    {
                        success = context.SaveChanges();
                        transaction.Commit();
                    }
                    catch (DbEntityValidationException ex)
                    {
                        transaction.Rollback();
                    }

                }
            }
            return success;
        }

        public void Terminate()
        {
            ContextManager.SetRepositoryContext(null, OBJECT_CONTEXT_KEY);
        }

        public void Dispose()
        {
            this.Dispose();
        }

        public TDbContext CreateDbContext<TDbContext>() where TDbContext : DbContext
        {
            throw new NotImplementedException();
        }
    }
}