using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Service.Interface
{
    public  interface IMemoryService<TViewModel, TEntity>
    {
        IEnumerable<TViewModel> GetAllbyMemory(string itemName, Expression<Func<TEntity, bool>> whereCondition);
    }
    public interface IReadOnlyService<TViewModel, TEntity>
    {
        IEnumerable<TViewModel> GetAll(Expression<Func<TEntity, bool>> whereCondition);

        IEnumerable<TViewModel> GetAll();
        
        IQueryable<TEntity> Query(Expression<Func<TEntity, bool>> whereCondition);

        long Count(Expression<Func<TEntity, bool>> whereCondition);

        long Count();
    }
}