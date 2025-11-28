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
    public class InstitutionalEvaluationCycleTech1Controller : ReportBaseController<InstitutionalEvaluationCycleTech1ViewModel>
    {
        public InstitutionalEvaluationCycleTech1Controller(
            IInstitutionalEvaluationCycleTech1Service InstitutionalEvaluationCycleTech1Service
            , IReadOnlyAppService<InstitutionalEvaluationCycleTech1ViewModel> readOnlyReportService
            , IStatCardAppService<InstitutionalEvaluationCycleTech1ViewModel> statCardAppService
            , IReadOnlyReportModel<InstitutionalEvaluationCycleTech1ViewModel> formModel
            , InstitutionalEvaluationCycleTech1DefinitionCollection InstitutionalEvaluationCycleTech1DefinitionCollection
            ) : base(readOnlyReportService, statCardAppService, formModel)
        {
            FormModel.ControllerName = "InstitutionalEvaluationCycleTech1";
            FormModel.DisplayForm = "_PartialInstitutionalEvaluationCycleTech1List";
            FormModel.FilterForm = "_PartialInstitutionalEvaluationCycleTech1Filter";
            FormModel.RptType = "校務評鑑";
            FormModel.DefinitionCollection = InstitutionalEvaluationCycleTech1DefinitionCollection;
        }

        public override string CardForm => "_PartialInstitutionalEvaluationCycleTech1Card";

        public override IEnumerable<InstitutionalEvaluationCycleTech1ViewModel> FilterExecuting(string Parameter)
        {
            //取得財4更新時間
            //ViewBag.UpdateTime = EvaluationUrl.GetFinUrlUpdateTime();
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

            FormModel.Entity = new InstitutionalEvaluationCycleTech1ViewModel();

            // 分頁
            FormModel.DataList = dataList.AsPagination(DefaultPageNumber, DefaultPageSize);

            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}