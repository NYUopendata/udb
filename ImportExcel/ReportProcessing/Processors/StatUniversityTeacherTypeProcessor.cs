using ImportExcel.StatService;
using ImportExcel.ReportProcessing;
using System.Collections.Generic;
using ImportExcel.OpenData.Teacher;

namespace ImportExcel.ReportProcessing.Processors
{
    public class StatUniversityTeacherTypeProcessor : ReportProcessorBase
    {
        public override string ReportType => "StatUniversityTeacherType";
        public override string FormName => "Stat University Teacher Type";

        protected override void ProcessInternal(Dictionary<string, string> dynamicArgList)
        {
            var form = new FrmStatUniversityTeacherType();
            form.ProcessSummary();
        }
    }
}
