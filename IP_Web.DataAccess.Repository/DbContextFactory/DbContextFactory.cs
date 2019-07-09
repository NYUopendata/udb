using IP_Web.DataAccess.Repository.Interface;
using System;
using System.Data.Entity;
using System.Data.Entity.Validation;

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

    public class IPContextFactory : IDbContextFactory
    {
        private const string OBJECT_CONTEXT_KEY = "IP.Web.DataAccess.IP";
        private readonly string _ConnectionString = "IPEntities";

        private DbContext _dbContext;

        private DbContext dbContext
        {
            get
            {
                //if (this._dbContext == null)
                //{
                Type t = typeof(DbContext);
                this._dbContext =
                    (DbContext)Activator.CreateInstance(t, this._ConnectionString);
                //}
                return _dbContext;
            }

            //get
            //{
            //    //向線程緩存中查詢，如果返回的是null，則創建，同時存入到這個線程緩存中
            //    //注意的是線程緩存CallContext，而不是我們熟悉的HttpRuntime.cache。意味著這個DbContext對象在這個線程內能被其他方法共享。
            //    object efDbContext = CallContext.GetData("IPEntities");
            //    //存入到這個線程緩存中
            //    if (efDbContext == null)
            //    {
            //        efDbContext = new IPEntities();
            //        CallContext.SetData("IPEntities", efDbContext);
            //    }
            //    return efDbContext as DbContext;
            //}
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
            IPContextManager.SetRepositoryContext(null, OBJECT_CONTEXT_KEY);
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

	public class MediaRecordContextFactory : IDbContextFactory, IDisposable
	{
		private const string OBJECT_CONTEXT_KEY = "MediaLiteracyBackend.DataAccess.MLEN.Record";
		private readonly string _ConnectionString = "MLEN_RecordEntities";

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

	public class MediaContextFactory : IDbContextFactory, IDisposable
	{
		private const string OBJECT_CONTEXT_KEY = "MediaLiteracyBackend.DataAccess.MLEN";
		private readonly string _ConnectionString = "MLENEntities";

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