using ImportExcel.StatService;
using ImportExcel.ReportProcessing;
using System.Collections.Generic;
using ImportExcel.OpenData.Teacher;

namespace ImportExcel.ReportProcessing.Processors
{
    public class StatTeacherSerialNumberProcessor : ReportProcessorBase
    {
        public override string ReportType => "StatTeacherSerialNumber";
        public override string FormName => "StatTeacherSerialNumber";

        protected override void ProcessInternal(Dictionary<string, string> dynamicArgList)
        {
            var form = new FrmStatTeacherSerialNumber();
            form.ProcessSummary();
        }
    }
}
