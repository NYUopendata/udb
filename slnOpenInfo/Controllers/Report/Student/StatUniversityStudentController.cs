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
    public class StatUniversityStudentController : ReportBaseController<StatUniversityStudentViewModel, OPENDATA_STAT_S_UNIVERSITY_STUDENT_STATISTICS_REPORT_VIEW, IStatUniversityStudent>
    {
        public StatUniversityStudentController()
            : this(new StatUniversityStudentService())
        {
        }

        public StatUniversityStudentController(StatUniversityStudentService service)
            : base(service)
        {
        }

        // GET: StatStudentStatistics
        public override string ControllerName => "StatUniversityStudent";

        public override string DisplayForm => "_PartialStatUniversityStudentList";

        public override string FilterForm => "_PartialStatUniversityStudentFilter";

        public override string RptType => "學生類";

        public override string FormName => Service.ExportSheetFormName(Convert.ToBoolean(ViewData["IsAuthenticated"]));

        public override string[] SheetHeader => Service.ExportSheetHeader(User.Identity.IsAuthenticated);

        public override string[] SheetColumn => Service.ExportSheetColumn(User.Identity.IsAuthenticated);

        public override string CardForm => string.Empty;

        public override Result Initial(FormDataRequest Parameter)
        {
            Result InitialResult = new Result();

			var PeriodList = Service.FilterExecuting(null).Where(x => x.ACTIVE.Equals("Y")).Select(x => x.YEAR).Distinct().ToList();

			var heipEduSystemList = DropDownList.GetHeipEduSystemAllList().Select(c => new { c.HEIP_EDU_SYSTEM, c.HEIP_EDU_SYSTEM_NAME }).ToList();

            ViewBag.PeriodList = new SelectList(PeriodList.ToList(), "YEAR");
            ViewBag.BuildTypeList = SystemComboBoxList.GetBuildTypeList();
            ViewBag.universityTypeList = SystemComboBoxList.GetUniversityTypeList();
            ViewBag.universityList = DropDownList.GetUniversityList();
            ViewBag.heipEduSystemList = new SelectList(heipEduSystemList.ToList(), "HEIP_EDU_SYSTEM", "HEIP_EDU_SYSTEM_NAME");

            FormModel.Entity = new StatUniversityStudentViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}