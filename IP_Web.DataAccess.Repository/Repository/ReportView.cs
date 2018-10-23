using IP_Web.DataAccess.Repository.DbContextFactory;
using IP_Web.DataAccess.Repository.Interface;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.DataAccess.Repository.Repository
{
    public interface IReportView<TView> : IDisposable where TView : class
    {
        /// <summary>
        /// Get a selected extiry by the object primary key ID
        /// </summary>
        /// <param name="id">Primary key ID</param>
        TView GetSingle(Expression<Func<TView, bool>> whereCondition);

        /// <summary>
        /// Load the entities using a linq expression filter
        /// </summary>
        /// <typeparam name="E">the entity type to load</typeparam>
        /// <param name="where">where condition</param>
        /// <returns>the loaded entity</returns>
        IList<TView> GetAll(Expression<Func<TView, bool>> whereCondition);

        /// <summary>
        /// Get all the element of this repository
        /// </summary>
        /// <returns></returns>
        IList<TView> GetAll();

        /// <summary>
        /// Query entities from the repository that match the linq expression selection criteria
        /// </summary>
        /// <typeparam name="E">the entity type to load</typeparam>
        /// <param name="where">where condition</param>
        /// <returns>the loaded entity</returns>
        IQueryable<TView> GetQueryable();

        /// <summary>
        /// Count using a filer
        /// </summary>
        long Count(Expression<Func<TView, bool>> whereCondition);

        /// <summary>
        /// All item count
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        long Count();
    }

    public abstract class ReportView<TView> : IReportView<TView>
        where TView : class
    {
        private readonly IDbSet<TView> _objectSet;
        private IDbContextFactory _Context;

        public IDbSet<TView> ObjectSet
        {
            get
            {
                return _objectSet;
            }
        }

        public ReportView()
           : this(new IPContextFactory())
        {
        }

        public ReportView(IDbContextFactory repositoryContext)
        {
            repositoryContext = repositoryContext ?? new IPContextFactory();
            _objectSet = repositoryContext.GetObjectSet<TView>();
            _Context = repositoryContext;
        }

        public long Count(Expression<Func<TView, bool>> whereCondition)
        {
            return this.ObjectSet.Where(whereCondition).LongCount();
        }

        public long Count()
        {
            return this.ObjectSet.LongCount();
        }

        public IList<TView> GetAll(Expression<Func<TView, bool>> whereCondition)
        {
            return this.ObjectSet.Where(whereCondition).ToList<TView>();
        }

        public IList<TView> GetAll()
        {
            return this.ObjectSet.ToList<TView>();
        }

        public IQueryable<TView> GetQueryable()
        {
            return this.ObjectSet.AsQueryable<TView>();
        }

        public TView GetSingle(Expression<Func<TView, bool>> whereCondition)
        {
            return this.ObjectSet.Where(whereCondition).FirstOrDefault<TView>();
        }

        public void Dispose()
        {
            this._Context.GetDbContext().Dispose();
        }
    }
}