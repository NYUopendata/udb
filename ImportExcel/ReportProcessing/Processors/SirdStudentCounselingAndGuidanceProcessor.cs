using ImportExcel.OpenData.Student;
using ImportExcel.ReportProcessing;
using System.Collections.Generic;

namespace ImportExcel.ReportProcessing.Processors
{
    public class SirdStudentCounselingAndGuidanceProcessor : ReportProcessorBase
    {
        public override string ReportType => "SirdStudentCounselingAndGuidance";
        public override string FormName => "SirdStudentCounselingAndGuidance";

        protected override void ProcessInternal(Dictionary<string, string> dynamicArgList)
        {
            var form = new FrmSirdStudentCounselingAndGuidance();
            form.ProcessSummary();
        }
    }
}
