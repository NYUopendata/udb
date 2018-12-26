using IP_Web.DataAccess.Heip;
using IP_Web.Domain.School.OpenData.Interface;
using IP_Web.Extension.Pagination;
using IP_Web.ReportBase.DataRequest;
using IP_Web.ReportBase.ExecuteResult;
using IP_Web.Service.School.OpenData;
using IP_Web.Service.School.OpenData.ViewModel;
using Newtonsoft.Json;
using OpenData.Controllers.ReportBase;
using OpenData.Models.ComBoBoxList;
using OpenData.Models.PageParameter;
using System;
using System.Collections.Generic;
using System.Web.Mvc;
using IP_Web.ReportBase.ToruCard;

namespace OpenData.Controllers.Report.School
{
    public class SirdAssistancesForStudentResourceController : ReportBaseController<SirdAssistancesForStudentResourceViewModel, OPENDATA_SIRD_ASSISTANCES_FOR_STUDENT_RESOURCE_REPORT_VIEW, ISirdAssistancesForStudentResource>
    {
        // GET: StatUniversityRegistrationRateStatistics
        public SirdAssistancesForStudentResourceController()
            : this(new SirdAssistancesForStudentResourceService())
        {
        }

        public SirdAssistancesForStudentResourceController(SirdAssistancesForStudentResourceService service)
            : base(service)
        {
        }

        // GET: StatStudentStatistics
        public override string ControllerName => "SirdAssistancesForStudentResource";

        public override string DisplayForm => "_PartialSirdAssistancesForStudentResourceList";

        public override string FilterForm => "_PartialSirdAssistancesForStudentResourceFilter";

        public override string RptType => "校務類";

        public override string FormName => Service.ExportSheetFormName(Convert.ToBoolean(ViewData["IsAuthenticated"]));

        public override string[] SheetHeader => Service.ExportSheetHeader(User.Identity.IsAuthenticated);

        public override string[] SheetColumn => Service.ExportSheetColumn(User.Identity.IsAuthenticated);

        public override string CardForm => "_PartialSirdAssistancesForStudentResourceCard";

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

            FormModel.Entity = new SirdAssistancesForStudentResourceViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}