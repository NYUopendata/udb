using ImportExcel.Queries;
using ImportExcel.ReportProcessing;
using System.Collections.Generic;

namespace ImportExcel.ReportProcessing.Processors
{
    public class QS1Processor : ReportProcessorBase
    {
        public override string ReportType => "QS1";
        public override string FormName => "QS1";

        protected override void ProcessInternal(Dictionary<string, string> dynamicArgList)
        {
            var form = new FrmQuery1 { DynamicArgList = dynamicArgList };
            form.ProcessSummary();
        }
    }
}
