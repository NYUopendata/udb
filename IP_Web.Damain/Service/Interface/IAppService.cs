using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Damain.Service.Interface
{
    public interface IAppService<TEntity> : IWriteOnlyAppService<TEntity>, IDisposable
        where TEntity : class
    {
        TEntity Get(int PrimaryKey, bool @readonly = false);
        IEnumerable<TEntity> GetAll(bool @readonly = false);

        IEnumerable<TEntity> GetAll(bool @readonly = false,Expression < Func<TEntity, bool>> whereCondition);

        IEnumerable<TEntity> Find(Expression<Func<TEntity, bool>> predicate, bool @readonly = false);
    }
}
