using ImportExcel.OpenData;
using ImportExcel.OpenData.Research;
using ImportExcel.ReportProcessing;
using System.Collections.Generic;

namespace ImportExcel.ReportProcessing.Processors
{
    public class SirdIndustryCooperativeResearchProjectProcessor : ReportProcessorBase
    {
        public override string ReportType => "SIRD_INDUSTRY_COOPERATIVE_RESEARCH_PROJECT";
        public override string FormName => "SIRD Industry Cooperative Research Project";

        protected override void ProcessInternal(Dictionary<string, string> dynamicArgList)
        {
            var form = new FrmSirdIndustryCooperativeResearchProject { DynamicArgList = dynamicArgList };
            form.ProcessSummary();
        }
    }
}
