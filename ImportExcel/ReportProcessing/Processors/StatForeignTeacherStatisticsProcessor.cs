using ImportExcel.StatService;
using ImportExcel.ReportProcessing;
using System.Collections.Generic;
using ImportExcel.OpenData;

namespace ImportExcel.ReportProcessing.Processors
{
    public class StatForeignTeacherStatisticsProcessor : ReportProcessorBase
    {
        public override string ReportType => "STAT_FOREIGN_TEACHER_STATISTICS";
        public override string FormName => "STAT_FOREIGN_TEACHER_STATISTICS";

        protected override void ProcessInternal(Dictionary<string, string> dynamicArgList)
        {
            var form = new FrmStatForeignTeacherStatistics { DynamicArgList = dynamicArgList };
            form.ProcessSummary();
        }
    }
}
