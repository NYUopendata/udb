using ImportExcel.OpenData.Student;
using ImportExcel.ReportProcessing;
using System.Collections.Generic;

namespace ImportExcel.ReportProcessing.Processors
{
    public class SirdCollegeGrandPeopleStatisticsAndDegreeInfoProcessor : ReportProcessorBase
    {
        public override string ReportType => "SirdCollegeGrandPeopleStatisticsAndDegreeInfo";
        public override string FormName => "SirdCollegeGrandPeopleStatisticsAndDegreeInfo";

        protected override void ProcessInternal(Dictionary<string, string> dynamicArgList)
        {
            var form = new FrmSirdCollegeGrandPeopleStatisticsAndDegreeInfo();
            form.ProcessSummary();
        }
    }
}
