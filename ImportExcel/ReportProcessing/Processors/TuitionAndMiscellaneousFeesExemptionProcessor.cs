using ImportExcel.OpenData;
using ImportExcel.OpenData.School;
using ImportExcel.ReportProcessing;
using System.Collections.Generic;

namespace ImportExcel.ReportProcessing.Processors
{
    /// <summary>
    /// Processor for Tuition and Miscellaneous Fees Exemption reports.
    /// </summary>
    public class TuitionAndMiscellaneousFeesExemptionProcessor : ReportProcessorBase
    {
        public override string ReportType => "TuitionAndMiscellaneousFeesExemption";
        public override string FormName => "Tuition And Miscellaneous Fees Exemption";

        protected override void ProcessInternal(Dictionary<string, string> dynamicArgList)
        {
            var form = new FrmTuitionAndMiscellaneousFeesExemption
            {
                DynamicArgList = dynamicArgList
            };
            form.ProcessSummary();
        }
    }
}
