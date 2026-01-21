using ImportExcel.OpenData.Evaluation;
using ImportExcel.Queries;
using ImportExcel.ReportProcessing;
using ImportExcel.Infrastructure.Abstractions;
using IP_Web.Service.System.Interface;
using System.Collections.Generic;
using System;

namespace ImportExcel.ReportProcessing.Processors
{
    public class InstituionalEvaluationProcessor : ReportProcessorBase
    {
        private readonly IPeriodQueryService _period;
        private readonly IUniversityQueryService _university;
        private readonly ISysSequenceService _sysSequence;
        private readonly Func<IUnitOfWork> _unitOfWorkFactory;

        public override string ReportType => "InstituionalEvaluation";
        public override string FormName => "Instituional Evaluation";

        public InstituionalEvaluationProcessor(
            IPeriodQueryService period,
            IUniversityQueryService university,
            ISysSequenceService sysSequence,
            Func<IUnitOfWork> unitOfWorkFactory)
        {
            _period = period ?? throw new System.ArgumentNullException(nameof(period));
            _university = university ?? throw new System.ArgumentNullException(nameof(university));
            _sysSequence = sysSequence ?? throw new System.ArgumentNullException(nameof(sysSequence));
            _unitOfWorkFactory = unitOfWorkFactory ?? throw new ArgumentNullException(nameof(unitOfWorkFactory));
        }

        protected override void ProcessInternal(Dictionary<string, string> dynamicArgList)
        {
            var form = new FrmInstituionalEvaluation(_period, _university, _sysSequence, _unitOfWorkFactory);
            form.ProcessSummary();
        }
    }
}
