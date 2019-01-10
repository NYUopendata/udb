using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Service.Base.BaseInterface
{
    public interface IReadOnlyService<TViewModel, TEntity> : IReadOnlyReportService<TViewModel>
    {
        IEnumerable<TViewModel> GetAll(Expression<Func<TEntity, bool>> whereCondition);

        IEnumerable<TViewModel> GetAll();

        IEnumerable<TViewModel> GetAllbyMemory(string itemName, Expression<Func<TEntity, bool>> whereCondition);

        IQueryable<TEntity> Query(Expression<Func<TEntity, bool>> whereCondition);

        long Count(Expression<Func<TEntity, bool>> whereCondition);

        long Count();
    }
}