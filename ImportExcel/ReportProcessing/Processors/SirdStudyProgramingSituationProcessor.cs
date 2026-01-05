using ImportExcel.OpenData.Student;
using ImportExcel.ReportProcessing;
using System.Collections.Generic;

namespace ImportExcel.ReportProcessing.Processors
{
    public class SirdStudyProgramingSituationProcessor : ReportProcessorBase
    {
        public override string ReportType => "SirdStudyProgramingSituation";
        public override string FormName => "SirdStudyProgramingSituation";

        protected override void ProcessInternal(Dictionary<string, string> dynamicArgList)
        {
            var form = new FrmSirdStudyProgramingSituation();
            form.ProcessSummary();
        }
    }
}
