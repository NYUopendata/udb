using IP_Web.Damain.Helper.Result;
using IP_Web.ReportBase.DataRequest;
using IP_Web.ReportBase.FormModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace IP_Web.ReportBase.Interface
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

        Result AfterConfirm(M obj, FormMode mode);
    }
}