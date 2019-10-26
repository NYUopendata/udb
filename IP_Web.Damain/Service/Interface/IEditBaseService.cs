using Infrastructure.Helper.Result.Interface;
using System;
using System.Linq.Expressions;

namespace IP_Web.Domain.Service.Interface
{
    public interface IEditBaseService<TViewModel, TEntity>
    {
        TEntity Find(Expression<Func<TEntity, bool>> whereCondition);

        TViewModel GetSingle(Expression<Func<TEntity, bool>> whereCondition);

        TViewModel GetSingle(string pk);

        IResult Validation(TViewModel entity);

        IResult Add(TViewModel entity);

        IResult Delete(TViewModel entity);

        IResult Update(TViewModel entity);
    }
}