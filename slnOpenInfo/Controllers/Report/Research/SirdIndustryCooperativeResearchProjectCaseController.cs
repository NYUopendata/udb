using IP_Web.DataAccess.Heip;
using IP_Web.Domain.Research.OpenData.Interface;
using IP_Web.ReportBase.DataRequest;
using IP_Web.ReportBase.ExecuteResult;
using IP_Web.Service.Research.OpenData;
using IP_Web.Service.Research.OpenData.ViewModel;
using OpenData.Controllers.ReportBase;
using OpenData.Models.ComBoBoxList;
using System;

namespace OpenData.Controllers.Report.Research
{
    public class SirdIndustryCooperativeResearchProjectCaseController : ReportBaseController<SirdIndustryCooperativeResearchProjectCaseViewModel, OPENDATA_R_SIRD_INDUSTRY_COOPERATIVE_RESEARCH_PROJECT_CASE_REPORT_VIEW, ISirdIndustryCooperativeResearchProjectCase>
    {
        // GET: StatUniversityRegistrationRateStatistics
        public SirdIndustryCooperativeResearchProjectCaseController()
            : this(new SirdIndustryCooperativeResearchProjectCaseService())
        {
        }

        public SirdIndustryCooperativeResearchProjectCaseController(SirdIndustryCooperativeResearchProjectCaseService service)
            : base(service)
        {
        }

        // GET: StatStudentStatistics
        public override string ControllerName
        {
            get { return "SirdIndustryCooperativeResearchProjectCase"; }
        }

        public override string DisplayForm
        {
            get { return "_PartialSirdIndustryCooperativeResearchProjectCaseList"; }
        }

        public override string FilterForm
        {
            get { return "_PartialSirdIndustryCooperativeResearchProjectCaseFilter"; }
        }

        public override string RptType
        {
            get { return "研究類"; }
        }

        public override string FormName
        {
            //get { return "研8.學校承接產學計畫案件數表-以「校」統計"; }
            get { return Service.ExportSheetFormName(Convert.ToBoolean(ViewData["IsAuthenticated"])); }
        }

        public override string[] SheetHeader
        {
            get
            {
                //            string[] sheet_header =  {this.FormName,"年度", "設立別", "學校類別","學校統計處代碼", "學校名稱"
                //		, "政府部門-產學合作計畫", "政府部門-委訓計畫"
                //		, "企業部門-產學合作計畫", "企業部門-委訓計畫"
                //		, "其他單位-產學合作計畫", "其他單位-委訓計畫"
                //};
                //            return sheet_header;
                return Service.ExportSheetHeader(User.Identity.IsAuthenticated);
            }
        }

        public override string[] SheetColumn
        {
            get
            {
                //string[] columnList = { "YEAR", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME", "D_5_COUNT", "D_6_COUNT", "D_7_COUNT", "D_8_COUNT", "D_9_COUNT", "D_10_COUNT" };
                //return columnList;
                return Service.ExportSheetColumn(User.Identity.IsAuthenticated);
            }
        }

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

            FormModel.Entity = new SirdIndustryCooperativeResearchProjectCaseViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}