using IP_Web.DataAccess.Repository.Interface;
using IP_Web.DataAccess.Repository.DbContextFactory;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Threading.Tasks;

namespace IP_Web.DataAccess.Repository.Repository
{
    //public class GenericRepository<TEntity> : IRepository<TEntity>
    //    where TEntity : class
    //{
    //    private DbContext _context { get; set; }

    //    //public GenericRepository()
    //    //    : this(new Cla01Entities())
    //    //{
    //    //}

    //    //public GenericRepository(DbContext context)
    //    //{
    //    //    if (context == null)
    //    //    {
    //    //        throw new ArgumentNullException("context");
    //    //    }
    //    //    this._context = context;
    //    //}

    //    public GenericRepository(IDbContextFactory factory)
    //    {
    //        if (factory == null)
    //        {
    //            throw new ArgumentNullException("factory");
    //        }
    //        this._context = factory.GetDbContext();
    //    }

    //    //public GenericRepository(ObjectContext context)
    //    //{
    //    //    if (context == null)
    //    //    {
    //    //        throw new ArgumentNullException("context");
    //    //    }
    //    //    this._context = new DbContext(context, true);
    //    //}

    //    /// <summary>
    //    /// 新增
    //    /// </summary>
    //    /// <param name="instance">The instance</param>
    //    /// <exception cref="System.ArgumentNullException">instance</exception>
    //    public void Create(TEntity instance)
    //    {
    //        if (instance == null)
    //        {
    //            throw new ArgumentNullException("instance");
    //        }
    //        else
    //        {
    //            this._context.Set<TEntity>().Add(instance);
    //            this.SaveChanges();
    //        }
    //    }

    //    /// <summary>
    //    /// 更新
    //    /// </summary>
    //    /// <param name="instance">The instance</param>
    //    /// <exception cref="System.NotImplementdException"></exception>
    //    public void Update(TEntity instance)
    //    {
    //        if (instance == null)
    //        {
    //            throw new ArgumentNullException("instance");
    //        }
    //        else
    //        {
    //            this._context.Entry(instance).State = EntityState.Modified;
    //            this.SaveChanges();
    //        }
    //    }

    //    /// <summary>
    //    /// 刪除
    //    /// </summary>
    //    /// <param name="instance">The instance</param>
    //    /// <exception cref="System.NotImplementException"></exception>
    //    public void Delete(TEntity instance)
    //    {
    //        if (instance == null)
    //        {
    //            throw new ArgumentNullException("instance");
    //        }
    //        else
    //        {
    //            this._context.Entry(instance).State = EntityState.Deleted;
    //            this.SaveChanges();
    //        }
    //    }

    //    public void ExcuteCommand(string Sql, params object[] Parameter)
    //    {
    //        this._context.Database.ExecuteSqlCommand(Sql, Parameter);
    //    }

    //    /// <summary>
    //    /// 取得篩選條件資料
    //    /// </summary>
    //    /// <param name="predicate">The predicate.</param>
    //    /// <returns></returns>
    //    public TEntity Get(System.Linq.Expressions.Expression<Func<TEntity, bool>> predicate)
    //    {
    //        return this._context.Set<TEntity>().AsNoTracking().FirstOrDefault(predicate);
    //    }

    //    /// <summary>
    //    /// 取得所有資料
    //    /// </summary>
    //    /// <returns></returns>
    //    public IQueryable<TEntity> GetAll()
    //    {
    //        return this._context.Set<TEntity>().AsQueryable().AsNoTracking();
    //    }

    //    public void SaveChanges()
    //    {
    //        this._context.SaveChanges();
    //    }

    //    public void Dispose()
    //    {
    //        this.Dispose(true);
    //        GC.SuppressFinalize(this);
    //    }

    //    protected virtual void Dispose(bool disposing)
    //    {
    //        if (disposing)
    //        {
    //            if (this._context != null)
    //            {
    //                this._context.Dispose();
    //                this._context = null;
    //            }
    //        }
    //    }

    //    public TEntity Get(string id)
    //    {
    //        return _context.Set<TEntity>().Find(id);
    //    }
    //}

}