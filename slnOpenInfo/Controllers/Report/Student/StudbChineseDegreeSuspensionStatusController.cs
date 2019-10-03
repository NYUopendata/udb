using IP_Web.ReportBase.DataRequest;
using IP_Web.Domain.Helper.Result;
using IP_Web.Domain.Student.ServiceLayer.ViewModel;
using OpenData.Controllers.ReportBase;
using OpenData.Models.ComBoBoxList;
using System.Linq;
using System.Web.Mvc;
using IP_Web.Domain.Student.ServiceLayer.Interface;
using IP_Web.Domain.Service.Interface;

namespace OpenData.Controllers.Report.Student
{
    public class StudbChineseDegreeSuspensionStatusController : ReportBaseController<StudbChineseDegreeSuspensionStatusViewModel>
    {
        public StudbChineseDegreeSuspensionStatusController(
            IStudbChineseDegreeSuspensionStatusService studbChineseDegreeSuspensionStatusService
            , IReadOnlyAppService<StudbChineseDegreeSuspensionStatusViewModel> readOnlyReportService)
            : base(readOnlyReportService)
        {
        }

        // GET: StatStudentStatistics
        public override string ControllerName => "StudbChineseDegreeSuspensionStatus";

        public override string DisplayForm => "_PartialStudbChineseDegreeSuspensionStatusList";

        public override string FilterForm => "_PartialStudbChineseDegreeSuspensionStatusFilter";

        public override string RptType => "學生類";

        public override string CardForm => string.Empty;

        public override Result Initial(FormDataRequest Parameter)
        {
            Result InitialResult = new Result();

            var PeriodList = ReadOnlyAppReportService.GetAll(null).Where(x => x.ACTIVE.Equals("Y")).Select(x => x.YEAR).Distinct().ToList();

            var heipEduSystemList = DropDownList.GetHeipEduSystemUnderBachelorOfDayList()
               .Select(c => new { c.HEIP_EDU_SYSTEM, c.HEIP_EDU_SYSTEM_NAME }).ToList();
             
            var temp = DropDownList.GetHeipEduSystemUnderBachelorOfDayList().ToList();
            ViewBag.PeriodList = new SelectList(PeriodList.ToList(), "YEAR");
            ViewBag.BuildTypeList = SystemComboBoxList.GetBuildTypeList();
            ViewBag.universityTypeList = SystemComboBoxList.GetUniversityTypeList();
            ViewBag.universityList = DropDownList.GetCurrentUniversityList();
            ViewBag.heipEduSystemList = new SelectList(heipEduSystemList, "HEIP_EDU_SYSTEM", "HEIP_EDU_SYSTEM_NAME");
            ViewBag.genderList = SystemComboBoxList.GetGenderList();

            FormModel.Entity = new StudbChineseDegreeSuspensionStatusViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}