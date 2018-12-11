using IP_Web.DataAccess.Heip;
using IP_Web.DataAccess.Repository.DbContextFactory;
using IP_Web.Domain.Teacher.OpenData;
using IP_Web.Domain.Teacher.OpenData.Interface;
using IP_Web.Extension.Pagination;
using IP_Web.ReportBase.DataRequest;
using IP_Web.ReportBase.MemoryCache;
using IP_Web.ReportBase.ExecuteResult;
using IP_Web.Service.Teacher.OpenData;
using IP_Web.Service.Teacher.OpenData.ViewModel;
using Newtonsoft.Json;
using OpenData.Controllers.ReportBase;
using OpenData.Models.ComBoBoxList;
using OpenData.Models.CardModel.Teacher;
using OpenData.Models.PageParameter;
using OpenData.Models.PageParameter.Teacher;
using OpenData.Models.ViewModel;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Json;
using System.Text;
using System.Web;
using System.Web.Mvc;

//建構Test

namespace OpenData.Controllers.Report.Teahcer
{
    public class SirdRegularResearchersController : ReportBaseController<SirdRegularResearchersViewModel, OPENDATA_T_SIRD_REGULAR_RESEARCHERS_REPORT_VIEW, ISirdRegularResearchers>
    {
		// GET: SirdRegularResearchers
		public SirdRegularResearchersController()
            : this(new SirdRegularResearchersService())
        {

        }
        public SirdRegularResearchersController(SirdRegularResearchersService service)
            : base(service)
        {

        }

        // GET: StatStudentStatistics
        public override string ControllerName
        {
            get { return "SirdRegularResearchers"; }
        }

        public override string DisplayForm
        {
            get { return "_PartialSirdRegularResearchersList"; }
        }

        public override string FilterForm
        {
            get { return "_PartialSirdRegularResearchersFilter"; }
        }

        public override string RptType
        {
            get { return "教職類"; }
        }
        public override string FormName
        {
			//get { return "教16-1. 專任研究人員及博士後研究人員表-以「系、所」統計"; }
			get { return Service.ExportSheetFormName(Convert.ToBoolean(ViewData["IsAuthenticated"])); }
		}
        public override string[] SheetHeader
        {
            get
            {
				//string[] sheet_header =  {this.FormName,"學年度", "學期", "設立別", "學校類別", "學校統計處代碼", "學校名稱","單位名稱", "國籍/地區別", "等級", "有支領彈性薪資之專任研究人員及博士後研究人員數-男", "有支領彈性薪資之專任研究人員及博士後研究人員數-女", "無支領彈性薪資之專任研究人員及博士後研究人員數-小計", "有支領彈性薪資之專任研究人員及博士後研究人員數-男", "無支領彈性薪資之專任研究人員及博士後研究人員數-女", "無支領彈性薪資之專任研究人員及博士後研究人員數-小計" };

				//return sheet_header;
				return Service.ExportSheetHeader(User.Identity.IsAuthenticated);
			}
        }
        public override string[] SheetColumn
        {
            get
            {
				//string[] columnList = { "YEAR", "SEMESTER", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME", "ISCED_NAME", "D_5_COUNT", "D_6_COUNT", "D_7_COUNT", "D_8_COUNT", "D_9_COUNT", "D_10_COUNT", "D_11_COUNT", "D_12_COUNT" };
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

            FormModel.Entity = new SirdRegularResearchersViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}