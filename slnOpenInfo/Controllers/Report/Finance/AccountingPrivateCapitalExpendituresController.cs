using IP_Web.DataAccess.Heip;
using IP_Web.DataAccess.Repository.DbContextFactory;
using IP_Web.Domain.Finance.OpenData.Interface;
using IP_Web.Extension.Pagination;
using IP_Web.ReportBase.DataRequest;
using IP_Web.ReportBase.MemoryCache;
using IP_Web.ReportBase.ExecuteResult;
using IP_Web.Service.Finance.OpenData;
using IP_Web.Service.Finance.OpenData.ViewModel;
using Newtonsoft.Json;
using OpenData.Controllers.ReportBase;
using OpenData.Models.ComBoBoxList;
using OpenData.Models.CardModel.Finance;
using OpenData.Models.PageParameter;
using OpenData.Models.PageParameter.Finance;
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

namespace OpenData.Controllers.Report.Finance
{
    public class AccountingPrivateCapitalExpendituresController : ReportBaseController<AccountingPrivateCapitalExpendituresViewModel, OPENDATA_ACCOUNTING_PRIVATE_CAPITAL_EXPENDITURES_REPORT_VIEW, IAccountingPrivateCapitalExpenditures>
    {
        // GET: StatUniversityRegistrationRateStatistics
        public AccountingPrivateCapitalExpendituresController()
            : this(new AccountingPrivateCapitalExpendituresService())
        {

        }
        public AccountingPrivateCapitalExpendituresController(AccountingPrivateCapitalExpendituresService service)
            : base(service)
        {

        }

        // GET: StatStudentStatistics
        public override string ControllerName
        {
            get { return "AccountingPrivateCapitalExpenditures"; }
        }

        public override string DisplayForm
        {
            get { return "_PartialAccountingPrivateCapitalExpendituresList"; }
        }

        public override string FilterForm
        {
            get { return "_PartialAccountingPrivateCapitalExpendituresFilter"; }
        }

        public override string RptType
        {
            get { return "財務類"; }
        }

        public override string FormName
        {
			//get { return "財2-8.私立學校各項資本支出情形-以「校」統計"; }
			get { return Service.ExportSheetFormName(Convert.ToBoolean(ViewData["IsAuthenticated"])); }
		}
        public override string[] SheetHeader
        {
            get
            {
				//機械儀器及設備	圖書及博物	無形資產	土地及土地改良物	房屋及建築	其他動產及不動產	合計             
				//            string[] sheet_header =  {this.FormName, "學年度","學校類別", "學校統計處代碼", "學校"
				//                    , "機械儀器及設備(單位：千元)" , "圖書及博物(單位：千元)"
				//                    , "無形資產(單位：千元)", "土地及土地改良物(單位：千元)"
				//                    ,"房屋及建築(單位：千元)","其他動產及不動產(單位：千元)"
				//                    ,"合計 (單位：千元)"
				//};
				//            return sheet_header;
				return Service.ExportSheetHeader(User.Identity.IsAuthenticated);
			}
        }
        public override string[] SheetColumn
        {
            get
            {
				//string[] columnList = { "YEAR", /*"BUILD_TYPE_NAME"*/ "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME", "D_5_COUNT", "D_6_COUNT", "D_7_COUNT", "D_8_COUNT", "D_9_COUNT"
				//        , "D_10_COUNT", "D_11_COUNT"
				//};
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


            var universityList = DropDownList.GetUniversityList().Where(x=>x.UNIVERSITY_KIND.Equals("Private")).Select(c => new { c.UNIVERSITY_KEY, c.UNIVERSITY_NAME }).ToList();


            //ViewBag.PeriodList = new SelectList(PeriodList.ToList(), "DATA_ID", "DATA_NAME");
            ViewBag.BuildTypeList = new SelectList(BuildTypeList.ToList(), "DATA_ID", "DATA_NAME");
            ViewBag.universityTypeList = new SelectList(universityTypeList.ToList(), "DATA_ID", "DATA_NAME");
            ViewBag.universityList = new SelectList(universityList.ToList(), "UNIVERSITY_KEY", "UNIVERSITY_NAME");

            FormModel.Entity = new AccountingPrivateCapitalExpendituresViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}