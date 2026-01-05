using ImportExcel.OpenData.Research;
using ImportExcel.OpenData.Teacher;
using ImportExcel.ReportProcessing;
using System.Collections.Generic;

namespace ImportExcel.ReportProcessing.Processors
{
    public class SirdInternationalAndCorssStraitSeminarProcessor : ReportProcessorBase
    {
        public override string ReportType => "SirdInternationalAndCorssStraitSeminar";
        public override string FormName => "SirdInternationalAndCorssStraitSeminar";

        protected override void ProcessInternal(Dictionary<string, string> dynamicArgList)
        {
            var form = new FrmSirdInternationalAndCorssStraitSeminar();
            form.ProcessSummary();
        }
    }
}
