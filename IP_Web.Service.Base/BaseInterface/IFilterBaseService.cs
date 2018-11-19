using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Service.Base.BaseInterface
{
    public interface IFilterBaseService<TViewModel, TEntity, TRepository> : IReportService<TViewModel>
    {
        List<TViewModel> GetAll(Expression<Func<TEntity, bool>> whereCondition);

        List<TViewModel> GetAll();

        List<TViewModel> GetAllbyMemory(string itemName, Expression<Func<TEntity, bool>> whereCondition);

        IQueryable<TEntity> Query(Expression<Func<TEntity, bool>> whereCondition);

        long Count(Expression<Func<TEntity, bool>> whereCondition);

        long Count();
    }
}