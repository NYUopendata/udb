using ImportExcel.OpenData.Student;
using ImportExcel.ReportProcessing;
using System.Collections.Generic;

namespace ImportExcel.ReportProcessing.Processors
{
    public class SirdFreshmanSourceProcessor : ReportProcessorBase
    {
        public override string ReportType => "SirdFreshmanSourceStatistics";
        public override string FormName => "SIRD Freshman Source Statistics";

        protected override void ProcessInternal(Dictionary<string, string> dynamicArgList)
        {
            var form = new FrmSirdFreshmanSource();
            form.ProcessSummary();
        }
    }
}
