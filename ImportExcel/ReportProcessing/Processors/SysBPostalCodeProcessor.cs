using ImportExcel.OpenData.SystemSetting;
using ImportExcel.ReportProcessing;
using ImportExcel.Ulist;
using System.Collections.Generic;

namespace ImportExcel.ReportProcessing.Processors
{
    public class SysBPostalCodeProcessor : ReportProcessorBase
    {
        public override string ReportType => "SYS_B_POSTAL_CODE";
        public override string FormName => "SYS_B_POSTAL_CODE";

        protected override void ProcessInternal(Dictionary<string, string> dynamicArgList)
        {
            var form = new FrmPostalCode { DynamicArgList = dynamicArgList };
            form.ProcessSummary();
        }
    }
}
