using ImportExcel.OpenData.Teacher;
using ImportExcel.ReportProcessing;
using System.Collections.Generic;

namespace ImportExcel.ReportProcessing.Processors
{
    public class PartTimeTeacherRecruitmentProcessor : ReportProcessorBase
    {
        public override string ReportType => "PartTimeTeacherRecruitment";
        public override string FormName => "PartTimeTeacherRecruitment";

        protected override void ProcessInternal(Dictionary<string, string> dynamicArgList)
        {
            var form = new FrmPartTimeTeacherRecruitment();
            form.ProcessSummary();
        }
    }
}
