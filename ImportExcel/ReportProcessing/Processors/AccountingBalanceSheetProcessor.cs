using ImportExcel.OpenData;
using ImportExcel.ReportProcessing;
using System.Collections.Generic;

namespace ImportExcel.ReportProcessing.Processors
{
    public class AccountingBalanceSheetProcessor : ReportProcessorBase
    {
        public override string ReportType => "ACCOUNTING_BALANCE_SHEET";
        public override string FormName => "ACCOUNTING_BALANCE_SHEET";

        protected override void ProcessInternal(Dictionary<string, string> dynamicArgList)
        {
            var form = new FrmAccountingBalanceSheet { DynamicArgList = dynamicArgList };
            form.ProcessSummary();
        }
    }
}
