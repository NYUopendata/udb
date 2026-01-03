using ImportExcel.OpenData;
using ImportExcel.ReportProcessing;
using System.Collections.Generic;

namespace ImportExcel.ReportProcessing.Processors
{
    public class AccountingPrivateAllIncomesProcessor : ReportProcessorBase
    {
        public override string ReportType => "ACCOUNTING_PRIVATE_ALL_INCOMES";
        public override string FormName => "ACCOUNTING_PRIVATE_ALL_INCOMES";

        protected override void ProcessInternal(Dictionary<string, string> dynamicArgList)
        {
            var form = new FrmAccountingPrivateAllIncomes { DynamicArgList = dynamicArgList };
            form.ProcessSummary();
        }
    }
}
