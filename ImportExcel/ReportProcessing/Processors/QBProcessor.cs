using ImportExcel.Queries;
using ImportExcel.ReportProcessing;
using System.Collections.Generic;

namespace ImportExcel.ReportProcessing.Processors
{
    public class QBProcessor : ReportProcessorBase
    {
        public override string ReportType => "QB";
        public override string FormName => "QB";

        protected override void ProcessInternal(Dictionary<string, string> dynamicArgList)
        {
            var form = new FrmQueryBook { DynamicArgList = dynamicArgList };
            form.ProcessSummary();
        }
    }
}
