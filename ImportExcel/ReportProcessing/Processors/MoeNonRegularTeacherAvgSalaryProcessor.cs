using ImportExcel.OpenData.Teacher;
using ImportExcel.Queries;
using ImportExcel.ReportProcessing;
using IP_Web.Service.System.Interface;
using System.Collections.Generic;

namespace ImportExcel.ReportProcessing.Processors
{
    public class MoeNonRegularTeacherAvgSalaryProcessor : ReportProcessorBase
    {
        private readonly IPeriodQueryService _period;
        private readonly IUniversityQueryService _university;
        private readonly ISysSequenceService _sysSequence;

        public override string ReportType => "MoeNonRegularTeacherAvgSalary";
        public override string FormName => "Moe Non Regular Teacher Avg Salary";

        public MoeNonRegularTeacherAvgSalaryProcessor(
            IPeriodQueryService period,
            IUniversityQueryService university,
            ISysSequenceService sysSequence)
        {
            _period = period ?? throw new System.ArgumentNullException(nameof(period));
            _university = university ?? throw new System.ArgumentNullException(nameof(university));
            _sysSequence = sysSequence ?? throw new System.ArgumentNullException(nameof(sysSequence));
        }

        protected override void ProcessInternal(Dictionary<string, string> dynamicArgList)
        {
            var form = new FrmMoeNonRegularTeacherAvgSalary(_period, _university, _sysSequence);
            form.ProcessSummary();
        }
    }
}
