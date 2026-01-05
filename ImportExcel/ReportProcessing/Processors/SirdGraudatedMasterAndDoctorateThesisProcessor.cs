using ImportExcel.OpenData.Student;
using ImportExcel.ReportProcessing;
using System.Collections.Generic;

namespace ImportExcel.ReportProcessing.Processors
{
    public class SirdGraudatedMasterAndDoctorateThesisProcessor : ReportProcessorBase
    {
        public override string ReportType => "SirdGraudatedMasterAndDoctorateThesis";
        public override string FormName => "SirdGraudatedMasterAndDoctorateThesis";

        protected override void ProcessInternal(Dictionary<string, string> dynamicArgList)
        {
            var form = new FrmSirdGraudatedMasterAndDoctorateThesis();
            form.ProcessSummary();
        }
    }
}
