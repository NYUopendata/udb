using Microsoft.Data.SqlClient;
using IP.Verification.Infrastructure;

namespace IP.Verification.Sql.Tests;

public sealed class UnlockGrantMigrationTests
{
    [Fact]
    public async Task V12_grant_is_scoped_to_first_stage_school_and_optional_exact_check()
    {
        var db = new IsolatedSqlDatabase(Environment.GetEnvironmentVariable("VERIFICATION_SQL_CONNECTION") ?? "",
            Environment.GetEnvironmentVariable("VERIFICATION_SQL_MACHINE") ?? "");
        await new SchemaMigrator(db).ApplyAsync();
        await using var c = await db.OpenAsync();
        using (var version = new SqlCommand("SELECT COUNT(*) FROM verification.SchemaMigration WHERE Version=12", c))
            Assert.Equal(1, (int)(await version.ExecuteScalarAsync())!);
        await using var t = (SqlTransaction)await c.BeginTransactionAsync();
        var period = "grant-" + Guid.NewGuid().ToString("N");
        async Task Execute(string sql)
        {
            using var cmd = new SqlCommand(sql, c, t);
            cmd.Parameters.AddWithValue("@period", period);
            await cmd.ExecuteNonQueryAsync();
        }
        const string seed = """
            INSERT verification.VerificationStage(PeriodId,Stage,OpenTimeUtc,CloseTimeUtc)
                VALUES(@period,'first',DATEADD(day,-1,SYSUTCDATETIME()),DATEADD(day,1,SYSUTCDATETIME()));
            INSERT verification.SchoolVerification(PeriodId,SchoolId,HasSubmittedSignature)
                VALUES(@period,'s1',1),(@period,'s2',1);
            INSERT verification.ReportCheck(PeriodId,SchoolId,CheckId,ReportId,DataRevision)
                VALUES(@period,'s1','r1','r1',N'd1'),(@period,'s2','r2','r2',N'd2');
            """;
        const string insert = """
            INSERT verification.UnlockGrant(PeriodId,SchoolId,GrantId,Stage,Scope,CheckId,Reason,
                CreatedRequirementRevision,ActorIssuer,ActorSubject,LegacyUserKey,CreatedAtUtc)
            VALUES(@period,'s1',NEWID(),'first',@scope,@check,N'核准重新檢核',4,N'fixture',NEWID(),N'admin',SYSUTCDATETIME())
            """;
        async Task Insert(string scope, string? check, int? error = null)
        {
            using var cmd = new SqlCommand(insert, c, t);
            cmd.Parameters.AddWithValue("@period", period);
            cmd.Parameters.AddWithValue("@scope", scope);
            cmd.Parameters.AddWithValue("@check", (object?)check ?? DBNull.Value);
            if (error is null) Assert.Equal(1, await cmd.ExecuteNonQueryAsync());
            else Assert.Equal(error, (await Assert.ThrowsAsync<SqlException>(() => cmd.ExecuteNonQueryAsync())).Number);
        }
        try
        {
            await Execute(seed);
            await Insert("REPORT_CHECK", "r1");
            await Insert("SCHOOL_PERIOD", null);
            await Insert("REPORT_CHECK", null, 547);
            await Insert("SCHOOL_PERIOD", "r1", 547);
            await Insert("REPORT_CHECK", "r2", 547);
            await Insert("OTHER", "r1", 547);
            using var read = new SqlCommand("SELECT COUNT(*) FROM verification.UnlockGrant WHERE PeriodId=@period", c, t);
            read.Parameters.AddWithValue("@period", period);
            Assert.Equal(2, (int)(await read.ExecuteScalarAsync())!);
        }
        finally { await t.RollbackAsync(); }
    }
}
