using ImportExcel.Base;
using ImportExcel.OpenDataInputModel.Financial.BalanceOfPayments.AggregateModel;
using ImportExcel.OpenDataInputModel.Financial.BalanceOfPayments.Commands;
using ImportExcel.Queries;
using IP_Web.DataAccess.IP;
using IP_Web.Service.System.Interface;
using System.Collections.Generic;

namespace ImportExcel.OpenData
{
    /// <summary>
    /// 財務類-財2-10.私立學校收支餘絀情形表-以「校」統計
    /// </summary>
    public partial class FrmAccountingBalanceOfPayments : FrmImportBaseForm<CreateAccountBalanceOfPaymentCommand>
    {
        public FrmAccountingBalanceOfPayments(IPeriodQueryService periodQueryService,
            IUniversityQueryService universityQueryService,
            ISysSequenceService sysSequence):base(periodQueryService, universityQueryService, sysSequence)
        {
            
        }
        public override void Execute(IEnumerable<CreateAccountBalanceOfPaymentCommand> commands)
        {
            var report = new AccountingBalanceOfPaymentsReport(base.FileName, IPEntities.GetSysDateTime());
            foreach (var command in commands)
            {
                var entityHandle = new CreateAccountBalanceOfPaymentCommandHandler(_universityQuery);
                report.AddDataRow(entityHandle.Handle(command));
            }
            var batchInsertcommand = new BatchInsertAccountBalanceOfPaymentCommand(report);
            var handler = new BatchInsertAccountBalanceOfPaymentCommandHandler(Agent_Conn.ActiveucClient, _sysSequence);
            handler.Handle(batchInsertcommand);
        }
    }
}