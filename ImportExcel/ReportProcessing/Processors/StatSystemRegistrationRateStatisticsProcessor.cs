using ImportExcel.StatService;
using ImportExcel.ReportProcessing;
using System.Collections.Generic;
using ImportExcel.OpenData;

namespace ImportExcel.ReportProcessing.Processors
{
    public class StatSystemRegistrationRateStatisticsProcessor : ReportProcessorBase
    {
        public override string ReportType => "STAT_SYSTEM_REGISTRATION_RATE_STATISTICS";
        public override string FormName => "STAT_SYSTEM_REGISTRATION_RATE_STATISTICS";

        protected override void ProcessInternal(Dictionary<string, string> dynamicArgList)
        {
            var form = new FrmStatSystemRegistrationRateStatistics { DynamicArgList = dynamicArgList };
            form.ProcessSummary();
        }
    }
}
