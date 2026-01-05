using ImportExcel.StatService;
using ImportExcel.ReportProcessing;
using System.Collections.Generic;
using ImportExcel.OpenData;

namespace ImportExcel.ReportProcessing.Processors
{
    public class StatRegularTeacherGrowthRateProcessor : ReportProcessorBase
    {
        public override string ReportType => "STAT_REGULAR_TEACHER_GROWTH_RATE";
        public override string FormName => "STAT_REGULAR_TEACHER_GROWTH_RATE";

        protected override void ProcessInternal(Dictionary<string, string> dynamicArgList)
        {
            var form = new FrmStatRegularTeacherGrowthRate { DynamicArgList = dynamicArgList };
            form.ProcessSummary();
        }
    }
}
