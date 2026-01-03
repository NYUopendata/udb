using ImportExcel.OpenData.Student;
using ImportExcel.ReportProcessing;
using System.Collections.Generic;

namespace ImportExcel.ReportProcessing.Processors
{
    public class StudentInternshipInstitutionProcessor : ReportProcessorBase
    {
        public override string ReportType => "StudentInternshipInstitution";
        public override string FormName => "StudentInternshipInstitution";

        protected override void ProcessInternal(Dictionary<string, string> dynamicArgList)
        {
            var form = new FrmStudentInternshipInstitution();
            form.ProcessSummary();
        }
    }
}
