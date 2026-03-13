using Infrastructure.Helper.PageParameter;
using Infrastructure.Helper.Result;
using Infrastructure.Helper.Result.Interface;
using Infrastructure.UI.Pagination;
using Infrastructure.WebExtension.ActionFilter;
using Infrastructure.WebExtension.Form;
using Infrastructure.WebExtension.Form.Controller.Interface;
using Infrastructure.WebExtension.Form.FormAction.Interface;
using Infrastructure.WebExtension.Form.FormModel;
using IP_Web.Domain.Service.Interface;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Net;
using Infrastructure.Helper.Validation.Specifications;
using OpenData.Validators;

namespace OpenData.Controllers.ReportBase
{
    public abstract class FilterFormBaseController<TViewModel, TEntity, TRepository> : Controller
        , IBaseController<TViewModel, TEntity, TRepository>
        , IBaseFormAction<TViewModel>
        , IFilterFormAction<TViewModel>
    {

        protected const int DefaultPageNumber = 1;

        protected const int DefaultPageSize = 10;

        protected IService<TViewModel, TEntity, TRepository> Service { get; set; }

        public abstract string BaseLayoutPage { get; }

        public Result result { get; set; }

        public FormModel<TViewModel> FormModel { get; set; }

        public FilterFormBaseController(IService<TViewModel, TEntity, TRepository> service)
        {
            Service = service;
            FormModel = new FormModel<TViewModel>();
            result = new Result(true);
        }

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
            if (!string.IsNullOrEmpty(Parameter.FilterParameters) && !new JsonParameterFormatSpecification().IsSatisfiedBy(Parameter.FilterParameters))
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            try
            {
                if (Parameter.PageSize == 0)
                    Parameter.PageSize = DefaultPageSize;
                FormModel.PageNumber = Parameter.PageNumber;
                FormModel.PageSize = Parameter.PageSize;
                FormModel.DataList = FilterExecuted(Parameter.FilterParameters);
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
            int pageNumber = DefaultPageNumber;
            int pageSize = DefaultPageSize;
            if (string.IsNullOrEmpty(Parameter) is false)
            {
                ParameterRequest Param = DeserializeParam(Parameter);
                var pagingResult = new ReportPagingParameterValidator().Valid(Param);
                if (!pagingResult.IsValid)
                    throw new InvalidOperationException("分頁參數無效");
                pageNumber = Param.PageNumber;
                pageSize = Param.PageSize;
            }

            IEnumerable<TViewModel> FilterData = FilterExecuting(Parameter);
            return FilterData.AsPagination(pageNumber, pageSize);
        }

        private ParameterRequest DeserializeParam(string Parameter)
        {
            try
            {
                return ParameterTranslate.Deserialize<ParameterRequest>(Parameter);
            }
            catch (JsonException)
            {
                throw new InvalidOperationException("參數格式錯誤");
            }
        }

        public abstract IResult Initial(FormDataRequest Parameter);

        public abstract IEnumerable<TViewModel> FilterExecuting(string Parameter);
    }
}