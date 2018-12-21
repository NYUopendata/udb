using IP_Web.DataAccess.Heip;
using IP_Web.Domain.Student.OpenData.Interface;
using IP_Web.Service.Student.OpenData.ViewModel;
using OpenData.Controllers.ReportBase;
using System;
using System.Linq;
using System.Web.Mvc;
using IP_Web.ReportBase.DataRequest;
using IP_Web.Service.Student.OpenData;
using OpenData.Models.ComBoBoxList;
using IP_Web.ReportBase.ExecuteResult;

namespace OpenData.Controllers.Report.Student
{
    public class StatUniversityForeignGraduateStudentController : ReportBaseController<StatUniversityForeignGraduateStudentViewModel, OPENDATA_S_STAT_UNIVERSITY_FOREIGN_GRADUATE_STUDENT_STATISTICS_REPORT_VIEW, IStatUniversityForeignGraduateStudent>
    {
        public StatUniversityForeignGraduateStudentController()
            : this(new StatUniversityForeignGraduateStudentService())
        {
        }

        public StatUniversityForeignGraduateStudentController(StatUniversityForeignGraduateStudentService service)
            : base(service)
        {
        }

        // GET: StatStudentStatistics
        public override string ControllerName
        {
            get { return "StatUniversityForeignGraduateStudent"; }
        }

        public override string DisplayForm
        {
            get { return "_PartialStatUniversityForeignGraduateStudentList"; }
        }

        public override string FilterForm
        {
            get { return "_PartialStatUniversityForeignGraduateStudentFilter"; }
        }

        public override string RptType
        {
            get { return "學生類"; }
        }

        public override string FormName
        {
            get { return Service.ExportSheetFormName(Convert.ToBoolean(ViewData["IsAuthenticated"])); }
        }

        public override string[] SheetHeader
        {
            get
            {
                return Service.ExportSheetHeader(User.Identity.IsAuthenticated);
            }
        }

        public override string[] SheetColumn
        {
            get
            {
                return Service.ExportSheetColumn(User.Identity.IsAuthenticated);
            }
        }

        public override Result Initial(FormDataRequest Parameter)
        {
            Result InitialResult = new Result();
            ///Check
            ///
            //var PeriodList = ContextManager.GetObjectSet(new SYS_RPT_MST(), "RPT_MST")
            //    .Where(x => x.ACTIVE.Equals("Y") && x.YEAR.Equals("106")).Select(c => new { c.YEAR }).Distinct().AsNoTracking().ToList();

            var heipEduSystemList = DropDownList.GetHeipEduSystemList().Select(c => new { c.HEIP_EDU_SYSTEM, c.HEIP_EDU_SYSTEM_NAME }).ToList();

            //ViewBag.PeriodList = new SelectList(PeriodList.ToList(), "DATA_ID", "DATA_NAME");
            ViewBag.BuildTypeList = SystemComboBoxList.GetBuildTypeList();
            ViewBag.universityTypeList = SystemComboBoxList.GetUniversityTypeList();
            ViewBag.universityList = DropDownList.GetUniversityList();
            ViewBag.heipEduSystemList = new SelectList(heipEduSystemList.ToList(), "HEIP_EDU_SYSTEM", "HEIP_EDU_SYSTEM_NAME");

            FormModel.Entity = new StatUniversityForeignGraduateStudentViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}