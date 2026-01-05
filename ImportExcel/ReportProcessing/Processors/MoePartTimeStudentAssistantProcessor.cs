using ImportExcel.OpenData.Student;
using ImportExcel.OpenData.Teacher;
using ImportExcel.ReportProcessing;
using System.Collections.Generic;

namespace ImportExcel.ReportProcessing.Processors
{
    public class MoePartTimeStudentAssistantProcessor : ReportProcessorBase
    {
        public override string ReportType => "MoePartTimeStudentAssistant";
        public override string FormName => "MoePartTimeStudentAssistant";

        protected override void ProcessInternal(Dictionary<string, string> dynamicArgList)
        {
            var form = new FrmMoePartTimeStudentAssistant();
            form.ProcessSummary();
        }
    }
}
