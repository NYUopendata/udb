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
    public class AccountingPublicFinancialStatusFollowUpController : ReportBaseController<AccountingPublicFinancialStatusFollowUpViewModel, OPENDATA_ACCOUNTING_PUBLIC_FINANCIAL_STATUS_FOLLOW_UP_REPORT_VIEW, IAccountingPublicFinancialStatusFollowUp>
    {
        // GET: StatUniversityRegistrationRateStatistics
        public AccountingPublicFinancialStatusFollowUpController()
            : this(new AccountingPublicFinancialStatusFollowUpService())
        {
        }

        public AccountingPublicFinancialStatusFollowUpController(AccountingPublicFinancialStatusFollowUpService service)
            : base(service)
        {
        }

        // GET: StatStudentStatistics
        public override string ControllerName
        {
            get { return "AccountingPublicFinancialStatusFollowUp"; }
        }

        public override string DisplayForm
        {
            get { return "_PartialAccountingPublicFinancialStatusFollowUpList"; }
        }

        public override string FilterForm
        {
            get { return "_PartialAccountingPublicFinancialStatusFollowUpFilter"; }
        }

        public override string RptType
        {
            get { return "財務類"; }
        }

        public override string FormName
        {
            //get { return "財1-6.查核國立各校財務狀況結果及追蹤辦理情形-以「校」統計"; }
            get { return Service.ExportSheetFormName(Convert.ToBoolean(ViewData["IsAuthenticated"])); }
        }

        public override string[] SheetHeader
        {
            get
            {
                ////機械儀器及設備	圖書及博物	無形資產	土地及土地改良物	房屋及建築	其他動產及不動產	合計
                //string[] sheet_header =  {this.FormName, "查核年度","設立別","學校類別" , "學校統計處代碼","學校名稱"
                //        , "受查範圍(年度)" , "未發現重大異常情形"
                //        , "建議改進事項(件)", "更正事項(件)","收回事項(件)"
                //        ,"查明事項(件)","其他事項(件)"
                //         ,"本部持續追蹤改善結果說明"
                //        ,"備註"
                //};
                //return sheet_header;
                return Service.ExportSheetHeader(User.Identity.IsAuthenticated);
            }
        }

        public override string[] SheetColumn
        {
            get
            {
                //string[] columnList = { "YEAR", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME","AUDIT_RANGE", "D_5_COUNT", "D_6_COUNT", "D_7_COUNT", "D_8_COUNT", "D_9_COUNT"
                //		, "D_10_COUNT", "D_11_COUNT", "D_12_COUNT"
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
            ViewBag.universityList = DropDownList.GetPublicUniversityList();

            FormModel.Entity = new AccountingPublicFinancialStatusFollowUpViewModel();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}