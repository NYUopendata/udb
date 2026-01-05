using ImportExcel.StatService;
using ImportExcel.ReportProcessing;
using System.Collections.Generic;
using ImportExcel.OpenData;

namespace ImportExcel.ReportProcessing.Processors
{
    public class StatUniversityRegistrationRateStatisticsProcessor : ReportProcessorBase
    {
        public override string ReportType => "STAT_UNIVERSITY_REGISTRATION_RATE_STATISTICS";
        public override string FormName => "STAT_UNIVERSITY_REGISTRATION_RATE_STATISTICS";

        protected override void ProcessInternal(Dictionary<string, string> dynamicArgList)
        {
            var form = new FrmStatUniversityRegistrationRateStatistics { DynamicArgList = dynamicArgList };
            form.ProcessSummary();
        }
    }
}
