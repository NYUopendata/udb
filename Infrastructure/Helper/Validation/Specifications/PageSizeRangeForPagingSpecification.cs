using Infrastructure.Helper.PageParameter;
using Infrastructure.Helper.Validation.Interface;

namespace Infrastructure.Helper.Validation.Specifications
{
    public class PageSizeRangeForPagingSpecification : ISpecification<ParameterRequest>
    {
        private static readonly int[] AllowedPageSizes = { 10, 50, 100 };

        public bool IsSatisfiedBy(ParameterRequest entity)
        {
            if (entity.PageSize == 0)
                return true;
            foreach (var size in AllowedPageSizes)
                if (entity.PageSize == size) return true;
            return false;
        }
    }
}
