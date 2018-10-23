using C1MvcQueryCheck.Models.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using IP_Web.Service.Base.BaseModel;
using C1MvcQueryCheck.Models;
using IP_Web.Service.BaseModel;
using IP_Web.Service.Base.BaseInterface;
using IP_Web.Service.System.Interface;
using IP_Web.DataAccess.Repository.Repository;
using IP_Web.Service.System;
using IP_Web.Extension.Pagination;
using IP_Web.Service.BaseInterface;
using System.Net;
using System.Reflection;
using System.ComponentModel.DataAnnotations;
using System.Linq.Expressions;
using System.Web.Routing;
using C1MvcQueryCheck.Models.DataRequest;
using C1MvcQueryCheck.Models.FormModel;

namespace C1MvcQueryCheck.Controllers.ReportBase
{
    [SessionExpireFilter]
    public abstract class DetailBaseController<M, T, E> : Controller, IBaseController<M, T, E>, IFormAction<M>, IFormInfo, IFormMasterDetail, IDetialFormAction
    where T : class
    where E :RepositoryBase<T>
    {
        public abstract string AddNewForm { get; }
        public abstract string ControllerName { get; }
        public abstract string MasterControllerName { get; }
        public abstract string DeleteForm { get; }
        public abstract string DisplayForm { get; }
        public abstract string EditForm { get; }
        public abstract string FormName { get; }
        public abstract bool IsDetialEditForm { get; }
        public abstract Expression<Func<T, bool>> MasterFieldExpression(string value);
        public FormModel<M> FormModel { get; }
        public ISysSequenceService ISysSeqService;
        private RepositoryBase<T> EnityData;
        public IService<M, T, E> Service;
        public Result result;
        public DetailBaseController(IService<M, T, E> service, RepositoryBase<T> entity)
        {
            Service = service;
            EnityData = entity;
            FormModel = new FormModel<M>();
            result = new Result(true);
            FormModel.ControllerName = ControllerName;
            FormModel.DisplayForm = DisplayForm;
            FormModel.AddNewForm = AddNewForm;
            FormModel.EditForm = EditForm;
            FormModel.DeleteForm = DeleteForm;
            FormModel.FormName = FormName;
            FormModel.IsDetialEditForm = IsDetialEditForm;
            this.ISysSeqService = new SysSequenceService();
        }
        [HttpGet]
        public virtual ActionResult AddNew(FormDataRequest Parameter)
        {
            BeforeAddorUpdate(Parameter);
            return PartialView(FormModel.AddNewForm, FormModel.Entity);
        }

        protected virtual IResult ServiceAddNewCommit(M obj)
        {
            IResult addRestult = new Result();
            addRestult.InnerResults.Add(Service.Add(SetSystemValue(obj, FormMode.AddNew)));
            return addRestult;
        }

        protected virtual IResult ServiceDeleteCommit(M obj)
        {
            IResult deleteResult = new Result();
            deleteResult.InnerResults.Add(Service.Delete(obj));
            return deleteResult;
        }

        [HttpPost, ActionName("AddNew")]
        [ValidateAntiForgeryToken]
        public virtual ActionResult AddNew(M obj)
        {
            FormDataRequest Parameter = new FormDataRequest();
            Parameter.PrimaryKey = GetMasterKey(obj);
            IResult addRestult = ServiceAddNewCommit(obj);
            if (AfterConfirm(ref obj,FormMode.AddNew).Success)
            {
                if (addRestult.InnerResults.Any(r => r.Success.Equals(true)))
                {
                    RouteData routeData = new RouteData();
                    routeData.Values.Add("Key", GetMasterKey(obj));
                    string url = Url.Action("Index", ControllerName, new { Key = Parameter.PrimaryKey });
                    return Json(new { success = true, url = url });
                }
                else
                {
                    
                    BeforeAddorUpdate(Parameter);
                    result.Success = addRestult.Success;
                    result.InnerResults.Add(addRestult);
                    return PartialView(FormModel.AddNewForm, obj);
                }

            }
            else
            {
                BeforeAddorUpdate(Parameter);
                result.InnerResults.Add(AfterConfirm(ref obj, FormMode.AddNew));
                return PartialView(FormModel.AddNewForm, obj);
            }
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
        public virtual ActionResult DeleteConfirmed(FormModel<M> obj)
        {
            FormDataRequest Parameter = new FormDataRequest();
            Parameter.PrimaryKey = GetMasterKey(obj.Entity);
            IResult deleteResult = ServiceDeleteCommit(obj.Entity);
            if (deleteResult.InnerResults.Any(r => r.Success.Equals(true)))
            {
                SetSystemValue(obj.Entity, FormMode.Delete);
                RouteData routeData = new RouteData();
                routeData.Values.Add("Key", GetMasterKey(obj.Entity));
                string url = Url.Action("Index", ControllerName, new { Key = Parameter.PrimaryKey });
                return Json(new { success = true, url = url });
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
        public virtual ActionResult Edit(FormModel<M> obj)
        {
            FormDataRequest Parameter = new FormDataRequest();
            Parameter.PrimaryKey = GetMasterKey(obj.Entity);
            M ViewModel = obj.Entity;
            if (AfterConfirm(ref ViewModel, FormMode.Modify ).Success)
            {
                IResult result = Service.Update(SetSystemValue(obj.Entity, FormMode.Modify));
                if (result.Success)
                {
                    RouteData routeData = new RouteData();
                    routeData.Values.Add("Key", GetMasterKey(obj.Entity));
                    string url = Url.Action("Index", ControllerName, new { Key = Parameter.PrimaryKey });
                    return Json(new { success = true, url = url });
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
                result.InnerResults.Add(AfterConfirm(ref ViewModel, FormMode.Modify));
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
            string UserGroupKey = Request["MasterFiled"];
            try
            {
                FormModel.DataList = Service.GetAll().AsPagination(_PageIndex);
            }
            catch (Exception ex)
            {
                result.InnerResults.Add(new Result() { Exception = ex, Messages = ex.Message, Success = false });
                throw ex;
            }
            return PartialView("_DetailIndex",FormModel);
        }
        //[HttpPost]
        public virtual ActionResult Read(FormDataRequest Parameter)
        {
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

        public virtual string GetMasterKey(M obj)
        {
            string Key = string.Empty;
            PropertyInfo[] properties = obj.GetType().GetProperties();
            foreach (PropertyInfo property in properties)
            {
                var attribute = Attribute.GetCustomAttribute(property, typeof(KeyAttribute)) as KeyAttribute;
                if (attribute != null) // This property has a KeyAttribute
                    Key = (string)property.GetValue(obj);
            }

            return Key;
        }

        public abstract Result Initial(FormDataRequest Parameter);

        public abstract Result AfterConfirm(ref M obj, FormMode mode);

        public abstract Result BeforeAddorUpdate(FormDataRequest Parameter);

        public virtual M SetSystemValue(M obj, FormMode mode)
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
                            property.SetValue(obj,HttpContext.User.GetUserKey());
                        if (property.Name.Equals("TRX_USER_SERIAL_KEY"))
                            property.SetValue(obj, 1);
                        if (property.Name.Equals("LOCAL_HOST_IP"))
                            property.SetValue(obj, Request.UserHostAddress);
                        if (property.Name.Equals("LOCAL_HOST_NAME"))
                            property.SetValue(obj, Request.Url.Host);
                    }
                    #endregion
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
                            property.SetValue(obj,HttpContext.User.GetUserKey());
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
                    #endregion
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
                            property.SetValue(obj,HttpContext.User.GetUserKey());
                        }
                        if (property.Name.Equals("TRX_USER_SERIAL_KEY"))
                            property.SetValue(obj, (int)property.GetValue(obj) + 1);
                        if (property.Name.Equals("LOCAL_HOST_IP"))
                            property.SetValue(obj, Request.UserHostAddress);
                        if (property.Name.Equals("LOCAL_HOST_NAME"))
                            property.SetValue(obj, Request.Url.Host);
                    }
                    #endregion
                    break;
            }


            return obj;
        }

        public virtual ActionResult List(string key)
        {
            throw new NotImplementedException();
        }

        [RequireRequestValue("key")]
        public virtual ActionResult Index(string key, int? PageIndex)
        {
            FormDataRequest Parameter = new FormDataRequest();
            int _PageIndex = 1;
            if (!PageIndex.Equals(null))
                _PageIndex = (int)PageIndex;
            Initial(Parameter);
            try
            {
                if (FormModel.DataList == null)
                    FormModel.DataList = Service.GetAll(MasterFieldExpression(key)).AsPagination(_PageIndex);
            }
            catch (Exception ex)
            {
                result.InnerResults.Add(new Result() { Exception = ex, Messages = ex.Message, Success = false });
                throw ex;
            }
            return PartialView("_DetailIndex", FormModel);
        }
        [HttpPost]
        //[RequireRequestValue("key")]
        public ActionResult DetailRead(string key, int PageIndex)
        {
            FormDataRequest Parameter = new FormDataRequest();
            Initial(Parameter);
            try
            {
                FormModel.DataList = Service.GetAll(MasterFieldExpression(key)).AsPagination(PageIndex);
            }
            catch (Exception ex)
            {
                result.InnerResults.Add(new Result() { Exception = ex, Messages = ex.Message, Success = false });
            }
            return PartialView(FormModel.DisplayForm, FormModel);
        }
    }
}