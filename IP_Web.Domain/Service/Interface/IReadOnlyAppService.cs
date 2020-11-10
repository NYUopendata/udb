using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Service.Interface
{
    public interface IReadOnlyAppService<TViewModel>
        where TViewModel : class
    {
        //TViewModel Get(int id);

        IEnumerable<TViewModel> GetAll(string Parameter);

        //IEnumerable<TViewModel> GetAll(Expression<Func<TViewModel, bool>> whereCondition);

        //IEnumerable<TViewModel> Find(Expression<Func<TViewModel, bool>> predicate);
    }
}