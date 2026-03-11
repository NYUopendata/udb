using System;
using System.Web.Mvc;
using IP_Web.Service.System.Interface;
using IP_Web.DataAccess.Repository.Repository;
using IP_Web.Service.System;
using System.Net;
using System.Reflection;
using System.ComponentModel.DataAnnotations;
using OpenData.ActionFilter;
using OpenData.Models;
using IP_Web.Domain.Service.Interface;
using Infrastructure.UI.Pagination;
using Infrastructure.WebExtension.Form.Controller.Interface;
using Infrastructure.WebExtension.Form.FormAction.Interface;
using Infrastructure.WebExtension.Form.FormInfo.Interface;
using Infrastructure.WebExtension.Form.FormModel;
using Infrastructure.Helper.Result;
using Infrastructure.WebExtension.ActionFilter;
using Infrastructure.WebExtension.Form;
using Infrastructure.Helper.Result.Interface;
using Infrastructure.WebExtension.Form.FormModel.Interface;
using OpenData.Validators;

namespace OpenData.Controllers.ReportBase
{
    [SessionExpireFilter]
    [CreateMenu]
    [ActionTimeAttribute]
    public abstract class MasterBaseController<TViewModel, TEntity, TRepository> : Controller, IBaseController<TViewModel, TEntity, TRepository>, IFormAction<TViewModel>, IFormInfo
    where TEntity : class
    {
        public abstract string AddNewForm { get; }
        public abstract string EditForm { get; }
        public abstract string DeleteForm { get; }
        public abstract bool IsDetialEditForm { get; }

        public string ControllerName { get; set; }
        public string DisplayForm { get; set; }
        public string FormName { get; set; }
        public string FilterForm { get; set; }
        public string RptType { get; set; }

        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        internal FormModel<TViewModel> FormModel { get; }
        internal ISysSequenceService ISysSeqService;
        internal IService<TViewModel, TEntity, TRepository> Service;
        internal Result result;

        public MasterBaseController(IService<TViewModel, TEntity, TRepository> service)
        {
            Service = service;
            FormModel = new FormModel<TViewModel>();
            result = new Result(true);
            FormModel.ControllerName = ControllerName;
            FormModel.DisplayForm = DisplayForm;
            FormModel.AddNewForm = AddNewForm;
            FormModel.EditForm = EditForm;
            FormModel.DeleteForm = DeleteForm;
            FormModel.FormName = FormName;
            FormModel.FilterForm = FilterForm;
            FormModel.IsDetialEditForm = IsDetialEditForm;
            this.ISysSeqService = new SysSequenceService();
        }

        [HttpGet]
        [PagingAttribute]
        public ActionResult AddNew(FormDataRequest Parameter)
        {
            FormModel.PageNumber = Parameter.PageNumber;
            FormModel.PageSize = Parameter.PageSize;
            BeforeAddorUpdate(Parameter);
            return View(FormModel.AddNewForm);
        }

        [HttpPost, ActionName("AddNew")]
        [ValidateAntiForgeryToken]
        public ActionResult AddNew(TViewModel obj)
        {
            int PageNumber = int.Parse(Request["PageNumber"].ToString());
            int PageSize = int.Parse(Request["PageSize"].ToString());
            if (AfterConfirm(obj, FormMode.AddNew).Success)
            {
                IResult addRestult = Service.Add(SetSystemValue(obj, FormMode.AddNew));
                if (addRestult.Success)
                {
                    return RedirectToAction("Index", new { PageSize = PageSize, PageNumber = PageNumber });
                }
                else
                {
                    BeforeAddorUpdate(new FormDataRequest());
                    result.Success = addRestult.Success;
                    result.InnerResults.Add(addRestult);
                    return View(FormModel.AddNewForm, obj);
                }
            }
            else
            {
                BeforeAddorUpdate(new FormDataRequest());
                result.InnerResults.Add(AfterConfirm(obj, FormMode.AddNew));
                return View(FormModel.AddNewForm, obj);
            }
        }

        [HttpGet]
        public ActionResult Delete(FormDataRequest Parameter)
        {
            FormModel.PageNumber = Parameter.PageNumber;
            FormModel.PageSize = Parameter.PageSize;
            if (Parameter.PrimaryKey == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            FormModel.Entity = Service.GetSingle(Parameter.PrimaryKey);

            if (FormModel.Entity == null)
            {
                return HttpNotFound();
            }
            return View(FormModel.DeleteForm, FormModel);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(FormModel<TViewModel> obj)
        {
            SetSystemValue(obj.Entity, FormMode.Delete);
            IResult result = Service.Delete(obj.Entity);
            if (result.Success)
            {
                return RedirectToAction("Index", new { PageSize = obj.PageSize, PageNumber = obj.PageNumber });
            }
            else
            {
                BeforeAddorUpdate(new FormDataRequest());
                result.InnerResults.Add(result);
                return View(FormModel.DeleteForm, obj);
            }
        }

        [HttpPost, ActionName("Edit")]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(FormModel<TViewModel> obj)
        {
            TViewModel ViewModel = obj.Entity;
            if (AfterConfirm(ViewModel, FormMode.Modify).Success)
            {
                IResult result = Service.Update(SetSystemValue(ViewModel, FormMode.Modify));
                if (result.Success)
                {
                    return RedirectToAction("Index", new { PageSize = obj.PageSize, PageNumber = obj.PageNumber });
                }
                else
                {
                    BeforeAddorUpdate(new FormDataRequest());
                    result.InnerResults.Add(result);
                    return View(FormModel.EditForm, obj);
                }
            }
            else
            {
                BeforeAddorUpdate(new FormDataRequest());
                result.InnerResults.Add(AfterConfirm(ViewModel, FormMode.AddNew));
                return View(FormModel.EditForm, obj);
            }
        }

        public ActionResult Edit(FormDataRequest Parameter)
        {
            FormModel.PageNumber = Parameter.PageNumber;
            FormModel.PageSize = Parameter.PageSize;
            if (Parameter.PrimaryKey == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Result systemResult = BeforeAddorUpdate(Parameter);
            if (!systemResult.Success)
            {
                return PartialView("_MessageBox", systemResult);
            }
            FormModel.Entity = Service.GetSingle(Parameter.PrimaryKey);

            if (FormModel.Entity == null)
            {
                return HttpNotFound();
            }
            return View(FormModel.EditForm, FormModel);
        }

        public virtual PartialViewResult _MessageBox(IResult Result)
        {
            Result = TempData["Restult"] as Result;
            return PartialView(Result);
        }

        [HttpGet]
        public ActionResult Index(int? PageNumber)
        {
            int pageIndex = 1;
            if (!PageNumber.Equals(null))
                this.PageIndex = (int)PageNumber;
            else
                this.PageIndex = pageIndex;
            Result InitialResult = Initial(new FormDataRequest());
            try
            {
                if (FormModel.DataList == null)
                    FormModel.DataList = Service.GetAll().AsPagination(this.PageIndex);
                //FormModel.PageNumber = this.PageIndex;
                //FormModel.PageNumber = FormModel.DataList.PageSize;
                ViewData["PageNumber"] = PageNumber;
                ViewData["PageSize"] = FormModel.DataList.PageSize;
            }
            catch (Exception ex)
            {
                result.InnerResults.Add(new Result() { Exception = ex, Messages = ex.Message, Success = false });
                throw ex;
            }

            return View(FormModel);
        }

        [HttpPost]
        [PagingAttribute]
        public ActionResult Read(FormDataRequest Parameter)
        {
            var formValidation = new FormDataRequestPagingValidator().Valid(Parameter);
            if (!formValidation.IsValid)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            try
            {
                this.PageIndex = Parameter.PageNumber;
                this.PageSize = Parameter.PageSize > 0 ? Parameter.PageSize : 10;
                Initial(Parameter);
                if (FormModel.DataList == null)
                    FormModel.DataList = Service.GetAll().AsPagination(Parameter.PageNumber, Parameter.PageSize);
                //FormModel.PageNumber = Parameter.PageNumber;
                //FormModel.PageNumber = Parameter.PageSize;
            }
            catch (Exception ex)
            {
                result.InnerResults.Add(new Result() { Exception = ex, Messages = ex.Message, Success = false });
            }
            return PartialView(FormModel.DisplayForm, FormModel);
        }

        public TViewModel SetSystemValue(TViewModel obj, FormMode mode)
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

        public abstract Result Initial(FormDataRequest Parameter);

        public abstract Result BeforeAddorUpdate(FormDataRequest Parameter);

        public abstract Result AfterConfirm(TViewModel obj, FormMode mode);
    }
}