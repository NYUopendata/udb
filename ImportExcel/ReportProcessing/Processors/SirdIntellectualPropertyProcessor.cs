using ImportExcel.OpenData;
using ImportExcel.OpenData.Research;
using ImportExcel.ReportProcessing;
using System.Collections.Generic;

namespace ImportExcel.ReportProcessing.Processors
{
    public class SirdIntellectualPropertyProcessor : ReportProcessorBase
    {
        public override string ReportType => "SIRD_INTELLECTUAL_PROPERTY_STATISTICS";
        public override string FormName => "SIRD Intellectual Property Statistics";

        protected override void ProcessInternal(Dictionary<string, string> dynamicArgList)
        {
            var form = new FrmSirdIntellectualProperty { DynamicArgList = dynamicArgList };
            form.ProcessSummary();
        }
    }
}
