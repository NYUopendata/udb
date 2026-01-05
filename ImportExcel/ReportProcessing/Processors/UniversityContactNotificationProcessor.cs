using ImportExcel.OpenData.SystemSetting;
using ImportExcel.ReportProcessing;
using ImportExcel.Ulist;
using System.Collections.Generic;

namespace ImportExcel.ReportProcessing.Processors
{
    public class UniversityContactNotificationProcessor : ReportProcessorBase
    {
        public override string ReportType => "UniversityContactNotification";
        public override string FormName => "University Contact Notification";

        protected override void ProcessInternal(Dictionary<string, string> dynamicArgList)
        {
            var form = new FrmOpendataUserNotification();
            form.ProcessSummary();
        }
    }
}
