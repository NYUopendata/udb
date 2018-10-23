using C1MvcQueryCheck.Models.DataRequest;
using C1MvcQueryCheck.Models.FormModel;
using IP_Web.Service.Base.BaseModel;
using IP_Web.Service.BaseModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace C1MvcQueryCheck.Models.Interface
{
    public interface IFormAction<M>
    {
        ActionResult Index(int? PageNumber);
        ActionResult Read(FormDataRequest Parameter);
        ActionResult AddNew(FormDataRequest Parameter);
        ActionResult AddNew(M obj);
        ActionResult Edit(FormDataRequest Parameter);
        ActionResult Edit(FormModel<M> model);
        ActionResult Delete(FormDataRequest Parameter);
        ActionResult DeleteConfirmed(FormModel<M> model);

        Result Initial(FormDataRequest Parameter);
        Result BeforeAddorUpdate(FormDataRequest Parameter);
        Result AfterConfirm(ref M obj, FormMode mode);
    }
}