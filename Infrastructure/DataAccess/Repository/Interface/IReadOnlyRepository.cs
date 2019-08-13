using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.DataAccess.Repository.Interface
{
    public interface IReadOnlyRepository<TEntity>
        where TEntity : class
    {
        TEntity Get(string Key);

        IEnumerable<TEntity> GetAll(bool @readonly = false);

        IEnumerable<TEntity> Find(Expression<Func<TEntity, bool>> predicate, bool @readonly = false);
    }
}