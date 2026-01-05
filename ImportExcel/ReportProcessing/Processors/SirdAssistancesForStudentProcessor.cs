using ImportExcel.OpenData;
using ImportExcel.OpenData.Student;
using ImportExcel.ReportProcessing;
using System.Collections.Generic;

namespace ImportExcel.ReportProcessing.Processors
{
    public class SirdAssistancesForStudentProcessor : ReportProcessorBase
    {
        public override string ReportType => "SIRD_ASSISTANCES_FOR_STUDENT";
        public override string FormName => "SIRD Assistances For Student";

        protected override void ProcessInternal(Dictionary<string, string> dynamicArgList)
        {
            var form = new FrmSirdAssistancesForStudent { DynamicArgList = dynamicArgList };
            form.ProcessSummary();
        }
    }
}
