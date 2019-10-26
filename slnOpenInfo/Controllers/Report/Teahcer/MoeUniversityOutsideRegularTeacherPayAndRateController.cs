using IP_Web.Domain.Teacher.ServiceLayer.ViewModel;
using OpenData.Controllers.ReportBase;
using OpenData.Models.ComBoBoxList;
using System.Web.Mvc;
using IP_Web.Domain.Teacher.ServiceLayer.Interface;
using IP_Web.Domain.Service.Interface;
using IP_Web.Service.Report.Interface;
using IP_Web.Domain.Teacher.ServiceLayer.StatDefinition;
using Infrastructure.WebExtension.Form.FormModel.Report.Interface;
using Infrastructure.WebExtension.Form;
using Infrastructure.Helper.Result;
using Infrastructure.Helper.Result.Interface;

namespace OpenData.Controllers.Report.Teahcer
{
    public class MoeUniversityOutsideRegularTeacherPayAndRateController : ReportBaseController<MoeUniversityOutsideRegularTeacherPayAndRateViewModel>
    {
        // GET: StatUniversityRegistrationRateStatistics
        public MoeUniversityOutsideRegularTeacherPayAndRateController(
            IMoeUniversityOutsideRegularTeacherPayAndRateService moeUniversityOutsideRegularTeacherPayAndRateService
            , IReadOnlyAppService<MoeUniversityOutsideRegularTeacherPayAndRateViewModel> readOnlyReportService
            , IStatCardAppService<MoeUniversityOutsideRegularTeacherPayAndRateViewModel> statCardAppService
            , IReadOnlyReportModel<MoeUniversityOutsideRegularTeacherPayAndRateViewModel> formModel
            , MoeUniversityOutsideRegularTeacherPayAndRateDefinitionCollection moeUniversityOutsideRegularTeacherPayAndRateDefinitionCollection
            ) : base(readOnlyReportService, statCardAppService, formModel)
        {
            FormModel.ControllerName = "MoeUniversityOutsideRegularTeacherPayAndRate";
            FormModel.DisplayForm = "_PartialMoeUniversityOutsideRegularTeacherPayAndRateList";
            FormModel.FilterForm = "_PartialMoeUniversityOutsideRegularTeacherPayAndRateFilter";
            FormModel.RptType = "教職類";
            FormModel.DefinitionCollection = moeUniversityOutsideRegularTeacherPayAndRateDefinitionCollection;
        }

        public override string CardForm => "_PartialSirdUniversityOutsideTeacherAndRateCard";

        [ValidateAntiForgeryToken]
        public override IResult Initial(FormDataRequest Parameter)
        {
            Result InitialResult = new Result();
            ///Check
            ///
            //var PeriodList = ContextManager.GetObjectSet(new SYS_RPT_MST(), "RPT_MST")
            //    .Where(x => x.ACTIVE.Equals("Y") && x.YEAR.Equals("106")).Select(c => new { c.YEAR }).Distinct().AsNoTracking().ToList();

            //ViewBag.PeriodList = new SelectList(PeriodList.ToList(), "DATA_ID", "DATA_NAME");
            ViewBag.BuildTypeList = SystemComboBoxList.GetBuildTypeList();
            ViewBag.universityTypeList = SystemComboBoxList.GetUniversityTypeList();
            ViewBag.universityList = DropDownList.GetCurrentUniversityList();

            FormModel.Entity = new MoeUniversityOutsideRegularTeacherPayAndRateViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}