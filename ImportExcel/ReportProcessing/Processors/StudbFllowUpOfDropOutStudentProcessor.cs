using ImportExcel.OpenData.Student;
using ImportExcel.ReportProcessing;
using System.Collections.Generic;

namespace ImportExcel.ReportProcessing.Processors
{
    public class StudbFllowUpOfDropOutStudentProcessor : ReportProcessorBase
    {
        public override string ReportType => "StudbFllowUpOfDropOutStudent";
        public override string FormName => "Student Follow Up Of Drop Out Student";

        protected override void ProcessInternal(Dictionary<string, string> dynamicArgList)
        {
            var form = new FrmStudbFllowUpOfDropOutStudent();
            form.ProcessSummary();
        }
    }
}
