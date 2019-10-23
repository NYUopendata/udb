using IP_Web.ReportBase.DataRequest;
using IP_Web.Domain.Helper.Result;
using IP_Web.Domain.Teacher.ServiceLayer.Interface;
using IP_Web.Domain.Teacher.ServiceLayer.ViewModel;
using OpenData.Controllers.ReportBase;
using OpenData.Models.ComBoBoxList;
using System.Web.Mvc;
using IP_Web.Domain.Service.Interface;
using IP_Web.Service.Report.Interface;
using IP_Web.ReportBase.FormModel.Report.Interface;
using IP_Web.Domain.Teacher.ServiceLayer.StatDefinition;

namespace OpenData.Controllers.Report.Teahcer
{
    public class SirdUniversityUnqualifiedAcadDirectorController : ReportBaseController<SirdUniversityUnqualifiedAcadDirectorViewModel>
    {
        public SirdUniversityUnqualifiedAcadDirectorController(
            ISirdUniversityUnqualifiedAcadDirectorService sirdUniversityUnqualifiedAcadDirectorService
            , IReadOnlyAppService<SirdUniversityUnqualifiedAcadDirectorViewModel> readOnlyReportService
            , IStatCardAppService<SirdUniversityUnqualifiedAcadDirectorViewModel> statCardAppService
            , IReadOnlyReportModel<SirdUniversityUnqualifiedAcadDirectorViewModel> formModel
            , SirdUniversityUnqualifiedAcadDirectorDefinitionCollection sirdUniversityUnqualifiedAcadDirectorDefinitionCollection
            ) : base(readOnlyReportService, statCardAppService, formModel)
        {
            FormModel.ControllerName = "SirdUniversityUnqualifiedAcadDirector";
            FormModel.DisplayForm = "_PartialSirdUniversityUnqualifiedAcadDirectorList";
            FormModel.FilterForm = "_PartialSirdUniversityUnqualifiedAcadDirectorFilter";
            FormModel.RptType = "教職類";
            FormModel.DefinitionCollection = sirdUniversityUnqualifiedAcadDirectorDefinitionCollection;
        }

        public override string CardForm => "_PartialSirdUniversityUnqualifiedAcadDirectorCard";

        [ValidateAntiForgeryToken]
        public override Result Initial(FormDataRequest Parameter)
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

            FormModel.Entity = new SirdUniversityUnqualifiedAcadDirectorViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}