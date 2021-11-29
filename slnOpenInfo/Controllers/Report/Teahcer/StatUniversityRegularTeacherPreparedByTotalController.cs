using IP_Web.Domain.Teacher.ServiceLayer.ViewModel;
using OpenData.Controllers.ReportBase;
using OpenData.Models.ComBoBoxList;
using System.Web.Mvc;
using IP_Web.Domain.Teacher.ServiceLayer.Interface;
using IP_Web.Domain.Service.Interface;
using IP_Web.Domain.Teacher.ServiceLayer.StatDefinition;
using IP_Web.Domain.Report.WebExtension.Interface;
using Infrastructure.WebExtension.Form;
using Infrastructure.Helper.Result.Interface;
using Infrastructure.Helper.Result;
using System.Linq;

namespace OpenData.Controllers.Report.Teahcer
{
    public class StatUniversityRegularTeacherPreparedByTotalController : ReportBaseController<StatUniversityRegularTeacherPreparedByTotalViewModel>
    {
        public StatUniversityRegularTeacherPreparedByTotalController(
            IStatUniversityRegularTeacherPreparedByTotalService statUniversityRegularTeacherPreparedByTotalService
            , IReadOnlyAppService<StatUniversityRegularTeacherPreparedByTotalViewModel> readOnlyReportService
            , IReadOnlyReportModel<StatUniversityRegularTeacherPreparedByTotalViewModel> formModel
            , StatUniversityRegularTeacherPreparedByTotalDefinitionCollection statUniversityRegularTeacherPreparedByTotalDefinitionCollection
            ) : base(readOnlyReportService, formModel)
        {
            FormModel.ControllerName = "StatUniversityRegularTeacherPreparedByTotal";
            FormModel.DisplayForm = "_PartialStatUniversityRegularTeacherPreparedByTotalList";
            FormModel.FilterForm = "_PartialStatUniversityRegularTeacherPreparedByTotalFilter";
            FormModel.RptType = "教職類";
            FormModel.DefinitionCollection = statUniversityRegularTeacherPreparedByTotalDefinitionCollection;
        }

        public override string CardForm => string.Empty;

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
            ViewBag.PreparedByList = SystemComboBoxList.GetPreparedByList();

            FormModel.Entity = new StatUniversityRegularTeacherPreparedByTotalViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}