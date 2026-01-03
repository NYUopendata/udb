using ImportExcel.OpenData.Teacher;
using ImportExcel.ReportProcessing;
using System.Collections.Generic;

namespace ImportExcel.ReportProcessing.Processors
{
    public class SirdUniversityOutsideTeachingStaffPayAndRateProcessor : ReportProcessorBase
    {
        public override string ReportType => "SirdUniversityOutsideTeachingStaffPayAndRate";
        public override string FormName => "SIRD University Outside Teaching Staff Pay And Rate";

        protected override void ProcessInternal(Dictionary<string, string> dynamicArgList)
        {
            var form = new FrmSirdUniversityOutsideTeachingStaffPayAndRate();
            form.ProcessSummary();
        }
    }
}
