using Infrastructure.Helper.PageParameter;
using Infrastructure.Helper.Validation;
using Infrastructure.Helper.Validation.Specifications;

namespace OpenData.Validators
{
    public class TourCardParameterValidator : Validation<ParameterRequest>
    {
        public TourCardParameterValidator()
        {
            AddRule(new ValidationRule<ParameterRequest>(
                new AuditStatusAllowedSpecification(), "AuditStatus 無效（僅允許 Y 或 N）"));
        }
    }
}
