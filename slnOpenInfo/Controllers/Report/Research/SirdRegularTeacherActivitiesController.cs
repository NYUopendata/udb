using IP_Web.Domain.Research.ServiceLayer.ViewModel;
using OpenData.Controllers.ReportBase;
using OpenData.Models.ComBoBoxList;
using IP_Web.Domain.Research.ServiceLayer.Interface;
using IP_Web.Domain.Service.Interface;
using IP_Web.Domain.Report.WebExtension.Interface;
using Infrastructure.Helper.Result.Interface;
using Infrastructure.WebExtension.Form;
using Infrastructure.Helper.Result;
using System.Linq;
using System.Web.Mvc;

namespace OpenData.Controllers.Report.Research
{
    public class SirdRegularTeacherActivitiesController : ReportBaseController<SirdRegularTeacherActivitiesViewModel>
    {
        // GET: StatUniversityRegistrationRateStatistics
        public SirdRegularTeacherActivitiesController(
            ISirdRegularTeacherActivitiesService SirdRegularTeacherActivities
            , IReadOnlyAppService<SirdRegularTeacherActivitiesViewModel> readOnlyReportService
            , IReadOnlyReportModel<SirdRegularTeacherActivitiesViewModel> formModel
            //, SirdRegularTeacherActivitiesDefinitionCollection sirdRegularTeacherActivitiesDefinitionCollection
            ) : base(readOnlyReportService, formModel)
        {
            FormModel.ControllerName = "SirdRegularTeacherActivities";
            FormModel.DisplayForm = "_PartialSirdRegularTeacherActivitiesList";
            FormModel.FilterForm = "_PartialSirdRegularTeacherActivitiesFilter";
            FormModel.RptType = "研究類";
            //FormModel.DefinitionCollection = ;
        }

        public override string CardForm => string.Empty;

        public override IResult Initial(FormDataRequest Parameter)
        {
            Result InitialResult = new Result();
            ///Check
            ///
            var PeriodList = ReadOnlyAppReportService.GetAll(null).Where(x => x.ACTIVE.Equals("Y")).Select(x => x.YEAR).Distinct().ToList();
            ViewBag.PeriodList = new SelectList(PeriodList.ToList(), "YEAR");
            ViewBag.BuildTypeList = SystemComboBoxList.GetBuildTypeList();
            ViewBag.universityTypeList = SystemComboBoxList.GetUniversityTypeList();
            ViewBag.universityList = DropDownList.GetCurrentUniversityList();

            FormModel.Entity = new SirdRegularTeacherActivitiesViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}