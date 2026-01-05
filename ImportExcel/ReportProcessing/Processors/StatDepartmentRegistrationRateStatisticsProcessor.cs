using ImportExcel.StatService;
using ImportExcel.Queries;
using ImportExcel.ReportProcessing;
using System.Collections.Generic;
using ImportExcel.OpenData;

namespace ImportExcel.ReportProcessing.Processors
{
    public class StatDepartmentRegistrationRateStatisticsProcessor : ReportProcessorBase
    {
        private readonly IUniversityQueryService _university;
        private readonly IPeriodQueryService _period;
        private readonly Agent_Conn _agentConnection;

        public override string ReportType => "STAT_DEPARTMENT_REGISTRATION_RATE_STATISTICS";
        public override string FormName => "STAT Department Registration Rate Statistics";

        public StatDepartmentRegistrationRateStatisticsProcessor(
            IUniversityQueryService university,
            IPeriodQueryService period,
            Agent_Conn agentConnection)
        {
            _university = university ?? throw new System.ArgumentNullException(nameof(university));
            _period = period ?? throw new System.ArgumentNullException(nameof(period));
            _agentConnection = agentConnection ?? throw new System.ArgumentNullException(nameof(agentConnection));
        }

        protected override void ProcessInternal(Dictionary<string, string> dynamicArgList)
        {
            var form = new FrmStatDepartmentRegistrationRateStatistics(_university, _period, _agentConnection);
            form.ProcessSummary();
        }
    }
}
