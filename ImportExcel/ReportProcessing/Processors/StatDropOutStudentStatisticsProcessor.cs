using ImportExcel.OpenData;
using ImportExcel.Queries;
using ImportExcel.ReportProcessing;
using System.Collections.Generic;

namespace ImportExcel.ReportProcessing.Processors
{
    public class StatDropOutStudentStatisticsProcessor : ReportProcessorBase
    {
        private readonly IUniversityQueryService _university;

        public override string ReportType => "STAT_DROP_OUT_STUDENT_STATISTICS";
        public override string FormName => "STAT Drop Out Student Statistics";

        public StatDropOutStudentStatisticsProcessor(IUniversityQueryService university)
        {
            _university = university ?? throw new System.ArgumentNullException(nameof(university));
        }

        protected override void ProcessInternal(Dictionary<string, string> dynamicArgList)
        {
            var form = new FrmStatDropOutStudentStatistics(_university);
            form.ProcessSummary();
        }
    }
}
