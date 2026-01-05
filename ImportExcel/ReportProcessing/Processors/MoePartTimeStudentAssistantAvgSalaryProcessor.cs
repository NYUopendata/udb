using ImportExcel.OpenData.Student;
using ImportExcel.OpenData.Teacher;
using ImportExcel.ReportProcessing;
using System.Collections.Generic;

namespace ImportExcel.ReportProcessing.Processors
{
    public class MoePartTimeStudentAssistantAvgSalaryProcessor : ReportProcessorBase
    {
        public override string ReportType => "MoePartTimeStudentAssistantAvgSalary";
        public override string FormName => "MoePartTimeStudentAssistantAvgSalary";

        protected override void ProcessInternal(Dictionary<string, string> dynamicArgList)
        {
            var form = new FrmMoePartTimeStudentAssistantAvgSalary();
            form.ProcessSummary();
        }
    }
}
