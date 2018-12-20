using IP_Web.DataAccess.Heip;
using IP_Web.Domain.Finance.OpenData.Interface;
using IP_Web.ReportBase.DataRequest;
using IP_Web.ReportBase.ExecuteResult;
using IP_Web.Service.Finance.OpenData;
using IP_Web.Service.Finance.OpenData.ViewModel;
using OpenData.Controllers.ReportBase;
using OpenData.Models.ComBoBoxList;
using System;

namespace OpenData.Controllers.Report.Finance
{
    public class AccountingPrivateFinanceRatioController : ReportBaseController<AccountingPrivateFinanceRatioViewModel, OPENDATA_ACCOUNTING_PRIVATE_FINANCE_RATIO_REPORT_VIEW, IAccountingPrivateFinanceRatio>
    {
        // GET: StatUniversityRegistrationRateStatistics
        public AccountingPrivateFinanceRatioController()
            : this(new AccountingPrivateFinanceRatioService())
        {
        }

        public AccountingPrivateFinanceRatioController(AccountingPrivateFinanceRatioService service)
            : base(service)
        {
        }

        // GET: StatStudentStatistics
        public override string ControllerName
        {
            get { return "AccountingPrivateFinanceRatio"; }
        }

        public override string DisplayForm
        {
            get { return "_PartialAccountingPrivateFinanceRatioList"; }
        }

        public override string FilterForm
        {
            get { return "_PartialAccountingPrivateFinanceRatioFilter"; }
        }

        public override string RptType
        {
            get { return "財務類"; }
        }

        public override string FormName
        {
            //get { return "財2-5.私立學校財務相關比率-以「校」統計"; }
            get { return Service.ExportSheetFormName(Convert.ToBoolean(ViewData["IsAuthenticated"])); }
        }

        public override string[] SheetHeader
        {
            get
            {
                //            string[] sheet_header =  {this.FormName, "學年度","學校類別" ,"學校統計處代碼", "學校","營運能力-累積餘絀比率燈號","營運能力-累積餘絀比率(%)數值","營運能力-資產效益比率燈號","營運能力-資產效益比率(%)數值","營運能力-學雜費收入變動率燈號","營運能力-學雜費收入變動率(%)數值","償債能力-現金流量比率燈號","償債能力-現金流量比率(%)數值","償債能力-速動比率燈號"  ,"償債能力-速動比率(%)數值"  ,"財務結構-負債變動率燈號","財務結構-負債變動率(%)數值","其他-舉債指數"

                //};
                //            return sheet_header;
                return Service.ExportSheetHeader(User.Identity.IsAuthenticated);
            }
        }

        public override string[] SheetColumn
        {
            get
            {
                //string[] columnList = { "YEAR"/*, "BUILD_TYPE_NAME""*/, "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME", "D_5_COUNT_LIGHT", "D_5_COUNT", "D_6_COUNT_LIGHT", "D_6_COUNT", "D_7_COUNT_LIGHT", "D_7_COUNT", "D_8_COUNT_LIGHT", "D_8_COUNT", "D_9_COUNT_LIGHT", "D_9_COUNT", "D_10_COUNT_LIGHT", "D_10_COUNT", "D_11_COUNT" };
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
            ViewBag.universityList = DropDownList.GetPrivateUniversityList();

            FormModel.Entity = new AccountingPrivateFinanceRatioViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}