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
using IP_Web.Service.Report.Interface;
using IP_Web.Domain.Student.ServiceLayer.StatDefinition;
using IP_Web.ReportBase.FormModel.Report.Interface;

namespace OpenData.Controllers.Report.Student
{
    public class SirdUniversityParticipationController : ReportBaseController<SirdUniversityParticipationViewModel>
    {
        public SirdUniversityParticipationController(
            ISirdUniversityParticipationService sirdUniversityParticipationService
            , IReadOnlyAppService<SirdUniversityParticipationViewModel> readOnlyReportService
            , IStatCardAppService<SirdUniversityParticipationViewModel> statCardAppService
            , IReadOnlyReportModel<SirdUniversityParticipationViewModel> formModel
            , SirdUniversityParticipationDefinitionCollection sirdUniversityParticipationDefinitionCollection)
            : base(readOnlyReportService, statCardAppService, formModel)
        {
            FormModel.ControllerName = "SirdUniversityParticipation";
            FormModel.DisplayForm = "_PartialSirdUniversityParticipationList";
            FormModel.FilterForm = "_PartialSirdUniversityParticipationFilter";
            FormModel.RptType = "學生類";
            FormModel.DefinitionCollection = sirdUniversityParticipationDefinitionCollection;
        }

        public override string CardForm => "_PartialSirdUniversityParticipationCard";

        public override Result Initial(FormDataRequest Parameter)
        {
            Result InitialResult = new Result();

            var PeriodList = ReadOnlyAppReportService.GetAll(null).Where(x => x.ACTIVE.Equals("Y")).Select(x => x.YEAR).Distinct().ToList();

            var heipEduSystemList = DropDownList.GetHeipEduSystemList().Select(c => new { c.HEIP_EDU_SYSTEM, c.HEIP_EDU_SYSTEM_NAME }).ToList();

            ViewBag.PeriodList = new SelectList(PeriodList.ToList(), "YEAR");
            ViewBag.BuildTypeList = SystemComboBoxList.GetBuildTypeList();
            ViewBag.universityTypeList = SystemComboBoxList.GetUniversityTypeList();
            ViewBag.universityList = DropDownList.GetCurrentUniversityList();
            ViewBag.heipEduSystemList = new SelectList(heipEduSystemList.ToList(), "HEIP_EDU_SYSTEM", "HEIP_EDU_SYSTEM_NAME");

            FormModel.Entity = new SirdUniversityParticipationViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}