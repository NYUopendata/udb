using IP_Web.Domain.Form;
using IP_Web.Domain.Form.FormInfo;
using IP_Web.Domain.Form.FormModel;
using IP_Web.Domain.Form.Interface;
using IP_Web.Domain.Helper.Result;
using IP_Web.Domain.Service.Interface;
using MediaLiteracyBackend.Models.BaseController;
using MediaLiteracyBackend.Models.Form.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace MediaLiteracyBackend.Models.EditController
{
    //public class EditFormBaseController<TViewModel, TEntity, TRepositoryBase> : ReadOnlyBaseController<TViewModel>
    //    , IBaseAction<TViewModel>, IEditAction<TViewModel>, IFilterAction<TViewModel>, IEditFormInfo, IReadOnlyFormInfo
    //     where TEntity : class
    //{
    //    public virtual string[] SheetHeader => throw new NotImplementedException();

    //    public virtual string[] SheetColumn => throw new NotImplementedException();

    //    public string AddNewForm => throw new NotImplementedException();

    //    public string EditForm => throw new NotImplementedException();

    //    public string DeleteForm => throw new NotImplementedException();

    //    public EditFormBaseController(IService<TViewModel, TEntity, TRepositoryBase> service)
    //        : base(service)
    //    {
    //    }

    //    public override IEnumerable<TViewModel> FilterExecuting(string Parameter)
    //    {
    //        throw new NotImplementedException();
    //    }

    //    public override Result Initial(FormDataRequest Parameter)
    //    {
    //        throw new NotImplementedException();
    //    }

    //    public ActionResult AddNew(FormDataRequest Parameter)
    //    {
    //        throw new NotImplementedException();
    //    }

    //    public ActionResult AddNew(TViewModel obj)
    //    {
    //        throw new NotImplementedException();
    //    }

    //    public ActionResult Edit(FormDataRequest Parameter)
    //    {
    //        throw new NotImplementedException();
    //    }

    //    public ActionResult Edit(EditFormModel<TViewModel> model)
    //    {
    //        throw new NotImplementedException();
    //    }

    //    public ActionResult Delete(FormDataRequest Parameter)
    //    {
    //        throw new NotImplementedException();
    //    }

    //    public ActionResult DeleteConfirmed(EditFormModel<TViewModel> model)
    //    {
    //        throw new NotImplementedException();
    //    }

    //    public Result BeforeAddorUpdate(FormDataRequest Parameter)
    //    {
    //        throw new NotImplementedException();
    //    }

    //    public Result AfterConfirm(ref TViewModel obj, FormMode mode)
    //    {
    //        throw new NotImplementedException();
    //    }
    //}
}