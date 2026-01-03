using ImportExcel.OpenData.School;
using ImportExcel.ReportProcessing;
using System.Collections.Generic;

namespace ImportExcel.ReportProcessing.Processors
{
    public class SirdDirectorAndSupervisorListProcessor : ReportProcessorBase
    {
        public override string ReportType => "SirdDirectorAndSupervisorList";
        public override string FormName => "SirdDirectorAndSupervisorList";

        protected override void ProcessInternal(Dictionary<string, string> dynamicArgList)
        {
            var form = new FrmSirdDirectorAndSupervisorList();
            form.ProcessSummary();
        }
    }
}
