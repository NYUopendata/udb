using IP_Web.Domain.Form;
using IP_Web.Domain.Form.FormModel;
using IP_Web.Domain.Form.Interface;
using IP_Web.Domain.Helper.PageParameter;
using IP_Web.Domain.Helper.Result;
using IP_Web.Domain.Service.Interface;
using IP_Web.Extension.Pagination;
using MediaLiteracyBackend.Models.BaseController.Interface;
using MediaLiteracyBackend.Models.Form.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace MediaLiteracyBackend.Models.BaseController
{
    public abstract class ReadOnlyBaseController<TViewModel> : Controller, IBaseController<TViewModel>, IBaseAction<TViewModel>, IFilterAction<TViewModel>, IReadOnlyFormInfo
           where TViewModel : class
    {
        public abstract string ControllerName { get; }

        public abstract string RptType { get; }

        public abstract string FormName { get; }

        public abstract string DisplayForm { get; }

        public abstract string FilterForm { get; }

        public ReadOnlyFormModel<TViewModel> FormModel { get; set; }

        protected IReadOnlyAppService<TViewModel> ReadOnlyAppReportService;

        protected IReportBaseSetting ReportBaseSetting;

        /// <summary>
        /// 執行結果
        /// </summary>
        protected Result result;

        protected int DefaultPageNumber = 1;

        protected int DefaultPageSize = 10;

        /// <summary>
        /// 建構子
        /// </summary>
        /// <param name="service"></param>
        public ReadOnlyBaseController(IReadOnlyAppService<TViewModel> _ReadOnlyAppReportService)
        {
            ReadOnlyAppReportService = _ReadOnlyAppReportService;
            ReportBaseSetting = _ReadOnlyAppReportService as IReportBaseSetting;
            FormModel = new ReadOnlyFormModel<TViewModel>();
            result = new Result(true);
            FormModel.ControllerName = ControllerName;
            FormModel.DisplayForm = DisplayForm;
            FormModel.FilterForm = FilterForm;
            FormModel.FormName = FormName;
            FormModel.RptType = RptType;
        }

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
            IEnumerable<TViewModel> FilterDate = FilterExecuting(Parameter);
            IParameterRequest Param = ParameterTranslate.Deserialize<ParameterRequest>(Parameter);
            return FilterDate.AsPagination(Param.PageNumber, Param.PageSize);
        }

        public IEnumerable<TViewModel> FilterExecuting(string Parameter)
        {
            return ReadOnlyAppReportService.GetAll(Parameter);
        }

        public ActionResult Index(int? PageNumber)
        {
            FormDataRequest Parameter = new FormDataRequest();
            int _PageIndex = 1;
            if (!PageNumber.Equals(null))
                _PageIndex = (int)PageNumber;
            Initial(Parameter);
            FormModel.PageNumber = DefaultPageNumber;
            FormModel.PageSize = DefaultPageSize;
            try
            {
				if (FormModel.DataList == null)
					FormModel.DataList = ReadOnlyAppReportService.GetAll(null).AsPagination(_PageIndex);
				ViewData["PageNumber"] = PageNumber;
				ViewData["PageSize"] = FormModel.DataList.PageSize;
			}
            catch (Exception ex)
            {
                result.InnerResults.Add(new Result() { Exception = ex, Messages = ex.Message, Success = false });
                throw ex;
            }
            return View("_ReportBasePage", FormModel);
        }

        public abstract Result Initial(FormDataRequest Parameter);

        public ActionResult Read(FormDataRequest Parameter)
        {
            try
            {
                FormModel.DataList = FilterExecuted(Parameter.FilterParameters);
                IParameterRequest Param = ParameterTranslate.Deserialize<ParameterRequest>(Parameter.FilterParameters);
                if (Param.PageSize == 0)
                    Param.PageSize = DefaultPageSize;
                FormModel.PageNumber = Parameter.PageNumber;
                FormModel.PageSize = Parameter.PageSize;
            }
            catch (Exception ex)
            {
                result.InnerResults.Add(new Result() { Exception = ex, Messages = ex.Message, Success = false });
            }
            return PartialView(FormModel.DisplayForm, FormModel);
        }
    }
}