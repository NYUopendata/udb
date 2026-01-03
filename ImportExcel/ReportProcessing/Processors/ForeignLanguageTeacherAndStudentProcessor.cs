using ImportExcel.OpenData.School;
using ImportExcel.ReportProcessing;
using System.Collections.Generic;

namespace ImportExcel.ReportProcessing.Processors
{
    public class ForeignLanguageTeacherAndStudentProcessor : ReportProcessorBase
    {
        public override string ReportType => "ForeignLanguageTeacherAndStudent";
        public override string FormName => "ForeignLanguageTeacherAndStudent";

        protected override void ProcessInternal(Dictionary<string, string> dynamicArgList)
        {
            var form = new FrmForeignLanguageTeacherAndStudent();
            form.ProcessSummary();
        }
    }
}
