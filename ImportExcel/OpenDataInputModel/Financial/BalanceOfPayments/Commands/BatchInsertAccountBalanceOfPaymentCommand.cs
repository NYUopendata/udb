using ImportExcel.OpenDataInputModel.Financial.BalanceOfPayments.AggregateModel;
using ImportExcel.OpenDataInputModel.Shared.Command;
using IP_Web.DataAccess.IP;
using IP_Web.Service.System.Interface;
using System.Data;
using System.Linq;

namespace ImportExcel.OpenDataInputModel.Financial.BalanceOfPayments.Commands
{
    public class BatchInsertAccountBalanceOfPaymentCommand
    {
        public BatchInsertAccountBalanceOfPaymentCommand(AccountingBalanceOfPaymentsReport report)
        {
            Report = report;
        }

    
        public AccountingBalanceOfPaymentsReport Report { get; }
    }

    public class BatchInsertAccountBalanceOfPaymentCommandHandler : IEventHandler<BatchInsertAccountBalanceOfPaymentCommand>
    {
        private Agent_Conn _agentRepository;
        private ISysSequenceService _sysSequenceService;
        public BatchInsertAccountBalanceOfPaymentCommandHandler(
            Agent_Conn agentRepository,
            ISysSequenceService sysSequenceService)
        {
            _agentRepository = agentRepository;
            _sysSequenceService = sysSequenceService;
        }
        private DataTable Data()
        {
            DataTable obj = new DataTable();
            DataColumn dc = obj.Columns.Add("RPT_SEQ", typeof(int));
            dc.AutoIncrement = true;
            obj.TableName = "ACCOUNTING_BALANCE_OF_PAYMENTS";
            obj.Columns.Add("BALANCE_PAYMENTS_KEY");
            obj.Columns.Add("BALANCE_PAYMENTS_SERIAL_KEY", typeof(int));
            obj.Columns.Add("YEAR", typeof(int));
            obj.Columns.Add("DATA_SOURCE");
            obj.Columns.Add("UNIVERSITY_KEY");
            obj.Columns.Add("INCOME", typeof(decimal));
            obj.Columns.Add("EXPENDITURE", typeof(decimal));
            obj.Columns.Add("SURPLUS_OR_DEFICIT", typeof(decimal));
            obj.Columns.Add("HAVE_DATA");
            obj.Columns.Add("ACTIVE");
            obj.Columns.Add("TRX_DATE");
            obj.Columns.Add("TRX_USER_KEY");
            obj.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
            obj.Columns.Add("ACCUMULATED_PROFIT_AND_LOSS", typeof(decimal));
            return obj;
        }
        public void Handle(BatchInsertAccountBalanceOfPaymentCommand request)
        {
            DataTable insertDataTable = Data();
            var total = request.Report.Rows.Count();
            var key = _sysSequenceService.GetsysKey("SEQ_RPT", total);
            int i = 0;
            foreach (var data in request.Report.Rows)
            {
                DataRow dr = insertDataTable.NewRow();
                dr["BALANCE_PAYMENTS_KEY"] = key[i];
                dr["BALANCE_PAYMENTS_SERIAL_KEY"] = 1;
                dr["YEAR"] = data.Row.Year;
                dr["DATA_SOURCE"] = request.Report.DataSource.Id;
                dr["UNIVERSITY_KEY"] = data.Row.University.Key;
                dr["INCOME"] = data.Row.Income.Value;
                dr["EXPENDITURE"] = data.Row.Expenses.Value;
                dr["SURPLUS_OR_DEFICIT"] = data.Row.CurrentPeriodSurplus.Value;
                dr["ACCUMULATED_PROFIT_AND_LOSS"] = data.Row.AccumulatedSurplus.Value;
                dr["HAVE_DATA"] = Public.YN.Y.ToString();
                dr["ACTIVE"] = Public.YN.N.ToString();
                dr["TRX_DATE"] = IPEntities.GetSysDateTime();
                dr["TRX_USER_KEY"] = "Robot";
                dr["TRX_USER_SERIAL_KEY"] = 1;
                insertDataTable.Rows.Add(dr);
                i++;
            }
            _agentRepository.ExecuteSqlBulkInsert(insertDataTable);
        }
    }
}
