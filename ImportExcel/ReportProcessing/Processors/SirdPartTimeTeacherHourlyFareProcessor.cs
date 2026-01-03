using ImportExcel.OpenData.Teacher;
using ImportExcel.ReportProcessing;
using System.Collections.Generic;

namespace ImportExcel.ReportProcessing.Processors
{
    public class SirdPartTimeTeacherHourlyFareProcessor : ReportProcessorBase
    {
        public override string ReportType => "SirdPartTimeTeacherHourlyFare";
        public override string FormName => "SirdPartTimeTeacherHourlyFare";

        protected override void ProcessInternal(Dictionary<string, string> dynamicArgList)
        {
            var form = new FrmSirdPartTimeTeacherHourlyFare();
            form.ProcessSummary();
        }
    }
}
