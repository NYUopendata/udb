using IP_Web.ReportBase.DataRequest;
using IP_Web.Domain.Helper.Result;
using IP_Web.Domain.Teacher.ServiceLayer.ViewModel;
using OpenData.Controllers.ReportBase;
using OpenData.Models.ComBoBoxList;
using IP_Web.Service.Report;
using System.Web.Mvc;
using IP_Web.Domain.Teacher.ServiceLayer.Interface;

namespace OpenData.Controllers.Report.Teahcer
{
    public class SirdUniversityRegularTeacherClassHourController : ReportBaseController<SirdUniversityRegularTeacherClassHourViewModel>
    {
        public SirdUniversityRegularTeacherClassHourController(ISirdUniversityRegularTeacherClassHourService sirdUniversityRegularTeacherClassHourService)
             : base(new ReadOnlyAppReportService<SirdUniversityRegularTeacherClassHourViewModel>(sirdUniversityRegularTeacherClassHourService)
                    , new StatCardAppService<SirdUniversityRegularTeacherClassHourViewModel>(sirdUniversityRegularTeacherClassHourService))
        {
        }

        // GET: StatStudentStatistics
        public override string ControllerName => "SirdUniversityRegularTeacherClassHour";

        public override string DisplayForm => "_PartialSirdUniversityRegularTeacherClassHourList";

        public override string FilterForm => "_PartialSirdUniversityRegularTeacherClassHourFilter";

        public override string RptType => "教職類";

        public override string CardForm => "_PartialUniversityRegularTeacherClassHourCard";

        [ValidateAntiForgeryToken]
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

            FormModel.Entity = new SirdUniversityRegularTeacherClassHourViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}