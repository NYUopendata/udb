using ImportExcel.OpenData;
using ImportExcel.ReportProcessing;
using System.Collections.Generic;

namespace ImportExcel.ReportProcessing.Processors
{
    public class AccountingRelatedRatioProcessor : ReportProcessorBase
    {
        public override string ReportType => "ACCOUNTING_RELATED_RATIO";
        public override string FormName => "ACCOUNTING_RELATED_RATIO";

        protected override void ProcessInternal(Dictionary<string, string> dynamicArgList)
        {
            var form = new FrmAccountingRelatedRatio { DynamicArgList = dynamicArgList };
            form.ProcessSummary();
        }
    }
}
