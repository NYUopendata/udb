using IP_Web.Domain.Evaluation.ServiceLayer.Interface;
using IP_Web.Domain.Evaluation.ServiceLayer.ViewModel;
using OpenData.Controllers.ReportBase;
using OpenData.Models.ComBoBoxList;
using System.Collections.Generic;
using IP_Web.Domain.Service.Interface;
using IP_Web.Service.Report.Interface;
using IP_Web.Domain.Evaluation.ServiceLayer.StatDefinition;
using IP_Web.Domain.Report.WebExtension.Interface;
using Infrastructure.WebExtension.Form;
using Infrastructure.Helper.Result;
using Infrastructure.Helper.Result.Interface;
using System.Linq;
using System.Web.Mvc;

namespace OpenData.Controllers.Report.Evaluation
{
    public class InstitutionalEvaluationCycle1Controller : ReportBaseController<InstitutionalEvaluationCycleViewModel>
    {
        public InstitutionalEvaluationCycle1Controller(
            IInstitutionalEvaluationCycle1Service iInstitutionalEvaluationCycle1Service
            , IReadOnlyAppService<InstitutionalEvaluationCycleViewModel> readOnlyReportService
            , IStatCardAppService<InstitutionalEvaluationCycleViewModel> statCardAppService
            , IReadOnlyReportModel<InstitutionalEvaluationCycleViewModel> formModel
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

        public override IEnumerable<InstitutionalEvaluationCycleViewModel> FilterExecuting(string Parameter)
        {
            //取得財4更新時間
            //ViewBag.UpdateTime = EvaluationUrl.GetFinUrlUpdateTime();
            return base.FilterExecuting(Parameter);
        }

        public override IResult Initial(FormDataRequest Parameter)
        {
            Result InitialResult = new Result();
            var PeriodList = ReadOnlyAppReportService.GetAll(null).Where(x => x.ACTIVE.Equals("Y")).Select(x => x.YEAR).Distinct().ToList();
            ViewBag.PeriodList = new SelectList(PeriodList.ToList(), "YEAR");
            ViewBag.BuildTypeList = SystemComboBoxList.GetBuildTypeList();
            ViewBag.universityTypeList = SystemComboBoxList.GetUniversityTypeList();
            ViewBag.universityList = DropDownList.GetPublicUniversityList();
            //ViewBag.UpdateTime = EvaluationUrl.GetFinUrlUpdateTime();

            FormModel.Entity = new InstitutionalEvaluationCycleViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}