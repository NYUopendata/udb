using Infrastructure.Helper.Validation;
using Infrastructure.Helper.Validation.Specifications;
using Infrastructure.WebExtension.Form;
using Infrastructure.WebExtension.Form.Specifications;

namespace OpenData.Validators
{
    public class FormDataRequestPagingValidator : Validation<FormDataRequest>
    {
        public FormDataRequestPagingValidator()
        {
            AddRule(new ValidationRule<FormDataRequest>(
                new FormDataRequestPagingRangeSpecification(), "分頁參數無效（頁碼必須 1..100000，每頁筆數僅允許 0、10、50、100）"));
        }
    }
}
