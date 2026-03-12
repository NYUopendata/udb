using Infrastructure.Helper.PageParameter;
using Infrastructure.Helper.Validation.Interface;
using Infrastructure.WebExtension.Form;

namespace Infrastructure.WebExtension.Form.Specifications
{
    public class FormDataRequestPagingRangeSpecification : ISpecification<FormDataRequest>
    {
        private static readonly int[] AllowedPageSizes = { 10, 50, 100 };

        public bool IsSatisfiedBy(FormDataRequest entity)
        {
            if (entity.PageNumber < 1 || entity.PageNumber > ParameterRequest.MaxPageNumber)
                return false;
            if (entity.PageSize == 0)
                return true;
            foreach (var size in AllowedPageSizes)
                if (entity.PageSize == size) return true;
            return false;
        }
    }
}
