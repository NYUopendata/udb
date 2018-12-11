using IP_Web.DataAccess.Heip;
using IP_Web.DataAccess.Repository.DbContextFactory;
using IP_Web.Domain.Research.OpenData.Interface;
using IP_Web.Extension.Pagination;
using IP_Web.ReportBase.DataRequest;
using IP_Web.ReportBase.MemoryCache;
using IP_Web.ReportBase.ExecuteResult;
using IP_Web.Service.Research.OpenData;
using IP_Web.Service.Research.OpenData.ViewModel;
using Newtonsoft.Json;
using OpenData.Controllers.ReportBase;
using OpenData.Models.ComBoBoxList;
using OpenData.Models.CardModel.Research;
using OpenData.Models.PageParameter;
using OpenData.Models.PageParameter.Research;
using OpenData.Models.ViewModel;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Json;
using System.Text;
using System.Web.Mvc;

namespace OpenData.Controllers.Report.Research
{
    public class SirdIndustryCooperativeResearchProjectRatioController : ReportBaseController<SirdIndustryCooperativeResearchProjectRatioViewModel, OPENDATA_SIRD_R_INDUSTRY_COOPERATIVE_RESEARCH_PROJECT_RATIO_REPORT_VIEW, ISirdIndustryCooperativeResearchProjectRatio>
    {
        // GET: StatUniversityRegistrationRateStatistics
        public SirdIndustryCooperativeResearchProjectRatioController()
            : this(new SirdIndustryCooperativeResearchProjectRatioService())
        {

        }
        public SirdIndustryCooperativeResearchProjectRatioController(SirdIndustryCooperativeResearchProjectRatioService service)
            : base(service)
        {

        }

        // GET: StatStudentStatistics
        public override string ControllerName
        {
            get { return "SirdIndustryCooperativeResearchProjectRatio"; }
        }

        public override string DisplayForm
        {
            get { return "_PartialSirdIndustryCooperativeResearchProjectRatioList"; }
        }

        public override string FilterForm
        {
            get { return "_PartialSirdIndustryCooperativeResearchProjectRatioFilter"; }
        }

        public override string RptType
        {
            get { return "研究類"; }
        }
        public override string FormName
        {
			//get { return "研1.學校承接各單位資助「各類計畫經費」及其每師平均承接金額-以「校」統計"; }
			get { return Service.ExportSheetFormName(Convert.ToBoolean(ViewData["IsAuthenticated"])); }
		}
        public override string[] SheetHeader
        {
            get
            {
				//string[] sheet_header =  {this.FormName,"年度", "設立別", "學校類別","學校統計處代碼", "學校名稱", "專任教師數","全校總經費(單位：元)", "學校承接計畫經費(單位：元)-小計", "學校承接計畫經費(單位：元)-政府部門資助"
				//    , "學校承接計畫經費(單位：元)-企業部門資助", "學校承接計畫經費(單位：元)-其他單位資助","承接計畫總經費佔全校總經費比率","專任教師每師平均承接計畫總經費(單位：元)" };
				//return sheet_header;
				return Service.ExportSheetHeader(User.Identity.IsAuthenticated);
			}
        }
        public override string[] SheetColumn
        {
            get
            {
				//string[] columnList = { "YEAR", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME", "D_5_COUNT", "TOTAL_FUNDS", "D_6_COUNT", "D_7_COUNT", "D_8_COUNT", "D_9_COUNT", "FUNDS_RATIO", "D_10_COUNT" };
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

            var BuildTypeList = ContextManager.GetObjectSet(new SSYS_COMBOBOX_LIST(), "BUILD_TYPE")
                .Where(x => x.ACTIVE.Equals("Y") && x.DATA_TYPE.Equals("BUILD_TYPE")).OrderBy(x => x.SORTING_CODE).Select(c => new { c.DATA_ID, c.DATA_NAME }).AsNoTracking().ToList();

            var allowedUniversityType = new[] { "Reg", "Tech","Rel" };
            var universityTypeList = ContextManager.GetObjectSet(new SSYS_COMBOBOX_LIST(), "UNIVERSITY_TYPE")
                .Where(x => x.ACTIVE.Equals("Y") && x.DATA_TYPE.Equals("UNIVERSITY_TYPE") && allowedUniversityType.Contains(x.DATA_ID)).OrderBy(x => x.SORTING_CODE).Select(c => new { c.DATA_ID, c.DATA_NAME }).AsNoTracking().ToList();


            var universityList = DropDownList.GetUniversityList().Select(c => new { c.UNIVERSITY_KEY, c.UNIVERSITY_NAME }).ToList();


            //ViewBag.PeriodList = new SelectList(PeriodList.ToList(), "DATA_ID", "DATA_NAME");
            ViewBag.BuildTypeList = new SelectList(BuildTypeList.ToList(), "DATA_ID", "DATA_NAME");
            ViewBag.universityTypeList = new SelectList(universityTypeList.ToList(), "DATA_ID", "DATA_NAME");
            ViewBag.universityList = new SelectList(universityList.ToList(), "UNIVERSITY_KEY", "UNIVERSITY_NAME");

            FormModel.Entity = new SirdIndustryCooperativeResearchProjectRatioViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}