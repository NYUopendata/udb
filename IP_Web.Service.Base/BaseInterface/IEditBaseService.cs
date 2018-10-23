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
    public interface IEditBaseService<M,T,E>
    {
        T Find(Expression<Func<T, bool>> whereCondition);
        M GetSingle(Expression<Func<T, bool>> whereCondition);

        M GetSingle(string pk);

        IResult Validation(M entity);

        IResult Add(M entity);

        IResult Delete(M entity);

        IResult Update(M entity);
    }
}
