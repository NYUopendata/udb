using ImportExcel.OpenData.Student;
using ImportExcel.ReportProcessing;
using System.Collections.Generic;

namespace ImportExcel.ReportProcessing.Processors
{
    public class StudentInternshipSituationProcessor : ReportProcessorBase
    {
        public override string ReportType => "StudentInternshipSituation";
        public override string FormName => "StudentInternshipSituation";

        protected override void ProcessInternal(Dictionary<string, string> dynamicArgList)
        {
            var form = new FrmStudentInternshipSituation();
            form.ProcessSummary();
        }
    }
}
