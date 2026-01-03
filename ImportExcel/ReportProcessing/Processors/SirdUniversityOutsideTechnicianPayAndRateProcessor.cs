using ImportExcel.OpenData.Teacher;
using ImportExcel.ReportProcessing;
using System.Collections.Generic;

namespace ImportExcel.ReportProcessing.Processors
{
    public class SirdUniversityOutsideTechnicianPayAndRateProcessor : ReportProcessorBase
    {
        public override string ReportType => "SirdUniversityOutsideTechnicianPayAndRate";
        public override string FormName => "SIRD University Outside Technician Pay And Rate";

        protected override void ProcessInternal(Dictionary<string, string> dynamicArgList)
        {
            var form = new FrmSirdUniversityOutsideTechnicianPayAndRate();
            form.ProcessSummary();
        }
    }
}
