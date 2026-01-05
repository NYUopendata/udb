using ImportExcel.StatService;
using ImportExcel.ReportProcessing;
using System.Collections.Generic;
using ImportExcel.OpenData.School;

namespace ImportExcel.ReportProcessing.Processors
{
    public class StatTeacherTeachingRatioProcessor : ReportProcessorBase
    {
        public override string ReportType => "StatTeacherTeachingRatio";
        public override string FormName => "StatTeacherTeachingRatio";

        protected override void ProcessInternal(Dictionary<string, string> dynamicArgList)
        {
            var form = new FrmStatTeacherTeachingRatio();
            form.ProcessSummary();
        }
    }
}
