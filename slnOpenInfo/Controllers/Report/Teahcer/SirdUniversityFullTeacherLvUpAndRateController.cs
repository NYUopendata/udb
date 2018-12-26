using IP_Web.DataAccess.Heip;
using IP_Web.Domain.Teacher.OpenData.Interface;
using IP_Web.ReportBase.DataRequest;
using IP_Web.ReportBase.ExecuteResult;
using IP_Web.Service.Teacher.OpenData;
using IP_Web.Service.Teacher.OpenData.ViewModel;
using OpenData.Controllers.ReportBase;
using OpenData.Models.ComBoBoxList;
using System;

namespace OpenData.Controllers.Report.Teahcer
{
    public class SirdUniversityFullTeacherLvUpAndRateController : ReportBaseController<SirdUniversityFullTeacherLvUpAndRateViewModel, OPENDATA_T_SIRD_UNIVERSITY_FULL_TEACHER_LVUP_AND_RATE_REPORT_VIEW, ISirdUniversityFullTeacherLvUpAndRate>
    {
        public SirdUniversityFullTeacherLvUpAndRateController()
            : this(new SirdUniversityFullTeacherLvUpAndRateService())
        {
        }

        public SirdUniversityFullTeacherLvUpAndRateController(SirdUniversityFullTeacherLvUpAndRateService service)
            : base(service)
        {
        }

        // GET: StatStudentStatistics
        public override string ControllerName => "SirdUniversityFullTeacherLvUpAndRate";

        public override string DisplayForm => "_PartialSirdUniversityFullTeacherLvUpAndRateList";

        public override string FilterForm => "_PartialSirdUniversityFullTeacherLvUpAndRateFilter";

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
            ViewBag.universityList = DropDownList.GetUniversityList();

            FormModel.Entity = new SirdUniversityFullTeacherLvUpAndRateViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}