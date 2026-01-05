using ImportExcel.OpenData.Student;
using ImportExcel.OpenData.Teacher;
using ImportExcel.ReportProcessing;
using System.Collections.Generic;

namespace ImportExcel.ReportProcessing.Processors
{
    public class MoePartTimeStudentAssistantImplementationProcessor : ReportProcessorBase
    {
        public override string ReportType => "MoePartTimeStudentAssistantImplementation";
        public override string FormName => "MoePartTimeStudentAssistantImplementation";

        protected override void ProcessInternal(Dictionary<string, string> dynamicArgList)
        {
            var form = new FrmMoePartTimeStudentAssistantImplementation();
            form.ProcessSummary();
        }
    }
}
