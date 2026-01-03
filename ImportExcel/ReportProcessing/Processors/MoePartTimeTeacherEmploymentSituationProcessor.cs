using ImportExcel.OpenData.Teacher;
using ImportExcel.ReportProcessing;
using System.Collections.Generic;

namespace ImportExcel.ReportProcessing.Processors
{
    public class MoePartTimeTeacherEmploymentSituationProcessor : ReportProcessorBase
    {
        public override string ReportType => "MoePartTimeTeacherEmploymentSituation";
        public override string FormName => "MoePartTimeTeacherEmploymentSituation";

        protected override void ProcessInternal(Dictionary<string, string> dynamicArgList)
        {
            var form = new FrmMoePartTimeTeacherEmploymentSituation();
            form.ProcessSummary();
        }
    }
}
