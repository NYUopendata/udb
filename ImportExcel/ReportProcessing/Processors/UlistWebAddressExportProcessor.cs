using ImportExcel.Ulist;
using ImportExcel.ReportProcessing;
using System.Collections.Generic;

namespace ImportExcel.ReportProcessing.Processors
{
    public class UlistWebAddressExportProcessor : ReportProcessorBase
    {
        public override string ReportType => "UlistWebAddressExport";
        public override string FormName => "UlistWebAddressExport";

        protected override void ProcessInternal(Dictionary<string, string> dynamicArgList)
        {
            var form = new FrmWebAddressError();
            form.ProcessSummary();
        }
    }
}
