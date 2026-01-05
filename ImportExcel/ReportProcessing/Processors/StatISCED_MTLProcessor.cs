using ImportExcel.StatService;
using ImportExcel.ReportProcessing;
using System.Collections.Generic;

namespace ImportExcel.ReportProcessing.Processors
{
    public class StatISCED_MTLProcessor : ReportProcessorBase
    {
        public override string ReportType => "STAT_ISCED_MTL";
        public override string FormName => "STAT_ISCED_MTL";

        protected override void ProcessInternal(Dictionary<string, string> dynamicArgList)
        {
            var form = new FrmStatISCED_F_DetialService { DynamicArgList = dynamicArgList };
            form.ProcessSummary();
        }
    }
}
