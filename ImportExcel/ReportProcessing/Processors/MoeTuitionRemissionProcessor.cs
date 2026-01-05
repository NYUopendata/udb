using ImportExcel.OpenData;
using ImportExcel.ReportProcessing;
using System.Collections.Generic;

namespace ImportExcel.ReportProcessing.Processors
{
    public class MoeTuitionRemissionProcessor : ReportProcessorBase
    {
        public override string ReportType => "MOE_TUITION_REMISSION";
        public override string FormName => "MOE_TUITION_REMISSION";

        protected override void ProcessInternal(Dictionary<string, string> dynamicArgList)
        {
            var form = new FrmMoeTuitionRemission();
            form.ProcessSummary();
        }
    }
}
