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
using Infrastructure.Helper.Result;
using Infrastructure.Helper.Result.Interface;
using System.Linq;
using System.Collections.Generic;

namespace OpenData.Controllers.Report.Teahcer
{
    public class MoeUniversityOutsideRegularTeacherPayAndRateController : ReportBaseController<MoeUniversityOutsideRegularTeacherPayAndRateViewModel>
    {
        // GET: StatUniversityRegistrationRateStatistics
        public MoeUniversityOutsideRegularTeacherPayAndRateController(
            IMoeUniversityOutsideRegularTeacherPayAndRateService moeUniversityOutsideRegularTeacherPayAndRateService
            , IReadOnlyAppService<MoeUniversityOutsideRegularTeacherPayAndRateViewModel> readOnlyReportService
            , IStatCardAppService<MoeUniversityOutsideRegularTeacherPayAndRateViewModel> statCardAppService
            , IReadOnlyReportModel<MoeUniversityOutsideRegularTeacherPayAndRateViewModel> formModel
            , MoeUniversityOutsideRegularTeacherPayAndRateDefinitionCollection moeUniversityOutsideRegularTeacherPayAndRateDefinitionCollection
            ) : base(readOnlyReportService, statCardAppService, formModel)
        {
            FormModel.ControllerName = "MoeUniversityOutsideRegularTeacherPayAndRate";
            FormModel.DisplayForm = "_PartialMoeUniversityOutsideRegularTeacherPayAndRateList";
            FormModel.FilterForm = "_PartialMoeUniversityOutsideRegularTeacherPayAndRateFilter";
            FormModel.RptType = "教職類";
            FormModel.DefinitionCollection = moeUniversityOutsideRegularTeacherPayAndRateDefinitionCollection;
        }

        public override string CardForm => "_PartialSirdUniversityOutsideTeacherAndRateCard";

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

            var teacherType = new SelectList(new List<SelectListItem>()
            {
                new SelectListItem {    Text ="請選擇", Value="" },
                new SelectListItem {    Text ="專案教學人員", Value="專案教學人員" },
                new SelectListItem {    Text ="專業技術人員", Value="專業技術人員" },
                new SelectListItem {    Text ="專業技術教師", Value="專業技術教師" },
            }, "Value", "Text");
            ViewBag.TeacherType = teacherType;

            FormModel.Entity = new MoeUniversityOutsideRegularTeacherPayAndRateViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}