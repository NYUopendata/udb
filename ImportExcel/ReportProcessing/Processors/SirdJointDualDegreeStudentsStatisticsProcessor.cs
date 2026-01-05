using ImportExcel.OpenData.Student;
using ImportExcel.Queries;
using ImportExcel.ReportProcessing;
using System.Collections.Generic;

namespace ImportExcel.ReportProcessing.Processors
{
    /// <summary>
    /// Processor for SIRD Joint/Dual Degree Students Statistics reports.
    /// Requires dependencies for university, education system, and period queries.
    /// </summary>
    public class SirdJointDualDegreeStudentsStatisticsProcessor : ReportProcessorBase
    {
        private readonly IUniversityQueryService _university;
        private readonly IEduSystemQueryService _eduSystem;
        private readonly IPeriodQueryService _period;
        private readonly Agent_Conn _agentConnection;

        public override string ReportType => "SIRD_JOINT_DUAL_DEGREE_STUDENTS_STATISTICS";
        public override string FormName => "SIRD Joint Dual Degree Students Statistics";

        public SirdJointDualDegreeStudentsStatisticsProcessor(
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
            var form = new FrmSirdJointDualDegreeStudentsStatistics(
                _university,
                _eduSystem,
                _period,
                _agentConnection);
            form.ProcessSummary();
        }
    }
}
