using ImportExcel.OpenData;
using ImportExcel.ReportProcessing;
using System.Collections.Generic;

namespace ImportExcel.ReportProcessing.Processors
{
    /// <summary>
    /// Processor for MOE Tuition Fee Standard reports.
    /// </summary>
    public class MoeTuitionFeeStandardProcessor : ReportProcessorBase
    {
        public override string ReportType => "MOE_TUITION_FEE_STANDARD";
        public override string FormName => "MOE Tuition Fee Standard";

        protected override void ProcessInternal(Dictionary<string, string> dynamicArgList)
        {
            var form = new FrmMoeTuitionFeeStandard
            {
                DynamicArgList = dynamicArgList
            };
            form.ProcessSummary();
        }
    }
}
