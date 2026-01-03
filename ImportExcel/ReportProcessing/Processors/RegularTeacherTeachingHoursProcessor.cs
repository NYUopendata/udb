using ImportExcel.OpenData.Teacher;
using ImportExcel.ReportProcessing;
using System.Collections.Generic;

namespace ImportExcel.ReportProcessing.Processors
{
    public class RegularTeacherTeachingHoursProcessor : ReportProcessorBase
    {
        public override string ReportType => "RegularTeacherTeachingHours";
        public override string FormName => "RegularTeacherTeachingHours";

        protected override void ProcessInternal(Dictionary<string, string> dynamicArgList)
        {
            var form = new FrmRegularTeacherTeachingHours();
            form.ProcessSummary();
        }
    }
}
