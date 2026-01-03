using ImportExcel.Queries;
using ImportExcel.ReportProcessing;
using System.Collections.Generic;

namespace ImportExcel.ReportProcessing.Processors
{
    public class QIProcessor : ReportProcessorBase
    {
        public override string ReportType => "QI";
        public override string FormName => "QI";

        protected override void ProcessInternal(Dictionary<string, string> dynamicArgList)
        {
            var form = new FrmRptQueryImport { DynamicArgList = dynamicArgList };
            form.ProcessSummary();
        }
    }
}
