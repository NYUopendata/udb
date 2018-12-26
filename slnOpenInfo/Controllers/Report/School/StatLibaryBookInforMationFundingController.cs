using IP_Web.DataAccess.Heip;
using IP_Web.Domain.School.OpenData.Interface;
using IP_Web.ReportBase.DataRequest;
using IP_Web.ReportBase.ExecuteResult;
using IP_Web.Service.School.OpenData;
using IP_Web.Service.School.OpenData.ViewModel;
using OpenData.Controllers.ReportBase;
using OpenData.Models.ComBoBoxList;
using System;

namespace OpenData.Controllers.Report.School
{
    public class StatLibaryBookInforMationFundingController : ReportBaseController<StatLibaryBookInforMationFundingViewModel, OPENDATA_STAT_U_LIBARY_BOOK_INFORMATION_FUNDING_REPORT_VIEW, IStatLibaryBookInforMationFunding>
    {
        // GET: StatUniversityRegistrationRateStatistics
        public StatLibaryBookInforMationFundingController()
            : this(new StatLibaryBookInforMationFundingService())
        {
        }

        public StatLibaryBookInforMationFundingController(StatLibaryBookInforMationFundingService service)
            : base(service)
        {
        }

        // GET: StatStudentStatistics
        public override string ControllerName => "StatLibaryBookInforMationFunding";

        public override string DisplayForm => "_PartialStatLibaryBookInforMationFundingList";

        public override string FilterForm => "_PartialStatLibaryBookInforMationFundingFilter";

        public override string RptType => "校務類";

        public override string FormName => Service.ExportSheetFormName(Convert.ToBoolean(ViewData["IsAuthenticated"]));

        public override string[] SheetHeader => Service.ExportSheetHeader(User.Identity.IsAuthenticated);

        public override string[] SheetColumn => Service.ExportSheetColumn(User.Identity.IsAuthenticated);

        public override string CardForm => string.Empty;

        public override Result Initial(FormDataRequest Parameter)
        {
            Result InitialResult = new Result();
            ///Check
            ///
            //var PeriodList = ContextManager.GetObjectSet(new SYS_RPT_MST(), "RPT_MST")
            //    //  .Where(x => x.ACTIVE.Equals("Y") && x.YEAR.Equals("106")).Select(c => new { c.YEAR }).Distinct().AsNoTracking().ToList();
            //    .Where(x => x.ACTIVE.Equals("Y") && x.YEAR.Equals("YEAR")).OrderBy(x => x.YEAR).Select(c => new { c.YEAR }).AsNoTracking().ToList();

            //ViewBag.PeriodList = new SelectList(PeriodList.ToList(), "DATA_ID", "DATA_NAME");
            ViewBag.BuildTypeList = SystemComboBoxList.GetBuildTypeList();
            ViewBag.universityTypeList = SystemComboBoxList.GetUniversityTypeList();
            ViewBag.universityList = DropDownList.GetUniversityList();

            FormModel.Entity = new StatLibaryBookInforMationFundingViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}