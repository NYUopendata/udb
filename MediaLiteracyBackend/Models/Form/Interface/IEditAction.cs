using IP_Web.Domain.Form;
using IP_Web.Domain.Form.FormModel;
using IP_Web.Domain.Helper.Result;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace MediaLiteracyBackend.Models.Form.Interface
{
    public interface IEditAction<TViewModel> : IBaseAction<TViewModel>, IFilterAction<TViewModel>
    {
        ActionResult AddNew(FormDataRequest Parameter);

        ActionResult AddNew(TViewModel obj);

        ActionResult Edit(FormDataRequest Parameter);

        ActionResult Edit(EditFormModel<TViewModel> model);

        ActionResult Delete(FormDataRequest Parameter);

        ActionResult DeleteConfirmed(EditFormModel<TViewModel> model);

        Result BeforeAddorUpdate(FormDataRequest Parameter);

        Result AfterConfirm(ref TViewModel obj, FormMode mode);
    }
}