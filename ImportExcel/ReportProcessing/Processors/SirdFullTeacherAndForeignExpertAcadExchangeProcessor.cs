using ImportExcel.OpenData.Research;
using ImportExcel.OpenData.Teacher;
using ImportExcel.ReportProcessing;
using System.Collections.Generic;

namespace ImportExcel.ReportProcessing.Processors
{
    public class SirdFullTeacherAndForeignExpertAcadExchangeProcessor : ReportProcessorBase
    {
        public override string ReportType => "SirdFullTeacherAndForeignExpertAcadExchange";
        public override string FormName => "SirdFullTeacherAndForeignExpertAcadExchange";

        protected override void ProcessInternal(Dictionary<string, string> dynamicArgList)
        {
            var form = new FrmSirdFullTeacherAndForeignExpertAcadExchange();
            form.ProcessSummary();
        }
    }
}
