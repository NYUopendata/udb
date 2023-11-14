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
    public class SirdUniversityOutsideTeacherAndRate_NewController : ReportBaseController<SirdUniversityOutsideTeacherAndRate_NewViewModel>
    {
        // GET: StatUniversityRegistrationRateStatistics
        public SirdUniversityOutsideTeacherAndRate_NewController(
            ISirdUniversityOutsideTeacherAndRate_NewService SirdUniversityOutsideTeacherAndRate_NewService
            , IReadOnlyAppService<SirdUniversityOutsideTeacherAndRate_NewViewModel> readOnlyReportService
            , IStatCardAppService<SirdUniversityOutsideTeacherAndRate_NewViewModel> statCardAppService
            , IReadOnlyReportModel<SirdUniversityOutsideTeacherAndRate_NewViewModel> formModel
            , SirdUniversityOutsideTeacherAndRate_NewDefinitionCollection SirdUniversityOutsideTeacherAndRate_NewDefinitionCollection
            ) : base(readOnlyReportService, statCardAppService, formModel)
        {
            FormModel.ControllerName = "SirdUniversityOutsideTeacherAndRate_New";
            FormModel.DisplayForm = "_PartialSirdUniversityOutsideTeacherAndRate_NewList";
            FormModel.FilterForm = "_PartialSirdUniversityOutsideTeacherAndRate_NewFilter";
            FormModel.RptType = "教職類";
            FormModel.DefinitionCollection = SirdUniversityOutsideTeacherAndRate_NewDefinitionCollection;
        }

        public override string CardForm => "_PartialSirdUniversityOutsideTeacherAndRate_NewCard";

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

            FormModel.Entity = new SirdUniversityOutsideTeacherAndRate_NewViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}