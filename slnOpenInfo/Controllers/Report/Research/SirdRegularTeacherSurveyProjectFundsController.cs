using IP_Web.ReportBase.DataRequest;
using IP_Web.Domain.Helper.Result;
using IP_Web.Domain.Research.ServiceLayer.ViewModel;
using OpenData.Controllers.ReportBase;
using OpenData.Models.ComBoBoxList;
using IP_Web.Service.Report;
using IP_Web.Domain.Research.ServiceLayer.Interface;

namespace OpenData.Controllers.Report.Research
{
    public class SirdRegularTeacherSurveyProjectFundsController : ReportBaseController<SirdRegularTeacherSurveyProjectFundsViewModel>
    {
        // GET: StatUniversityRegistrationRateStatistics
        public SirdRegularTeacherSurveyProjectFundsController(ISirdRegularTeacherSurveyProjectFundsService sirdRegularTeacherSurveyProjectFundsService)
               : base(new ReadOnlyAppReportService<SirdRegularTeacherSurveyProjectFundsViewModel>(sirdRegularTeacherSurveyProjectFundsService)
                      , new StatCardAppService<SirdRegularTeacherSurveyProjectFundsViewModel>(sirdRegularTeacherSurveyProjectFundsService))
        {
        }

        // GET: StatStudentStatistics
        public override string ControllerName => "SirdRegularTeacherSurveyProjectFunds";

        public override string DisplayForm => "_PartialSirdRegularTeacherSurveyProjectFundsList";

        public override string FilterForm => "_PartialSirdRegularTeacherSurveyProjectFundsFilter";

        public override string RptType => "研究類";

        public override string CardForm => "_PartialSirdRegularTeacherSurveyProjectFundsCard";

        public override Result Initial(FormDataRequest Parameter)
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

            FormModel.Entity = new SirdRegularTeacherSurveyProjectFundsViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}