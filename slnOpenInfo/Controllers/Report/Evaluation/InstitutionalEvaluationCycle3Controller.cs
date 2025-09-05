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
    public class InstitutionalEvaluationCycle3Controller : ReportBaseController<InstitutionalEvaluationCycle3ViewModel>
    {
        public InstitutionalEvaluationCycle3Controller(
            IInstitutionalEvaluationCycle3Service InstitutionalEvaluationCycle3Service
            , IReadOnlyAppService<InstitutionalEvaluationCycle3ViewModel> readOnlyReportService
            , IStatCardAppService<InstitutionalEvaluationCycle3ViewModel> statCardAppService
            , IReadOnlyReportModel<InstitutionalEvaluationCycle3ViewModel> formModel
            , InstitutionalEvaluationCycle3DefinitionCollection InstitutionalEvaluationCycle3DefinitionCollection
            ) : base(readOnlyReportService, statCardAppService, formModel)
        {
            FormModel.ControllerName = "InstitutionalEvaluationCycle3";
            FormModel.DisplayForm = "_PartialInstitutionalEvaluationCycle3List";
            FormModel.FilterForm = "_PartialInstitutionalEvaluationCycle3Filter";
            FormModel.RptType = "校務評鑑";
            FormModel.DefinitionCollection = InstitutionalEvaluationCycle3DefinitionCollection;
        }

        public override string CardForm => "_PartialInstitutionalEvaluationCycle3Card";

        public override IEnumerable<InstitutionalEvaluationCycle3ViewModel> FilterExecuting(string Parameter)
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
            ViewBag.universityList = DropDownList.GetPrivateCurrentUniversityList();

            FormModel.Entity = new InstitutionalEvaluationCycle3ViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}