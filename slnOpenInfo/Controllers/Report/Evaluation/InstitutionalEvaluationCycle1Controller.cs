using Infrastructure.Helper.Result;
using Infrastructure.Helper.Result.Interface;
using Infrastructure.UI.Pagination;
using Infrastructure.WebExtension.Form;
using IP_Web.Domain.Evaluation.ServiceLayer.Interface;
using IP_Web.Domain.Evaluation.ServiceLayer.StatDefinition;
using IP_Web.Domain.Evaluation.ServiceLayer.ViewModel;
using IP_Web.Domain.Report.WebExtension.Interface;
using IP_Web.Domain.Service.Interface;
using IP_Web.Service.Report.Interface;
using OpenData.Controllers.ReportBase;
using OpenData.Models.ComBoBoxList;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace OpenData.Controllers.Report.Evaluation
{
    public class InstitutionalEvaluationCycle1Controller : ReportBaseController<InstitutionalEvaluationCycle1ViewModel>
    {
        public InstitutionalEvaluationCycle1Controller(
            IInstitutionalEvaluationCycle1Service institutionalEvaluationCycle1Service
            , IReadOnlyAppService<InstitutionalEvaluationCycle1ViewModel> readOnlyReportService
            , IStatCardAppService<InstitutionalEvaluationCycle1ViewModel> statCardAppService
            , IReadOnlyReportModel<InstitutionalEvaluationCycle1ViewModel> formModel
            , InstitutionalEvaluationCycle1DefinitionCollection institutionalEvaluationCycle1DefinitionCollection
            ) : base(readOnlyReportService, statCardAppService, formModel)
        {
            FormModel.ControllerName = "InstitutionalEvaluationCycle1";
            FormModel.DisplayForm = "_PartialInstitutionalEvaluationCycle1List";
            FormModel.FilterForm = "_PartialInstitutionalEvaluationCycle1Filter";
            FormModel.RptType = "校務評鑑";
            FormModel.DefinitionCollection = institutionalEvaluationCycle1DefinitionCollection;
        }

        public override string CardForm => "_PartialInstitutionalEvaluationCycle1Card";

        public override IEnumerable<InstitutionalEvaluationCycle1ViewModel> FilterExecuting(string Parameter)
        {
            return base.FilterExecuting(Parameter);
        }

        public override IResult Initial(FormDataRequest Parameter)
        {
            Result InitialResult = new Result();

            // 取得資料，例如 _service 或直接 ReadOnlyAppReportService
            var dataList = ReadOnlyAppReportService.GetAll(null)
                           .Where(x => x.ACTIVE.Equals("N"))
                           .OrderBy(x => x.YEAR)
                           .ThenBy(x => x.UNIVERSITY_ID)
                           .ToList();

            FormModel.Entity = new InstitutionalEvaluationCycle1ViewModel();

            // 分頁
            FormModel.DataList = dataList.AsPagination(DefaultPageNumber, DefaultPageSize);

            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}