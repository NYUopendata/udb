using IP_Web.DataAccess.Heip;
using IP_Web.Domain.Student.OpenData.Interface;
using IP_Web.Service.Student.OpenData.ViewModel;
using OpenData.Controllers.ReportBase;
using System;
using System.Linq;
using System.Web.Mvc;
using IP_Web.ReportBase.DataRequest;
using IP_Web.ReportBase.ExecuteResult;
using IP_Web.Service.Student.OpenData;
using OpenData.Models.ComBoBoxList;

namespace OpenData.Controllers.Report.Student
{
    public class StatUniversityGraduateStudentController : ReportBaseController<StatUniversityGraduateStudentViewModel, OPENDATA_STAT_S_UNIVERSITY_GRADUATE_STUDENT_STATISTICS_REPORT_VIEW, IStatUniversityGraduateStudent>
    {
        public StatUniversityGraduateStudentController()
            : this(new StatUniversityGraduateStudentService())
        {
        }

        public StatUniversityGraduateStudentController(StatUniversityGraduateStudentService service)
            : base(service)
        {
        }

        // GET: StatStudentStatistics
        public override string ControllerName => "StatUniversityGraduateStudent";

        public override string DisplayForm => "_PartialStatUniversityGraduateStudentList";

        public override string FilterForm => "_PartialStatUniversityGraduateStudentFilter";

        public override string RptType => "學生類";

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

            //var heipEduSystemList = ContextManager.GetObjectSet(new SYS_HEIP_EDU_SYSTEM(), "SYS_HEIP_EDU_SYSTEM")
            //   .Where(x => x.ACTIVE.Equals("Y") && x.HEIP_EDU_SYSTEM != "Other").OrderBy(x => x.SORTING_CODE).Select(c => new { c.HEIP_EDU_SYSTEM, c.HEIP_EDU_SYSTEM_NAME }).Distinct().AsNoTracking().ToList();
            var heipEduSystemList = DropDownList.GetHeipEduSystemAllList().Select(c => new { c.HEIP_EDU_SYSTEM, c.HEIP_EDU_SYSTEM_NAME }).ToList();

            //ViewBag.PeriodList = new SelectList(PeriodList.ToList(), "DATA_ID", "DATA_NAME");
            ViewBag.BuildTypeList = SystemComboBoxList.GetBuildTypeList();
            ViewBag.universityTypeList = SystemComboBoxList.GetUniversityTypeList();
            ViewBag.universityList = DropDownList.GetUniversityList();
            ViewBag.heipEduSystemList = new SelectList(heipEduSystemList.ToList(), "HEIP_EDU_SYSTEM", "HEIP_EDU_SYSTEM_NAME");

            FormModel.Entity = new StatUniversityGraduateStudentViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}