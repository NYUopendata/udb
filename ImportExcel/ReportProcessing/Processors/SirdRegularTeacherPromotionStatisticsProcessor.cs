using ImportExcel.OpenData.Teacher;
using ImportExcel.ReportProcessing;
using System.Collections.Generic;

namespace ImportExcel.ReportProcessing.Processors
{
    public class SirdRegularTeacherPromotionStatisticsProcessor : ReportProcessorBase
    {
        public override string ReportType => "SirdRegularTeacherPromotionStatistics";
        public override string FormName => "SirdRegularTeacherPromotionStatistics";

        protected override void ProcessInternal(Dictionary<string, string> dynamicArgList)
        {
            var form = new FrmSirdRegularTeacherPromotionStatistics();
            form.ProcessSummary();
        }
    }
}
