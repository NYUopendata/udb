using IP_Web.Domain.School.ServiceLayer.ViewModel;
using OpenData.Controllers.ReportBase;
using OpenData.Models.ComBoBoxList;
using IP_Web.Domain.School.ServiceLayer.Interface;
using IP_Web.Domain.Service.Interface;
using IP_Web.Service.Report.Interface;
using IP_Web.Domain.School.ServiceLayer.StatDefinition;
using IP_Web.Domain.Report.WebExtension.Interface;
using Infrastructure.WebExtension.Form;
using Infrastructure.Helper.Result.Interface;
using Infrastructure.Helper.Result;
using System.Linq;
using System.Web.Mvc;

namespace OpenData.Controllers.Report.School
{
    public class SirdMemberOfTheBoardRelativesByBloodController : ReportBaseController<SirdMemberOfTheBoardRelativesByBloodViewModel>
    {
        // GET: StatUniversityRegistrationRateStatistics
        public SirdMemberOfTheBoardRelativesByBloodController(
            ISirdMemberOfTheBoardRelativesByBloodService SirdMemberOfTheBoardRelativesByBloodService
            , IReadOnlyAppService<SirdMemberOfTheBoardRelativesByBloodViewModel> readOnlyReportService
            , IStatCardAppService<SirdMemberOfTheBoardRelativesByBloodViewModel> statCardAppService
            , IReadOnlyReportModel<SirdMemberOfTheBoardRelativesByBloodViewModel> formModel
            , SirdMemberOfTheBoardRelativesByBloodDefinitionCollection SirdMemberOfTheBoardRelativesByBloodDefinitionCollection
            ) : base(readOnlyReportService, statCardAppService, formModel)
        {
            FormModel.ControllerName = "SirdMemberOfTheBoardRelativesByBlood";
            FormModel.DisplayForm = "_PartialSirdMemberOfTheBoardRelativesByBloodList";
            FormModel.FilterForm = "_PartialSirdMemberOfTheBoardRelativesByBloodFilter";
            FormModel.RptType = "校務類";
            FormModel.DefinitionCollection = SirdMemberOfTheBoardRelativesByBloodDefinitionCollection;
        }

        public override string CardForm => "_PartialSirdMemberOfTheBoardRelativesByBloodCard";

        public override IResult Initial(FormDataRequest Parameter)
        {
            Result InitialResult = new Result();
            ///Check
            ///
            var PeriodList = ReadOnlyAppReportService.GetAll(null).Where(x => x.ACTIVE.Equals("Y")).Select(x => x.YEAR).Distinct().ToList();
            ViewBag.PeriodList = new SelectList(PeriodList.ToList(), "YEAR");
            ViewBag.BuildTypeList = SystemComboBoxList.GetBuildTypeList();
            ViewBag.universityTypeList = SystemComboBoxList.GetUniversityTypeList();
            ViewBag.universityList = DropDownList.GetPrivateCurrentUniversityList();

            FormModel.Entity = new SirdMemberOfTheBoardRelativesByBloodViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}