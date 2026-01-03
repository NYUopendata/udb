using ImportExcel.OpenData.Teacher;
using ImportExcel.ReportProcessing;
using System.Collections.Generic;

namespace ImportExcel.ReportProcessing.Processors
{
    public class SirdUniversityOutsideTeacherAndRateProcessor : ReportProcessorBase
    {
        public override string ReportType => "SirdUniversityOutsideTeacherAndRate";
        public override string FormName => "SIRD University Outside Teacher And Rate";

        protected override void ProcessInternal(Dictionary<string, string> dynamicArgList)
        {
            var form = new FrmSirdUniversityOutsideTeacherAndRate();
            form.ProcessSummary();
        }
    }
}
