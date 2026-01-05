using ImportExcel.OpenData;
using ImportExcel.ReportProcessing;
using System.Collections.Generic;

namespace ImportExcel.ReportProcessing.Processors
{
    public class AccountingWebAddressProcessor : ReportProcessorBase
    {
        public override string ReportType => "ACCOUNTING_WEB_ADDRESS";
        public override string FormName => "ACCOUNTING_WEB_ADDRESS";

        protected override void ProcessInternal(Dictionary<string, string> dynamicArgList)
        {
            var form = new FrmAccountingWebAddress { DynamicArgList = dynamicArgList };
            form.ProcessSummary();
        }
    }
}
