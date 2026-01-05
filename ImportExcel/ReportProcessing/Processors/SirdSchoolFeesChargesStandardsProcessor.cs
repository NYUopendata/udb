using ImportExcel.OpenData.School;
using ImportExcel.ReportProcessing;
using System.Collections.Generic;

namespace ImportExcel.ReportProcessing.Processors
{
    public class SirdSchoolFeesChargesStandardsProcessor : ReportProcessorBase
    {
        public override string ReportType => "SirdSchoolFeesChargesStandards";
        public override string FormName => "SirdSchoolFeesChargesStandards";

        protected override void ProcessInternal(Dictionary<string, string> dynamicArgList)
        {
            var form = new FrmSirdSchoolFeesChargesStandards();
            form.ProcessSummary();
        }
    }
}
