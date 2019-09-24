using IP_Web.ReportBase.DataRequest;
using IP_Web.Domain.Helper.Result;
using IP_Web.Domain.Student.ServiceLayer.ViewModel;
using OpenData.Controllers.ReportBase;
using OpenData.Models.ComBoBoxList;
using System.Linq;
using System.Web.Mvc;
using IP_Web.Domain.Student.ServiceLayer.Interface;
using IP_Web.Domain.Service.Interface;
using IP_Web.Service.Report.Interface;

namespace OpenData.Controllers.Report.Student
{
    public class SirdStudySituationMinorController : ReportBaseController<SirdStudySituationMinorViewModel>
    {
        public SirdStudySituationMinorController(
            ISirdStudySituationMinorService sirdStudySituationMinorService
            , IReadOnlyAppService<SirdStudySituationMinorViewModel> readOnlyReportService
            , IStatCardAppService<SirdStudySituationMinorViewModel> statCardAppService)
            : base(readOnlyReportService, statCardAppService)
        {
        }

        // GET: StatStudentStatistics
        public override string ControllerName => "SirdStudySituationMinor";

        public override string DisplayForm => "_PartialSirdStudySituationMinorList";

        public override string FilterForm => "_PartialSirdStudySituationMinorFilter";

        public override string RptType => "學生類";

        public override string CardForm => "_PartialSirdStudySituationMinorCard";

        public override Result Initial(FormDataRequest Parameter)
        {
            Result InitialResult = new Result();

            //var heipEduSystemList = ContextManager.GetObjectSet(new SYS_HEIP_EDU_SYSTEM(), "SYS_HEIP_EDU_SYSTEM")
            //   .Where(x => x.ACTIVE.Equals("Y") && x.HEIP_EDU_SYSTEM != "Other").OrderBy(x => x.SORTING_CODE).Select(c => new { c.HEIP_EDU_SYSTEM, c.HEIP_EDU_SYSTEM_NAME }).Distinct().AsNoTracking().ToList();

            var PeriodList = ReadOnlyAppReportService.GetAll(null).Where(x => x.ACTIVE.Equals("Y")).Select(x => x.YEAR).Distinct().ToList();
            var heipEduSystemList = DropDownList.GetHeipEduSystemList().Select(c => new { c.HEIP_EDU_SYSTEM, c.HEIP_EDU_SYSTEM_NAME }).ToList();

            ViewBag.PeriodList = new SelectList(PeriodList.ToList(), "YEAR");
            ViewBag.BuildTypeList = SystemComboBoxList.GetBuildTypeList();
            ViewBag.universityTypeList = SystemComboBoxList.GetUniversityTypeList();
            ViewBag.universityList = DropDownList.GetCurrentUniversityList();
            ViewBag.heipEduSystemList = new SelectList(heipEduSystemList.ToList(), "HEIP_EDU_SYSTEM", "HEIP_EDU_SYSTEM_NAME");

            FormModel.Entity = new SirdStudySituationMinorViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}