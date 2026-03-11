using System;
using System.Linq;
using System.Web.Mvc;
using IP_Web.Service.System.Interface;
using IP_Web.Service.System;
using System.Net;
using System.Reflection;
using System.ComponentModel.DataAnnotations;
using System.Linq.Expressions;
using System.Web.Routing;
using OpenData.Models;
using IP_Web.Domain.Service.Interface;
using IP_Web.DataAccess.Repository.Interface;
using Infrastructure.UI.Pagination;
using Infrastructure.WebExtension.Form.Controller.Interface;
using Infrastructure.WebExtension.Form.FormAction.Interface;
using Infrastructure.WebExtension.Form.FormInfo.Interface;
using Infrastructure.WebExtension.Form.FormModel;
using Infrastructure.Helper.Result;
using Infrastructure.WebExtension.Form;
using OpenData.Validators;
using Infrastructure.Helper.Result.Interface;
using Infrastructure.WebExtension.ActionFilter;
using Infrastructure.WebExtension.Form.FormModel.Interface;
using OpenData.ActionFilter;

namespace OpenData.Controllers.ReportBase
{
    [SessionExpireFilter]
    [ActionTimeAttribute]
    public abstract class DetailBaseController<TViewModel, TEntity, TRepository> : Controller, IBaseController<TViewModel, TEntity, TRepository>, IFormAction<TViewModel>, IFormMasterDetail, IDetailFormAction
    where TEntity : class
        where TRepository : IRepository<TEntity>
    {
        public abstract string AddNewForm { get; }

        //public string ControllerName { get; set; }
        public abstract string MasterControllerName { get; }

        public abstract string DeleteForm { get; }

        //public string DisplayForm { get; set; }
        public abstract string EditForm { get; }

        //public string FilterForm { get; set; }
        //public string RptType { get; set; }

        //public string FormName { get; set; }

        public abstract string ReturnUrl { get; }

        public bool RedirectToMasterForm { get; set; }
        public abstract bool IsDetialEditForm { get; }

        public abstract Expression<Func<TEntity, bool>> MasterFieldExpression(string value);

        public FormModel<TViewModel> FormModel { get; }
        public ISysSequenceService ISysSeqService;

        //private RepositoryBase<T> EnityData;
        public IService<TViewModel, TEntity, TRepository> Service;

        public Result result;

        public DetailBaseController(IService<TViewModel, TEntity, TRepository> service)
        {
            Service = service;
            //EnityData = entity;
            FormModel = new FormModel<TViewModel>();
            result = new Result(true);
            //FormModel.ControllerName = ControllerName;
            //FormModel.DisplayForm = DisplayForm;
            FormModel.AddNewForm = AddNewForm;
            FormModel.EditForm = EditForm;
            FormModel.DeleteForm = DeleteForm;
            //FormModel.FormName = FormName;
            //FormModel.FilterForm = FilterForm;
            FormModel.IsDetialEditForm = IsDetialEditForm;
            this.ISysSeqService = new SysSequenceService();
        }

        [HttpGet]
        public virtual ActionResult AddNew(FormDataRequest Parameter)
        {
            BeforeAddorUpdate(Parameter);
            return PartialView(FormModel.AddNewForm, FormModel.Entity);
        }

        protected virtual IResult ServiceAddNewCommit(TViewModel obj)
        {
            IResult addRestult = result;
            addRestult.InnerResults.Add(Service.Add(SetSystemValue(obj, FormMode.AddNew)));
            return addRestult;
        }

        protected virtual IResult ServiceDeleteCommit(TViewModel obj)
        {
            IResult deleteResult = new Result();
            deleteResult.InnerResults.Add(Service.Delete(obj));
            return deleteResult;
        }

        [HttpPost, ActionName("AddNew")]
        [ValidateAntiForgeryToken]
        public virtual ActionResult AddNew(TViewModel obj)
        {
            FormDataRequest Parameter = new FormDataRequest();
            Parameter.PrimaryKey = GetMasterKey(obj);
            if (AfterConfirm(obj, FormMode.AddNew).Success)
            {
                IResult addRestult = ServiceAddNewCommit(obj);
                    RouteData routeData = new RouteData();
                    routeData.Values.Add("PrimaryKey", GetMasterKey(obj));
                    string url = string.Empty;
                    if (!string.IsNullOrEmpty(ReturnUrl) && RedirectToMasterForm)
                        url = Url.Action("Index", MasterControllerName, new { PageNumber = 1, PageSize = 10 });
                    else
                        url = Url.Action("Index", FormModel.ControllerName, new { Parameter.PrimaryKey });
                    string messageUrl = Url.Action("_MessageBox", FormModel.ControllerName, new { Result = addRestult });
                    TempData["Restult"] = addRestult;
                    return Json(new { success = true, RedirectToMaster = RedirectToMasterForm, url, target =$"{FormModel.DisplayForm}replacetarget", messageUrl });
            }
            else
            {
                BeforeAddorUpdate(Parameter);
                string url = string.Empty;
                result = AfterConfirm(obj, FormMode.AddNew);
                string messageUrl = Url.Action("_MessageBox", FormModel.ControllerName, new { Result = result });
                url = Url.Action("Index", FormModel.ControllerName, new { Parameter.PrimaryKey });
                TempData["Restult"] = result;
                return Json(new { success = false, RedirectToMaster = RedirectToMasterForm, url, target =$"{FormModel.DisplayForm}replacetarget", messageUrl });
                    //return PartialView(FormModel.AddNewForm, obj);
                }
        }

        public virtual PartialViewResult _MessageBox(IResult Result)
        {
            Result = TempData["Restult"] as Result;
            return PartialView(Result);
        }

        [HttpGet]
        public virtual ActionResult Delete(FormDataRequest Parameter)
        {
            if (Parameter.PrimaryKey == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            FormModel.Entity = Service.GetSingle(Parameter.PrimaryKey);

            if (FormModel.Entity == null)
            {
                return HttpNotFound();
            }
            return PartialView("Delete", FormModel);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public virtual ActionResult DeleteConfirmed(FormModel<TViewModel> obj)
        {
            FormDataRequest Parameter = new FormDataRequest();
            Parameter.PrimaryKey = GetMasterKey(obj.Entity);
            SetSystemValue(obj.Entity, FormMode.Delete);
            IResult deleteResult = ServiceDeleteCommit(obj.Entity);
            if (deleteResult.InnerResults.Any(r => r.Success.Equals(true)))
            {
                RouteData routeData = new RouteData();
                routeData.Values.Add("Key", GetMasterKey(obj.Entity));
                string url = Url.Action("Index", FormModel.ControllerName, new { Parameter.PrimaryKey });
                string messageUrl = Url.Action("_MessageBox", FormModel.ControllerName, new { Result = deleteResult });
                TempData["Restult"] = deleteResult;
                return Json(new { success = true, url, target = string.Format("{0}{1}", FormModel.DisplayForm, "replacetarget"), messageUrl });
            }
            else
            {
                BeforeAddorUpdate(Parameter);
                result.InnerResults.Add(result);
                return PartialView(DeleteForm, obj);
            }
        }

        [HttpPost, ActionName("Edit")]
        [ValidateAntiForgeryToken]
        public virtual ActionResult Edit(FormModel<TViewModel> obj)
        {
            FormDataRequest Parameter = new FormDataRequest();
            Parameter.PrimaryKey = GetMasterKey(obj.Entity);
            TViewModel ViewModel = obj.Entity;
            if (AfterConfirm(ViewModel, FormMode.Modify).Success)
            {
                IResult result = this.result;
                result.InnerResults.Add(Service.Update(SetSystemValue(obj.Entity, FormMode.Modify)));
                if (result.InnerResults.Any(r => r.Success.Equals(true)))
                {
                    RouteData routeData = new RouteData();
                    routeData.Values.Add("PrimaryKey", GetMasterKey(obj.Entity));
                    string url = Url.Action("Index", FormModel.ControllerName, new { Parameter.PrimaryKey });
                    string messageUrl = Url.Action("_MessageBox", FormModel.ControllerName, new { Result = result });
                    TempData["Restult"] = result;
                    return Json(new { success = true, url, target = string.Format("{0}{1}", FormModel.DisplayForm, "replacetarget"), messageUrl });
                }
                else
                {
                    BeforeAddorUpdate(Parameter);
                    result.InnerResults.Add(result);
                    return PartialView(EditForm, obj);
                }
            }
            else
            {
                BeforeAddorUpdate(Parameter);
                result.InnerResults.Add(AfterConfirm(ViewModel, FormMode.Modify));
                return View(obj);
            }
        }

        [HttpGet]
        public virtual ActionResult Edit(FormDataRequest Parameter)
        {
            if (Parameter.PrimaryKey == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            BeforeAddorUpdate(Parameter);

            FormModel.Entity = Service.GetSingle(Parameter.PrimaryKey);

            if (FormModel.Entity == null)
            {
                return HttpNotFound();
            }
            return PartialView("Edit", FormModel);
        }

        public virtual ActionResult Index(int? PageIndex)
        {
            FormDataRequest Parameter = new FormDataRequest();
            int _PageIndex = 1;
            if (!PageIndex.Equals(null))
                _PageIndex = (int)PageIndex;
            Initial(Parameter);
            try
            {
                FormModel.DataList = Service.GetAll().AsPagination(_PageIndex);
            }
            catch (Exception ex)
            {
                result.InnerResults.Add(new Result() { Exception = ex, Messages = ex.Message, Success = false });
                throw ex;
            }
            ModelState.Clear();
            return PartialView("_DetailIndex", FormModel);
        }

        //[HttpPost]
        public virtual ActionResult Read(FormDataRequest Parameter)
        {
            var formValidation = new FormDataRequestPagingValidator().Valid(Parameter);
            if (!formValidation.IsValid)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            Initial(Parameter);
            try
            {
                FormModel.DataList = Service.GetAll().AsPagination(Parameter.PageNumber);
            }
            catch (Exception ex)
            {
                result.InnerResults.Add(new Result() { Exception = ex, Messages = ex.Message, Success = false });
            }
            return PartialView(FormModel.DisplayForm, FormModel);
        }

        public virtual string GetMasterKey(TViewModel obj)
        {
            string Key = string.Empty;
            PropertyInfo[] properties = obj.GetType().GetProperties();
            foreach (PropertyInfo property in properties)
            {
                if (Attribute.GetCustomAttribute(property, typeof(KeyAttribute)) is KeyAttribute attribute) // This property has a KeyAttribute
                    Key = (string)property.GetValue(obj);
            }

            return Key;
        }

        public abstract Result Initial(FormDataRequest Parameter);

        public abstract Result AfterConfirm(TViewModel obj, FormMode mode);

        public abstract Result BeforeAddorUpdate(FormDataRequest Parameter);

        public virtual TViewModel SetSystemValue(TViewModel obj, FormMode mode)
        {
            PropertyInfo[] properties = obj.GetType().GetProperties();
            switch (mode)
            {
                case FormMode.AddNew:

                    #region 新增

                    foreach (PropertyInfo property in properties)
                    {
                        var attribute = Attribute.GetCustomAttribute(property, typeof(KeyAttribute)) as KeyAttribute;
                        if (attribute != null) // This property has a KeyAttribute
                            property.SetValue(obj, ISysSeqService.GetsysKey("SEQ_RPT"));
                        if (property.Name.Contains("SERIAL_KEY") && property.PropertyType == typeof(int))
                            property.SetValue(obj, 1);
                        if (property.Name.Equals("ACTIVE"))
                            property.SetValue(obj, "Y");
                        if (property.Name.Equals("TRX_MODE"))
                            property.SetValue(obj, mode.ToString());
                        if (property.Name.Equals("TRX_DATE"))
                            property.SetValue(obj, ISysSeqService.GetSysDateTime());
                        if (property.Name.Equals("TRX_USER_KEY"))
                            property.SetValue(obj, HttpContext.User.GetUserKey());
                        if (property.Name.Equals("TRX_USER_SERIAL_KEY"))
                            property.SetValue(obj, 1);
                        if (property.Name.Equals("LOCAL_HOST_IP"))
                            property.SetValue(obj, Request.UserHostAddress);
                        if (property.Name.Equals("LOCAL_HOST_NAME"))
                            property.SetValue(obj, Request.Url.Host);
                    }

                    #endregion 新增

                    break;

                case FormMode.Modify:

                    #region 修改

                    string originaluser = string.Empty;
                    foreach (PropertyInfo property in properties)
                    {
                        if (property.Name.Contains("SERIAL_KEY") && property.PropertyType == typeof(int))
                            property.SetValue(obj, (int)property.GetValue(obj) + 1);
                        if (property.Name.Equals("TRX_MODE"))
                            property.SetValue(obj, mode.ToString());
                        if (property.Name.Equals("TRX_DATE"))
                            property.SetValue(obj, ISysSeqService.GetSysDateTime());
                        if (property.Name.Equals("TRX_USER_SERIAL_KEY"))
                            property.SetValue(obj, 1);

                        if (property.Name.Equals("TRX_USER_KEY"))
                        {
                            originaluser = (string)property.GetValue(obj);
                            property.SetValue(obj, HttpContext.User.GetUserKey());
                        }
                        if (property.Name.Equals("TRX_USER_SERIAL_KEY"))
                        {
                            if (HttpContext.User.GetUserKey().Equals(originaluser))
                                property.SetValue(obj, (int)property.GetValue(obj) + 1);
                            else
                                property.SetValue(obj, 1);
                        }

                        if (property.Name.Equals("LOCAL_HOST_IP"))
                            property.SetValue(obj, Request.UserHostAddress);
                        if (property.Name.Equals("LOCAL_HOST_NAME"))
                            property.SetValue(obj, Request.Url.Host);
                    }

                    #endregion 修改

                    break;

                case FormMode.Delete:

                    #region 刪除

                    foreach (PropertyInfo property in properties)
                    {
                        if (property.Name.Contains("SERIAL_KEY") && property.PropertyType == typeof(int))
                            property.SetValue(obj, (int)property.GetValue(obj) + 1);
                        if (property.Name.Equals("TRX_MODE"))
                            property.SetValue(obj, mode.ToString());
                        if (property.Name.Equals("TRX_DATE"))
                            property.SetValue(obj, ISysSeqService.GetSysDateTime());
                        if (property.Name.Equals("TRX_USER_SERIAL_KEY"))
                            property.SetValue(obj, 1);
                        if (property.Name.Equals("TRX_USER_KEY"))
                        {
                            originaluser = (string)property.GetValue(obj);
                            property.SetValue(obj, HttpContext.User.GetUserKey());
                        }
                        if (property.Name.Equals("TRX_USER_SERIAL_KEY"))
                            property.SetValue(obj, (int)property.GetValue(obj) + 1);
                        if (property.Name.Equals("LOCAL_HOST_IP"))
                            property.SetValue(obj, Request.UserHostAddress);
                        if (property.Name.Equals("LOCAL_HOST_NAME"))
                            property.SetValue(obj, Request.Url.Host);
                    }

                    #endregion 刪除

                    break;
            }

            return obj;
        }

        public virtual ActionResult List(string PrimaryKey)
        {
            throw new NotImplementedException();
        }

        [RequireRequestValue("PrimaryKey")]
        public virtual ActionResult Index(string PrimaryKey, int? PageIndex)
        {
            FormDataRequest Parameter = new FormDataRequest();
            if (this.IsDetialEditForm)
            {
                FormModel.MasterPrimaryKey = PrimaryKey;
                Parameter.MasterPrimaryKey = PrimaryKey;
            }

            int _PageIndex = 1;
            if (!PageIndex.Equals(null))
                _PageIndex = (int)PageIndex;
            Initial(Parameter);
            try
            {
                if (FormModel.DataList == null)
                    FormModel.DataList = Service.GetAll(MasterFieldExpression(PrimaryKey)).AsPagination(_PageIndex);
            }
            catch (Exception ex)
            {
                result.InnerResults.Add(new Result() { Exception = ex, Messages = ex.Message, Success = false });
                throw ex;
            }
            ModelState.Clear();
            return PartialView("_DetailIndex", FormModel);
        }

        [HttpPost]
        //[RequireRequestValue("key")]
        public ActionResult DetailRead(string PrimaryKey, int PageIndex)
        {
            FormDataRequest Parameter = new FormDataRequest();
            if (this.IsDetialEditForm)
                FormModel.MasterPrimaryKey = PrimaryKey;
            Initial(Parameter);
            try
            {
                FormModel.DataList = Service.GetAll(MasterFieldExpression(PrimaryKey)).AsPagination(PageIndex);
            }
            catch (Exception ex)
            {
                result.InnerResults.Add(new Result() { Exception = ex, Messages = ex.Message, Success = false });
            }
            return PartialView(FormModel.DisplayForm, FormModel);
        }
    }
}