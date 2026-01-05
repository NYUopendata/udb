using ImportExcel.OpenData;
using ImportExcel.OpenData.Teacher;
using ImportExcel.ReportProcessing;
using System.Collections.Generic;

namespace ImportExcel.ReportProcessing.Processors
{
    public class SirdTeacherStatisticsProcessor : ReportProcessorBase
    {
        public override string ReportType => "SIRD_TEACHER_STATISTICS";
        public override string FormName => "SIRD Teacher Statistics";

        protected override void ProcessInternal(Dictionary<string, string> dynamicArgList)
        {
            var form = new FrmSirdTeacherStatistics { DynamicArgList = dynamicArgList };
            form.ProcessSummary();
        }
    }
}
