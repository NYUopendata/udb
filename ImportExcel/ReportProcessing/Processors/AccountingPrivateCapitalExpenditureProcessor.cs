using ImportExcel.OpenData;
using ImportExcel.ReportProcessing;
using System.Collections.Generic;

namespace ImportExcel.ReportProcessing.Processors
{
    public class AccountingPrivateCapitalExpenditureProcessor : ReportProcessorBase
    {
        public override string ReportType => "ACCOUNTING_PRIVATE_CAPITAL_EXPENDITURE";
        public override string FormName => "ACCOUNTING_PRIVATE_CAPITAL_EXPENDITURE";

        protected override void ProcessInternal(Dictionary<string, string> dynamicArgList)
        {
            var form = new FrmAccountingPrivateCapitalExpenditure { DynamicArgList = dynamicArgList };
            form.ProcessSummary();
        }
    }
}
