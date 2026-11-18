using IP.Verification.Infrastructure;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Sql.Tests;

public sealed class SourceChangeReceiptMigrationTests
{
    private static IsolatedSqlDatabase Database() => new(
        Environment.GetEnvironmentVariable("VERIFICATION_SQL_CONNECTION") ?? "",
        Environment.GetEnvironmentVariable("VERIFICATION_SQL_MACHINE") ?? "");

    [Fact]
    public async Task Source_batch_is_unique_and_each_pair_references_an_existing_check()
    {
        var db = Database(); await new SchemaMigrator(db).ApplyAsync();
        await using var c = await db.OpenAsync();
        Assert.Equal(15, await Scalar(c, "SELECT MAX(Version) FROM verification.SchemaMigration"));
        await using var t = (SqlTransaction)await c.BeginTransactionAsync();
        var period = "source-" + Guid.NewGuid().ToString("N");
        var receipt = Guid.NewGuid();
        try
        {
            await Execute(c, t, "INSERT verification.SchoolVerification(PeriodId,SchoolId) VALUES(@period,'s1'); INSERT verification.ReportCheck(PeriodId,SchoolId,CheckId,ReportId,DataRevision) VALUES(@period,'s1','r1','r1',N'old'),(@period,'s1','r2','r2',N'old')", period, receipt);
            await Execute(c, t, "INSERT verification.SourceChangeReceipt(ReceiptId,SourceSystem,SourceBatchId,PayloadHash,SourceEvidenceHash,ExpectedPairCount,AppliedAtUtc) VALUES(@receipt,N'source-a',N'batch-1',0x01,0x02,2,SYSUTCDATETIME())", period, receipt);
            const string pair = "INSERT verification.SourceChangePair(ReceiptId,PeriodId,SchoolId,CheckId,PreviousDataRevision,NewDataRevision,BeforeCheckVersion,AfterCheckVersion,BeforeRequirementRevision,AfterRequirementRevision) VALUES(@receipt,@period,@school,'r1',N'old',N'new',0x0000000000000001,0x0000000000000002,1,2)";
            await Execute(c, t, pair.Replace("@school", "'s1'"), period, receipt);
            await Execute(c, t, "INSERT verification.SourceChangePair(ReceiptId,PeriodId,SchoolId,CheckId,PreviousDataRevision,NewDataRevision,BeforeCheckVersion,AfterCheckVersion,BeforeRequirementRevision,AfterRequirementRevision) VALUES(@receipt,@period,'s1','r2',N'old',N'OLD',0x0000000000000001,0x0000000000000002,1,2)", period, receipt);
            Assert.Equal(2, await Scalar(c, "SELECT COUNT(*) FROM verification.SourceChangePair WHERE ReceiptId=@receipt", t, period, receipt));
            Assert.Equal(2627, (await Assert.ThrowsAsync<SqlException>(() => Execute(c, t,
                "INSERT verification.SourceChangeReceipt(ReceiptId,SourceSystem,SourceBatchId,PayloadHash,SourceEvidenceHash,ExpectedPairCount,AppliedAtUtc) VALUES(NEWID(),N'source-a',N'batch-1',0x03,0x02,1,SYSUTCDATETIME())", period, receipt))).Number);
            Assert.Equal(547, (await Assert.ThrowsAsync<SqlException>(() => Execute(c, t,
                pair.Replace("@school", "'missing'"), period, receipt))).Number);
            Assert.Equal(2, await Scalar(c, "SELECT COUNT(*) FROM verification.SourceChangePair WHERE ReceiptId=@receipt", t, period, receipt));
        }
        finally { await t.RollbackAsync(); }
    }

    [Fact]
    public async Task Nonempty_source_receipt_blocks_empty_schema_rollback_and_cleanup_restores_it()
    {
        var db = Database(); var migrator = new SchemaMigrator(db); await migrator.ApplyAsync();
        await using var c = await db.OpenAsync(); var receipt = Guid.NewGuid();
        try
        {
            using (var cmd = new SqlCommand("INSERT verification.SourceChangeReceipt(ReceiptId,SourceSystem,SourceBatchId,PayloadHash,SourceEvidenceHash,ExpectedPairCount,AppliedAtUtc) VALUES(@receipt,N'source-a',N'batch-rollback',0x01,0x02,1,SYSUTCDATETIME())", c))
            { cmd.Parameters.AddWithValue("@receipt", receipt); await cmd.ExecuteNonQueryAsync(); }
            await Assert.ThrowsAsync<InvalidOperationException>(() => migrator.RevertEmptyAsync());
            Assert.Equal(15, await Scalar(c, "SELECT MAX(Version) FROM verification.SchemaMigration"));
            Assert.Equal(1, await Scalar(c, "SELECT COUNT(*) FROM verification.SourceChangeReceipt WHERE ReceiptId=@receipt", null, null, receipt));
        }
        finally
        {
            using var cmd = new SqlCommand("DELETE verification.SourceChangeReceipt WHERE ReceiptId=@receipt", c);
            cmd.Parameters.AddWithValue("@receipt", receipt); await cmd.ExecuteNonQueryAsync();
        }
        await migrator.RevertEmptyAsync();
        await migrator.ApplyAsync();
        Assert.Equal(15, await Scalar(c, "SELECT MAX(Version) FROM verification.SchemaMigration"));
    }

    private static async Task<int> Scalar(SqlConnection c, string sql, SqlTransaction? t = null,
        string? period = null, Guid? receipt = null)
    {
        using var cmd = new SqlCommand(sql, c, t);
        if (period is not null) cmd.Parameters.AddWithValue("@period", period);
        if (receipt is not null) cmd.Parameters.AddWithValue("@receipt", receipt.Value);
        return (int)(await cmd.ExecuteScalarAsync())!;
    }

    private static async Task Execute(SqlConnection c, SqlTransaction t, string sql, string period, Guid receipt)
    {
        using var cmd = new SqlCommand(sql, c, t);
        cmd.Parameters.AddWithValue("@period", period); cmd.Parameters.AddWithValue("@receipt", receipt);
        await cmd.ExecuteNonQueryAsync();
    }
}
