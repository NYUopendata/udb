using ImportExcel.OpenData;
using ImportExcel.OpenData.Student;
using ImportExcel.Queries;
using ImportExcel.ReportProcessing;
using System.Collections.Generic;

namespace ImportExcel.ReportProcessing.Processors
{
    public class SirdEmploymentCounselorProcessor : ReportProcessorBase
    {
        private readonly IUniversityQueryService _university;
        private readonly IPeriodQueryService _period;
        private readonly Agent_Conn _agentConnection;

        public override string ReportType => "SIRD_EMPLOYMENT_COUNSELOR";
        public override string FormName => "SIRD Employment Counselor";

        public SirdEmploymentCounselorProcessor(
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
            var form = new FrmSirdEmployMentCounselor(_university, _period, _agentConnection);
            form.ProcessSummary();
        }
    }
}
