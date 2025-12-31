using ImportExcel.OpenDataInputModel.Financial.BalanceOfPayments.AggregateModel;
using ImportExcel.OpenDataInputModel.Financial.BalanceOfPayments.Commands;
using ImportExcel.OpenDataInputModel.Financial.BalanceOfPayments.Dto;
using ImportExcel.OpenDataInputModel.Financial.BalanceOfPayments.Entity;
using ImportExcel.OpenDataInputModel.Shared;
using ImportExcel.OpenDataInputModel.Shared.Command;
using ImportExcel.Queries;
using IP_Web.Service.System.Interface;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace ImportExcel.OpenDataInputModel.Financial.BalanceOfPayments.Services
{
    /// <summary>
    /// 匯入前的基本檢核。
    /// </summary>
    public class AccountingBalanceOfPaymentsImportSpecification
    {
        public void Validate(IEnumerable<AccountBalanceOfPaymentDto> dtos)
        {
            if (dtos == null)
                throw new ArgumentNullException(nameof(dtos));

            if (!dtos.Any())
                throw new InvalidOperationException("No balance of payments data to import.");
        }
    }

    /// <summary>
    /// 匯入財務收支餘絀資料，接收 DTO 集合並完成驗證、轉換與批次寫入。
    /// </summary>
    public class ImportAccountingBalanceOfPaymentsHandler:IEventHandler<ImportAccountBalanceOfPaymentCommand>
    {
        private readonly IUniversityQueryService _universityQueryService;
        private readonly ISysSequenceService _sysSequenceService;
        private readonly Agent_Conn _agentRepository;
        private readonly AccountingBalanceOfPaymentsImportSpecification _specification;
        private readonly DataTable _dataTableTemplate;

        public ImportAccountingBalanceOfPaymentsHandler(
            IUniversityQueryService universityQueryService,
            ISysSequenceService sysSequenceService,
            Agent_Conn agentRepository,
            AccountingBalanceOfPaymentsImportSpecification specification)
        {
            _universityQueryService = universityQueryService;
            _sysSequenceService = sysSequenceService;
            _agentRepository = agentRepository;
            _specification = specification;
            _dataTableTemplate = CreateSchemaTable();
        }

        public void Handle(ImportAccountBalanceOfPaymentCommand command)
        {
            if (command == null)
                throw new ArgumentNullException(nameof(command));

            var dtoList = command.Rows?.ToList() ?? new List<AccountBalanceOfPaymentDto>();
            _specification.Validate(dtoList);

            var report = new AccountingBalanceOfPaymentsReport(command.DataSource, command.TrxDate);
            int i = 1;
            foreach (var dto in dtoList)
            {
                report.AddDataRow(CreateRow(i ,dto));
                i++;
            }

            var insertTable = BuildDataTable(report);
            _agentRepository.ExecuteSqlBulkInsert(insertTable);
        }

        private AccountingBalanceOfPaymentRows CreateRow(int index,AccountBalanceOfPaymentDto dto)
        {
            var university = UniversityInfo.FromString(dto.UniversityId, _universityQueryService);
            var entity = AccountingBalanceOfPayments.CreateNew(
                int.Parse(dto.Year),
                university,
                dto.Income,
                dto.Expenses,
                dto.CurrentPeriodSurplus,
                dto.AccumulatedSurplus);
            return new AccountingBalanceOfPaymentRows(index, entity);
        }

        private DataTable BuildDataTable(AccountingBalanceOfPaymentsReport report)
        {
            DataTable obj = _dataTableTemplate.Clone();
            var total = report.Rows.Count();
            var keys = _sysSequenceService.GetsysKey("SEQ_RPT", total);
            int i = 0;
            foreach (var data in report.Rows)
            {
                DataRow dr = obj.NewRow();
                dr["BALANCE_PAYMENTS_KEY"] = keys[i];
                dr["BALANCE_PAYMENTS_SERIAL_KEY"] = 1;
                dr["YEAR"] = data.Row.Year;
                dr["DATA_SOURCE"] = report.DataSource.Id;
                dr["UNIVERSITY_KEY"] = data.Row.University.Key;
                dr["INCOME"] = data.Row.Income.Value;
                dr["EXPENDITURE"] = data.Row.Expenses.Value;
                dr["SURPLUS_OR_DEFICIT"] = data.Row.CurrentPeriodSurplus.Value;
                dr["ACCUMULATED_PROFIT_AND_LOSS"] = data.Row.AccumulatedSurplus.Value;
                dr["HAVE_DATA"] = Public.YN.Y.ToString();
                dr["ACTIVE"] = Public.YN.N.ToString();
                dr["TRX_DATE"] = report.TrxDate;
                dr["TRX_USER_KEY"] = "Robot";
                dr["TRX_USER_SERIAL_KEY"] = 1;
                obj.Rows.Add(dr);
                i++;
            }
            return obj;
        }

        private DataTable CreateSchemaTable()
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
    }
}
