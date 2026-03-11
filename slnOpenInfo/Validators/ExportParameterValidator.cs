using Infrastructure.Helper.PageParameter;
using Infrastructure.Helper.Validation;
using Infrastructure.Helper.Validation.Specifications;

namespace OpenData.Validators
{
    public class ExportParameterValidator : Validation<ParameterRequest>
    {
        public ExportParameterValidator()
        {
            AddRule(new ValidationRule<ParameterRequest>(
                new ExportPageNumberRangeSpecification(), "頁碼無效（必須為 0 到 100000 之間）"));
            AddRule(new ValidationRule<ParameterRequest>(
                new ExportPageSizeRangeSpecification(), "每頁筆數無效（僅允許 0、10、50、100）"));
            AddRule(new ValidationRule<ParameterRequest>(
                new AuditStatusAllowedSpecification(), "AuditStatus 無效（僅允許 Y 或 N）"));
        }
    }
}
