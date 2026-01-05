using ImportExcel.OpenData;
using ImportExcel.ReportProcessing;
using System.Collections.Generic;

namespace ImportExcel.ReportProcessing.Processors
{
    public class AccountingFinancialSituationProcessor : ReportProcessorBase
    {
        public override string ReportType => "ACCOUNTING_FINANCIAL_SITUATION";
        public override string FormName => "ACCOUNTING_FINANCIAL_SITUATION";

        protected override void ProcessInternal(Dictionary<string, string> dynamicArgList)
        {
            var form = new FrmAccountingFinancialSituation { DynamicArgList = dynamicArgList };
            form.ProcessSummary();
        }
    }
}
