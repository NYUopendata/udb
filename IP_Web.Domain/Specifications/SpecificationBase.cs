using System;
using System.Collections.Generic;
using System.Data.Entity.Core.Metadata.Edm;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Specifications
{
    public abstract class SpecificationBase<T> : ISpecification<T>
    {
        public Expression<Func<T, bool>> Criteria { get; }
        public IReadOnlyList<Expression<Func<T, object>>> Includes => _includes.AsReadOnly();
        public IReadOnlyList<string> IncludeStrings => _includeStrings.AsReadOnly();
        private readonly Lazy<Func<T, bool>> _compiledCriteria;
        private readonly List<Expression<Func<T, object>>> _includes;
        private readonly List<string> _includeStrings;

        protected SpecificationBase(Expression<Func<T, bool>> criteria)
        {
            Criteria = criteria ?? throw new ArgumentNullException(nameof(criteria));
            _compiledCriteria = new Lazy<Func<T, bool>>(() => Criteria.Compile(), true);
            _includes = new List<Expression<Func<T, object>>>();
            _includeStrings = new List<string>();
        }

        public bool IsSatisfiedBy(T entity)
            => _compiledCriteria.Value(entity);

        protected virtual void AddInclude(Expression<Func<T, object>> includeExpression)
        {
            if (includeExpression == null) throw new ArgumentNullException(nameof(includeExpression));
            _includes.Add(includeExpression);
        }

        protected virtual void AddInclude(string includeString)
        {
            if (string.IsNullOrEmpty(includeString)) throw new ArgumentNullException(nameof(includeString));
            _includeStrings.Add(includeString);
        }
    }
}
