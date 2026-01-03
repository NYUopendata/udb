using ImportExcel.OpenData.Teacher;
using ImportExcel.ReportProcessing;
using System.Collections.Generic;

namespace ImportExcel.ReportProcessing.Processors
{
    public class RegularTeacherTeachingHoursGreaterThanRulesProcessor : ReportProcessorBase
    {
        public override string ReportType => "RegularTeacherTeachingHoursGreaterThanRules";
        public override string FormName => "RegularTeacherTeachingHoursGreaterThanRules";

        protected override void ProcessInternal(Dictionary<string, string> dynamicArgList)
        {
            var form = new FrmRegularTeacherTeachingHoursGreaterThanRules();
            form.ProcessSummary();
        }
    }
}
