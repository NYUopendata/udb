using ImportExcel.OpenData.Teacher;
using ImportExcel.ReportProcessing;
using System.Collections.Generic;

namespace ImportExcel.ReportProcessing.Processors
{
    public class WorkingAfterRetirementProcessor : ReportProcessorBase
    {
        public override string ReportType => "WorkingAfterRetirement";
        public override string FormName => "WorkingAfterRetirement";

        protected override void ProcessInternal(Dictionary<string, string> dynamicArgList)
        {
            var form = new FrmWorkingAfterRetirement();
            form.ProcessSummary();
        }
    }
}
