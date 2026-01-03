using ImportExcel.OpenData;
using ImportExcel.ReportProcessing;
using System.Collections.Generic;

namespace ImportExcel.ReportProcessing.Processors
{
    public class AccountingFinancialRatioProcessor : ReportProcessorBase
    {
        public override string ReportType => "ACCOUNTING_FINANCIAL_RATIO";
        public override string FormName => "ACCOUNTING_FINANCIAL_RATIO";

        protected override void ProcessInternal(Dictionary<string, string> dynamicArgList)
        {
            var form = new FrmAccountingFinancialRatio { DynamicArgList = dynamicArgList };
            form.ProcessSummary();
        }
    }
}
