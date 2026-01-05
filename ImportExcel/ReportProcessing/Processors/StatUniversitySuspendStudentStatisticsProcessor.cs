using ImportExcel.StatService;
using ImportExcel.ReportProcessing;
using System.Collections.Generic;
using ImportExcel.OpenData;

namespace ImportExcel.ReportProcessing.Processors
{
    public class StatUniversitySuspendStudentStatisticsProcessor : ReportProcessorBase
    {
        public override string ReportType => "STAT_UNIVERSITY_SUSPEND_STUDENT_STATISTICS";
        public override string FormName => "STAT_UNIVERSITY_SUSPEND_STUDENT_STATISTICS";

        protected override void ProcessInternal(Dictionary<string, string> dynamicArgList)
        {
            var form = new FrmStatUniversitySuspendStudentStatistics { DynamicArgList = dynamicArgList };
            form.ProcessSummary();
        }
    }
}
