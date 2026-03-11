using Infrastructure.Helper.PageParameter;
using Infrastructure.Helper.Validation.Interface;

namespace Infrastructure.Helper.Validation.Specifications
{
    /// <summary>
    /// Export 情境：PageNumber 允許 0（代表全部匯出）或 1..MaxPageNumber。
    /// </summary>
    public class ExportPageNumberRangeSpecification : ISpecification<ParameterRequest>
    {
        public bool IsSatisfiedBy(ParameterRequest entity)
        {
            return entity.PageNumber >= 0 && entity.PageNumber <= ParameterRequest.MaxPageNumber;
        }
    }
}
