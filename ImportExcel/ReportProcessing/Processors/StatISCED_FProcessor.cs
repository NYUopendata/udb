using ImportExcel.StatService;
using ImportExcel.ReportProcessing;
using System.Collections.Generic;

namespace ImportExcel.ReportProcessing.Processors
{
    public class StatISCED_FProcessor : ReportProcessorBase
    {
        public override string ReportType => "StatISCED_F";
        public override string FormName => "StatISCED_F";

        protected override void ProcessInternal(Dictionary<string, string> dynamicArgList)
        {
            var form = new FrmStatISCED_FService { DynamicArgList = dynamicArgList };
            form.ProcessSummary();
        }
    }
}
