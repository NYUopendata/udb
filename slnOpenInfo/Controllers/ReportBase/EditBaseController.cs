using IP_Web.Service.System;
using IP_Web.Service.System.Interface;
using System;
using System.ComponentModel.DataAnnotations;
using System.Reflection;
using System.Web.Mvc;
using System.Net;
using OpenData.ActionFilter;
using OpenData.Models;
using IP_Web.Domain.Service.Interface;
using Infrastructure.UI.Pagination;
using Infrastructure.WebExtension.Form.Controller.Interface;
using Infrastructure.WebExtension.Form.FormAction.Interface;
using Infrastructure.WebExtension.Form.FormInfo.Interface;
using Infrastructure.Authorzation.Interface;
using Infrastructure.WebExtension.Form.FormModel;
using Infrastructure.Helper.Result;
using Infrastructure.WebExtension.Form;
using Infrastructure.WebExtension.ActionFilter;
using Infrastructure.Helper.Result.Interface;
using Infrastructure.WebExtension.Form.FormModel.Interface;
using OpenData.Validators;

namespace OpenData.Controllers.ReportBase
{
    [SessionExpireFilter]
    [CreateMenu]
    public abstract class EditBaseController<TViewModel, TEntity, TRepository> : Controller, IBaseController<TViewModel, TEntity, TRepository>, IFormAction<TViewModel>, IFormInfo
    where TEntity : class

    {
        protected virtual new IOpenDataPrincipal User
        {
            get { return HttpContext.User as IOpenDataPrincipal; }
        }

        public string ControllerName { get; set; }

        /// <summary>
        /// 功能名稱
        /// </summary>
        public string FormName { get; set; }

        /// <summary>
        /// 顯示頁面
        /// </summary>
        public string DisplayForm { get; set; }

        /// <summary>
        /// 新增頁面
        /// </summary>
        public abstract string AddNewForm { get; }

        /// <summary>
        /// 修改頁面
        /// </summary>
        public abstract string EditForm { get; }

        /// <summary>
        /// 刪除頁面
        /// </summary>
        public abstract string DeleteForm { get; }

        public string FilterForm { get; set; }
        public string RptType { get; set; }
        public FormModel<TViewModel> FormModel { get; }

        private ISysSequenceService ISysSeqService;
        public IService<TViewModel, TEntity, TRepository> Service;
        public Result result;

        public EditBaseController(IService<TViewModel, TEntity, TRepository> service)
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
            this.ISysSeqService = new SysSequenceService();
        }

        public virtual ActionResult Index(int? PageNumber)
        {
            FormDataRequest Parameter = new FormDataRequest();
            int _PageIndex = 1;
            if (!PageNumber.Equals(null)&& !PageNumber.Equals(0))
                _PageIndex = (int)PageNumber;
            Initial(Parameter);
            try
            {
                if (FormModel.DataList == null)
                    FormModel.DataList = Service.GetAll().AsPagination(_PageIndex);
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
        public virtual ActionResult Read(FormDataRequest Parameter)
        {
            var formValidation = new FormDataRequestPagingValidator().Valid(Parameter);
            if (!formValidation.IsValid)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            try
            {
                FormModel.DataList = Service.GetAll().AsPagination(Parameter.PageNumber, Parameter.PageSize);
            }
            catch (Exception ex)
            {
                result.InnerResults.Add(new Result() { Exception = ex, Messages = ex.Message, Success = false });
            }
            return PartialView(FormModel.DisplayForm, FormModel);
        }

        [HttpGet]
        public virtual ActionResult Details(string Key)
        {
            throw new NotImplementedException();
        }

        [HttpGet]
        [PagingAttribute]
        public virtual ActionResult AddNew(FormDataRequest Parameter)
        {
            FormModel.PageNumber = Parameter.PageNumber;
            FormModel.PageSize = Parameter.PageSize;
            BeforeAddorUpdate(Parameter);
            return View(FormModel.AddNewForm);
        }

        [HttpPost, ActionName("AddNew")]
        [ValidateAntiForgeryToken]
        public virtual ActionResult AddNew(TViewModel obj)
        {
            int PageNumber = int.Parse(Request["PageNumber"].ToString());
            int PageSize = int.Parse(Request["PageSize"].ToString());
            if (AfterConfirm(obj, FormMode.AddNew).Success)
            {
                IResult addRestult = Service.Add(SetSystemValue(obj, FormMode.AddNew));
                if (addRestult.Success)
                {
                    return RedirectToAction("Index", new { PageSize, PageNumber });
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
        public virtual ActionResult Edit(FormDataRequest Parameter)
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
        public virtual ActionResult Edit(FormModel<TViewModel> obj)
        {
            //FormModel<M> test = Request.Params["EditModel"] as FormModel<M>;
            FormDataRequest Parameter = new FormDataRequest();
            TViewModel ViewModel = obj.Entity;
            if (AfterConfirm(ViewModel, FormMode.Modify).Success)
            {
                IResult result = Service.Update(SetSystemValue(ViewModel, FormMode.Modify));
                if (result.Success)
                {
                    string url = Url.Action("Index", ControllerName, new { obj.PageSize, obj.PageNumber });
                    return Json(new { success = true, url });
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
        public virtual ActionResult Delete(FormDataRequest Parameter)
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
        public virtual ActionResult DeleteConfirmed(FormModel<TViewModel> obj)
        {
            FormDataRequest Parameter = new FormDataRequest();
            IResult result = Service.Delete(SetSystemValue(obj.Entity, FormMode.Delete));
            if (result.Success)
            {
                string url = Url.Action("Index", ControllerName, new { obj.PageSize, obj.PageNumber });
                return Json(new { success = true, url });
            }
            else
            {
                BeforeAddorUpdate(Parameter);
                result.InnerResults.Add(result);
                return PartialView(DeleteForm, obj);
            }
        }

        public virtual PartialViewResult _MessageBox(IResult Result)
        {
            Result = TempData["Restult"] as Result;
            return PartialView(Result);
        }

        public abstract Result Initial(FormDataRequest Parameter);

        public abstract Result BeforeAddorUpdate(FormDataRequest Parameter);

        public abstract Result AfterConfirm(TViewModel obj, FormMode mode);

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