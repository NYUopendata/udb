using ImportExcel.OpenData;
using ImportExcel.OpenData.Research;
using ImportExcel.ReportProcessing;
using System.Collections.Generic;

namespace ImportExcel.ReportProcessing.Processors
{
    public class SirdTeacherResearchSponsorProcessor : ReportProcessorBase
    {
        public override string ReportType => "SIRD_TEACHER_RESEARCH_SPONSOR";
        public override string FormName => "SIRD Teacher Research Sponsor";

        protected override void ProcessInternal(Dictionary<string, string> dynamicArgList)
        {
            var form = new FrmSirdTeacherResearchSponsor { DynamicArgList = dynamicArgList };
            form.ProcessSummary();
        }
    }
}
