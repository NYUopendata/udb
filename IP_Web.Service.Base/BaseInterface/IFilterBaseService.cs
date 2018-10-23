using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Service.Base.BaseInterface
{
    public interface IFilterBaseService<M, T, E>
    {
        List<M> GetAll(Expression<Func<T, bool>> whereCondition);

        List<M> GetAll();

        List<M> GetAllbyMemory(string itemName, Expression<Func<T, bool>> whereCondition);

        IQueryable<T> Query(Expression<Func<T, bool>> whereCondition);

        long Count(Expression<Func<T, bool>> whereCondition);

        long Count();
    }
}
