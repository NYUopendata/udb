using IP_Web.DataAccess.Heip;
using IP_Web.Domain.Research.OpenData.Interface;
using IP_Web.Extension.Pagination;
using IP_Web.ReportBase.DataRequest;
using IP_Web.ReportBase.ExecuteResult;
using IP_Web.Service.Research.OpenData;
using IP_Web.Service.Research.OpenData.ViewModel;
using Newtonsoft.Json;
using OpenData.Controllers.ReportBase;
using OpenData.Models.ComBoBoxList;
using OpenData.Models.PageParameter;
using System;
using System.Collections.Generic;
using System.Web.Mvc;
using IP_Web.ReportBase.ToruCard;

namespace OpenData.Controllers.Report.Research
{
    public class SirdIndustryCooperativeResearchProjectController : ReportBaseController<SirdIndustryCooperativeResearchProjectViewModel, OPENDATA_SIRD_INDUSTRY_COOPERATIVE_RESEARCH_PROJECT_REPORT_VIEW, ISirdIndustryCooperativeResearchProject>
    {
        // GET: StatUniversityRegistrationRateStatistics
        public SirdIndustryCooperativeResearchProjectController()
            : this(new SirdIndustryCooperativeResearchProjectService())
        {
        }

        public SirdIndustryCooperativeResearchProjectController(SirdIndustryCooperativeResearchProjectService service)
            : base(service)
        {
        }

        // GET: StatStudentStatistics
        public override string ControllerName => "SirdIndustryCooperativeResearchProject";

        public override string DisplayForm => "_PartialSirdIndustryCooperativeResearchProjectList";

        public override string FilterForm => "_PartialSirdIndustryCooperativeResearchProjectFilter";

        public override string RptType => "研究類";

        public override string FormName => Service.ExportSheetFormName(Convert.ToBoolean(ViewData["IsAuthenticated"]));

        public override string[] SheetHeader => Service.ExportSheetHeader(User.Identity.IsAuthenticated);

        public override string[] SheetColumn => Service.ExportSheetColumn(User.Identity.IsAuthenticated);

        public override string CardForm => "_PartialSirdIndustryCooperativeResearchProjectCard";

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

            FormModel.Entity = new SirdIndustryCooperativeResearchProjectViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}