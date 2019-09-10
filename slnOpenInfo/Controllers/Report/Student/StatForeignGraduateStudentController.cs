using IP_Web.ReportBase.DataRequest;
using IP_Web.Domain.Helper.Result;
using IP_Web.Domain.Student.ServiceLayer;
using IP_Web.Domain.Student.ServiceLayer.ViewModel;
using OpenData.Controllers.ReportBase;
using OpenData.Models.ComBoBoxList;
using System.Linq;
using System.Web.Mvc;
using IP_Web.Service.Report;
using IP_Web.Domain.Student.ServiceLayer.Interface;

namespace OpenData.Controllers.Report.Student
{
    public class StatForeignGraduateStudentController : ReportBaseController<StatForeignGraduateStudentViewModel>
    {
        public StatForeignGraduateStudentController(IStatForeignGraduateStudentService statForeignGraduateStudentService)
            : base(new ReadOnlyAppReportService<StatForeignGraduateStudentViewModel>(statForeignGraduateStudentService)
                   , new StatCardAppService<StatForeignGraduateStudentViewModel>(statForeignGraduateStudentService))
        {
        }

        // GET: StatStudentStatistics
        public override string ControllerName => "StatForeignGraduateStudent";

        public override string DisplayForm => "_PartialStatForeignGraduateStudentList";

        public override string FilterForm => "_PartialStatForeignGraduateStudentFilter";

        public override string RptType => "學生類";

        public override string CardForm => "_PartialStatForeignGraduateStudentCard";

        public override Result Initial(FormDataRequest Parameter)
        {
            Result InitialResult = new Result();

            var PeriodList = ReadOnlyAppReportService.GetAll(null).Where(x => x.ACTIVE.Equals("Y")).Select(x => x.YEAR).Distinct().ToList();

            var heipEduSystemList = DropDownList.GetHeipEduSystemOfDayList().Select(c => new { c.HEIP_EDU_SYSTEM, c.HEIP_EDU_SYSTEM_NAME }).ToList();

            ViewBag.PeriodList = new SelectList(PeriodList.ToList(), "YEAR");
            ViewBag.BuildTypeList = SystemComboBoxList.GetBuildTypeList();
            ViewBag.universityTypeList = SystemComboBoxList.GetUniversityTypeList();
            ViewBag.universityList = DropDownList.GetCurrentUniversityList();
            ViewBag.heipEduSystemList = new SelectList(heipEduSystemList.ToList(), "HEIP_EDU_SYSTEM", "HEIP_EDU_SYSTEM_NAME");

            FormModel.Entity = new StatForeignGraduateStudentViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}