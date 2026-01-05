using ImportExcel.OpenData.Teacher;
using ImportExcel.ReportProcessing;
using System.Collections.Generic;

namespace ImportExcel.ReportProcessing.Processors
{
    public class PartTimeTeacherNotRehireReasonProcessor : ReportProcessorBase
    {
        public override string ReportType => "PartTimeTeacherNotRehireReason";
        public override string FormName => "PartTimeTeacherNotRehireReason";

        protected override void ProcessInternal(Dictionary<string, string> dynamicArgList)
        {
            var form = new FrmPartTimeTeacherNotRehireReasons();
            form.ProcessSummary();
        }
    }
}
