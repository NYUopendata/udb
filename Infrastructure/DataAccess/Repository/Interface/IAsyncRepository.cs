using Infrastructure.Entity;
using Infrastructure.Helper.Validation.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.DataAccess.Repository.Interface
{
    public interface IAsyncRepository<TEntity> where TEntity : BaseEntity
    {
        Task<TEntity> GetByIdAsync(int id);

        Task<List<TEntity>> ListAllAsync();

        Task<List<TEntity>> ListAsync(ISpecification<TEntity> spec);

        Task<IList<TEntity>> GetAllAsync(Expression<Func<TEntity, bool>> whereCondition);

        Task<IList<TEntity>> GetAllAsync();

        Task<TEntity> GetSingleAsync(Expression<Func<TEntity, bool>> whereCondition);

        Task<TEntity> AddAsync(TEntity entity);

        Task UpdateAsync(TEntity entity);

        Task DeleteAsync(TEntity entity);
    }
}