using System.Data;
using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Cli.Queries;
using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

public sealed class SqlFinancialSituationPersistence(
    IAccountingDbContextFactory contextFactory,
    ISysSequenceService sysSequenceService,
    IFinancialSituationQueryService queryService,
    Func<DateTime>? clock = null) : IFinancialSituationPersistence
{
    private readonly Func<DateTime> _clock = clock ?? (() => DateTime.Now);

    public FinancialSituationPersistenceResult Commit(FinancialSituationWritePlan writePlan, ImportRequest request)
    {
        using var context = contextFactory.Create();
        var trxDateText = _clock().ToString("yyyy/MM/dd HH:mm:ss");
        var insertRows = new List<FinancialSituationWritePlanRow>();
        var updateGroups = new List<(string? Result, string? Comment, IReadOnlyList<FinancialSituationExistingRecord> Existing)>();

        // 決策鍵：(YEAR, UNIVERSITY_KEY)，每個學校只查一次 DB
        foreach (var schoolGroup in writePlan.Rows.GroupBy(r => (r.Year, r.UniversityKey)))
        {
            var existing = queryService.FindByYearAndUniversity(context, schoolGroup.Key.Year, schoolGroup.Key.UniversityKey);
            if (existing.Count > 0)
            {
                // UPDATE 模式：從 incoming data 取 RESULT/COMMENT，更新 DB 所有既有列
                var first = schoolGroup.First();
                updateGroups.Add((first.Result, first.Comment, existing));
            }
            else
            {
                // INSERT 模式：學校無既有資料
                insertRows.AddRange(schoolGroup);
            }
        }

        if (insertRows.Count > 0)
        {
            var keys = sysSequenceService.GetsysKey(context, "SEQ_RPT", insertRows.Count);
            var insertModels = insertRows.Select((row, index) => new FinancialSituationDataModel(
                RPT_SEQ: row.RptSeq,
                FINANCIAL_SITUATION_KEY: keys[index],
                FINANCIAL_SITUATION_SERIAL_KEY: row.FinancialSituationSerialKey,
                YEAR: row.Year,
                DATA_SOURCE: row.DataSource,
                UNIVERSITY_KEY: row.UniversityKey,
                AUDIT_RANGE: row.AuditRange,
                SITUATION: row.Situation,
                FACTOR: row.Factor,
                COUNT: row.Count,
                RESULT: row.Result,
                COMMENT: row.Comment,
                HAVE_DATA: row.HaveData,
                ACTIVE: row.Active,
                TRX_DATE: trxDateText,
                TRX_USER_KEY: row.TransactionUserKey,
                TRX_USER_SERIAL_KEY: row.TransactionUserSerialKey));

            context.BulkInsert(FinancialSituationDataTable.Create(insertModels));
        }

        if (updateGroups.Count > 0)
        {
            var allExisting = updateGroups.SelectMany(g => g.Existing).ToArray();
            context.BulkInsert(FinancialSituationLogDataTable.Create(
                allExisting.Select(e => ToLogDataModel(e, trxDateText))));

            foreach (var (result, comment, existingList) in updateGroups)
                foreach (var existing in existingList)
                    ExecuteUpdate(context, result, comment, existing, trxDateText);
        }

        context.Commit();

        return new FinancialSituationPersistenceResult(
            "mssql",
            writePlan.TableName,
            writePlan.Rows.Count,
            writePlan.Rows.Count,
            null,
            true,
            InsertedRowCount: insertRows.Count,
            UpdatedRowCount: updateGroups.Sum(g => g.Existing.Count));
    }

    private static FinancialSituationLogDataModel ToLogDataModel(FinancialSituationExistingRecord existing, string logDate)
        => new(
            existing.RptSeq,
            existing.FinancialSituationKey,
            existing.SerialKey,
            existing.Year,
            existing.DataSource,
            existing.UniversityKey,
            existing.AuditRange,
            existing.Situation,
            existing.Factor,
            existing.Count,
            existing.Result,
            existing.Comment,
            existing.HaveData,
            existing.Active,
            existing.TrxDate,
            existing.TrxUserKey,
            existing.TrxUserSerialKey,
            logDate);

    private static void ExecuteUpdate(
        IAccountingDbContext context,
        string? result,
        string? comment,
        FinancialSituationExistingRecord existing,
        string trxDateText)
    {
        using var command = context.Connection.CreateCommand();
        command.Transaction = context.Transaction;
        command.CommandText = """
            UPDATE dbo.ACCOUNTING_FINANCIAL_SITUATION
            SET RESULT = @Result,
                COMMENT = @Comment,
                FINANCIAL_SITUATION_SERIAL_KEY = @SerialKey,
                TRX_DATE = @TrxDate
            WHERE FINANCIAL_SITUATION_KEY = @Key
              AND FINANCIAL_SITUATION_SERIAL_KEY = @ExistingSerialKey;
            """;

        AddParameter(command, "@Result", result);
        AddParameter(command, "@Comment", comment);
        AddParameter(command, "@SerialKey", existing.SerialKey + 1);
        AddParameter(command, "@TrxDate", trxDateText);
        AddParameter(command, "@Key", existing.FinancialSituationKey);
        AddParameter(command, "@ExistingSerialKey", existing.SerialKey);

        var rowsAffected = command.ExecuteNonQuery();
        if (rowsAffected != 1)
            throw new InvalidOperationException(
                $"Expected exactly one ACCOUNTING_FINANCIAL_SITUATION row to update for key '{existing.FinancialSituationKey}', actual: {rowsAffected}.");
    }

    private static void AddParameter(IDbCommand command, string name, object? value)
    {
        var parameter = command.CreateParameter();
        parameter.ParameterName = name;
        parameter.Value = value ?? DBNull.Value;
        command.Parameters.Add(parameter);
    }
}
