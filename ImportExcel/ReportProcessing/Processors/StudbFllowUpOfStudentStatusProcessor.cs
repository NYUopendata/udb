using ImportExcel.OpenData.Student;
using ImportExcel.ReportProcessing;
using System.Collections.Generic;

namespace ImportExcel.ReportProcessing.Processors
{
    public class StudbFllowUpOfStudentStatusProcessor : ReportProcessorBase
    {
        public override string ReportType => "StudbFllowUpOfStudentStatus";
        public override string FormName => "Student Follow Up Of Student Status";

        protected override void ProcessInternal(Dictionary<string, string> dynamicArgList)
        {
            var form = new FrmStudbFllowUpOfStudentStatus();
            form.ProcessSummary();
        }
    }
}
