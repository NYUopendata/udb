using Infrastructure.Helper.Result;
using Infrastructure.WebExtension.Form.FormModel.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Infrastructure.WebExtension.Form.FormAction.Interface
{
    public interface IFormAction<M>
    {
        ActionResult Index(int? PageNumber);

        ActionResult Read(FormDataRequest Parameter);

        ActionResult AddNew(FormDataRequest Parameter);

        ActionResult AddNew(M obj);

        ActionResult Edit(FormDataRequest Parameter);

        ActionResult Edit(IFormModel<M> model);

        ActionResult Delete(FormDataRequest Parameter);

        ActionResult DeleteConfirmed(IFormModel<M> model);

        Result Initial(FormDataRequest Parameter);

        Result BeforeAddorUpdate(FormDataRequest Parameter);

        Result AfterConfirm(M obj, FormMode mode);
    }
}