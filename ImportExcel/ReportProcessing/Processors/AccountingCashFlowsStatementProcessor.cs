using ImportExcel.OpenData;
using ImportExcel.ReportProcessing;
using System.Collections.Generic;

namespace ImportExcel.ReportProcessing.Processors
{
    public class AccountingCashFlowsStatementProcessor : ReportProcessorBase
    {
        public override string ReportType => "ACCOUNTING_CASH_FLOWS_STATEMENT";
        public override string FormName => "ACCOUNTING_CASH_FLOWS_STATEMENT";

        protected override void ProcessInternal(Dictionary<string, string> dynamicArgList)
        {
            var form = new FrmAccountingCashFlowsStatement { DynamicArgList = dynamicArgList };
            form.ProcessSummary();
        }
    }
}
