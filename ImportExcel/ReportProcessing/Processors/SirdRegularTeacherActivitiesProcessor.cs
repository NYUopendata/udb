using ImportExcel.OpenData.Research;
using ImportExcel.OpenData.Teacher;
using ImportExcel.ReportProcessing;
using System.Collections.Generic;

namespace ImportExcel.ReportProcessing.Processors
{
    public class SirdRegularTeacherActivitiesProcessor : ReportProcessorBase
    {
        public override string ReportType => "SirdRegularTeacherActivities";
        public override string FormName => "SirdRegularTeacherActivities";

        protected override void ProcessInternal(Dictionary<string, string> dynamicArgList)
        {
            var form = new FrmSirdRegularTeacherActivities();
            form.ProcessSummary();
        }
    }
}
