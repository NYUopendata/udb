using Infrastructure.Helper.Result;
using Infrastructure.Form.FormModel.Interface;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace Infrastructure.Form.FormAction.Interface
{
    public interface IEditFormAction<TViewModel> : IBaseFormAction<TViewModel>, IFilterFormAction<TViewModel>
    {
        ActionResult AddNew(FormDataRequest Parameter);

        ActionResult AddNew(TViewModel obj);

        ActionResult Edit(FormDataRequest Parameter);

        ActionResult Edit(IEditFormModel<TViewModel> model);

        ActionResult Delete(FormDataRequest Parameter);

        ActionResult DeleteConfirmed(IEditFormModel<TViewModel> model);

        Result BeforeAddorUpdate(FormDataRequest Parameter);

        Result AfterConfirm(ref TViewModel obj, FormMode mode);
    }
}