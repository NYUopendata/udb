using ImportExcel.StatService;
using ImportExcel.ReportProcessing;
using System.Collections.Generic;
using ImportExcel.OpenData;

namespace ImportExcel.ReportProcessing.Processors
{
    public class StatSuspendStudentStatisticsProcessor : ReportProcessorBase
    {
        public override string ReportType => "STAT_SUSPEND_STUDENT_STATISTICS";
        public override string FormName => "STAT_SUSPEND_STUDENT_STATISTICS";

        protected override void ProcessInternal(Dictionary<string, string> dynamicArgList)
        {
            var form = new FrmStatSuspendStudentStatistics { DynamicArgList = dynamicArgList };
            form.ProcessSummary();
        }
    }
}
