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
using IP_Web.Domain.Service.Interface;
using IP_Web.ReportBase.FormModel.Report.Interface;

namespace OpenData.Controllers.Report.Student
{
    public class SirdStudentOutsideSchoolTrainingController : ReportBaseController<SirdStudentOutsideSchoolTrainingViewModel>
    {
        public SirdStudentOutsideSchoolTrainingController(
            ISirdStudentOutsideSchoolTrainingService sirdStudentOutsideSchoolTrainingService
            , IReadOnlyAppService<SirdStudentOutsideSchoolTrainingViewModel> readOnlyReportService
            , IReadOnlyReportModel<SirdStudentOutsideSchoolTrainingViewModel> formModel
            )
            : base(readOnlyReportService, formModel)
        {
            FormModel.ControllerName = "SirdStudentOutsideSchoolTraining";
            FormModel.DisplayForm = "_PartialSirdStudentOutsideSchoolTrainingList";
            FormModel.FilterForm = "_PartialSirdStudentOutsideSchoolTrainingFilter";
            FormModel.RptType = "學生類";
        }

        public override string CardForm => string.Empty;

        public override Result Initial(FormDataRequest Parameter)
        {
            Result InitialResult = new Result();

            //var PeriodList = ContextManager.GetObjectSet(new SYS_RPT_MST(), "RPT_MST")
            //    .Where(x => x.ACTIVE.Equals("Y") && x.YEAR.Equals("106")).Select(c => new { c.YEAR }).Distinct().AsNoTracking().ToList();

            var PeriodList = ReadOnlyAppReportService.GetAll(null).Where(x => x.ACTIVE.Equals("Y")).Select(x => x.YEAR).Distinct().ToList();
            var heipEduSystemList = DropDownList.GetHeipEduSystemList()
                .Select(c => new { c.HEIP_EDU_SYSTEM, c.HEIP_EDU_SYSTEM_NAME }).ToList()
                .Where(x => !x.HEIP_EDU_SYSTEM.Contains("T") && !x.HEIP_EDU_SYSTEM.Contains("M") && !x.HEIP_EDU_SYSTEM.Contains("D"));

            ViewBag.PeriodList = new SelectList(PeriodList.ToList(), "YEAR");
            ViewBag.BuildTypeList = SystemComboBoxList.GetBuildTypeList();
            ViewBag.universityTypeList = SystemComboBoxList.GetUniversityTypeList();
            ViewBag.universityList = DropDownList.GetCurrentUniversityList();
            ViewBag.heipEduSystemList = new SelectList(heipEduSystemList.ToList(), "HEIP_EDU_SYSTEM", "HEIP_EDU_SYSTEM_NAME");

            FormModel.Entity = new SirdStudentOutsideSchoolTrainingViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}