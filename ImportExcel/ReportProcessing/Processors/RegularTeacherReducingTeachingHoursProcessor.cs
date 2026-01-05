using ImportExcel.OpenData.Teacher;
using ImportExcel.ReportProcessing;
using System.Collections.Generic;

namespace ImportExcel.ReportProcessing.Processors
{
    public class RegularTeacherReducingTeachingHoursProcessor : ReportProcessorBase
    {
        public override string ReportType => "RegularTeacherReducingTeachingHours";
        public override string FormName => "Regular Teacher Reducing Teaching Hours";

        protected override void ProcessInternal(Dictionary<string, string> dynamicArgList)
        {
            var form = new FrmRegularTeacherReducingTeachingHours();
            form.ProcessSummary();
        }
    }
}
