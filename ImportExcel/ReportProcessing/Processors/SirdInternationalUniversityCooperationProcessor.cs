using ImportExcel.OpenData;
using ImportExcel.OpenData.Student;
using ImportExcel.ReportProcessing;
using System.Collections.Generic;

namespace ImportExcel.ReportProcessing.Processors
{
    /// <summary>
    /// Processor for SIRD International University Cooperation reports.
    /// </summary>
    public class SirdInternationalUniversityCooperationProcessor : ReportProcessorBase
    {
        public override string ReportType => "SIRD_INTERNATIONAL_UNIVERSITY_COOPERATION";
        public override string FormName => "SIRD International University Cooperation";

        protected override void ProcessInternal(Dictionary<string, string> dynamicArgList)
        {
            var form = new FrmSirdInterNationalUniversityCooperation
            {
                DynamicArgList = dynamicArgList
            };
            form.ProcessSummary();
        }
    }
}
