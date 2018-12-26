using IP_Web.DataAccess.Heip;
using IP_Web.Domain.Research.OpenData.Interface;
using IP_Web.ReportBase.DataRequest;
using IP_Web.Service.Research.OpenData;
using IP_Web.Service.Research.OpenData.ViewModel;
using OpenData.Controllers.ReportBase;
using OpenData.Models.ComBoBoxList;
using System;
using IP_Web.ReportBase.ExecuteResult;

namespace OpenData.Controllers.Report.Research
{
    public class SirdUniversityFullTeacherAndForeignExpertAcadExchangeController : ReportBaseController<SirdUniversityFullTeacherAndForeignExpertAcadExchangeViewModel, OPENDATA_R_SIRD_UNIVERSITY_FULL_TEACHER_AND_FOREIGN_EXPERT_ACAD_EXCHANGE_REPORT_VIEW, ISirdUniversityFullTeacherAndForeignExpertAcadExchange>
    {
        // GET: StatUniversityRegistrationRateStatistics
        public SirdUniversityFullTeacherAndForeignExpertAcadExchangeController()
            : this(new SirdUniversityFullTeacherAndForeignExpertAcadExchangeService())
        {
        }

        public SirdUniversityFullTeacherAndForeignExpertAcadExchangeController(SirdUniversityFullTeacherAndForeignExpertAcadExchangeService service)
            : base(service)
        {
        }

        // GET: StatStudentStatistics
        public override string ControllerName => "SirdUniversityFullTeacherAndForeignExpertAcadExchange";

        public override string DisplayForm => "_PartialSirdUniversityFullTeacherAndForeignExpertAcadExchangeList";

        public override string FilterForm => "_PartialSirdUniversityFullTeacherAndForeignExpertAcadExchangeFilter";

        public override string RptType => "研究類";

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

            //ViewBag.PeriodList = new SelectList(PeriodList.ToList(), "DATA_ID", "DATA_NAME");
            ViewBag.BuildTypeList = SystemComboBoxList.GetBuildTypeList();
            ViewBag.universityTypeList = SystemComboBoxList.GetUniversityTypeList();
            ViewBag.universityList = DropDownList.GetUniversityList();

            FormModel.Entity = new SirdUniversityFullTeacherAndForeignExpertAcadExchangeViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}