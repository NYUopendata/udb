using ImportExcel.StatService;
using ImportExcel.ReportProcessing;
using System.Collections.Generic;
using ImportExcel.OpenData.Teacher;

namespace ImportExcel.ReportProcessing.Processors
{
    public class StatTeacherIntegationProcessor : ReportProcessorBase
    {
        public override string ReportType => "StatTeacherIntegation";
        public override string FormName => "StatTeacherIntegation";

        protected override void ProcessInternal(Dictionary<string, string> dynamicArgList)
        {
            var form = new FrmStatTeacherIntegation { DynamicArgList = dynamicArgList };
            form.ProcessSummary();
        }
    }
}
