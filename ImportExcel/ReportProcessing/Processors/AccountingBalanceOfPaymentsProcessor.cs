using ImportExcel.OpenData;
using ImportExcel.OpenDataInputModel.Financial.BalanceOfPayments;
using ImportExcel.Queries;
using ImportExcel.ReportProcessing;
using IP_Web.Service.System.Interface;
using System.Collections.Generic;

namespace ImportExcel.ReportProcessing.Processors
{
    public class AccountingBalanceOfPaymentsProcessor : ReportProcessorBase
    {
        private readonly IPeriodQueryService _period;
        private readonly IUniversityQueryService _university;
        private readonly ISysSequenceService _sysSequence;

        public override string ReportType => "ACCOUNTING_BALANCE_OF_PAYMENTS";
        public override string FormName => "Accounting Balance Of Payments";

        public AccountingBalanceOfPaymentsProcessor(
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
            var form = new FrmAccountingBalanceOfPayments(_period, _university, _sysSequence);
            form.ProcessSummary();
        }
    }
}
