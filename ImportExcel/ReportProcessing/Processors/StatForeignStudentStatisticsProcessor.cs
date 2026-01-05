using ImportExcel.StatService;
using ImportExcel.Queries;
using ImportExcel.ReportProcessing;
using System.Collections.Generic;
using ImportExcel.OpenData;

namespace ImportExcel.ReportProcessing.Processors
{
    public class StatForeignStudentStatisticsProcessor : ReportProcessorBase
    {
        private readonly IUniversityQueryService _university;

        public override string ReportType => "STAT_FOREIGN_STUDENT_STATISTICS";
        public override string FormName => "STAT Foreign Student Statistics";

        public StatForeignStudentStatisticsProcessor(IUniversityQueryService university)
        {
            _university = university ?? throw new System.ArgumentNullException(nameof(university));
        }

        protected override void ProcessInternal(Dictionary<string, string> dynamicArgList)
        {
            var form = new FrmStatForeignStudentStatistics(_university);
            form.ProcessSummary();
        }
    }
}
