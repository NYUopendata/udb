using ImportExcel.StatService;
using ImportExcel.ReportProcessing;
using System.Collections.Generic;
using ImportExcel.OpenData.Student;

namespace ImportExcel.ReportProcessing.Processors
{
    public class StatStudentRetentionRateStatisticsProcessor : ReportProcessorBase
    {
        public override string ReportType => "StatStudentRetentionRateStatistics";
        public override string FormName => "StatStudentRetentionRateStatistics";

        protected override void ProcessInternal(Dictionary<string, string> dynamicArgList)
        {
            var form = new FrmStatStudentRetentionRateStatistics();
            form.ProcessSummary();
        }
    }
}
