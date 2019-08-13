using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.DataAccess.Repository.Interface
{
    public interface IBaseRepository<T> : IDisposable where T : class
    {
        //DbSet<T> DatabaseSet { get; set; }
        //DbContext _context { get; set; }

        T Find(string key);

        T Find(Expression<Func<T, bool>> predicate);

        ICollection<T> Select(Expression<Func<T, bool>> predicate = null,
            Expression<Func<T, string>> orderBy = null,
            string includeProperties = "");

        ICollection<T> Select(string predicate,
            string orderBy,
            string includeProperties = "");

        T Create(T obj);

        T Update(T obj);

        bool Delete(T obj);

        bool Delete(string key);

        bool Delete(Expression<Func<T, bool>> predicate);

        IQueryable<T> SelectAsQuery(
            Expression<Func<T, bool>> predicate = null,
            Expression<Func<T, string>> orderBy = null,
            string includeProperties = "");
    }
}