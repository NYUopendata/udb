using ImportExcel.StatService;
using ImportExcel.ReportProcessing;
using System.Collections.Generic;
using ImportExcel.OpenData.Teacher;

namespace ImportExcel.ReportProcessing.Processors
{
    public class StatUniversityTeacherStudentRatioProcessor : ReportProcessorBase
    {
        public override string ReportType => "StatUniversityTeacherStudentRatio";
        public override string FormName => "StatUniversityTeacherStudentRatio";

        protected override void ProcessInternal(Dictionary<string, string> dynamicArgList)
        {
            var form = new FrmStatUniversityTeacherStudentRatio();
            form.ProcessSummary();
        }
    }
}
