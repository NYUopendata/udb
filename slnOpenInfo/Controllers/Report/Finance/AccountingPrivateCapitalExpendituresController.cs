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

            //ViewBag.PeriodList = new SelectList(PeriodList.ToList(), "DATA_ID", "DATA_NAME");
            ViewBag.BuildTypeList = SystemComboBoxList.GetBuildTypeList();
            ViewBag.universityTypeList = SystemComboBoxList.GetUniversityTypeList();
            ViewBag.universityList = DropDownList.GetPrivateUniversityList();

            FormModel.Entity = new AccountingPrivateCapitalExpendituresViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}