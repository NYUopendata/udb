using ImportExcel.OpenDataInputModel.Evaluation.InstituionalEvaluation;
using ImportExcel.Queries;
using ImportExcel.ReportProcessing;
using IP_Web.Service.System.Interface;
using System.Collections.Generic;

namespace ImportExcel.ReportProcessing.Processors
{
    public class InstituionalEvaluationProcessor : ReportProcessorBase
    {
        private readonly IPeriodQueryService _period;
        private readonly IUniversityQueryService _university;
        private readonly ISysSequenceService _sysSequence;

        public override string ReportType => "InstituionalEvaluation";
        public override string FormName => "Instituional Evaluation";

        public InstituionalEvaluationProcessor(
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
            var form = new FrmInstituionalEvaluation(_period, _university, _sysSequence);
            form.ProcessSummary();
        }
    }
}
