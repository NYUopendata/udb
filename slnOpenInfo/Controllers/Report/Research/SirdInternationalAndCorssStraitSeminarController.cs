using IP_Web.ReportBase.DataRequest;
using IP_Web.Domain.Helper.Result;
using IP_Web.Domain.Research.ServiceLayer;
using IP_Web.Domain.Research.ServiceLayer.ViewModel;
using OpenData.Controllers.ReportBase;
using OpenData.Models.ComBoBoxList;
using IP_Web.Service.Report;
using IP_Web.Domain.Research.OpenData.Interface;
using IP_Web.Domain.Service.Interface;
using IP_Web.ReportBase.FormModel.Report.Interface;

namespace OpenData.Controllers.Report.Research
{
    public class SirdInternationalAndCorssStraitSeminarController : ReportBaseController<SirdInternationalAndCorssStraitSeminarViewModel>
    {
        // GET: StatUniversityRegistrationRateStatistics
        public SirdInternationalAndCorssStraitSeminarController(
            ISirdInternationalAndCorssStraitSeminar SirdInternationalAndCorssStraitSeminar
            , IReadOnlyAppService<SirdInternationalAndCorssStraitSeminarViewModel> readOnlyReportService
            , IReadOnlyReportModel<SirdInternationalAndCorssStraitSeminarViewModel> formModel
            //, SirdInternationalAndCorssStraitSeminarDefinitionCollection sirdInternationalAndCorssStraitSeminarDefinitionCollection
            ) : base(readOnlyReportService, formModel)
        {
            FormModel.ControllerName = "SirdInternationalAndCorssStraitSeminar";
            FormModel.DisplayForm = "_PartialSirdInternationalAndCorssStraitSeminarList";
            FormModel.FilterForm = "_PartialSirdInternationalAndCorssStraitSeminarFilter";
            FormModel.RptType = "研究類";
            //FormModel.DefinitionCollection = ;
        }

        public override string CardForm => string.Empty;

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

            FormModel.Entity = new SirdInternationalAndCorssStraitSeminarViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}