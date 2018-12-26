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
    public class SirdSchoolFeesChargesStandardsController : ReportBaseController<SirdSchoolFeesChargesStandardsViewModel, OPENDATA_U_SIRD_SCHOOL_FEES_CHARGES_STANDARDS_REPORT_VIEW, ISirdSchoolFeesChargesStandards>
    {
        // GET: StatUniversityRegistrationRateStatistics
        public SirdSchoolFeesChargesStandardsController()
            : this(new SirdSchoolFeesChargesStandardsService())
        {
        }

        public SirdSchoolFeesChargesStandardsController(SirdSchoolFeesChargesStandardsService service)
            : base(service)
        {
        }

        // GET: StatStudentStatistics
        public override string ControllerName => "SirdSchoolFeesChargesStandards";

        public override string DisplayForm => "_PartialSirdSchoolFeesChargesStandardsList";

        public override string FilterForm => "_PartialSirdSchoolFeesChargesStandardsFilter";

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
            //    .Where(x => x.ACTIVE.Equals("Y") && x.YEAR.Equals("106")).Select(c => new { c.YEAR }).Distinct().AsNoTracking().ToList();

            //   var heipEduSystemList = DropDownList.GetHeipEduSystemList()
            //.Select(c => new { c.HEIP_EDU_SYSTEM, c.HEIP_EDU_SYSTEM_NAME }).ToList()
            // .Where(x => !x.HEIP_EDU_SYSTEM.Contains("T") && !x.HEIP_EDU_SYSTEM.Contains("M") && !x.HEIP_EDU_SYSTEM.Contains("D"));

            //ViewBag.PeriodList = new SelectList(PeriodList.ToList(), "DATA_ID", "DATA_NAME");
            ViewBag.BuildTypeList = SystemComboBoxList.GetBuildTypeList();
            ViewBag.universityTypeList = SystemComboBoxList.GetUniversityTypeList();
            ViewBag.universityList = DropDownList.GetUniversityList();

            FormModel.Entity = new SirdSchoolFeesChargesStandardsViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}