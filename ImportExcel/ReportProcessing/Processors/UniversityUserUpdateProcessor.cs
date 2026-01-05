using ImportExcel.OpenData.SystemSetting;
using ImportExcel.ReportProcessing;
using System.Collections.Generic;

namespace ImportExcel.ReportProcessing.Processors
{
    public class UniversityUserUpdateProcessor : ReportProcessorBase
    {
        public override string ReportType => "UniversityUserUpdate";
        public override string FormName => "University User Update";

        protected override void ProcessInternal(Dictionary<string, string> dynamicArgList)
        {
            var form = new FrmUniversityUserUpdate();
            form.ProcessSummary();
        }
    }
}
