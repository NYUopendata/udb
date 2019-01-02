using IP_Web.DataAccess.Heip;
using IP_Web.Domain.Teacher.OpenData.Interface;
using IP_Web.ReportBase.DataRequest;
using IP_Web.ReportBase.ExecuteResult;
using IP_Web.Service.Teacher.OpenData;
using IP_Web.Service.Teacher.OpenData.ViewModel;
using OpenData.Controllers.ReportBase;
using OpenData.Models.ComBoBoxList;
using System;

//建構Test

namespace OpenData.Controllers.Report.Teahcer
{
    public class MoePrivateUniversityInsideRegularTeacherPayAndRateController : ReportBaseController<MoePrivateUniversityInsideRegularTeacherPayAndRateViewModel, OPENDATA_T_MOE_PRIVATE_UNIVERSITY_INSIDE_REGULAR_TEACHER_PAY_AND_RATE_REPORT_VIEW, IMoePrivateUniversityInsideRegularTeacherPayAndRate>
    {
        // GET: StatUniversityRegistrationRateStatistics
        public MoePrivateUniversityInsideRegularTeacherPayAndRateController()
            : this(new MoePrivateUniversityInsideRegularTeacherPayAndRateService())
        {
        }

        public MoePrivateUniversityInsideRegularTeacherPayAndRateController(MoePrivateUniversityInsideRegularTeacherPayAndRateService service)
            : base(service)
        {
        }

        // GET: StatStudentStatistics
        public override string ControllerName => "MoePrivateUniversityInsideRegularTeacherPayAndRate";

        public override string DisplayForm => "_PartialMoePrivateUniversityInsideRegularTeacherPayAndRateList";

        public override string FilterForm => "_PartialMoePrivateUniversityInsideRegularTeacherPayAndRateFilter";

        public override string RptType => "教職類";

        public override string FormName => Service.ExportSheetFormName(Convert.ToBoolean(ViewData["IsAuthenticated"]));

        public override string[] SheetHeader => Service.ExportSheetHeader(User.Identity.IsAuthenticated);

        public override string[] SheetColumn => Service.ExportSheetColumn(User.Identity.IsAuthenticated);

        public override string CardForm => string.Empty;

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
            ViewBag.universityList = DropDownList.GetPrivateUniversityList();

            FormModel.Entity = new MoePrivateUniversityInsideRegularTeacherPayAndRateViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}