using System.Data;
using System.Text.Json;
using Dapper;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.Student;
using IPWeb.ReportImport.Cli.Accounting;
using IPWeb.ReportImport.Cli.Infrastructure.Batch;
using IPWeb.ReportImport.Cli.Infrastructure.Database;
using IPWeb.ReportImport.Cli.Student;

namespace IPWeb.ReportImport.Cli.Infrastructure.Persistence;

public sealed class JsonSirdInternationalUniversityCollaborationPersistence : ISirdInternationalUniversityCollaborationPersistence
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web) { WriteIndented = true };

    public SirdInternationalUniversityCooperationPersistenceResult Commit(
        SirdInternationalUniversityCollaborationWritePlan writePlan, SirdInternationalUniversityCooperationImportRequest request)
    {
        var outputPath = request.OutputPath;
        if (string.IsNullOrWhiteSpace(outputPath)) throw new InvalidOperationException("OutputPath is required for JSON persistence.");
        var result = new SirdInternationalUniversityCooperationPersistenceResult("json", writePlan.TableName, writePlan.Rows.Count, writePlan.Rows.Count, outputPath, false);
        var directory = Path.GetDirectoryName(outputPath);
        if (!string.IsNullOrWhiteSpace(directory)) Directory.CreateDirectory(directory);
        File.WriteAllText(outputPath, JsonSerializer.Serialize(new SirdInternationalUniversityCollaborationJsonArtifact(
            "ipweb.student.student-sird-international-university-collaboration.persistence-artifact.v1", result, writePlan), JsonOptions));
        return result;
    }
}

public sealed class SqlSirdInternationalUniversityCollaborationPersistence(
    IAccountingDbContextFactory contextFactory,
    ISysSequenceService sysSequenceService,
    Func<DateTime>? clock = null,
    IReportBatchService? batch = null) : ISirdInternationalUniversityCollaborationPersistence
{
    private readonly Func<DateTime> _clock = clock ?? (() => DateTime.Now);

    public SirdInternationalUniversityCooperationPersistenceResult Commit(
        SirdInternationalUniversityCollaborationWritePlan writePlan, SirdInternationalUniversityCooperationImportRequest request)
    {
        if (writePlan.TableName != SirdInternationalUniversityCollaborationImporter.TableName)
            throw new InvalidOperationException($"Unexpected table '{writePlan.TableName}'.");
        using var context = contextFactory.Create();
        RejectNullsForNotNullColumns(context, writePlan);
        // 表冊批次：年度型（學期 NULL），配號前確認單一學年與單一來源。
        var batchStart = ReportBatchScope.Prepare(batch, context, writePlan.TableName, writePlan.Rows.Count,
            writePlan.Rows.Select(r => (r.Year, (int?)null)), writePlan.Rows.Select(r => r.DataSource), request.SourceManifestPath);
        var keys = sysSequenceService.GetsysKey(context, "SEQ_RPT", writePlan.Rows.Count);
        if (keys.Length != writePlan.Rows.Count) throw new InvalidOperationException("SEQ_RPT returned an unexpected key count.");
        var rptSeqOffset = context.Connection.ExecuteScalar<int>(
            $"SELECT ISNULL(MAX([RPT_SEQ]), -1) + 1 FROM [dbo].[{writePlan.TableName}]", transaction: context.Transaction);
        var trxDate = _clock().ToString("yyyy/MM/dd HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture);
        using var table = CreateTable(writePlan, keys, rptSeqOffset, trxDate);
        var handle = ReportBatchScope.Begin(batch, context, batchStart, table);
        context.BulkInsert(table);
        ReportBatchScope.Complete(batch, context, handle, writePlan.Rows.Count);
        context.Commit();
        return new("mssql", writePlan.TableName, writePlan.Rows.Count, writePlan.Rows.Count, null, true);
    }

    /// <summary>D12：空白為 null；欄位不允許 NULL 時於配號前拒絕，不補預設值。</summary>
    private static void RejectNullsForNotNullColumns(IAccountingDbContext context, SirdInternationalUniversityCollaborationWritePlan plan)
    {
        if (plan.Rows.All(r => r.Count is not null && r.Nt is not null)) return;
        var nullable = context.Connection.Query<(string Name, bool IsNullable)>(
            "SELECT name, is_nullable FROM sys.columns WHERE object_id = OBJECT_ID(@T) AND name IN ('COUNT','NT')",
            new { T = "dbo." + plan.TableName }, context.Transaction).ToDictionary(x => x.Name, x => x.IsNullable, StringComparer.OrdinalIgnoreCase);
        var issues = NullIssues(plan, nullable);
        if (issues.Count > 0) throw new AccountingImportException(issues);
    }

    /// <summary>依欄位可否為 NULL 列出違規列；缺欄資訊視為不允許 NULL。</summary>
    public static IReadOnlyList<ValidationIssue> NullIssues(SirdInternationalUniversityCollaborationWritePlan plan, IReadOnlyDictionary<string, bool> nullable)
    {
        var issues = new List<ValidationIssue>();
        if (!nullable.GetValueOrDefault("COUNT"))
            issues.AddRange(plan.Rows.Where(r => r.Count is null).Select(r => new ValidationIssue("NullNotAllowedByTable",
                $"COUNT 為空白（{r.CollaborationItem}），但 {plan.TableName}.COUNT 不允許 NULL。", r.SourceRowNumber, "COUNT")));
        if (!nullable.GetValueOrDefault("NT"))
            issues.AddRange(plan.Rows.Where(r => r.Nt is null).Select(r => new ValidationIssue("NullNotAllowedByTable",
                $"金額為空白，但 {plan.TableName}.NT 不允許 NULL。", r.SourceRowNumber, "NT")));
        return issues;
    }

    private static DataTable CreateTable(SirdInternationalUniversityCollaborationWritePlan plan, string[] keys, int rptSeqOffset, string trxDate)
    {
        var t = new DataTable("dbo." + plan.TableName);
        t.Columns.Add("RPT_SEQ", typeof(int)); t.Columns.Add("COLLABORATION_KEY", typeof(string)); t.Columns.Add("COLLABORATION_SERIAL_KEY", typeof(int));
        t.Columns.Add("YEAR", typeof(int)); t.Columns.Add("DATA_SOURCE", typeof(string)); t.Columns.Add("UNIVERSITY_KEY", typeof(string));
        t.Columns.Add("NATION_ID", typeof(string)); t.Columns.Add("COLLABORATION_ITEM", typeof(string)); t.Columns.Add("COUNT", typeof(int));
        t.Columns.Add("NT", typeof(string)); t.Columns.Add("HAVE_DATA", typeof(string)); t.Columns.Add("ACTIVE", typeof(string));
        t.Columns.Add("TRX_DATE", typeof(string)); t.Columns.Add("TRX_USER_KEY", typeof(string)); t.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
        for (var i = 0; i < plan.Rows.Count; i++)
        {
            var r = plan.Rows[i];
            t.Rows.Add(checked(r.RptSeq + rptSeqOffset), keys[i], 1, r.Year, r.DataSource, r.UniversityKey, r.NationId, r.CollaborationItem,
                (object?)r.Count ?? DBNull.Value, (object?)r.Nt ?? DBNull.Value, "Y", "N", trxDate, "Robot", 1);
        }
        return t;
    }
}
