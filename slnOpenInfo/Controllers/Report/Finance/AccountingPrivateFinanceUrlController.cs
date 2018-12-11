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
using OpenData.Helpers;
using IP_Web.Service.System;
using System.Globalization;

namespace OpenData.Controllers.Report.Finance
{
    public class AccountingPrivateFinanceUrlController : ReportBaseController<AccountingFinanceUrlViewModel, OPENDATA_ACCOUNTING_FINANCE_URL_REPORT_VIEW, IAccountingFinanceUrl>
    {
        // GET: StatUniversityRegistrationRateStatistics
        public AccountingPrivateFinanceUrlController()
            : this(new AccountingPrivateFinanceUrlService())
        {

        }
        public AccountingPrivateFinanceUrlController(AccountingPrivateFinanceUrlService service)
            : base(service)
        {

        }

        // GET: StatStudentStatistics
        public override string ControllerName
        {
            get { return "AccountingPrivateFinanceUrl"; }
        }

        public override string DisplayForm
        {
            get { return "_PartialAccountingPrivateFinanceUrlList"; }
        }

        public override string FilterForm
        {
            get { return "_PartialAccountingPrivateFinanceUrlFilter"; }
        }

        public override string RptType
        {
            get { return "財務類"; }
        }

        public override string FormName
        {
			//get { return "財2-4.私立學校財務報表公告網址"; }
			get { return Service.ExportSheetFormName(Convert.ToBoolean(ViewData["IsAuthenticated"])); }
		}
        public override string[] SheetHeader
        {
            get
            {
				//string[] sheet_header =  {this.FormName, "設立別", "學校類別", "學校統計處代碼", "學校名稱", "財務報告公告網址" };
				//return sheet_header;
				return Service.ExportSheetHeader(User.Identity.IsAuthenticated);
            }
        }
        public override string[] SheetColumn
        {
            get
            {
				//string[] columnList = { "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME", "URL" };
				//return columnList;
				return Service.ExportSheetColumn(User.Identity.IsAuthenticated);
			}
        }
        public override IEnumerable<AccountingFinanceUrlViewModel> FilterExecuting(string Parameter)
        {

            //取得財4更新時間
            Bible b = new Bible();
            ViewBag.UpdateTime = b.GetFinUrlUpdateTime();
            return base.FilterExecuting(Parameter);

        }  

        public override Result Initial(FormDataRequest Parameter)
        {
            Result InitialResult = new Result();
            var BuildTypeList = ContextManager.GetObjectSet(new SSYS_COMBOBOX_LIST(), "BUILD_TYPE")
                .Where(x => x.ACTIVE.Equals("Y") && x.DATA_TYPE.Equals("BUILD_TYPE")).OrderBy(x => x.SORTING_CODE).Select(c => new { c.DATA_ID, c.DATA_NAME }).AsNoTracking().ToList();

            var allowedUniversityType = new[] { "Reg", "Tech","Rel" };
            var universityTypeList = ContextManager.GetObjectSet(new SSYS_COMBOBOX_LIST(), "UNIVERSITY_TYPE")
                .Where(x => x.ACTIVE.Equals("Y") && x.DATA_TYPE.Equals("UNIVERSITY_TYPE") && allowedUniversityType.Contains(x.DATA_ID)).OrderBy(x => x.SORTING_CODE).Select(c => new { c.DATA_ID, c.DATA_NAME }).AsNoTracking().ToList();


			//var universityList = DropDownList.GetUniversityList().Select(c => new { c.UNIVERSITY_KEY, c.UNIVERSITY_NAME }).ToList();
			var universityList = DropDownList.GetUniversityList().Where(x => x.UNIVERSITY_KIND.Equals("Private")).Select(c => new { c.UNIVERSITY_KEY, c.UNIVERSITY_NAME }).ToList();

			//ViewBag.PeriodList = new SelectList(PeriodList.ToList(), "DATA_ID", "DATA_NAME");
			ViewBag.BuildTypeList = new SelectList(BuildTypeList.ToList(), "DATA_ID", "DATA_NAME");
            ViewBag.universityTypeList = new SelectList(universityTypeList.ToList(), "DATA_ID", "DATA_NAME");
            ViewBag.universityList = new SelectList(universityList.ToList(), "UNIVERSITY_KEY", "UNIVERSITY_NAME");

			AccountingWebService AccountingWeb = new AccountingWebService();	

			var query = (from a in AccountingWeb.GetAll()
						 orderby a.TRX_DATE descending
						 select a.TRX_DATE).First().ToString();

			DateTime datetime = DateTime.Parse(query);
			TaiwanCalendar cal = new TaiwanCalendar();

			query = (String.Format(" {0}年{1}月{2}日", cal.GetYear(datetime), datetime.Month, datetime.Day));

			ViewBag.UpdateTime = query;


			FormModel.Entity = new AccountingFinanceUrlViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}