using ImportExcel.Ulist;
using ImportExcel.ReportProcessing;
using System.Collections.Generic;

namespace ImportExcel.ReportProcessing.Processors
{
    public class UlistErrorExportProcessor : ReportProcessorBase
    {
        public override string ReportType => "UlistErrorExport";
        public override string FormName => "UlistErrorExport";

        protected override void ProcessInternal(Dictionary<string, string> dynamicArgList)
        {
            var form = new FrmUlistErrorExport();
            form.ProcessSummary();
        }
    }
}
