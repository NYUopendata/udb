using IP_Web.Domain.Teacher.ServiceLayer.Interface;
using IP_Web.Domain.Teacher.ServiceLayer.StatDefinition;
using IP_Web.Domain.Teacher.ServiceLayer.ViewModel;
using IP_Web.Domain.Service.Interface;
using IP_Web.Domain.Report.WebExtension.Interface;
using IP_Web.Service.Report.Interface;
using Infrastructure.Helper.Result;
using Infrastructure.Helper.Result.Interface;
using Infrastructure.WebExtension.Form;
using OpenData.Controllers.ReportBase;
using OpenData.Models.ComBoBoxList;
using System.Linq;
using System.Web.Mvc;

namespace OpenData.Controllers.Report.Teahcer
{
    public class SirdProfessionalCounselorController : ReportBaseController<SirdProfessionalCounselorViewModel>
    {
        public SirdProfessionalCounselorController(
            ISirdProfessionalCounselorService sirdProfessionalCounselorService
            , IReadOnlyAppService<SirdProfessionalCounselorViewModel> readOnlyReportService
            , IStatCardAppService<SirdProfessionalCounselorViewModel> statCardAppService
            , IReadOnlyReportModel<SirdProfessionalCounselorViewModel> formModel
            , SirdProfessionalCounselorDefinitionCollection sirdProfessionalCounselorDefinitionCollection
            ) : base(readOnlyReportService, statCardAppService, formModel)
        {
            FormModel.ControllerName = "SirdProfessionalCounselor";
            FormModel.DisplayForm = "_PartialSirdProfessionalCounselorList";
            FormModel.FilterForm = "_PartialSirdProfessionalCounselorFilter";
            FormModel.RptType = "教職類";
            FormModel.DefinitionCollection = sirdProfessionalCounselorDefinitionCollection;
        }

        public override string CardForm => "_PartialSirdProfessionalCounselorCard";

        [ValidateAntiForgeryToken]
        public override IResult Initial(FormDataRequest Parameter)
        {
            Result initialResult = new Result();
            var periodList = ReadOnlyAppReportService.GetAll(null).Where(x => x.ACTIVE.Equals("Y")).Select(x => x.YEAR).Distinct().ToList();
            ViewBag.PeriodList = new SelectList(periodList.ToList(), "YEAR");
            ViewBag.BuildTypeList = SystemComboBoxList.GetBuildTypeList();
            ViewBag.universityTypeList = SystemComboBoxList.GetUniversityTypeList();
            ViewBag.universityList = DropDownList.GetCurrentUniversityList();

            FormModel.Entity = new SirdProfessionalCounselorViewModel();
            if (initialResult.InnerResults.Count == 0)
                initialResult.Success = true;
            return initialResult;
        }
    }
}