using IP_Web.DataAccess.Heip;
using IP_Web.Domain.Student.OpenData.Interface;
using IP_Web.Service.Student.OpenData.ViewModel;
using OpenData.Controllers.ReportBase;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using IP_Web.ReportBase.DataRequest;
using IP_Web.Service.Student.OpenData;
using IP_Web.Extension.Pagination;
using OpenData.Models.ComBoBoxList;
using Newtonsoft.Json;
using IP_Web.ReportBase.ExecuteResult;
using IP_Web.ReportBase.PageParameter;
using IP_Web.ReportBase.ToruCard;

namespace OpenData.Controllers.Report.Student
{
    public class SirdContinuingEducationAndExchangeStudentController : ReportBaseController<SirdContinuingEducationAndExchangeStudentViewModel, OPENDATA_SIRD_CONTINUING_EDUCATION_AND_EXCHANGE_STUDENTS_STATISTICS_REPORT_VIEW, ISirdContinuingEducationAndExchangeStudent>
    {
        public SirdContinuingEducationAndExchangeStudentController()
            : this(new SirdContinuingEducationAndExchangeStudentService())
        {
        }

        public SirdContinuingEducationAndExchangeStudentController(SirdContinuingEducationAndExchangeStudentService service)
            : base(service)
        {
        }

        // GET: StatStudentStatistics
        public override string ControllerName => "SirdContinuingEducationAndExchangeStudent";

        public override string DisplayForm => "_PartialSirdContinuingEducationAndExchangeStudentList";

        public override string FilterForm => "_PartialSirdContinuingEducationAndExchangeStudentFilter";

        public override string RptType => "學生類";

        public override string FormName => Service.ExportSheetFormName(Convert.ToBoolean(ViewData["IsAuthenticated"]));

        public override string[] SheetHeader => Service.ExportSheetHeader(User.Identity.IsAuthenticated);

        public override string[] SheetColumn => Service.ExportSheetColumn(User.Identity.IsAuthenticated);

        public override string CardForm => "_PartialSirdContinuingEducationAndExchangeStudentCard";

        public override Result Initial(FormDataRequest Parameter)
        {
            Result InitialResult = new Result();

			//var heipEduSystemList = ContextManager.GetObjectSet(new SYS_HEIP_EDU_SYSTEM(), "SYS_HEIP_EDU_SYSTEM")
			//   .Where(x => x.ACTIVE.Equals("Y") && x.HEIP_EDU_SYSTEM != "Other" && !x.HEIP_EDU_SYSTEM.Contains("T")).OrderBy(x => x.SORTING_CODE).Select(c => new { c.HEIP_EDU_SYSTEM, c.HEIP_EDU_SYSTEM_NAME }).Distinct().AsNoTracking().ToList();

			var PeriodList = Service.FilterExecuting(null).Where(x => x.ACTIVE.Equals("Y")).Select(x => x.YEAR).Distinct().ToList();
			var heipEduSystemList = DropDownList.GetHeipEduSystemList()
                .Select(c => new { c.HEIP_EDU_SYSTEM, c.HEIP_EDU_SYSTEM_NAME }).ToList()
                .Where(x => !x.HEIP_EDU_SYSTEM.Contains("T"));

            ViewBag.PeriodList = new SelectList(PeriodList.ToList(), "YEAR");
            ViewBag.BuildTypeList = SystemComboBoxList.GetBuildTypeList();
            ViewBag.universityTypeList = SystemComboBoxList.GetUniversityTypeList();
            ViewBag.universityList = DropDownList.GetUniversityList();
            ViewBag.heipEduSystemList = new SelectList(heipEduSystemList.ToList(), "HEIP_EDU_SYSTEM", "HEIP_EDU_SYSTEM_NAME");

            FormModel.Entity = new SirdContinuingEducationAndExchangeStudentViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}