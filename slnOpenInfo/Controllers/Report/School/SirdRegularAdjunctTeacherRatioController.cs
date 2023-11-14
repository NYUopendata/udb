using IP_Web.Domain.School.ServiceLayer.ViewModel;
using OpenData.Controllers.ReportBase;
using OpenData.Models.ComBoBoxList;
using System.Web.Mvc;
using System.Linq;
using IP_Web.Domain.School.ServiceLayer.Interface;
using IP_Web.Domain.Service.Interface;
using IP_Web.Service.Report.Interface;
using IP_Web.Domain.School.ServiceLayer.StatDefinition;
using IP_Web.Domain.Report.WebExtension.Interface;
using Infrastructure.Helper.Result;
using Infrastructure.WebExtension.Form;
using Infrastructure.Helper.Result.Interface;
using System.Collections.Generic;

namespace OpenData.Controllers.Report.School
{
    public class SirdRegularAdjunctTeacherRatioController : ReportBaseController<SirdRegularAdjunctTeacherRatioViewModel>
    {
        // GET: StatUniversityRegistrationRateStatistics
        public SirdRegularAdjunctTeacherRatioController(
            ISirdRegularAdjunctTeacherRatioService SirdRegularAdjunctTeacherRatioService
            , IReadOnlyAppService<SirdRegularAdjunctTeacherRatioViewModel> readOnlyReportService
            , IStatCardAppService<SirdRegularAdjunctTeacherRatioViewModel> statCardAppService
            , IReadOnlyReportModel<SirdRegularAdjunctTeacherRatioViewModel> formModel
            , SirdRegularAdjunctTeacherRatioDefinitionCollection SirdRegularAdjunctTeacherRatioDefinitionCollection
            ) : base(readOnlyReportService, statCardAppService, formModel)
        {
            FormModel.ControllerName = "SirdRegularAdjunctTeacherRatio";
            FormModel.DisplayForm = "_PartialSirdRegularAdjunctTeacherRatioList";
            FormModel.FilterForm = "_PartialSirdRegularAdjunctTeacherRatioFilter";
            FormModel.RptType = "校務類";
            FormModel.DefinitionCollection = SirdRegularAdjunctTeacherRatioDefinitionCollection;
        }

        public override string CardForm => "_PartialSirdRegularAdjunctTeacherRatioCard";

        public override IResult Initial(FormDataRequest Parameter)
        {
            Result InitialResult = new Result();
            ///Check
            ///
     

            var heipEduSystemList = DropDownList.GetHeipEduSystemUnderBachelorOfDayList().Select(c => new { c.HEIP_EDU_SYSTEM, c.HEIP_EDU_SYSTEM_NAME }).ToList();

            //.Select(c => new { c.HEIP_EDU_SYSTEM, c.HEIP_EDU_SYSTEM_NAME }).ToList()
            // .Where(x => !x.HEIP_EDU_SYSTEM.Contains("T") && !x.HEIP_EDU_SYSTEM.Contains("M") && !x.HEIP_EDU_SYSTEM.Contains("D"));

            var PeriodList = ReadOnlyAppReportService.GetAll(null).Where(x => x.ACTIVE.Equals("Y")).Select(x => x.YEAR).Distinct().ToList();
            ViewBag.PeriodList = new SelectList(PeriodList.ToList(), "YEAR");

            ViewBag.BuildTypeList = SystemComboBoxList.GetBuildTypeList();
            ViewBag.universityTypeList = SystemComboBoxList.GetUniversityTypeList();
            ViewBag.universityList = DropDownList.GetCurrentUniversityList();
            ViewBag.heipEduSystemList = new SelectList(heipEduSystemList.ToList(), "HEIP_EDU_SYSTEM", "HEIP_EDU_SYSTEM_NAME");

            ViewBag.semesterList = DropDownList.GetSemesterList();
            var subjectCategory = new SelectList(new List<SelectListItem>()
            {
                new SelectListItem {    Text ="專業科目", Value="專業科目" },
                new SelectListItem {    Text ="共同科目", Value="共同科目" },
                new SelectListItem {    Text ="通識科目", Value="通識科目" },
            }, "Value", "Text");
            ViewBag.SubjectCategory = subjectCategory;

            var courseCategory = new SelectList(new List<SelectListItem>()
            {
                new SelectListItem {    Text ="必修", Value="必修" },
                new SelectListItem {    Text ="選修", Value="選修" },
            }, "Value", "Text");
            ViewBag.CourseCategory = courseCategory;

            FormModel.Entity = new SirdRegularAdjunctTeacherRatioViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}