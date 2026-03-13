using Infrastructure.Helper.PageParameter;
using Infrastructure.Helper.Validation.Interface;
using Infrastructure.WebExtension.Form;

namespace Infrastructure.WebExtension.Form.Specifications
{
    public class FormDataRequestPagingRangeSpecification : ISpecification<FormDataRequest>
    {
        public bool IsSatisfiedBy(FormDataRequest entity)
        {
            if (entity.PageNumber < 1 || entity.PageNumber > ParameterRequest.MaxPageNumber)
                return false;
            return ParameterRequest.IsAllowedPagingPageSize(entity.PageSize);
        }
    }
}
