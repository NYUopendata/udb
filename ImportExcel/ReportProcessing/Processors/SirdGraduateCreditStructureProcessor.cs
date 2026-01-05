using ImportExcel.OpenData;
using ImportExcel.OpenData.Student;
using ImportExcel.ReportProcessing;
using System.Collections.Generic;

namespace ImportExcel.ReportProcessing.Processors
{
    public class SirdGraduateCreditStructureProcessor : ReportProcessorBase
    {
        public override string ReportType => "SIRD_GRADUATE_CREDIT_STRUCTURE";
        public override string FormName => "SIRD Graduate Credit Structure";

        protected override void ProcessInternal(Dictionary<string, string> dynamicArgList)
        {
            var form = new FrmSirdGraduateCreditStructure { DynamicArgList = dynamicArgList };
            form.ProcessSummary();
        }
    }
}
