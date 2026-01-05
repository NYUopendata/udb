using ImportExcel.OpenData;
using ImportExcel.OpenData.Student;
using ImportExcel.Queries;
using ImportExcel.ReportProcessing;
using System.Collections.Generic;

namespace ImportExcel.ReportProcessing.Processors
{
    /// <summary>
    /// Processor for SIRD Study Situation Statistics reports.
    /// </summary>
    public class SirdStudySituationStatisticsProcessor : ReportProcessorBase
    {
        private readonly IUniversityQueryService _university;
        private readonly IEduSystemQueryService _eduSystem;
        private readonly IPeriodQueryService _period;
        private readonly Agent_Conn _agentConnection;

        public override string ReportType => "SIRD_STUDY_SITUATION_STATISTICS";
        public override string FormName => "SIRD Study Situation Statistics";

        public SirdStudySituationStatisticsProcessor(
            IUniversityQueryService university,
            IEduSystemQueryService eduSystem,
            IPeriodQueryService period,
            Agent_Conn agentConnection)
        {
            _university = university ?? throw new System.ArgumentNullException(nameof(university));
            _eduSystem = eduSystem ?? throw new System.ArgumentNullException(nameof(eduSystem));
            _period = period ?? throw new System.ArgumentNullException(nameof(period));
            _agentConnection = agentConnection ?? throw new System.ArgumentNullException(nameof(agentConnection));
        }

        protected override void ProcessInternal(Dictionary<string, string> dynamicArgList)
        {
            var form = new FrmSirdStudySituationStatistics(
                _university,
                _eduSystem,
                _period,
                _agentConnection);
            form.ProcessSummary();
        }
    }
}
