using Infrastructure.DataAccess.DbFactory.Interface;
using Infrastructure.DataAccess.Repository.Interface;
using Infrastructure.Entity;
using Infrastructure.Helper.Validation.Interface;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.DataAccess.Repository
{
    public class GenericRepository<TEntity> : IRepository<TEntity> where TEntity : BaseEntity
    {
        protected readonly IDbContextFactory _dbContext;
        private readonly IDbSet<TEntity> _objectSet;

        public GenericRepository(IDbContextFactory repositoryContext)
        {
            //repositoryContext = repositoryContext ?? new IPContextFactory();
            _objectSet = repositoryContext.GetObjectSet<TEntity>();
            _dbContext = repositoryContext;
        }

        public void Add(TEntity entity)
        {
            _dbContext.GetDbContext().Set<TEntity>().Add(entity);
            _dbContext.SaveChanges();
        }

        public IEnumerable<TEntity> GetAll(bool @readonly = false)
        {
            throw new NotImplementedException();
        }

        public void Delete(TEntity entity)
        {
            _dbContext.GetDbContext().Set<TEntity>().Remove(entity);
            _dbContext.SaveChanges();
        }

        public IEnumerable<TEntity> Find(Expression<Func<TEntity, bool>> predicate, bool @readonly = false)
        {
            throw new NotImplementedException();
        }

        public TEntity Get(string Key)
        {
            throw new NotImplementedException();
        }

        public void Update(TEntity entity)
        {
            _dbContext.GetDbContext().Entry(entity).State = EntityState.Modified;
            _dbContext.SaveChanges();
        }
    }
}