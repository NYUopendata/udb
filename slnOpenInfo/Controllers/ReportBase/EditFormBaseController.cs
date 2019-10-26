using System;
using System.Collections.Generic;
using System.Web.Mvc;
using OpenData.ActionFilter;
using IP_Web.Domain.Service.Interface;
using Infrastructure.WebExtension.Form;
using Infrastructure.Helper.Result;
using Infrastructure.WebExtension.Form.FormAction.Interface;
using Infrastructure.WebExtension.Form.FormInfo.Interface;
using Infrastructure.WebExtension.Form.FormModel.Interface;
using Infrastructure.Helper.Result.Interface;

namespace OpenData.Controllers.ReportBase
{
    [SessionExpireFilter]
    [CreateMenu]
    public class EditFormBaseController<TViewModel, TEntity, TRepositoryBase> : FilterBaseController<TViewModel, TEntity, TRepositoryBase>
        , IReportFormAction<TViewModel>, IEditFormAction<TViewModel>, IEditFormInfo
         where TEntity : class
    {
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

        public override IResult Initial(FormDataRequest Parameter)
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

        public ActionResult Edit(IEditFormModel<TViewModel> model)
        {
            throw new NotImplementedException();
        }

        public ActionResult Delete(FormDataRequest Parameter)
        {
            throw new NotImplementedException();
        }

        public ActionResult DeleteConfirmed(IEditFormModel<TViewModel> model)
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