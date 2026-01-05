using ImportExcel.OpenData;
using ImportExcel.OpenData.Student;
using ImportExcel.ReportProcessing;
using System.Collections.Generic;

namespace ImportExcel.ReportProcessing.Processors
{
    public class SirdCompulsoryCourseCreditsProcessor : ReportProcessorBase
    {
        public override string ReportType => "SIRD_COMPULSORY_COURSE_CREDITS";
        public override string FormName => "SIRD Compulsory Course Credits";

        protected override void ProcessInternal(Dictionary<string, string> dynamicArgList)
        {
            var form = new FrmSirdCompulsoryCourseCredits { DynamicArgList = dynamicArgList };
            form.ProcessSummary();
        }
    }
}
