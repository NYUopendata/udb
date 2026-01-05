using ImportExcel.Base;
using ImportExcel.OpenDataInputModel.Financial.BalanceOfPayments.Commands;
using ImportExcel.OpenDataInputModel.Financial.BalanceOfPayments.Dto;
using ImportExcel.OpenDataInputModel.Financial.BalanceOfPayments.Services;
using ImportExcel.Queries;
using IP_Web.DataAccess.IP;
using IP_Web.Service.System.Interface;
using System.Collections.Generic;

namespace ImportExcel.OpenData
{
    /// <summary>
    /// 財務類-財2-10.私立學校收支餘絀情形表-以「校」統計
    /// </summary>
    public partial class FrmAccountingBalanceOfPayments : FrmImportBaseForm<AccountBalanceOfPaymentDto>
    {
        public FrmAccountingBalanceOfPayments(IPeriodQueryService periodQueryService,
            IUniversityQueryService universityQueryService,
            ISysSequenceService sysSequence):base(periodQueryService, universityQueryService, sysSequence)
        {
            
        }
        public override void Execute(IEnumerable<AccountBalanceOfPaymentDto> commands)
        {
            var handler = new ImportAccountingBalanceOfPaymentsHandler(
                _universityQuery,
                _sysSequence,
                Agent_Conn.ActiveucClient,
                new AccountingBalanceOfPaymentsImportSpecification());

            var command = new ImportAccountBalanceOfPaymentCommand(commands, base.FileName, IPEntities.GetSysDateTime());
            handler.Handle(command);
        }
    }
}