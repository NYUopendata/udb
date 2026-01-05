using ImportExcel.StatService;
using ImportExcel.ReportProcessing;
using System.Collections.Generic;
using ImportExcel.OpenData;

namespace ImportExcel.ReportProcessing.Processors
{
    public class StatAccommodationStatusProcessor : ReportProcessorBase
    {
        public override string ReportType => "STAT_ACCOMMODATION_STATUS";
        public override string FormName => "STAT_ACCOMMODATION_STATUS";

        protected override void ProcessInternal(Dictionary<string, string> dynamicArgList)
        {
            var form = new FrmStatAccommodationStatus { DynamicArgList = dynamicArgList };
            form.ProcessSummary();
        }
    }
}
