using ImportExcel.StatService;
using ImportExcel.Queries;
using ImportExcel.ReportProcessing;
using System.Collections.Generic;
using ImportExcel.OpenData;

namespace ImportExcel.ReportProcessing.Processors
{
    public class StatUniversityDropOutStudentStatisticsProcessor : ReportProcessorBase
    {
        private readonly IUniversityQueryService _university;

        public override string ReportType => "STAT_UNIVERSITY_DROP_OUT_STUDENT_STATISTICS";
        public override string FormName => "STAT University Drop Out Student Statistics";

        public StatUniversityDropOutStudentStatisticsProcessor(IUniversityQueryService university)
        {
            _university = university ?? throw new System.ArgumentNullException(nameof(university));
        }

        protected override void ProcessInternal(Dictionary<string, string> dynamicArgList)
        {
            var form = new FrmStatUniversityDropOutStudentStatistics(_university);
            form.ProcessSummary();
        }
    }
}
