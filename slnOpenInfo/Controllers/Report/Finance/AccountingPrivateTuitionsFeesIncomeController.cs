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
using IP_Web.ReportBase.ToruCard;

namespace OpenData.Controllers.Report.Finance
{
    public class AccountingPrivateTuitionsFeesIncomeController : ReportBaseController<AccountingTuitionsFeesIncomeViewModel, OPENDATA_ACCOUNTING_TUITIONS_FEES_INCOME_REPORT_VIEW, IAccountingTuitionsFeesIncome>
    {
        // GET: StatUniversityRegistrationRateStatistics
        public AccountingPrivateTuitionsFeesIncomeController()
            : this(new AccountingPrivateTuitionsFeesIncomeService())
        {

        }
        public AccountingPrivateTuitionsFeesIncomeController(AccountingPrivateTuitionsFeesIncomeService service)
            : base(service)
        {

        }

        // GET: StatStudentStatistics
        public override string ControllerName
        {
            get { return "AccountingPrivateTuitionsFeesIncome"; }
        }

        public override string DisplayForm
        {
            get { return "_PartialAccountingPrivateTuitionsFeesIncomeList"; }
        }

        public override string FilterForm
        {
            get { return "_PartialAccountingPrivateTuitionsFeesIncomeFilter"; }
        }

        public override string RptType
        {
            get { return "財務類"; }
        }
        public override string FormName
        {
			//get { return "財2-2.私立學校學雜費收入占總收入比率-以「校」統計"; }
			get { return Service.ExportSheetFormName(Convert.ToBoolean(ViewData["IsAuthenticated"])); }
		}
        public override string[] SheetHeader
        {
            get
            {
				//string[] sheet_header =  {this.FormName,"年度別", "設立別", "學校類別", "學校統計處代碼", "學校名稱", "學雜費收入(單位：千元)", "業務總收入(總收入)(單位：千元)", "學雜費收入占總收入之比率" };
				//return sheet_header;
				return Service.ExportSheetHeader(User.Identity.IsAuthenticated);
            }
        }
        public override string[] SheetColumn
        {
            get
            {
				//string[] columnList = { "YEAR", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME", "D_5_COUNT", "D_6_COUNT", "D_7_COUNT" };
				//return columnList;
				return Service.ExportSheetColumn(User.Identity.IsAuthenticated);
			}
        }

        //[ChildActionOnly]
        public ActionResult TourCard(string Card, string Parameter)
        {
            TourParameterRequest Param = JsonConvert.DeserializeObject<TourParameterRequest>(Parameter);
            if (Param.PageNumber.Equals(0))
                Param.PageNumber = 1;
            if (Param.PageSize.Equals(0))
                Param.PageSize = 10;
            string jsonParameter = JsonConvert.SerializeObject(Param);
            CardModel card = Service.GetTourCard(Card, Parameter);
            if (card != null)
            {
                card.ControllerName = this.ControllerName;
                card.ActionName = "TourFilter";
                card.ParameterRequest = jsonParameter;
            }
            return PartialView("_PartialAccountingTuitionsFeesIncomeCard", card);
        }

        public ActionResult TourFilter(string Parameter)
        {
            TourParameterRequest Param = JsonConvert.DeserializeObject<TourParameterRequest>(Parameter);
            IEnumerable<AccountingTuitionsFeesIncomeViewModel> FilterDate = FilterExecuting(Parameter);
            FormModel.DataList = FilterDate.AsPagination(Param.PageNumber, Param.PageSize);
            FormModel.PageNumber = Param.PageNumber;
            FormModel.PageSize = Param.PageSize;
            ViewData["AREA_ID"] = Param.AreaId == null ? "N" : Param.AreaId;
            ViewData["AREA_NAME"] = Param.AreaName == null ? "N" : Param.AreaName;
            ViewData["UNIVERSITY_KEY"] = Param.UniversityKey;
            ViewData["UNIVERSITY_ID"] = Param.UniversityId;
            ViewData["UNIVERSITY_NAME"] = Param.UniversityName;
            ViewData["ISCED_ID"] = Param.IscedId == null ? "N" : Param.IscedId;
            ViewData["ISCED_NAME"] = Param.IscedName == null ? "N" : Param.IscedName;
            ViewData["EDU_SYSTEM_ID"] = Param.EduSystemId == null ? "N" : Param.EduSystemId;
            ViewData["EDU_SYSTEM_NAME"] = Param.EduSystemName == null ? "N" : Param.EduSystemName;

            //AccountingTuitionsFeesIncomeParameterRequest AccountingTuitionsFeesIncome = new AccountingTuitionsFeesIncomeParameterRequest();
            //List<string> universitylist = new List<string>();
            //universitylist.Add(Param.UniversityKey);
            //AccountingTuitionsFeesIncome.UniversityList = universitylist.ToArray();

            //FormModel.FilterParameters = ParameterTranslate.Serialize(AccountingTuitionsFeesIncome);

            return View("TourReportBasePage", FormModel);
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

            var allowedUniversityType = new[] { "Reg", "Tech" };
            var universityTypeList = ContextManager.GetObjectSet(new SSYS_COMBOBOX_LIST(), "UNIVERSITY_TYPE")
                .Where(x => x.ACTIVE.Equals("Y") && x.DATA_TYPE.Equals("UNIVERSITY_TYPE") && allowedUniversityType.Contains(x.DATA_ID)).OrderBy(x => x.SORTING_CODE).Select(c => new { c.DATA_ID, c.DATA_NAME }).AsNoTracking().ToList();


			//var universityList = DropDownList.GetUniversityList().Select(c => new { c.UNIVERSITY_KEY, c.UNIVERSITY_NAME }).ToList();
			var universityList = DropDownList.GetUniversityList().Where(x => x.UNIVERSITY_KIND.Equals("Private")).Select(c => new { c.UNIVERSITY_KEY, c.UNIVERSITY_NAME }).ToList();

			//ViewBag.PeriodList = new SelectList(PeriodList.ToList(), "DATA_ID", "DATA_NAME");
			ViewBag.BuildTypeList = new SelectList(BuildTypeList.ToList(), "DATA_ID", "DATA_NAME");
            ViewBag.universityTypeList = new SelectList(universityTypeList.ToList(), "DATA_ID", "DATA_NAME");
            ViewBag.universityList = new SelectList(universityList.ToList(), "UNIVERSITY_KEY", "UNIVERSITY_NAME");

            FormModel.Entity = new AccountingTuitionsFeesIncomeViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}