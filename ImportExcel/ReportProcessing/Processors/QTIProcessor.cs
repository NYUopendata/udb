using ImportExcel.Queries;
using ImportExcel.ReportProcessing;
using System.Collections.Generic;

namespace ImportExcel.ReportProcessing.Processors
{
    public class QTIProcessor : ReportProcessorBase
    {
        public override string ReportType => "QTI";
        public override string FormName => "QTI";

        protected override void ProcessInternal(Dictionary<string, string> dynamicArgList)
        {
            var form = new FrmTeacherQuery { DynamicArgList = dynamicArgList };
            form.ProcessSummary();
        }
    }
}
