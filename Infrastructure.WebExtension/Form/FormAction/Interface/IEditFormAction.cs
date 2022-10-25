using System.Web.Mvc;
using Infrastructure.Helper.Result;
using Infrastructure.WebExtension.Form.FormModel;

namespace Infrastructure.WebExtension.Form.FormAction.Interface
{
    public interface IEditFormAction<TViewModel> : IBaseFormAction<TViewModel>, IFilterFormAction<TViewModel>
    {
        ActionResult AddNew(FormDataRequest Parameter);

        ActionResult AddNew(TViewModel model);

        ActionResult Edit(FormDataRequest Parameter);

        ActionResult Edit(FormModel<TViewModel> model);

        ActionResult Delete(FormDataRequest Parameter);

        ActionResult DeleteConfirmed(FormModel<TViewModel> model);

        Result BeforeAddorUpdate(FormDataRequest Parameter);

        Result AfterConfirm(TViewModel model, FormMode mode);
    }
}