using ImportExcel.OpenData.Teacher;
using ImportExcel.ReportProcessing;
using System.Collections.Generic;

namespace ImportExcel.ReportProcessing.Processors
{
    public class SirdUniversityRegularResearchersProcessor : ReportProcessorBase
    {
        public override string ReportType => "SirdUniversityRegularResearchers";
        public override string FormName => "SirdUniversityRegularResearchers";

        protected override void ProcessInternal(Dictionary<string, string> dynamicArgList)
        {
            var form = new FrmSirdUniversityRegularResearchers();
            form.ProcessSummary();
        }
    }
}
