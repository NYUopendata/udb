using IP_Web.Domain.Teacher.ServiceLayer.ViewModel;
using OpenData.Controllers.ReportBase;
using OpenData.Models.ComBoBoxList;
using System.Web.Mvc;
using IP_Web.Domain.Teacher.ServiceLayer.Interface;
using IP_Web.Domain.Service.Interface;
using IP_Web.Service.Report.Interface;
using IP_Web.Domain.Teacher.ServiceLayer.StatDefinition;
using Infrastructure.Helper.Result;
using Infrastructure.WebExtension.Form;
using IP_Web.Domain.Report.WebExtension.Interface;
using Infrastructure.Helper.Result.Interface;
using System.Linq;

namespace OpenData.Controllers.Report.Teahcer
{
    public class StatUniversityTeacherStudentRatioController : ReportBaseController<StatUniversityTeacherStudentRatioViewModel>
    {
        public StatUniversityTeacherStudentRatioController(
            IStatUniversityTeacherStudentRatioService statUniversityTeacherStudentRatioService
            , IReadOnlyAppService<StatUniversityTeacherStudentRatioViewModel> readOnlyReportService
            , IStatCardAppService<StatUniversityTeacherStudentRatioViewModel> statCardAppService
            , IReadOnlyReportModel<StatUniversityTeacherStudentRatioViewModel> formModel
            , StatUniversityTeacherStudentRatioDefinitionCollection statUniversityTeacherStudentRatioDefinitionCollection
            ) : base(readOnlyReportService, statCardAppService, formModel)
        {
            FormModel.ControllerName = "StatUniversityTeacherStudentRatio";
            FormModel.DisplayForm = "_PartialStatUniversityTeacherStudentRatioList";
            FormModel.FilterForm = "_PartialStatUniversityTeacherStudentRatioFilter";
            FormModel.RptType = "教職類";
            FormModel.DefinitionCollection = statUniversityTeacherStudentRatioDefinitionCollection;
        }

        public override string CardForm => "_PartialStatUniversityTeacherStudentRatioCard";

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

            FormModel.Entity = new StatUniversityTeacherStudentRatioViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}