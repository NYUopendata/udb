using IP_Web.DataAccess.Repository.DbContextFactory;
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
    public abstract class RepositoryBase<TEntity> : IRepository<TEntity>, IRepositoryAsync<TEntity>
        where TEntity : class
    {
        public RepositoryBase()
            : this(new IPContextFactory())
        {
        }

        public RepositoryBase(IDbContextFactory repositoryContext)
        {
            repositoryContext = repositoryContext ?? new IPContextFactory();
            _objectSet = repositoryContext.GetObjectSet<TEntity>();
            _Context = repositoryContext;
        }

        public abstract Expression<Func<TEntity, bool>> SearchFilters(TEntity obj);

        public abstract Expression<Func<TEntity, bool>> SearchFiltersByPk(string pk);

        public abstract Expression<Func<TEntity, bool>> GetFilters();

        private readonly IDbSet<TEntity> _objectSet;
        private IDbContextFactory _Context;

        public IDbSet<TEntity> ObjectSet
        {
            get
            {
                return _objectSet;
            }
        }

        #region IRepository Members

        public void Add(TEntity entity)
        {
            using (var contect = _Context.GetDbContext())
            {
                contect.Entry(entity).State = EntityState.Added;

                contect.Entry(entity).CurrentValues.SetValues(entity);
                //this.ObjectSet.Add(entity);
                contect.SaveChanges();
            }
            //this.ObjectSet.Add(entity);
            //DbContext contect = _Context.GetDbContext();
            //_Context.GetObjectSet<TEntity>().Add(entity);
            //_Context.SaveChanges();
        }

        public void AddRange(ICollection<TEntity> entityList)
        {
            throw new NotImplementedException();
        }

        public void Insert(TEntity entity)
        {
            using (var contect = _Context.GetDbContext())
            {
                this.ObjectSet.Add(entity);
                contect.SaveChanges();
            }
        }

        public void Update(TEntity entity, TEntity NewEntity)
        {
            DbContext contect = _Context.GetDbContext();
            //this.ObjectSet.Attach(entity);
            contect.Entry(entity).State = EntityState.Modified;
            contect.Entry(entity).CurrentValues.SetValues(NewEntity);
            contect.SaveChanges();
            //using (var contect = _Context.GetDbContext())
            //{
            //    this.ObjectSet.Attach(entity);
            //    contect.Entry(entity).State = EntityState.Modified;
            //    contect.Entry(entity).CurrentValues.SetValues(NewEntity);
            //    contect.SaveChanges();
            //}
        }

        public void Delete(TEntity entity)
        {
            //this.ObjectSet.Attach(entity);
            //int indexkey = _Context.ObjectContext.Entry(entity).CurrentValues.GetValue<int>("RPT_SEQ");
            //T delteobj = this.ObjectSet.SingleOrDefault(FilterByPk("000012835B6F"));
            ObjectSet.Remove(entity);
            _Context.SaveChanges();
        }

        public virtual IEnumerable<TEntity> GetAll()
        {
            return this.ObjectSet.AsNoTracking().ToList<TEntity>();
        }

        public virtual IEnumerable<TEntity> GetAll(Expression<Func<TEntity, bool>> whereCondition)
        {
            return this.ObjectSet.Where(whereCondition).AsNoTracking().ToList<TEntity>();
        }

        public TEntity GetSingle(Expression<Func<TEntity, bool>> whereCondition)
        {
            return this.ObjectSet.Where(whereCondition).FirstOrDefault<TEntity>();
        }

        public void Attach(TEntity entity)
        {
            this.ObjectSet.Attach(entity);
        }

        public virtual IQueryable<TEntity> GetQueryable()
        {
            return this.ObjectSet.AsQueryable<TEntity>().AsNoTracking();
        }

        public long Count()
        {
            return this.ObjectSet.LongCount<TEntity>();
        }

        public long Count(Expression<Func<TEntity, bool>> whereCondition)
        {
            return this.ObjectSet.Where(whereCondition).LongCount<TEntity>();
        }

        #endregion IRepository Members

        protected abstract Expression<Func<TEntity, object>> pkFieldExpression
        {
            get;
        }

        protected Expression<Func<TEntity, bool>> FilterByPk(object Pk)
        {
            //ent => PkFieldExpression(ent) == Pk
            Expression finalExpression = Expression.Constant(true);
            ParameterExpression entity = Expression.Parameter(typeof(TEntity), "ent");
            Expression keyValue = Expression.Invoke(this.pkFieldExpression, entity);
            Expression pkValue = Expression.Constant(Pk, keyValue.Type);
            Expression body = Expression.Equal(keyValue, pkValue);
            //finalExpression = Expression.AndAlso(finalExpression, body);
            //return finalExpression;
            return Expression.Lambda<Func<TEntity, bool>>(body, entity);
        }

        public virtual TEntity Load(object Pk)
        {
            //IEnumerable<T> table = this.ObjectSet.AsEnumerable<T>();
            //table.SingleOrDefault(this.FilterByPk(Pk));
            //            contentQuery.Where(
            //   content => content.Tags.Any(tag => tags.Any(t => t.Name == tag.Name))
            //);
            TEntity ent = ObjectSet.SingleOrDefault(this.FilterByPk(Pk));
            //T
            //return ObjectSet.SingleOrDefault(ent => this.pkFieldExpression == Pk);
            //this.Entity = ent;
            return ent;
        }

        #region IRepository Member witn Return Entities

        public TEntity Insert(TEntity entity, bool status)
        {
            this.ObjectSet.Add(entity);
            _Context.SaveChanges();
            return entity;
        }

        #endregion IRepository Member witn Return Entities

        public async Task<IList<TEntity>> GetAllAsync(Expression<Func<TEntity, bool>> whereCondition)
        {
            return await ObjectSet.Where(whereCondition).ToListAsync();
        }

        public async Task<IList<TEntity>> GetAllAsync()
        {
            return await this.ObjectSet.ToListAsync<TEntity>();
        }

        public async Task<TEntity> GetSingleAsync(Expression<Func<TEntity, bool>> whereCondition)
        {
            return await this.ObjectSet.Where(whereCondition).FirstOrDefaultAsync<TEntity>();
        }
    }
}