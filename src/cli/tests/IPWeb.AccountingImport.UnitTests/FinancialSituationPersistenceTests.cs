using System.Collections;
using System.Data;
using System.Data.Common;
using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Cli.Infrastructure.Persistence;
using IPWeb.AccountingImport.Cli.Queries;
using IPWeb.AccountingImport.Contracts.Accounting;

#pragma warning disable CS8764
#pragma warning disable CS8604

namespace IPWeb.AccountingImport.UnitTests;

public sealed class FinancialSituationPersistenceTests
{
    [Fact]
    public void Financial_situation_data_model_member_names_match_database_columns()
    {
        var parameters = typeof(FinancialSituationDataModel)
            .GetConstructors()
            .Single()
            .GetParameters()
            .Select(static parameter => parameter.Name!)
            .ToArray();

        Assert.Equal(
        [
            "RPT_SEQ",
            "FINANCIAL_SITUATION_KEY",
            "FINANCIAL_SITUATION_SERIAL_KEY",
            "YEAR",
            "DATA_SOURCE",
            "UNIVERSITY_KEY",
            "AUDIT_RANGE",
            "SITUATION",
            "FACTOR",
            "COUNT",
            "RESULT",
            "COMMENT",
            "HAVE_DATA",
            "ACTIVE",
            "TRX_DATE",
            "TRX_USER_KEY",
            "TRX_USER_SERIAL_KEY",
        ], parameters);
    }

    [Fact]
    public void Financial_situation_data_table_uses_database_column_shape()
    {
        var row = new FinancialSituationDataModel(
            RPT_SEQ: 0,
            FINANCIAL_SITUATION_KEY: "1",
            FINANCIAL_SITUATION_SERIAL_KEY: 1,
            YEAR: 113,
            DATA_SOURCE: "ACCOUNTING",
            UNIVERSITY_KEY: "UT-0001",
            AUDIT_RANGE: "112、113",
            SITUATION: "TRACE",
            FACTOR: "已改善完畢",
            COUNT: 0,
            RESULT: null,
            COMMENT: null,
            HAVE_DATA: "Y",
            ACTIVE: "N",
            TRX_DATE: "2026/04/24 12:00:00",
            TRX_USER_KEY: "Robot",
            TRX_USER_SERIAL_KEY: 1);

        var table = FinancialSituationDataTable.Create([row]);

        Assert.Equal("dbo.ACCOUNTING_FINANCIAL_SITUATION", table.TableName);
        Assert.Equal(
        [
            "RPT_SEQ",
            "FINANCIAL_SITUATION_KEY",
            "FINANCIAL_SITUATION_SERIAL_KEY",
            "YEAR",
            "DATA_SOURCE",
            "UNIVERSITY_KEY",
            "AUDIT_RANGE",
            "SITUATION",
            "FACTOR",
            "COUNT",
            "RESULT",
            "COMMENT",
            "HAVE_DATA",
            "ACTIVE",
            "TRX_DATE",
            "TRX_USER_KEY",
            "TRX_USER_SERIAL_KEY",
        ], table.Columns.Cast<DataColumn>().Select(static column => column.ColumnName));
        Assert.Equal(DBNull.Value, table.Rows[0]["RESULT"]);
        Assert.Equal(DBNull.Value, table.Rows[0]["COMMENT"]);
        Assert.Equal("N", table.Rows[0]["ACTIVE"]);
    }

    [Fact]
    public void Financial_situation_log_data_model_member_names_match_database_columns()
    {
        var parameters = typeof(FinancialSituationLogDataModel)
            .GetConstructors()
            .Single()
            .GetParameters()
            .Select(static parameter => parameter.Name!)
            .ToArray();

        Assert.Equal(
        [
            "RPT_SEQ",
            "FINANCIAL_SITUATION_KEY",
            "FINANCIAL_SITUATION_SERIAL_KEY",
            "YEAR",
            "DATA_SOURCE",
            "UNIVERSITY_KEY",
            "AUDIT_RANGE",
            "SITUATION",
            "FACTOR",
            "COUNT",
            "RESULT",
            "COMMENT",
            "HAVE_DATA",
            "ACTIVE",
            "TRX_DATE",
            "TRX_USER_KEY",
            "TRX_USER_SERIAL_KEY",
            "LOG_DATE",
        ], parameters);
    }

    [Fact]
    public void Financial_situation_log_data_table_uses_database_column_shape()
    {
        var row = new FinancialSituationLogDataModel(
            RPT_SEQ: 0,
            FINANCIAL_SITUATION_KEY: "1",
            FINANCIAL_SITUATION_SERIAL_KEY: 1,
            YEAR: 113,
            DATA_SOURCE: "ACCOUNTING",
            UNIVERSITY_KEY: "UT-0001",
            AUDIT_RANGE: "112、113",
            SITUATION: "TRACE",
            FACTOR: "原始追蹤原因",
            COUNT: 0,
            RESULT: "舊結果",
            COMMENT: "舊備註",
            HAVE_DATA: "Y",
            ACTIVE: "N",
            TRX_DATE: "2026/04/24 08:00:00",
            TRX_USER_KEY: "Robot",
            TRX_USER_SERIAL_KEY: 1,
            LOG_DATE: "2026/04/24 12:00:00");

        var table = FinancialSituationLogDataTable.Create([row]);

        Assert.Equal("dbo.ACCOUNTING_FINANCIAL_SITUATION_LOG", table.TableName);
        Assert.Equal(
        [
            "RPT_SEQ",
            "FINANCIAL_SITUATION_KEY",
            "FINANCIAL_SITUATION_SERIAL_KEY",
            "YEAR",
            "DATA_SOURCE",
            "UNIVERSITY_KEY",
            "AUDIT_RANGE",
            "SITUATION",
            "FACTOR",
            "COUNT",
            "RESULT",
            "COMMENT",
            "HAVE_DATA",
            "ACTIVE",
            "TRX_DATE",
            "TRX_USER_KEY",
            "TRX_USER_SERIAL_KEY",
            "LOG_DATE",
        ], table.Columns.Cast<DataColumn>().Select(static column => column.ColumnName));
    }

    [Fact]
    public void Sql_financial_situation_persistence_inserts_new_rows_and_reports_insert_counts()
    {
        var context = new RecordingDbContext();
        var sequenceService = new RecordingSysSequenceService(["000000000001"]);
        var persistence = new SqlFinancialSituationPersistence(
            new RecordingDbContextFactory(context),
            sequenceService,
            new StubFinancialSituationQueryService(),
            () => new DateTime(2026, 4, 24, 12, 0, 0));
        var plan = CreateWritePlan(
        [
            new FinancialSituationWritePlanRow(
                RptSeq: 0,
                TemporaryFinancialSituationKey: "DRYRUN-FINANCIAL-SITUATION-000001",
                FinancialSituationSerialKey: 1,
                Year: 114,
                DataSource: "ACCOUNTING",
                UniversityKey: "UT-0001",
                AuditRange: "113、114",
                Situation: "IMPROVE",
                Factor: null,
                Count: 1,
                Result: "新增結果",
                Comment: "新增備註",
                HaveData: "Y",
                Active: "N",
                TransactionUserKey: "Robot",
                TransactionUserSerialKey: 1),
        ]);

        var result = persistence.Commit(plan, CreateMssqlRequest());

        Assert.Equal("mssql", result.Provider);
        Assert.Equal(1, result.PreparedRowCount);
        Assert.Equal(1, result.CommittedRowCount);
        Assert.Equal(1, result.InsertedRowCount);
        Assert.Equal(0, result.UpdatedRowCount);
        Assert.True(result.HasDatabaseSideEffects);
        Assert.True(context.Committed);
        Assert.Single(sequenceService.Requests);
        Assert.Equal(("SEQ_RPT", 1), sequenceService.Requests[0]);
        Assert.Single(context.BulkTables);
        Assert.Equal("dbo.ACCOUNTING_FINANCIAL_SITUATION", context.BulkTables[0].TableName);
        Assert.Equal("000000000001", context.BulkTables[0].Rows[0]["FINANCIAL_SITUATION_KEY"]);
        Assert.Empty(context.ExecutedCommands);
    }

    [Fact]
    public void Sql_financial_situation_persistence_updates_existing_rows_after_logging_snapshot()
    {
        var context = new RecordingDbContext();
        var sequenceService = new RecordingSysSequenceService(["000000000001"]);
        var existing = new FinancialSituationExistingRecord(
            FinancialSituationKey: "EXISTING-KEY-1",
            SerialKey: 2,
            RptSeq: 7,
            Year: 113,
            DataSource: "ACCOUNTING",
            UniversityKey: "UT-0001",
            AuditRange: "112、113",
            Situation: "TRACE",
            Factor: "舊追蹤原因",
            Count: 0,
            Result: "舊結果",
            Comment: "舊備註",
            HaveData: "Y",
            Active: "N",
            TrxDate: "2026/04/24 08:00:00",
            TrxUserKey: "Robot",
            TrxUserSerialKey: 1);
        var persistence = new SqlFinancialSituationPersistence(
            new RecordingDbContextFactory(context),
            sequenceService,
            new StubFinancialSituationQueryService(existing),
            () => new DateTime(2026, 4, 24, 12, 0, 0));
        var plan = CreateWritePlan(
        [
            new FinancialSituationWritePlanRow(
                RptSeq: 0,
                TemporaryFinancialSituationKey: "DRYRUN-FINANCIAL-SITUATION-000001",
                FinancialSituationSerialKey: 1,
                Year: 113,
                DataSource: "ACCOUNTING",
                UniversityKey: "UT-0001",
                AuditRange: "112、113",
                Situation: "TRACE",
                Factor: "新追蹤原因",
                Count: 0,
                Result: "新結果",
                Comment: "新備註",
                HaveData: "Y",
                Active: "N",
                TransactionUserKey: "Robot",
                TransactionUserSerialKey: 1),
        ]);

        var result = persistence.Commit(plan, CreateMssqlRequest());

        Assert.Equal(0, result.InsertedRowCount);
        Assert.Equal(1, result.UpdatedRowCount);
        Assert.Equal(1, result.CommittedRowCount);
        Assert.Empty(sequenceService.Requests);
        Assert.Single(context.BulkTables);
        Assert.Equal("dbo.ACCOUNTING_FINANCIAL_SITUATION_LOG", context.BulkTables[0].TableName);
        Assert.Equal("EXISTING-KEY-1", context.BulkTables[0].Rows[0]["FINANCIAL_SITUATION_KEY"]);
        Assert.Equal(2, context.BulkTables[0].Rows[0]["FINANCIAL_SITUATION_SERIAL_KEY"]);
        Assert.Equal("舊結果", context.BulkTables[0].Rows[0]["RESULT"]);
        Assert.Equal("舊備註", context.BulkTables[0].Rows[0]["COMMENT"]);
        Assert.Equal("2026/04/24 12:00:00", context.BulkTables[0].Rows[0]["LOG_DATE"]);
        Assert.Single(context.ExecutedCommands);
        Assert.Contains("UPDATE dbo.ACCOUNTING_FINANCIAL_SITUATION", context.ExecutedCommands[0].CommandText, StringComparison.Ordinal);
        Assert.Equal("EXISTING-KEY-1", context.ExecutedCommands[0].Parameters["@Key"]);
        Assert.Equal("新結果", context.ExecutedCommands[0].Parameters["@Result"]);
        Assert.Equal("新備註", context.ExecutedCommands[0].Parameters["@Comment"]);
        Assert.Equal("2026/04/24 12:00:00", context.ExecutedCommands[0].Parameters["@TrxDate"]);
    }

    [Fact]
    public void Sql_financial_situation_persistence_mixes_insert_and_update_in_single_commit()
    {
        var context = new RecordingDbContext();
        var sequenceService = new RecordingSysSequenceService(["000000000001"]);
        var existing = new FinancialSituationExistingRecord(
            FinancialSituationKey: "EXISTING-KEY-2",
            SerialKey: 1,
            RptSeq: 4,
            Year: 113,
            DataSource: "ACCOUNTING",
            UniversityKey: "UT-0002",
            AuditRange: "112、113",
            Situation: "IMPROVE",
            Factor: null,
            Count: 3,
            Result: "舊改善",
            Comment: "舊註記",
            HaveData: "Y",
            Active: "N",
            TrxDate: "2026/04/24 08:00:00",
            TrxUserKey: "Robot",
            TrxUserSerialKey: 1);
        var persistence = new SqlFinancialSituationPersistence(
            new RecordingDbContextFactory(context),
            sequenceService,
            new StubFinancialSituationQueryService(existing),
            () => new DateTime(2026, 4, 24, 12, 0, 0));
        var plan = CreateWritePlan(
        [
            new FinancialSituationWritePlanRow(
                RptSeq: 0,
                TemporaryFinancialSituationKey: "DRYRUN-FINANCIAL-SITUATION-000001",
                FinancialSituationSerialKey: 1,
                Year: 114,
                DataSource: "ACCOUNTING",
                UniversityKey: "UT-0001",
                AuditRange: "113、114",
                Situation: "RECOVER",
                Factor: null,
                Count: 1,
                Result: "新增結果",
                Comment: "新增備註",
                HaveData: "Y",
                Active: "N",
                TransactionUserKey: "Robot",
                TransactionUserSerialKey: 1),
            new FinancialSituationWritePlanRow(
                RptSeq: 1,
                TemporaryFinancialSituationKey: "DRYRUN-FINANCIAL-SITUATION-000002",
                FinancialSituationSerialKey: 1,
                Year: 113,
                DataSource: "ACCOUNTING",
                UniversityKey: "UT-0002",
                AuditRange: "112、113",
                Situation: "IMPROVE",
                Factor: null,
                Count: 3,
                Result: "新改善",
                Comment: "新註記",
                HaveData: "Y",
                Active: "N",
                TransactionUserKey: "Robot",
                TransactionUserSerialKey: 1),
        ]);

        var result = persistence.Commit(plan, CreateMssqlRequest());

        Assert.Equal(1, result.InsertedRowCount);
        Assert.Equal(1, result.UpdatedRowCount);
        Assert.Equal(2, result.CommittedRowCount);
        Assert.Single(sequenceService.Requests);
        Assert.Equal(("SEQ_RPT", 1), sequenceService.Requests[0]);
        Assert.Equal(2, context.BulkTables.Count);
        Assert.Contains(context.BulkTables, static table => table.TableName == "dbo.ACCOUNTING_FINANCIAL_SITUATION" && table.Rows.Count == 1);
        Assert.Contains(context.BulkTables, static table => table.TableName == "dbo.ACCOUNTING_FINANCIAL_SITUATION_LOG" && table.Rows.Count == 1);
        Assert.Single(context.ExecutedCommands);
        Assert.Equal("EXISTING-KEY-2", context.ExecutedCommands[0].Parameters["@Key"]);
    }

    private static FinancialSituationWritePlan CreateWritePlan(IReadOnlyList<FinancialSituationWritePlanRow> rows)
        => new(
            "ACCOUNTING_FINANCIAL_SITUATION",
            DryRun: false,
            "Legacy",
            rows);

    private static ImportRequest CreateMssqlRequest()
        => new(
            "input.xlsx",
            "財1-6-113年度查核(已更新至115年3月)",
            DryRun: false,
            OutputFormat: "json",
            SourceManifestPath: null,
            Target: ReportPersistenceTarget.Mssql,
            OutputPath: null);

    private sealed class RecordingDbContextFactory(RecordingDbContext context) : IAccountingDbContextFactory
    {
        public IAccountingDbContext Create() => context;
    }

    private sealed class RecordingDbContext : IAccountingDbContext
    {
        private readonly RecordingDbConnection _connection;
        private readonly RecordingDbTransaction _transaction;

        public RecordingDbContext()
        {
            _connection = new RecordingDbConnection(this);
            _transaction = new RecordingDbTransaction(_connection);
        }

        public IDbConnection Connection => _connection;

        public IDbTransaction Transaction => _transaction;

        public List<DataTable> BulkTables { get; } = [];

        public List<ExecutedCommand> ExecutedCommands { get; } = [];

        public bool Committed { get; private set; }

        public void BulkInsert(DataTable table)
        {
            BulkTables.Add(table);
        }

        public void Commit()
        {
            Committed = true;
        }

        public void Dispose()
        {
        }
    }

    private sealed class RecordingSysSequenceService(IReadOnlyList<string> keys) : ISysSequenceService
    {
        public List<(string SeqId, int Count)> Requests { get; } = [];

        public string[] GetsysKey(IAccountingDbContext context, string seqId, int count)
        {
            Requests.Add((seqId, count));
            return keys.Take(count).ToArray();
        }
    }

    private sealed class StubFinancialSituationQueryService(params FinancialSituationExistingRecord[] existingRows) : IFinancialSituationQueryService
    {
        private readonly Dictionary<(int Year, string UniversityKey, string AuditRange, string Situation), FinancialSituationExistingRecord> _rows =
            existingRows.ToDictionary(
                static row => (row.Year, row.UniversityKey, row.AuditRange, row.Situation),
                static row => row);

        public FinancialSituationExistingRecord? Find(
            IAccountingDbContext context,
            int year,
            string universityKey,
            string auditRange,
            string situation)
            => _rows.GetValueOrDefault((year, universityKey, auditRange, situation));
    }

    private sealed record ExecutedCommand(string CommandText, IReadOnlyDictionary<string, object?> Parameters);

    private sealed class RecordingDbConnection(RecordingDbContext owner) : DbConnection
    {
        public override string? ConnectionString { get; set; } = string.Empty;

        public override string Database => "Recording";

        public override string DataSource => "Recording";

        public override string ServerVersion => "1.0";

        public override ConnectionState State => ConnectionState.Open;

        public override void ChangeDatabase(string databaseName)
        {
        }

        public override void Close()
        {
        }

        public override void Open()
        {
        }

        protected override DbTransaction BeginDbTransaction(IsolationLevel isolationLevel) => new RecordingDbTransaction(this);

        protected override DbCommand CreateDbCommand() => new RecordingDbCommand(owner, this);
    }

    private sealed class RecordingDbTransaction(DbConnection connection) : DbTransaction
    {
        public override IsolationLevel IsolationLevel => IsolationLevel.ReadCommitted;

        protected override DbConnection DbConnection => connection;

        public override void Commit()
        {
        }

        public override void Rollback()
        {
        }
    }

    private sealed class RecordingDbCommand(RecordingDbContext owner, DbConnection connection) : DbCommand
    {
        private readonly RecordingDbParameterCollection _parameters = new();

        public override string? CommandText { get; set; } = string.Empty;

        public override int CommandTimeout { get; set; }

        public override CommandType CommandType { get; set; } = CommandType.Text;

        public override bool DesignTimeVisible { get; set; }

        public override UpdateRowSource UpdatedRowSource { get; set; }

        protected override DbConnection? DbConnection { get; set; } = connection;

        protected override DbParameterCollection DbParameterCollection => _parameters;

        protected override DbTransaction? DbTransaction { get; set; }

        public override void Cancel()
        {
        }

        public override int ExecuteNonQuery()
        {
            owner.ExecutedCommands.Add(new ExecutedCommand(
                CommandText,
                _parameters.Cast<DbParameter>().ToDictionary(static parameter => parameter.ParameterName, static parameter => parameter.Value)));
            return 1;
        }

        public override object? ExecuteScalar() => null;

        public override void Prepare()
        {
        }

        protected override DbParameter CreateDbParameter() => new RecordingDbParameter();

        protected override DbDataReader ExecuteDbDataReader(CommandBehavior behavior) => throw new NotSupportedException();
    }

    private sealed class RecordingDbParameterCollection : DbParameterCollection
    {
        private readonly List<DbParameter> _parameters = [];

        public override int Count => _parameters.Count;

        public override object SyncRoot => ((ICollection)_parameters).SyncRoot;

        public override int Add(object value)
        {
            _parameters.Add((DbParameter)value);
            return _parameters.Count - 1;
        }

        public override void AddRange(Array values)
        {
            foreach (var value in values)
            {
                Add(value!);
            }
        }

        public override void Clear() => _parameters.Clear();

        public override bool Contains(object value) => _parameters.Contains((DbParameter)value);

        public override bool Contains(string value) => _parameters.Any(parameter => parameter.ParameterName == value);

        public override void CopyTo(Array array, int index) => _parameters.ToArray().CopyTo(array, index);

        public override IEnumerator GetEnumerator() => _parameters.GetEnumerator();

        public override int IndexOf(object value) => _parameters.IndexOf((DbParameter)value);

        public override int IndexOf(string parameterName) => _parameters.FindIndex(parameter => parameter.ParameterName == parameterName);

        public override void Insert(int index, object value) => _parameters.Insert(index, (DbParameter)value);

        public override void Remove(object value) => _parameters.Remove((DbParameter)value);

        public override void RemoveAt(int index) => _parameters.RemoveAt(index);

        public override void RemoveAt(string parameterName)
        {
            var index = IndexOf(parameterName);
            if (index >= 0)
            {
                RemoveAt(index);
            }
        }

        protected override DbParameter GetParameter(int index) => _parameters[index];

        protected override DbParameter GetParameter(string parameterName) => _parameters[IndexOf(parameterName)];

        protected override void SetParameter(int index, DbParameter value) => _parameters[index] = value;

        protected override void SetParameter(string parameterName, DbParameter value)
        {
            var index = IndexOf(parameterName);
            if (index >= 0)
            {
                _parameters[index] = value;
                return;
            }

            _parameters.Add(value);
        }
    }

    private sealed class RecordingDbParameter : DbParameter
    {
        public override DbType DbType { get; set; }

        public override ParameterDirection Direction { get; set; } = ParameterDirection.Input;

        public override bool IsNullable { get; set; }

        public override string? ParameterName { get; set; } = string.Empty;

        public override string? SourceColumn { get; set; } = string.Empty;

        public override object? Value { get; set; }

        public override bool SourceColumnNullMapping { get; set; }

        public override int Size { get; set; }

        public override void ResetDbType()
        {
        }
    }
}

#pragma warning restore CS8604
#pragma warning restore CS8764
