using IP_Web.ReportBase.DataRequest;
using IP_Web.Domain.Helper.Result;
using IP_Web.Domain.Research.ServiceLayer;
using IP_Web.Domain.Research.ServiceLayer.ViewModel;
using OpenData.Controllers.ReportBase;
using OpenData.Models.ComBoBoxList;
using IP_Web.Service.Report;
using IP_Web.Domain.Research.OpenData.Interface;
using IP_Web.Domain.Service.Interface;

namespace OpenData.Controllers.Report.Research
{
    public class SirdFullTeacherAndForeignExpertAcadExchangeController : ReportBaseController<SirdFullTeacherAndForeignExpertAcadExchangeViewModel>
    {
        // GET: StatUniversityRegistrationRateStatistics
        public SirdFullTeacherAndForeignExpertAcadExchangeController(
                      ISirdFullTeacherAndForeignExpertAcadExchange SirdFullTeacherAndForeignExpertAcadExchange
            , IReadOnlyAppService<SirdFullTeacherAndForeignExpertAcadExchangeViewModel> readOnlyReportService)
            : base(readOnlyReportService)
        {
        }

        // GET: StatStudentStatistics
        public override string ControllerName => "SirdFullTeacherAndForeignExpertAcadExchange";

        public override string DisplayForm => "_PartialSirdFullTeacherAndForeignExpertAcadExchangeList";

        public override string FilterForm => "_PartialSirdFullTeacherAndForeignExpertAcadExchangeFilter";

        public override string RptType => "研究類";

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

            FormModel.Entity = new SirdFullTeacherAndForeignExpertAcadExchangeViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}