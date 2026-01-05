using ImportExcel.OpenData.Teacher;
using ImportExcel.ReportProcessing;
using System.Collections.Generic;

namespace ImportExcel.ReportProcessing.Processors
{
    public class SirdUniversityUnqualifiedAcadDirectorProcessor : ReportProcessorBase
    {
        public override string ReportType => "SirdUniversityUnqualifiedAcadDirector";
        public override string FormName => "SIRD University Unqualified Academic Director";

        protected override void ProcessInternal(Dictionary<string, string> dynamicArgList)
        {
            var form = new FrmSirdUniversityUnqualifiedAcadDirector();
            form.ProcessSummary();
        }
    }
}
