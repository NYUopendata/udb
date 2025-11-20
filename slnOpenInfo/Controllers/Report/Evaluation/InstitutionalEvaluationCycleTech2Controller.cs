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
    public class InstitutionalEvaluationCycleTech2Controller : ReportBaseController<InstitutionalEvaluationCycleTech2ViewModel>
    {
        public InstitutionalEvaluationCycleTech2Controller(
            IInstitutionalEvaluationCycleTech2Service InstitutionalEvaluationCycleTech2Service
            , IReadOnlyAppService<InstitutionalEvaluationCycleTech2ViewModel> readOnlyReportService
            , IStatCardAppService<InstitutionalEvaluationCycleTech2ViewModel> statCardAppService
            , IReadOnlyReportModel<InstitutionalEvaluationCycleTech2ViewModel> formModel
            , InstitutionalEvaluationCycleTech2DefinitionCollection InstitutionalEvaluationCycleTech2DefinitionCollection
            ) : base(readOnlyReportService, statCardAppService, formModel)
        {
            FormModel.ControllerName = "InstitutionalEvaluationCycleTech2";
            FormModel.DisplayForm = "_PartialInstitutionalEvaluationCycleTech2List";
            FormModel.FilterForm = "_PartialInstitutionalEvaluationCycleTech2Filter";
            FormModel.RptType = "校務評鑑";
            FormModel.DefinitionCollection = InstitutionalEvaluationCycleTech2DefinitionCollection;
        }

        public override string CardForm => "_PartialInstitutionalEvaluationCycleTech2Card";

        public override IEnumerable<InstitutionalEvaluationCycleTech2ViewModel> FilterExecuting(string Parameter)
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

            FormModel.Entity = new InstitutionalEvaluationCycleTech2ViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}