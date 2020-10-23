using Infrastructure.Helper.Result;
using Infrastructure.WebExtension.Form.FormModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Infrastructure.WebExtension.Form.FormAction.Interface
{
    public interface IFormAction<TViewModel>
    {
        ActionResult Index(int? PageNumber);

        ActionResult Read(FormDataRequest Parameter);

        ActionResult AddNew(FormDataRequest Parameter);

        ActionResult AddNew(TViewModel obj);

        ActionResult Edit(FormDataRequest Parameter);

        ActionResult Edit(FormModel<TViewModel> model);

        ActionResult Delete(FormDataRequest Parameter);

        ActionResult DeleteConfirmed(FormModel<TViewModel> model);

        Result Initial(FormDataRequest Parameter);

        Result BeforeAddorUpdate(FormDataRequest Parameter);

        Result AfterConfirm(TViewModel obj, FormMode mode);
    }
}