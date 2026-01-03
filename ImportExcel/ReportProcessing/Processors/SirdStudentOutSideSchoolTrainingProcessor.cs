using ImportExcel.OpenData.Student;
using ImportExcel.ReportProcessing;
using System.Collections.Generic;

namespace ImportExcel.ReportProcessing.Processors
{
    public class SirdStudentOutSideSchoolTrainingProcessor : ReportProcessorBase
    {
        public override string ReportType => "SirdStudentOutSideSchoolTraining";
        public override string FormName => "SirdStudentOutSideSchoolTraining";

        protected override void ProcessInternal(Dictionary<string, string> dynamicArgList)
        {
            var form = new FrmSirdStudentOutSideSchoolTraining();
            form.ProcessSummary();
        }
    }
}
