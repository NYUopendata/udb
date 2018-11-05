using IP_Web.ReportBase.ExecuteResult;
using IP_Web.Service.BaseInterface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Service.Base.BaseInterface
{
    public interface IEditBaseService<TViewModel, TEntity, TRepository>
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