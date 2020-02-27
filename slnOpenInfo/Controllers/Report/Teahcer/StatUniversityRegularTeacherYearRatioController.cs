using IP_Web.Domain.Teacher.ServiceLayer.ViewModel;
using OpenData.Controllers.ReportBase;
using OpenData.Models.ComBoBoxList;
using System.Web.Mvc;
using IP_Web.Domain.Teacher.ServiceLayer.Interface;
using IP_Web.Domain.Service.Interface;
using IP_Web.Domain.Teacher.ServiceLayer.StatDefinition;
using Infrastructure.WebExtension.Form;
using Infrastructure.Helper.Result.Interface;
using Infrastructure.Helper.Result;
using IP_Web.Domain.Report.WebExtension.Interface;
using System.Linq;
using System.Collections.Generic;

namespace OpenData.Controllers.Report.Teahcer
{
    public class StatUniversityRegularTeacherYearRatioController : ReportBaseController<StatUniversityRegularTeacherYearRatioViewModel>
    {
        public StatUniversityRegularTeacherYearRatioController(
            IStatUniversityRegularTeacherYearRatioService statUniversityRegularTeacherYearRatioService
            , IReadOnlyAppService<StatUniversityRegularTeacherYearRatioViewModel> readOnlyReportService
            , IReadOnlyReportModel<StatUniversityRegularTeacherYearRatioViewModel> formModel
            , StatUniversityRegularTeacherYearRatioDefinitionCollection statUniversityRegularTeacherYearRatioDefinitionCollection
            ) : base(readOnlyReportService, formModel)
        {
            FormModel.ControllerName = "StatUniversityRegularTeacherYearRatio";
            FormModel.DisplayForm = "_PartialStatUniversityRegularTeacherYearRatioList";
            FormModel.FilterForm = "_PartialStatUniversityRegularTeacherYearRatioFilter";
            FormModel.RptType = "教職類";
            FormModel.DefinitionCollection = statUniversityRegularTeacherYearRatioDefinitionCollection;
        }

        public override string CardForm => string.Empty;

        [ValidateAntiForgeryToken]
        public override IResult Initial(FormDataRequest Parameter)
        {
            Result InitialResult = new Result();
            ///Check
            ///
            //var PeriodList = ReadOnlyAppReportService.GetAll(null).Where(x => x.ACTIVE.Equals("Y")).Select(x => x.YEAR).Distinct().ToList();
            ViewBag.PeriodList = new SelectList(new List<int>() { 108 }, "YEAR");
            ViewBag.BuildTypeList = SystemComboBoxList.GetBuildTypeList();
            ViewBag.universityTypeList = SystemComboBoxList.GetUniversityTypeList();
            ViewBag.universityList = DropDownList.GetCurrentUniversityList();

            FormModel.Entity = new StatUniversityRegularTeacherYearRatioViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}