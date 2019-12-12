using IP_Web.Domain.Student.ServiceLayer.Interface;
using IP_Web.Domain.Student.ServiceLayer.ViewModel;
using OpenData.Controllers.ReportBase;
using OpenData.Models.ComBoBoxList;
using System.Linq;
using System.Web.Mvc;
using IP_Web.Domain.Service.Interface;
using IP_Web.Service.Report.Interface;
using IP_Web.Domain.Student.ServiceLayer.StatDefinition;
using IP_Web.Domain.Report.WebExtension.Interface;
using Infrastructure.WebExtension.Form;
using Infrastructure.Helper.Result.Interface;
using Infrastructure.Helper.Result;
using Infrastructure.Helper.Log;
using OpenData.ActionFilter;

namespace OpenData.Controllers.Report.Student
{
    
    public class StatStudentController : ReportBaseController<StatStudentViewModel>
    {
        private readonly IStatStudentService _statStudentService;
        StopWatch stopWatch = new StopWatch();
        public StatStudentController(
            IStatStudentService statStudentService
            , IReadOnlyAppService<StatStudentViewModel> readOnlyReportService
            , IStatCardAppService<StatStudentViewModel> statCardAppService
            , IReadOnlyReportModel<StatStudentViewModel> formModel
            , StatStudentDefinitionCollection statStudentDefinition
            )
            : base(readOnlyReportService, statCardAppService, formModel)
        {
            _statStudentService = statStudentService;
            FormModel.ControllerName = "StatStudent";
            FormModel.DisplayForm = "_PartialStatStudentList";
            FormModel.FilterForm = "_PartialStatStudentFilter";
            FormModel.RptType = "學生類";
            FormModel.DefinitionCollection = statStudentDefinition;
        }

        public override string CardForm => "_PartialStatStudentCard";

        public override IResult Initial(FormDataRequest Parameter)
        {
            
            Result InitialResult = new Result();
            ///Check
            ///
            //var PeriodList = ContextManager.GetObjectSet(new SYS_RPT_MST(), "RPT_MST")
            //    .Where(x => x.ACTIVE.Equals("Y") && x.YEAR.Equals("106")).Select(c => new { c.YEAR }).Distinct().AsNoTracking().ToList();
            var PeriodList = ReadOnlyAppReportService.GetAll(null).Where(x => x.ACTIVE.Equals("Y")).Select(x => x.YEAR).Distinct().ToList();

            var heipEduSystemList = DropDownList.GetHeipEduSystemAllList().Select(c => new { c.HEIP_EDU_SYSTEM, c.HEIP_EDU_SYSTEM_NAME }).ToList();

            ViewBag.PeriodList = new SelectList(PeriodList.ToList(), "YEAR");
            ViewBag.BuildTypeList = SystemComboBoxList.GetBuildTypeList();
            ViewBag.universityTypeList = SystemComboBoxList.GetUniversityTypeList();
            var temp = DropDownList.GetCurrentUniversityList().ToList();

            ViewBag.universityList = DropDownList.GetCurrentUniversityList();
            ViewBag.heipEduSystemList = new SelectList(heipEduSystemList.ToList(), "HEIP_EDU_SYSTEM", "HEIP_EDU_SYSTEM_NAME");

            FormModel.Entity = new StatStudentViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}