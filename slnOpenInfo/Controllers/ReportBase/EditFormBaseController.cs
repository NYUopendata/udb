using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using IP_Web.DataAccess.Repository.Repository;
using IP_Web.ReportBase;
using IP_Web.ReportBase.DataRequest;
using IP_Web.ReportBase.ExecuteResult;
using IP_Web.ReportBase.FormModel;
using IP_Web.ReportBase.Interface;
using IP_Web.Service.Base.BaseInterface;
using OpenData.ActionFilter;

namespace OpenData.Controllers.ReportBase
{
    [SessionExpireFilter]
    [CreateMenu]
    public class EditFormBaseController<TViewModel,TEntity, TRepositoryBase> : FilterBaseController<TViewModel, TEntity, TRepositoryBase>
        , IReportFormAction<TViewModel>, IEditFormAction<TViewModel>, IEditFormInfo
         where TEntity : class
    {
        public override string ControllerName => throw new NotImplementedException();

        public override string DisplayForm => throw new NotImplementedException();

        public override string FilterForm => throw new NotImplementedException();

        public override string RptType => throw new NotImplementedException();

        public override string FormName => throw new NotImplementedException();

        public override string[] SheetHeader => throw new NotImplementedException();

        public override string[] SheetColumn => throw new NotImplementedException();

        public string AddNewForm => throw new NotImplementedException();

        public string EditForm => throw new NotImplementedException();

        public string DeleteForm => throw new NotImplementedException();

        public EditFormBaseController(IService<TViewModel, TEntity, TRepositoryBase> service)
            : base(service)
        {

        }

        public override IEnumerable<TViewModel> FilterExecuting(string Parameter)
        {
            throw new NotImplementedException();
        }

        public override Result Initial(FormDataRequest Parameter)
        {
            throw new NotImplementedException();
        }

        public ActionResult AddNew(FormDataRequest Parameter)
        {
            throw new NotImplementedException();
        }

        public ActionResult AddNew(TViewModel obj)
        {
            throw new NotImplementedException();
        }

        public ActionResult Edit(FormDataRequest Parameter)
        {
            throw new NotImplementedException();
        }

        public ActionResult Edit(FormModel<TViewModel> model)
        {
            throw new NotImplementedException();
        }

        public ActionResult Delete(FormDataRequest Parameter)
        {
            throw new NotImplementedException();
        }

        public ActionResult DeleteConfirmed(FormModel<TViewModel> model)
        {
            throw new NotImplementedException();
        }

        public Result BeforeAddorUpdate(FormDataRequest Parameter)
        {
            throw new NotImplementedException();
        }

        public Result AfterConfirm(ref TViewModel obj, FormMode mode)
        {
            throw new NotImplementedException();
        }
    }
}