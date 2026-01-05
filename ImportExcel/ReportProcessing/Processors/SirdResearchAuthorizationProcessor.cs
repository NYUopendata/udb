using ImportExcel.OpenData;
using ImportExcel.OpenData.Research;
using ImportExcel.ReportProcessing;
using System.Collections.Generic;

namespace ImportExcel.ReportProcessing.Processors
{
    public class SirdResearchAuthorizationProcessor : ReportProcessorBase
    {
        public override string ReportType => "SIRD_RESEARCH_AUTHORIZATION_STATISTICS";
        public override string FormName => "SIRD Research Authorization Statistics";

        protected override void ProcessInternal(Dictionary<string, string> dynamicArgList)
        {
            var form = new FrmSirdResearchAuthorization { DynamicArgList = dynamicArgList };
            form.ProcessSummary();
        }
    }
}
