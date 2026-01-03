using ImportExcel.Queries;
using ImportExcel.ReportProcessing;
using System.Collections.Generic;

namespace ImportExcel.ReportProcessing.Processors
{
    public class QTIEDProcessor : ReportProcessorBase
    {
        public override string ReportType => "QTIED";
        public override string FormName => "QTIED";

        protected override void ProcessInternal(Dictionary<string, string> dynamicArgList)
        {
            var form = new FrmRptUlistTeacherExpertiseDifferent { DynamicArgList = dynamicArgList };
            form.ProcessSummary();
        }
    }
}
