using ImportExcel.OpenData.School;
using ImportExcel.ReportProcessing;
using System.Collections.Generic;

namespace ImportExcel.ReportProcessing.Processors
{
    public class SirdOpenDataWebSiteListProcessor : ReportProcessorBase
    {
        public override string ReportType => "SirdOpenDataWebSiteList";
        public override string FormName => "SirdOpenDataWebSiteList";

        protected override void ProcessInternal(Dictionary<string, string> dynamicArgList)
        {
            var form = new FrmSirdOpenDataWebSiteList();
            form.ProcessSummary();
        }
    }
}
