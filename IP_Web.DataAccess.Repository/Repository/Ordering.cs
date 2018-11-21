using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.DataAccess.Repository.Repository
{
    public class Ordering<T>
    {
        private readonly Func<IQueryable<T>, IOrderedQueryable<T>> transform;

        private Ordering(Func<IQueryable<T>, IOrderedQueryable<T>> transform)
        {
            this.transform = transform;
        }

        public static Ordering<T> Create<TKey>(Expression<Func<T, TKey>> primary)
        {
            return new Ordering<T>(query => query.OrderBy(primary));
        }

        public Ordering<T> ThenBy<TKey>(Expression<Func<T, TKey>> secondary)
        {

            return new Ordering<T>(query => transform(query).ThenBy(secondary));
        }

        public Ordering<T> CreateOrderByDescending<TKey>(Expression<Func<T, TKey>> primary)
        {
            return new Ordering<T>(query => query.OrderByDescending(primary));
        }

        // And more for the descending methods...

        internal IOrderedQueryable<T> Apply(IQueryable<T> query)
        {
            return transform(query);
        }
    }
}
