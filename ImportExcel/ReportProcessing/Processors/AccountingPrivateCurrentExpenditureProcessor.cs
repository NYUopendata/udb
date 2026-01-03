using ImportExcel.OpenData;
using ImportExcel.ReportProcessing;
using System.Collections.Generic;

namespace ImportExcel.ReportProcessing.Processors
{
    public class AccountingPrivateCurrentExpenditureProcessor : ReportProcessorBase
    {
        public override string ReportType => "ACCOUNTING_PRIVATE_CURRENT_EXPENDITURE";
        public override string FormName => "ACCOUNTING_PRIVATE_CURRENT_EXPENDITURE";

        protected override void ProcessInternal(Dictionary<string, string> dynamicArgList)
        {
            var form = new FrmAccountingPrivateCurrentExpenditure { DynamicArgList = dynamicArgList };
            form.ProcessSummary();
        }
    }
}
