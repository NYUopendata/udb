using ImportExcel.OpenData.Research;
using ImportExcel.OpenData.Student;
using ImportExcel.ReportProcessing;
using System.Collections.Generic;

namespace ImportExcel.ReportProcessing.Processors
{
    public class SirdInternationalUniversityCollaborationProcessor : ReportProcessorBase
    {
        public override string ReportType => "SirdInternationalUniversityCollaboration";
        public override string FormName => "SirdInternationalUniversityCollaboration";

        protected override void ProcessInternal(Dictionary<string, string> dynamicArgList)
        {
            var form = new FrmSirdInternationalUniversityCollaboration();
            form.ProcessSummary();
        }
    }
}
