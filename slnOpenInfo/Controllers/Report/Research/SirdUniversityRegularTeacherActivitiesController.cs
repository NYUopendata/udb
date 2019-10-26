using IP_Web.Domain.Research.ServiceLayer.ViewModel;
using OpenData.Controllers.ReportBase;
using OpenData.Models.ComBoBoxList;
using IP_Web.Domain.Research.ServiceLayer.Interface;
using IP_Web.Domain.Service.Interface;
using Infrastructure.WebExtension.Form.FormModel.Report.Interface;
using Infrastructure.WebExtension.Form;
using Infrastructure.Helper.Result;
using Infrastructure.Helper.Result.Interface;

namespace OpenData.Controllers.Report.Research
{
    public class SirdUniversityRegularTeacherActivitiesController : ReportBaseController<SirdUniversityRegularTeacherActivitiesViewModel>
    {
        // GET: StatUniversityRegistrationRateStatistics
        public SirdUniversityRegularTeacherActivitiesController(
            ISirdUniversityRegularTeacherActivitiesService sirdUniversityRegularTeacherActivitiesService
            , IReadOnlyAppService<SirdUniversityRegularTeacherActivitiesViewModel> readOnlyReportService
            , IReadOnlyReportModel<SirdUniversityRegularTeacherActivitiesViewModel> formModel
            //, SirdUniversityRegularTeacherActivitiesDefinitionCollection sirdUniversityRegularTeacherActivitiesDefinitionCollection
            ) : base(readOnlyReportService, formModel)
        {
            FormModel.ControllerName = "SirdUniversityRegularTeacherActivities";
            FormModel.DisplayForm = "_PartialSirdUniversityRegularTeacherActivitiesList";
            FormModel.FilterForm = "_PartialSirdUniversityRegularTeacherActivitiesFilter";
            FormModel.RptType = "研究類";
            //FormModel.DefinitionCollection = ;
        }

        public override string CardForm => string.Empty;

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

            FormModel.Entity = new SirdUniversityRegularTeacherActivitiesViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}