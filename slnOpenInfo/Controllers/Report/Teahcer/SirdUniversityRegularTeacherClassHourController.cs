using IP_Web.Domain.Teacher.ServiceLayer.ViewModel;
using OpenData.Controllers.ReportBase;
using OpenData.Models.ComBoBoxList;
using System.Web.Mvc;
using IP_Web.Domain.Teacher.ServiceLayer.Interface;
using IP_Web.Domain.Service.Interface;
using IP_Web.Service.Report.Interface;
using IP_Web.Domain.Teacher.ServiceLayer.StatDefinition;
using IP_Web.Domain.Report.WebExtension.Interface;
using Infrastructure.WebExtension.Form;
using Infrastructure.Helper.Result.Interface;
using Infrastructure.Helper.Result;
using System.Linq;

namespace OpenData.Controllers.Report.Teahcer
{
    public class SirdUniversityRegularTeacherClassHourController : ReportBaseController<SirdUniversityRegularTeacherClassHourViewModel>
    {
        public SirdUniversityRegularTeacherClassHourController(
            ISirdUniversityRegularTeacherClassHourService sirdUniversityRegularTeacherClassHourService
            , IReadOnlyAppService<SirdUniversityRegularTeacherClassHourViewModel> readOnlyReportService
            , IStatCardAppService<SirdUniversityRegularTeacherClassHourViewModel> statCardAppService
            , IReadOnlyReportModel<SirdUniversityRegularTeacherClassHourViewModel> formModel
            , SirdUniversityRegularTeacherClassHourDefinitionCollection sirdUniversityRegularTeacherClassHourDefinitionCollection
            ) : base(readOnlyReportService, statCardAppService, formModel)
        {
            FormModel.ControllerName = "SirdUniversityRegularTeacherClassHour";
            FormModel.DisplayForm = "_PartialSirdUniversityRegularTeacherClassHourList";
            FormModel.FilterForm = "_PartialSirdUniversityRegularTeacherClassHourFilter";
            FormModel.RptType = "教職類";
            FormModel.DefinitionCollection = sirdUniversityRegularTeacherClassHourDefinitionCollection;
        }

        public override string CardForm => "_PartialUniversityRegularTeacherClassHourCard";

        [ValidateAntiForgeryToken]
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

            FormModel.Entity = new SirdUniversityRegularTeacherClassHourViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}