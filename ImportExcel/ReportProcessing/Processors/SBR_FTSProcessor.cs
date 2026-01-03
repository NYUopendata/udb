using ImportExcel.OpenData.School;
using ImportExcel.ReportProcessing;
using System.Collections.Generic;

namespace ImportExcel.ReportProcessing.Processors
{
    public class SBR_FTSProcessor : ReportProcessorBase
    {
        public override string ReportType => "SBR_FTS";
        public override string FormName => "SBR_FTS";

        protected override void ProcessInternal(Dictionary<string, string> dynamicArgList)
        {
            var form = new FrmForeignLanguageTeacherAndStudent { DynamicArgList = dynamicArgList };
            form.ProcessSummary();
        }
    }
}
