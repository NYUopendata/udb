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
        var updateRows = new List<(FinancialSituationWritePlanRow Row, FinancialSituationExistingRecord Existing)>();

        // 以 (YEAR, UNIVERSITY_KEY) 為存在性判斷鍵，每個學校只查一次 DB
        var existingBySchool = writePlan.Rows
            .GroupBy(r => (r.Year, r.UniversityKey))
            .ToDictionary(
                g => g.Key,
                g => queryService.FindByYearAndUniversity(context, g.Key.Year, g.Key.UniversityKey)
                    .ToDictionary(e => (e.AuditRange, e.Situation)));

        foreach (var row in writePlan.Rows)
        {
            var schoolMap = existingBySchool[(row.Year, row.UniversityKey)];
            if (schoolMap.Count > 0)
            {
                // 學校有既有資料 → UPDATE 模式：找到對應 row 才 UPDATE，找不到則跳過
                if (schoolMap.TryGetValue((row.AuditRange, row.Situation), out var existing))
                    updateRows.Add((row, existing));
            }
            else
            {
                // 學校無既有資料 → INSERT 模式
                insertRows.Add(row);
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

        if (updateRows.Count > 0)
        {
            var logRows = updateRows.Select(update => ToLogDataModel(update.Existing, trxDateText)).ToArray();
            context.BulkInsert(FinancialSituationLogDataTable.Create(logRows));

            foreach (var (row, existing) in updateRows)
            {
                ExecuteUpdate(context, row, existing, trxDateText);
            }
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
            UpdatedRowCount: updateRows.Count);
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
        FinancialSituationWritePlanRow row,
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

        AddParameter(command, "@Result", row.Result);
        AddParameter(command, "@Comment", row.Comment);
        AddParameter(command, "@SerialKey", existing.SerialKey + 1);
        AddParameter(command, "@TrxDate", trxDateText);
        AddParameter(command, "@Key", existing.FinancialSituationKey);
        AddParameter(command, "@ExistingSerialKey", existing.SerialKey);

        var rowsAffected = command.ExecuteNonQuery();
        if (rowsAffected != 1)
        {
            throw new InvalidOperationException(
                $"Expected exactly one ACCOUNTING_FINANCIAL_SITUATION row to update for key '{existing.FinancialSituationKey}', actual: {rowsAffected}.");
        }
    }

    private static void AddParameter(IDbCommand command, string name, object? value)
    {
        var parameter = command.CreateParameter();
        parameter.ParameterName = name;
        parameter.Value = value ?? DBNull.Value;
        command.Parameters.Add(parameter);
    }
}
