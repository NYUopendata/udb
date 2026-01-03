using ImportExcel.OpenData.Teacher;
using ImportExcel.ReportProcessing;
using System.Collections.Generic;

namespace ImportExcel.ReportProcessing.Processors
{
    public class MoeNonRegularTeacherStatisticsProcessor : ReportProcessorBase
    {
        public override string ReportType => "MoeNonRegularTeacherStatistics";
        public override string FormName => "MoeNonRegularTeacherStatistics";

        protected override void ProcessInternal(Dictionary<string, string> dynamicArgList)
        {
            var form = new FrmMoeNonRegularTeacherStatistics();
            form.ProcessSummary();
        }
    }
}
