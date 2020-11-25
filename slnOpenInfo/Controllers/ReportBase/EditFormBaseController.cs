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
using IP_Web.Domain.Common;

namespace OpenData.Controllers.ReportBase
{
    [SessionExpireFilter]
    [CreateMenu]
    public abstract class EditFormBaseController<TViewModel, TEntity, TRepository> : FilterFormBaseController<TViewModel, TEntity, TRepository>
        , IEditFormAction<TViewModel>
         where TEntity : class
    {

        public virtual bool UsePartialEditPage => true;

        public virtual bool UsePartialDeletePage => true;

        private ISysSequenceService ISysSeqService { get; set; }

        public EditFormBaseController(IService<TViewModel, TEntity, TRepository> service, ISysSequenceService sysSeqService) :base(service)
        {

            Service = service;
            ISysSeqService = sysSeqService;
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
            if (UsePartialEditPage)
                return PartialView("Edit", FormModel);
            else
                return View(FormModel.EditForm, FormModel);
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
                    if (UsePartialEditPage)
                        return PartialView(model.EditForm, model);
                    else
                        return View(FormModel.EditForm, model);
                    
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
            if (UsePartialDeletePage)
                return PartialView("Delete", FormModel);
            else
                return View(FormModel.DeleteForm, FormModel);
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
                if (UsePartialDeletePage)
                    return PartialView(model.DeleteForm, FormModel);
                else
                    return View(FormModel.DeleteForm, FormModel);
            }
        }

        public virtual PartialViewResult _MessageBox(IResult Result)
        {
            Result = TempData["Restult"] as Result;
            return PartialView(Result);
        }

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