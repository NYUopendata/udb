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
using Infrastructure.WebExtension.Form.Controller.Interface;
using Infrastructure.UI.Pagination;
using IP_Web.Service.System.Interface;
using Infrastructure.WebExtension.Form.FormModel;
using Infrastructure.WebExtension.ActionFilter;
using System.Net;
using System.Reflection;
using OpenData.Models;
using System.ComponentModel.DataAnnotations;
using Infrastructure.Helper.PageParameter;

namespace OpenData.Controllers.ReportBase
{
    [SessionExpireFilter]
    [CreateMenu]
    public abstract class EditFormBaseController<TViewModel, TEntity, TRepository> : Controller, IBaseController<TViewModel, TEntity, TRepository>
        , IEditFormAction<TViewModel>
         where TEntity : class
    {

        protected const int DefaultPageNumber = 1;

        protected const int DefaultPageSize = 10;

        private ISysSequenceService ISysSeqService { get; set; }
        protected IService<TViewModel, TEntity, TRepository> Service { get; set; }
        /// <summary>
        /// 頁面Model
        /// </summary>
        public FormModel<TViewModel> FormModel { get; }

        public Result result { get; set; }

        public abstract string BaseLayoutPage { get; }

        public EditFormBaseController(IService<TViewModel, TEntity, TRepository> service)
        {
            Service = service;
            FormModel = new FormModel<TViewModel>();
            result = new Result(true);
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
        public ActionResult AddNew(TViewModel model)
        {
            int PageNumber = int.Parse(Request["PageNumber"].ToString());
            int PageSize = int.Parse(Request["PageSize"].ToString());
            if (AfterConfirm(model, FormMode.AddNew).Success)
            {
                IResult addRestult = Service.Add(SetSystemValue(model, FormMode.AddNew));
                if (addRestult.Success)
                {
                    return RedirectToAction("Index", new { PageSize, PageNumber });
                }
                else
                {
                    BeforeAddorUpdate(new FormDataRequest());
                    result.Success = addRestult.Success;
                    result.InnerResults.Add(addRestult);
                    return View(FormModel.AddNewForm, model);
                }
            }
            else
            {
                BeforeAddorUpdate(new FormDataRequest());
                result.InnerResults.Add(AfterConfirm(model, FormMode.AddNew));
                return View(FormModel.AddNewForm, model);
            }
        }

        [HttpGet]
        public ActionResult Edit(FormDataRequest Parameter)
        {
            FormModel.PageNumber = Parameter.PageNumber;
            FormModel.PageSize = Parameter.PageSize;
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

        [HttpPost, ActionName("Edit")]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(IEditFormModel<TViewModel> model)
        {
            FormDataRequest Parameter = new FormDataRequest();
            TViewModel ViewModel = model.Entity;
            if (AfterConfirm(ViewModel, FormMode.Modify).Success)
            {
                IResult result = Service.Update(SetSystemValue(ViewModel, FormMode.Modify));
                if (result.Success)
                {
                    string url = Url.Action("Index", model.ControllerName, new { model.PageSize, model.PageNumber });
                    return Json(new { success = true, url });
                }
                else
                {
                    BeforeAddorUpdate(Parameter);
                    result.InnerResults.Add(result);
                    return PartialView(model.EditForm, model);
                }
            }
            else
            {
                BeforeAddorUpdate(Parameter);
                result.InnerResults.Add(AfterConfirm(ViewModel, FormMode.Modify));
                return View(model);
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
            return PartialView("Delete", FormModel);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(IEditFormModel<TViewModel> model)
        {
            FormDataRequest Parameter = new FormDataRequest();
            IResult result = Service.Delete(SetSystemValue(model.Entity, FormMode.Delete));
            if (result.Success)
            {
                string url = Url.Action("Index", model.ControllerName, new { model.PageSize, model.PageNumber });
                return Json(new { success = true, url });
            }
            else
            {
                BeforeAddorUpdate(Parameter);
                result.InnerResults.Add(result);
                return PartialView(model.DeleteForm, model);
            }
        }

        public virtual PartialViewResult _MessageBox(IResult Result)
        {
            Result = TempData["Restult"] as Result;
            return PartialView(Result);
        }

        public abstract Result BeforeAddorUpdate(FormDataRequest Parameter);

        public abstract Result AfterConfirm(TViewModel obj, FormMode mode);

        public ActionResult Index(int? PageNumber)
        {
            FormDataRequest Parameter = new FormDataRequest();
            if (!PageNumber.Equals(null))
                FormModel.PageNumber = (int)PageNumber;
            else
                FormModel.PageNumber = DefaultPageNumber;
            FormModel.PageSize = DefaultPageSize;
            Initial(Parameter);
            if (string.IsNullOrEmpty(BaseLayoutPage))
                return View(FormModel);
            else
                return View(BaseLayoutPage, FormModel);
        }

        [HttpPost]
        [PagingAttribute]
        public ActionResult Read(FormDataRequest Parameter)
        {
            try
            {
                FormModel.DataList = FilterExecuted(Parameter.FilterParameters);
                if (Parameter.PageSize == 0)
                    Parameter.PageSize = DefaultPageSize;
                FormModel.PageNumber = Parameter.PageNumber;
                FormModel.PageSize = Parameter.PageSize;
            }
            catch (Exception ex)
            {
                result.InnerResults.Add(new Result() { Exception = ex, Messages = ex.Message, Success = false });
            }
            return PartialView(FormModel.DisplayForm, FormModel);
        }

        [HttpPost]
        public ActionResult Filter(string parameters)
        {
            FormModel.FilterParameters = parameters;
            FormModel.DataList = FilterExecuted(parameters);
            FormModel.PageNumber = FormModel.DataList.PageNumber;
            FormModel.PageSize = FormModel.DataList.PageSize;
            return PartialView(FormModel.DisplayForm, FormModel);
        }

        public IPagination<TViewModel> FilterExecuted(string Parameter)
        {
            IEnumerable<TViewModel> FilterData = FilterExecuting(Parameter);
            IParameterRequest Param = ParameterTranslate.Deserialize<ParameterRequest>(Parameter);
            return FilterData.AsPagination(Param.PageNumber, Param.PageSize);
        }

        public abstract IResult Initial(FormDataRequest Parameter);

        public abstract IEnumerable<TViewModel> FilterExecuting(string Parameter);

        public TViewModel SetSystemValue(TViewModel obj, FormMode mode)
        {
            PropertyInfo[] properties = obj.GetType().GetProperties();
            switch (mode)
            {
                case FormMode.AddNew:

                    #region 新增

                    foreach (PropertyInfo property in properties)
                    {
                        if (Attribute.GetCustomAttribute(property, typeof(KeyAttribute)) is KeyAttribute attribute) // This property has a KeyAttribute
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
                        if (property.Name.Contains("SERIAL_KEY") && !property.Name.Contains("TRX") && property.PropertyType == typeof(int))
                            property.SetValue(obj, (int)property.GetValue(obj) + 1);
                        if (property.Name.Equals("TRX_MODE"))
                            property.SetValue(obj, mode.ToString());
                        if (property.Name.Equals("TRX_DATE"))
                            property.SetValue(obj, ISysSeqService.GetSysDateTime());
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
    }
}