using IP_Web.DataAccess.Repository.Interface;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.DataAccess.Repository.Repository
{
    /// <summary>
    /// 測試
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class BaseRepository<T> : IBaseRepository<T>, IExcuteCommand<T> where T : class
    {
        public BaseRepository(IDbContextFactory factory)
        {
            if (factory == null)
            {
                throw new ArgumentNullException("factory");
            }
            this._context = factory.GetDbContext();

            this.DatabaseSet = _context.Set<T>();
        }

        public DbSet<T> DatabaseSet { get; set; }
        private DbContext _context { get; set; }

        public virtual T Create(T obj)
        {
            this._context.Entry<T>(obj).State = EntityState.Added;
            this._context.SaveChanges();
            return obj;
        }

        public virtual bool Delete(T obj)
        {
            //if (obj is ILogicallyDeletable)
            //{
            //    this._context.Entry<T>(obj).State = EntityState.Modified;
            //    (obj as ILogicallyDeletable).IsDeleted = true;
            //}
            //else
            //{
            //    this._context.Entry<T>(obj).State = EntityState.Deleted;
            //}
            return this._context.SaveChanges() == 1;
        }

        public virtual bool Delete(string key)
        {
            T obj = Find(key);
            return Delete(obj);
        }

        public virtual bool Delete(Expression<Func<T, bool>> predicate)
        {
            foreach (T item in Select(predicate))
            {
                Delete(item);
            }
            return this._context.SaveChanges() == 1;
        }

        public virtual void Dispose()
        {
            this._context.Dispose();
        }

        public virtual T Find(string key)
        {
            return this.DatabaseSet.Find(key);
        }

        public virtual T Find(Expression<Func<T, bool>> predicate)
        {
            return Select(predicate).FirstOrDefault();
        }

        public ICollection<T> Select(string predicate, string orderBy, string includeProperties = "")
        {
            //IQueryable<T> query = DatabaseSet;
            //var keyPropertyName = DatabaseSet.ElementType.KeyMembers[0].ToString();
            IQueryable<T> query = DatabaseSet.SqlQuery(predicate).AsQueryable();
            return query.ToList();
        }

        public virtual ICollection<T> Select(
            Expression<Func<T, bool>> predicate = null,
            Expression<Func<T, string>> orderBy = null,
            string includeProperties = "")
        {
            return SelectAsQuery(predicate, orderBy, includeProperties).ToList();
        }

        public virtual IQueryable<T> SelectAsQuery(
           Expression<Func<T, bool>> predicate = null,
           Expression<Func<T, string>> orderBy = null,
           string includeProperties = "")
        {
            IQueryable<T> query = this.DatabaseSet;

            if (predicate != null)
                query = query.Where(predicate);

            foreach (var includeProperty in includeProperties.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
                query = query.Include(includeProperty);

            if (orderBy != null)
                query = query.OrderBy(orderBy);

            return query;
        }

        public IEnumerable<T> SqlQuery(string sql, params object[] parameters)
        {
            return _context.Database.SqlQuery<T>(sql, parameters);
        }

        public virtual T Update(T obj)
        {
            this._context.Entry<T>(obj).State = EntityState.Modified;
            this._context.SaveChanges();
            return obj;
        }
    }
}