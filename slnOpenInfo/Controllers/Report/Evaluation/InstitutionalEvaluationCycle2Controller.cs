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
    public class InstitutionalEvaluationCycle2Controller : ReportBaseController<InstitutionalEvaluationCycle2ViewModel>
    {
        public InstitutionalEvaluationCycle2Controller(
            IInstitutionalEvaluationCycle2Service InstitutionalEvaluationCycle2Service
            , IReadOnlyAppService<InstitutionalEvaluationCycle2ViewModel> readOnlyReportService
            , IStatCardAppService<InstitutionalEvaluationCycle2ViewModel> statCardAppService
            , IReadOnlyReportModel<InstitutionalEvaluationCycle2ViewModel> formModel
            , InstitutionalEvaluationCycle2DefinitionCollection InstitutionalEvaluationCycle2DefinitionCollection
            ) : base(readOnlyReportService, statCardAppService, formModel)
        {
            FormModel.ControllerName = "InstitutionalEvaluationCycle2";
            FormModel.DisplayForm = "_PartialInstitutionalEvaluationCycle2List";
            FormModel.FilterForm = "_PartialInstitutionalEvaluationCycle2Filter";
            FormModel.RptType = "校務評鑑";
            FormModel.DefinitionCollection = InstitutionalEvaluationCycle2DefinitionCollection;
        }

        public override string CardForm => "_PartialInstitutionalEvaluationCycle2Card";

        public override IEnumerable<InstitutionalEvaluationCycle2ViewModel> FilterExecuting(string Parameter)
        {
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

            FormModel.Entity = new InstitutionalEvaluationCycle2ViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}