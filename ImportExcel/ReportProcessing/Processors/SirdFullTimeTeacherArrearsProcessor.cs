using ImportExcel.OpenData.Teacher;
using ImportExcel.ReportProcessing;
using System.Collections.Generic;

namespace ImportExcel.ReportProcessing.Processors
{
    public class SirdFullTimeTeacherArrearsProcessor : ReportProcessorBase
    {
        public override string ReportType => "SirdFullTimeTeacherArrears";
        public override string FormName => "SirdFullTimeTeacherArrears";

        protected override void ProcessInternal(Dictionary<string, string> dynamicArgList)
        {
            var form = new FrmFullTimeTeacherArrears();
            form.ProcessSummary();
        }
    }
}
