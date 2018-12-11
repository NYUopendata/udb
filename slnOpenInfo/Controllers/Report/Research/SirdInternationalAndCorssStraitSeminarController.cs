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
    public class SirdInternationalAndCorssStraitSeminarController : ReportBaseController<SirdInternationalAndCorssStraitSeminarViewModel, OPENDATA_R_SIRD_INTERNATIONAL_AND_CORSS_STRAIT_SEMINAR_REPORT_VIEW, ISirdInternationalAndCorssStraitSeminar>
    {
        // GET: StatUniversityRegistrationRateStatistics
        public SirdInternationalAndCorssStraitSeminarController()
            : this(new SirdInternationalAndCorssStraitSeminarService())
        {

        }
        public SirdInternationalAndCorssStraitSeminarController(SirdInternationalAndCorssStraitSeminarService service)
            : base(service)
        {

        }

        // GET: StatStudentStatistics
        public override string ControllerName
        {
            get { return "SirdInternationalAndCorssStraitSeminar"; }
        }

        public override string DisplayForm
        {
            get { return "_PartialSirdInternationalAndCorssStraitSeminarList"; }
        }

        public override string FilterForm
        {
            get { return "_PartialSirdInternationalAndCorssStraitSeminarFilter"; }
        }

        public override string RptType
        {
            get { return "研究類"; }
        }
        public override string FormName
        {
			//get { return "研7. 學校辦理國際及兩岸學術交流活動統計-以「校」統計"; }
			get { return Service.ExportSheetFormName(Convert.ToBoolean(ViewData["IsAuthenticated"])); }
		}
        public override string[] SheetHeader
        {
            get
            {
				//           string[] sheet_header =  {this.FormName,"學年度", "設立別", "學校類別","學校統計處代碼", "學校名稱", "合作學校國別(地區)區域別"
				//	, "與國外及兩岸大學建立姊妹校數"/*, "建立跨國學位合作(雙聯學制)學校數"*/
				//, "與國外及兩岸學校進行學術合作交流計畫件數", "與國外及兩岸學校進行學術合作交流計畫金額" };
				//           return sheet_header;
				return Service.ExportSheetHeader(User.Identity.IsAuthenticated);
			}
        }
        public override string[] SheetColumn
        {
            get
            {
				//          string[] columnList = { "YEAR", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME","AREA", "D_5_COUNT", "D_6_COUNT", "D_7_COUNT"
				//};
				//          return columnList;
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

            FormModel.Entity = new SirdInternationalAndCorssStraitSeminarViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}