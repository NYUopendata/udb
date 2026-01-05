using ImportExcel.StatService;
using ImportExcel.ReportProcessing;
using System.Collections.Generic;
using ImportExcel.OpenData;

namespace ImportExcel.ReportProcessing.Processors
{
    public class StatUniversityTeacherStatisticsProcessor : ReportProcessorBase
    {
        public override string ReportType => "STAT_UNIVERSITY_TEACHER_STATISTICS";
        public override string FormName => "STAT_UNIVERSITY_TEACHER_STATISTICS";

        protected override void ProcessInternal(Dictionary<string, string> dynamicArgList)
        {
            var form = new FrmStatUniversityTeacherStatistics { DynamicArgList = dynamicArgList };
            form.ProcessSummary();
        }
    }
}
