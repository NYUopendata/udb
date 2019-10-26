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
using Infrastructure.WebExtension.Form.FormModel.Report.Interface;
using Infrastructure.Helper.Result.Interface;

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
            //var PeriodList = ContextManager.GetObjectSet(new SYS_RPT_MST(), "RPT_MST")
            //    .Where(x => x.ACTIVE.Equals("Y") && x.YEAR.Equals("106")).Select(c => new { c.YEAR }).Distinct().AsNoTracking().ToList();

            //ViewBag.PeriodList = new SelectList(PeriodList.ToList(), "DATA_ID", "DATA_NAME");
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