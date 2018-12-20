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
    public class AccountingPrivateCurrentExpenditureController : ReportBaseController<AccountingPrivateCurrentExpenditureViewModel, OPENDATA_ACCOUNTING_PRIVATE_CURRENT_EXPENDITURE_REPORT_VIEW, IAccountingPrivateCurrentExpenditure>
    {
        // GET: StatUniversityRegistrationRateStatistics
        public AccountingPrivateCurrentExpenditureController()
            : this(new AccountingPrivateCurrentExpenditureService())
        {
        }

        public AccountingPrivateCurrentExpenditureController(AccountingPrivateCurrentExpenditureService service)
            : base(service)
        {
        }

        // GET: StatStudentStatistics
        public override string ControllerName
        {
            get { return "AccountingPrivateCurrentExpenditure"; }
        }

        public override string DisplayForm
        {
            get { return "_PartialAccountingPrivateCurrentExpenditureList"; }
        }

        public override string FilterForm
        {
            get { return "_PartialAccountingPrivateCurrentExpenditureFilter"; }
        }

        public override string RptType
        {
            get { return "財務類"; }
        }

        public override string FormName
        {
            //get { return "財2-7.私立學校各項經常支出情形-以「校」統計"; }
            get { return Service.ExportSheetFormName(Convert.ToBoolean(ViewData["IsAuthenticated"])); }
        }

        public override string[] SheetHeader
        {
            get
            {
                //人事費支出(含退休撫卹)	業務費(不含折舊及攤銷)	折舊及攤銷	獎學金支出 補助弱勢清寒學生之助學性支出  建築物及設備之維護費用 利息費用    各項投資、基金及附屬機構損失 其他校務支出  合計

                //          string[] sheet_header =  {this.FormName, "學年度","學校類別", "學校統計處代碼", "學校"
                //                  , "人事費支出(含退休撫卹+超額年金)金額(單位：千元)" , "人事費支出(含退休撫卹+超額年金)%"
                //, "業務費(不含折舊及攤銷)金額(單位：千元)", "業務費(不含折舊及攤銷)%"
                //                  ,"折舊及攤銷金額(單位：千元)","折舊及攤銷%"
                //                  ,"獎學金支出金額(單位：千元)","獎學金支出%"
                //                  ,"補助弱勢清寒學生之助學性支出金額(單位：千元)","補助弱勢清寒學生之助學性支出%"
                //                  ," 建築物及設備之維護費用金額(單位：千元)"," 建築物及設備之維護費用%"
                //                  ,"利息費用金額(單位：千元)","利息費用%"
                //                  ,"各項投資、基金及附屬機構損失金額(單位：千元)","各項投資、基金及附屬機構損失%"
                //                  ,"其他校務支出金額(單位：千元)","其他校務支出%"
                //                  ,"合計金額(單位：千元)","合計%"

                //          };
                //          return sheet_header;
                return Service.ExportSheetHeader(User.Identity.IsAuthenticated);
            }
        }

        public override string[] SheetColumn
        {
            get
            {
                //string[] columnList = { "YEAR"/*, "BUILD_TYPE_NAME"*/, "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME"
                //        , "D_5_COUNT", "D_6_COUNT", "D_7_COUNT", "D_8_COUNT", "D_9_COUNT"
                //        , "D_10_COUNT", "D_11_COUNT", "D_12_COUNT", "D_13_COUNT", "D_14_COUNT", "D_15_COUNT", "D_16_COUNT", "D_17_COUNT", "D_18_COUNT", "D_19_COUNT"
                //        , "D_20_COUNT", "D_21_COUNT", "D_22_COUNT", "D_23_COUNT", "D_24_COUNT"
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

            //ViewBag.PeriodList = new SelectList(PeriodList.ToList(), "DATA_ID", "DATA_NAME");
            ViewBag.BuildTypeList = SystemComboBoxList.GetBuildTypeList();
            ViewBag.universityTypeList = SystemComboBoxList.GetUniversityTypeList();
            ViewBag.universityList = DropDownList.GetPrivateUniversityList();

            FormModel.Entity = new AccountingPrivateCurrentExpenditureViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}