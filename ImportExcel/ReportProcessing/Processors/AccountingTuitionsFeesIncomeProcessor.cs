using ImportExcel.OpenData;
using ImportExcel.ReportProcessing;
using System.Collections.Generic;

namespace ImportExcel.ReportProcessing.Processors
{
    public class AccountingTuitionsFeesIncomeProcessor : ReportProcessorBase
    {
        public override string ReportType => "ACCOUNTING_TUITIONS_FEES_INCOME";
        public override string FormName => "ACCOUNTING_TUITIONS_FEES_INCOME";

        protected override void ProcessInternal(Dictionary<string, string> dynamicArgList)
        {
            var form = new FrmAccountingTuitionsFeesIncome { DynamicArgList = dynamicArgList };
            form.ProcessSummary();
        }
    }
}
