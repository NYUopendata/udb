using Infrastructure.Form.FormModel.Interface;
using Infrastructure.Helper.Result;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Infrastructure.Form.FormAction.Interface
{
    public interface IFormAction<M>
    {
        ActionResult Index(int? PageNumber);

        ActionResult Read(FormDataRequest Parameter);

        ActionResult AddNew(FormDataRequest Parameter);

        ActionResult AddNew(M obj);

        ActionResult Edit(FormDataRequest Parameter);

        ActionResult Edit(IFormModel model);

        ActionResult Delete(FormDataRequest Parameter);

        ActionResult DeleteConfirmed(IFormModel model);

        Result Initial(FormDataRequest Parameter);

        Result BeforeAddorUpdate(FormDataRequest Parameter);

        Result AfterConfirm(M obj, FormMode mode);
    }
}