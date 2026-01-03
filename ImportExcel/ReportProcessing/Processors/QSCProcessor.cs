using ImportExcel.Queries;
using ImportExcel.ReportProcessing;
using System.Collections.Generic;

namespace ImportExcel.ReportProcessing.Processors
{
    public class QSCProcessor : ReportProcessorBase
    {
        public override string ReportType => "QSC";
        public override string FormName => "QSC";

        protected override void ProcessInternal(Dictionary<string, string> dynamicArgList)
        {
            var form = new FrmStringLevenshteinDistance { DynamicArgList = dynamicArgList };
            form.ProcessSummary();
        }
    }
}
