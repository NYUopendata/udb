using Infrastructure.Helper.PageParameter;
using Infrastructure.Helper.Validation.Interface;

namespace Infrastructure.Helper.Validation.Specifications
{
    public class PageNumberRangeForPagingSpecification : ISpecification<ParameterRequest>
    {
        public bool IsSatisfiedBy(ParameterRequest entity)
        {
            return entity.PageNumber >= 1 && entity.PageNumber <= ParameterRequest.MaxPageNumber;
        }
    }
}
