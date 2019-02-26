using IP_Web.Domain.Helper.Result;
using IP_Web.ReportBase.DataRequest;
using IP_Web.ReportBase.FormModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace IP_Web.ReportBase.Interface
{
    public interface IEditFormAction<M> : IBaseFormAction<M>, IFilterFormAction<M>
    {
        ActionResult AddNew(FormDataRequest Parameter);

        ActionResult AddNew(M obj);

        ActionResult Edit(FormDataRequest Parameter);

        ActionResult Edit(FormModel<M> model);

        ActionResult Delete(FormDataRequest Parameter);

        ActionResult DeleteConfirmed(FormModel<M> model);

        Result BeforeAddorUpdate(FormDataRequest Parameter);

        Result AfterConfirm(ref M obj, FormMode mode);
    }
}