using ImportExcel.OpenData;
using ImportExcel.OpenData.Student;
using ImportExcel.ReportProcessing;
using System.Collections.Generic;

namespace ImportExcel.ReportProcessing.Processors
{
    public class SirdContinuingEducationAndExchangeStudentsStatisticsProcessor : ReportProcessorBase
    {
        public override string ReportType => "SIRD_CONTINUING_EDUCATION_AND_EXCHANGE_STUDENTS_STATISTICS";
        public override string FormName => "SIRD Continuing Education And Exchange Students Statistics";

        protected override void ProcessInternal(Dictionary<string, string> dynamicArgList)
        {
            var form = new FrmSirdContinuingEducationAndExchangeStudentStatistics("")
            {
                DynamicArgList = dynamicArgList
            };
            form.ProcessSummary();
        }
    }
}
