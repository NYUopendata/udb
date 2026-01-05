using ImportExcel.OpenDataInputModel.Financial.BalanceOfPayments.Dto;
using System.Collections.Generic;

namespace ImportExcel.OpenDataInputModel.Financial.BalanceOfPayments.Commands
{
    public class ImportAccountBalanceOfPaymentCommand
    {
        public ImportAccountBalanceOfPaymentCommand(IEnumerable<AccountBalanceOfPaymentDto> rows, string dataSource, string trxDate)
        {
            Rows = rows;
            DataSource = dataSource;
            TrxDate = trxDate;
        }

        public IEnumerable<AccountBalanceOfPaymentDto> Rows { get; }

        public string DataSource { get; }

        public string TrxDate { get; }
    }
}
