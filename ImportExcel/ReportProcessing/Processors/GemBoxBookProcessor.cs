using ImportExcel.Queries;
using ImportExcel.ReportProcessing;
using ImportExcel.Ulist;
using System.Collections.Generic;

namespace ImportExcel.ReportProcessing.Processors
{
    public class GemBoxBookProcessor : ReportProcessorBase
    {
        public override string ReportType => "GemBoxBook";
        public override string FormName => "GemBoxBook";

        protected override void ProcessInternal(Dictionary<string, string> dynamicArgList)
        {
            var form = new FrmQueryBookByGemBox { DynamicArgList = dynamicArgList };
            form.ProcessSummary();
        }
    }
}
