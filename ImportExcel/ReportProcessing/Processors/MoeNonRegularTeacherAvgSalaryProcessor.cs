using ImportExcel.OpenData.Teacher;
using ImportExcel.Queries;
using ImportExcel.ReportProcessing;
using System.Collections.Generic;

namespace ImportExcel.ReportProcessing.Processors
{
    public class MoeNonRegularTeacherAvgSalaryProcessor : ReportProcessorBase
    {
        private readonly IUniversityQueryService _university;
        private readonly Agent_Conn _agentConnection;

        public override string ReportType => "MoeNonRegularTeacherAvgSalary";
        public override string FormName => "Moe Non Regular Teacher Avg Salary";

        public MoeNonRegularTeacherAvgSalaryProcessor(
            IUniversityQueryService university,
            Agent_Conn agentConnection)
        {
            _university = university ?? throw new System.ArgumentNullException(nameof(university));
            _agentConnection = agentConnection ?? throw new System.ArgumentNullException(nameof(agentConnection));
        }

        protected override void ProcessInternal(Dictionary<string, string> dynamicArgList)
        {
            var form = new FrmMoeNonRegularTeacherAvgSalary(_university, _agentConnection);
            form.ProcessSummary();
        }
    }
}
