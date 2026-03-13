using Infrastructure.Helper.PageParameter;
using Infrastructure.Helper.Validation.Interface;

namespace Infrastructure.Helper.Validation.Specifications
{
    public class PageSizeRangeForPagingSpecification : ISpecification<ParameterRequest>
    {
        public bool IsSatisfiedBy(ParameterRequest entity)
        {
            return ParameterRequest.IsAllowedPagingPageSize(entity.PageSize);
        }
    }
}
