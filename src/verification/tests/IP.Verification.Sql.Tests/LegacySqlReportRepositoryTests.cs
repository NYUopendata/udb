using System.Data;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using IP.Verification.Contracts;
using IP.Verification.Infrastructure;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Sql.Tests;

public sealed class LegacySqlReportRepositoryTests
{
    private static readonly VerificationActor Actor = new("fixture-issuer", Guid.Parse("11111111-1111-4111-8111-111111111111"), "WI06");

    [Fact]
    public void Guard_rejects_a_reference_database_before_connecting()
    {
        var error = Assert.Throws<InvalidOperationException>(() => new LegacyEnhancedSqlDatabase(
            "Server=127.0.0.1,14339;Database=VerificationLegacyReference;User ID=verification_migration;Password=secret-sentinel",
            "fixture-machine"));
        Assert.DoesNotContain("secret-sentinel", error.Message);
    }

    [Fact]
    public async Task Response_writes_legacy_row_and_extension_journals_in_one_transaction()
    {
        await using var fixture = await Fixture.CreateAsync(seedSequence: true);
        var comment = new string('甲', 201);
        var result = await fixture.RespondAsync(comment);
        var old = await fixture.RowAsync("""
            SELECT r.AUDIT_RESULT_KEY,r.COMMENT,r.UNIVERSITY_KEY,r.ACTIVE,h.FullComment,
                c.State,c.ResponseRevision,s.RequirementRevision,q.NOW_VALUE
            FROM dbo.QA_OPENDATA_STAT_AUDIT_RESULT r
            JOIN verification_ext.ResponseHistory h ON h.LegacyResultSeq=r.RPT_SEQ
            JOIN verification_ext.CheckCurrent c ON c.PeriodId=h.PeriodId AND c.SchoolId=h.SchoolId AND c.CheckId=h.CheckId
            JOIN verification_ext.SchoolState s ON s.PeriodId=c.PeriodId AND s.SchoolId=c.SchoolId
            JOIN dbo.SYS_SEQ q ON q.ID='SEQ_RPT'
            WHERE h.PeriodId=@period AND h.SchoolId=@school AND h.CheckId='r1'
            """);
        var auditCount = await fixture.CountAsync("verification_ext.AuditEvent");
        var receiptCount = await fixture.CountAsync("verification_ext.IdempotencyRecord");
        Assert.Equal(ResponseWriteStatus.Committed, result.Status);
        Assert.Equal("000000002711", old[0]);
        Assert.Equal(DBNull.Value, old[1]);
        Assert.Equal(fixture.SchoolKey, old[2]);
        Assert.Equal("Y", old[3]);
        Assert.Equal(comment, old[4]);
        Assert.Equal("COMPLETED", old[5]);
        Assert.Equal(1L, old[6]);
        Assert.Equal(2L, old[7]);
        Assert.Equal(10001L, old[8]);
        Assert.Equal(1, auditCount);
        Assert.Equal(1, receiptCount);
    }

    [Fact]
    public async Task Missing_legacy_sequence_leaves_no_response_or_journal()
    {
        await using var fixture = await Fixture.CreateAsync(seedSequence: false);
        var error = await Record.ExceptionAsync(() => fixture.RespondAsync("已檢核"));
        var oldCount = await fixture.CountAsync("dbo.QA_OPENDATA_STAT_AUDIT_RESULT");
        var historyCount = await fixture.CountAsync("verification_ext.ResponseHistory");
        var auditCount = await fixture.CountAsync("verification_ext.AuditEvent");
        var receiptCount = await fixture.CountAsync("verification_ext.IdempotencyRecord");
        Assert.Equal("Legacy SEQ_RPT is missing or exhausted.", Assert.IsType<InvalidOperationException>(error).Message);
        Assert.Equal(0, oldCount);
        Assert.Equal(0, historyCount);
        Assert.Equal(0, auditCount);
        Assert.Equal(0, receiptCount);
    }

    [Fact]
    public async Task Same_request_id_replays_without_a_second_legacy_result()
    {
        await using var fixture = await Fixture.CreateAsync(seedSequence: true);
        var requestId = Guid.NewGuid();
        var first = await fixture.RespondAsync("已檢核", requestId);
        var retry = await fixture.RespondAsync("已檢核", requestId);
        var oldCount = await fixture.CountAsync("dbo.QA_OPENDATA_STAT_AUDIT_RESULT");
        var historyCount = await fixture.CountAsync("verification_ext.ResponseHistory");
        Assert.Equal(ResponseWriteStatus.Committed, first.Status);
        Assert.Equal(ResponseWriteStatus.Replayed, retry.Status);
        Assert.Equal(first.Response, retry.Response);
        Assert.Equal(1, oldCount);
        Assert.Equal(1, historyCount);
    }

    [Fact]
    public async Task Early_close_rejects_new_response_before_old_result_is_allocated()
    {
        await using var fixture = await Fixture.CreateAsync(seedSequence: true);
        await fixture.CloseWindowAsync();
        var result = await fixture.RespondAsync("已檢核");
        var oldCount = await fixture.CountAsync("dbo.QA_OPENDATA_STAT_AUDIT_RESULT");
        var auditCount = await fixture.CountAsync("verification_ext.AuditEvent");
        Assert.Equal(ResponseWriteStatus.PeriodClosed, result.Status);
        Assert.Equal(0, oldCount);
        Assert.Equal(0, auditCount);
    }

    [Fact]
    public async Task Revised_response_preserves_old_history_and_one_current_legacy_result()
    {
        await using var fixture = await Fixture.CreateAsync(seedSequence: true);
        var first = await fixture.RespondAsync("初次回報");
        var nextVersion = await fixture.CurrentETagAsync();
        var second = await fixture.RespondAsync("修訂回報", etag: nextVersion);
        var oldCount = await fixture.CountAsync("dbo.QA_OPENDATA_STAT_AUDIT_RESULT");
        var activeCount = await fixture.CountActiveLegacyResultsAsync(true);
        var inactiveCount = await fixture.CountActiveLegacyResultsAsync(false);
        var historyCount = await fixture.CountAsync("verification_ext.ResponseHistory");
        var current = await fixture.RowAsync("""
            SELECT c.State,c.ResponseRevision,c.CurrentHistoryRevision,s.RequirementRevision,r.COMMENT,r.ACTIVE
            FROM verification_ext.CheckCurrent c
            JOIN verification_ext.SchoolState s ON s.PeriodId=c.PeriodId AND s.SchoolId=c.SchoolId
            JOIN dbo.QA_OPENDATA_STAT_AUDIT_RESULT r ON r.RPT_SEQ=c.CurrentResultSeq
            WHERE c.PeriodId=@period AND c.SchoolId=@school AND c.CheckId='r1'
            """);
        Assert.Equal(ResponseWriteStatus.Committed, first.Status);
        Assert.Equal(ResponseWriteStatus.Committed, second.Status);
        Assert.Equal(2, oldCount);
        Assert.Equal(1, activeCount);
        Assert.Equal(1, inactiveCount);
        Assert.Equal(2, historyCount);
        Assert.Equal("COMPLETED", current[0]);
        Assert.Equal(2L, current[1]);
        Assert.Equal(2L, current[2]);
        Assert.Equal(3L, current[3]);
        Assert.Equal("修訂回報", current[4]);
        Assert.Equal("Y", current[5]);
    }

    [Fact]
    public async Task Failed_revision_can_roll_back_to_the_previous_completed_result()
    {
        await using var fixture = await Fixture.CreateAsync(seedSequence: true);
        await fixture.RespondAsync("原回報");
        var nextVersion = await fixture.CurrentETagAsync();
        fixture.SaveBeforeReplacement();
        await fixture.RemoveSequenceAsync();
        var error = await Record.ExceptionAsync(() => fixture.RespondAsync("新回報", etag: nextVersion));
        fixture.RollbackReplacement();
        var current = await fixture.RowAsync("""
            SELECT c.State,c.ResponseRevision,s.RequirementRevision,r.COMMENT,r.ACTIVE
            FROM verification_ext.CheckCurrent c
            JOIN verification_ext.SchoolState s ON s.PeriodId=c.PeriodId AND s.SchoolId=c.SchoolId
            JOIN dbo.QA_OPENDATA_STAT_AUDIT_RESULT r ON r.RPT_SEQ=c.CurrentResultSeq
            WHERE c.PeriodId=@period AND c.SchoolId=@school AND c.CheckId='r1'
            """);
        var oldCount = await fixture.CountAsync("dbo.QA_OPENDATA_STAT_AUDIT_RESULT");
        var historyCount = await fixture.CountAsync("verification_ext.ResponseHistory");
        var auditCount = await fixture.CountAsync("verification_ext.AuditEvent");
        Assert.IsType<InvalidOperationException>(error);
        Assert.Equal("COMPLETED", current[0]);
        Assert.Equal(1L, current[1]);
        Assert.Equal(2L, current[2]);
        Assert.Equal("原回報", current[3]);
        Assert.Equal("Y", current[4]);
        Assert.Equal(1, oldCount);
        Assert.Equal(1, historyCount);
        Assert.Equal(1, auditCount);
    }

    private sealed class Fixture : IAsyncDisposable
    {
        private readonly SqlConnection connection;
        private readonly SqlTransaction transaction;
        private readonly LegacySqlReportRepository repository;
        private readonly VerificationResourceName resource;
        private readonly string version;

        private Fixture(SqlConnection connection, SqlTransaction transaction, LegacySqlReportRepository repository,
            VerificationResourceName resource, string version, string schoolKey)
        {
            this.connection = connection;
            this.transaction = transaction;
            this.repository = repository;
            this.resource = resource;
            this.version = version;
            SchoolKey = schoolKey;
        }

        public string SchoolKey { get; }
        private string Period => resource.Period;
        private string School => resource.School!;

        public static async Task<Fixture> CreateAsync(bool seedSequence)
        {
            var builder = new SqlConnectionStringBuilder(Environment.GetEnvironmentVariable("VERIFICATION_SQL_CONNECTION") ?? "")
            {
                InitialCatalog = "VerificationLegacyEnhanced"
            };
            var database = new LegacyEnhancedSqlDatabase(builder.ConnectionString,
                Environment.GetEnvironmentVariable("VERIFICATION_SQL_MACHINE") ?? "");
            var connection = await database.OpenAsync();
            var transaction = (SqlTransaction)await connection.BeginTransactionAsync(IsolationLevel.Serializable);
            try
            {
                var token = Guid.NewGuid().ToString("N")[..8];
                var period = "wi06p-" + token;
                var school = "wi06s-" + token;
                var periodKey = "P" + token.ToUpperInvariant();
                var formKey = "F" + token.ToUpperInvariant();
                var schoolKey = "S" + token.ToUpperInvariant();
                var periodSeq = (int)(await Scalar(connection, transaction, """
                    INSERT dbo.SYS_B_PERIOD(PERIOD_KEY,PERIOD_SERIAL_KEY,YEAR,SEMESTER,ACTIVE,
                        TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY)
                    OUTPUT INSERTED.RPT_SEQ VALUES(@periodKey,1,115,1,'Y','2026/11/19 00:00:00','WI06',1)
                    """, ("@periodKey", periodKey)))!;
                var formSeq = (int)(await Scalar(connection, transaction, """
                    INSERT dbo.QA_OPENDATA_STAT_AUDIT_FORM(QA_OPENDATA_STAT_KEY,
                        QA_OPENDATA_STAT_SERIAL_KEY,PERIOD_KEY,SECTION,FORM_KEY,CHECK_STATUS,
                        ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY)
                    OUTPUT INSERTED.RPT_SEQ VALUES(@formKey,1,@periodKey,'First','REPORT1','Processing',
                        'Y','2026/11/19 00:00:00','WI06',1)
                    """, ("@formKey", formKey), ("@periodKey", periodKey)))!;
                var schoolSeq = (int)(await Scalar(connection, transaction, """
                    INSERT dbo.SBRD_UNIVERSITY_MTL(UNIVERSITY_KEY,UNIVERSITY_SERIAL_KEY,
                        STAT_UNIVERSITY_ID,EXTERNAL_UNIVERSITY_ID,UNIVERSITY_GROUP_KEY,
                        UNIVERSITY_CHT_NAME,UNIVERSITY_ENG_NAME,BUILD_TYPE,UNIVERSITY_TYPE,
                        UNIVERSITY_STATE,UNIVERSITY_VERSION,ACTIVE,TRX_DATE,TRX_USER_KEY,
                        TRX_USER_SERIAL_KEY)
                    OUTPUT INSERTED.RPT_SEQ VALUES(@schoolKey,1,@schoolKey,@schoolKey,'G','School','School',
                        'Public','University','Current',1,'Y','2026/11/19 00:00:00','WI06',1)
                    """, ("@schoolKey", schoolKey)))!;
                await Execute(connection, transaction, """
                    INSERT verification_ext.PeriodBinding(PeriodId,LegacyPeriodSeq,LegacyPeriodKey)
                    VALUES(@period,@periodSeq,@periodKey)
                    """, ("@period", period), ("@periodSeq", periodSeq), ("@periodKey", periodKey));
                await Execute(connection, transaction, """
                    INSERT verification_ext.ReportBinding(PeriodId,ConfigId,ReportId,Stage,
                        LegacyFormSeq,LegacyPeriodKey,LegacySection,LegacyFormKey)
                    VALUES(@period,'c1','r1','first',@formSeq,@periodKey,'First',@formKey)
                    """, ("@period", period), ("@formSeq", formSeq), ("@periodKey", periodKey), ("@formKey", formKey));
                await Execute(connection, transaction, """
                    INSERT verification_ext.SchoolBinding(PeriodId,SchoolId,LegacySchoolSeq,LegacySchoolKey)
                    VALUES(@period,@school,@schoolSeq,@schoolKey)
                    """, ("@period", period), ("@school", school), ("@schoolSeq", schoolSeq), ("@schoolKey", schoolKey));
                await Execute(connection, transaction, """
                    INSERT verification_ext.SchoolState(PeriodId,SchoolId) VALUES(@period,@school);
                    INSERT verification_ext.StageWindow(PeriodId,Stage,OpenTimeUtc,CloseTimeUtc)
                    VALUES(@period,'first',DATEADD(day,-1,SYSUTCDATETIME()),DATEADD(day,1,SYSUTCDATETIME()));
                    INSERT verification_ext.CheckCurrent(PeriodId,SchoolId,CheckId,ConfigId,DataRevision)
                    VALUES(@period,@school,'r1','c1','data-v1');
                    """, ("@period", period), ("@school", school));
                if (seedSequence)
                    await Execute(connection, transaction, """
                        INSERT dbo.SYS_SEQ(ID,NOW_VALUE,START_VAL,MAX_VAL,ID_LEN)
                        VALUES('SEQ_RPT',10000,1,2147483647,12)
                        """);
                var rawVersion = (byte[])(await Scalar(connection, transaction, """
                    SELECT Version FROM verification_ext.CheckCurrent
                    WHERE PeriodId=@period AND SchoolId=@school AND CheckId='r1'
                    """, ("@period", period), ("@school", school)))!;
                var name = $"verificationPeriods/{period}/schoolVerifications/{school}/reportChecks/r1";
                VerificationResourceName.TryParse(name, out var resource);
                return new(connection, transaction, new(database, TimeSpan.FromMinutes(5)), resource!,
                    "\"" + Convert.ToBase64String(rawVersion) + "\"", schoolKey);
            }
            catch
            {
                await transaction.RollbackAsync();
                await transaction.DisposeAsync();
                await connection.DisposeAsync();
                throw;
            }
        }

        public Task<ResponseWriteResult> RespondAsync(string comment, Guid? requestId = null, string? etag = null)
        {
            var currentVersion = etag ?? version;
            var request = new ResponseWrite(resource.Name, currentVersion, "data-v1", comment, requestId ?? Guid.NewGuid());
            return repository.PersistWithinTransactionAsync(connection, transaction, resource, Actor, request,
                Convert.FromBase64String(currentVersion[1..^1]), CancellationToken.None);
        }

        public async Task<string> CurrentETagAsync()
        {
            var raw = (byte[])(await Scalar(connection, transaction, """
                SELECT Version FROM verification_ext.CheckCurrent
                WHERE PeriodId=@period AND SchoolId=@school AND CheckId='r1'
                """, ("@period", Period), ("@school", School)))!;
            return "\"" + Convert.ToBase64String(raw) + "\"";
        }

        public void SaveBeforeReplacement() => transaction.Save("before-replacement");

        public void RollbackReplacement() => transaction.Rollback("before-replacement");

        public Task RemoveSequenceAsync() => Execute(connection, transaction,
            "DELETE dbo.SYS_SEQ WHERE ID='SEQ_RPT'");

        public async Task<int> CountActiveLegacyResultsAsync(bool active)
        {
            using var command = new SqlCommand("SELECT COUNT(*) FROM dbo.QA_OPENDATA_STAT_AUDIT_RESULT WHERE ACTIVE=@active",
                connection, transaction);
            command.Parameters.Add("@active", SqlDbType.NVarChar, 1).Value = active ? "Y" : "N";
            return (int)(await command.ExecuteScalarAsync())!;
        }

        public Task CloseWindowAsync() => Execute(connection, transaction, """
            UPDATE verification_ext.StageWindow SET ClosedAtUtc=SYSUTCDATETIME()
            WHERE PeriodId=@period AND Stage='first'
            """, ("@period", Period));

        public async Task<object[]> RowAsync(string sql)
        {
            using var command = new SqlCommand(sql, connection, transaction);
            command.Parameters.AddWithValue("@period", Period);
            command.Parameters.AddWithValue("@school", School);
            await using var reader = await command.ExecuteReaderAsync();
            if (!await reader.ReadAsync()) throw new InvalidOperationException("Expected synthetic response row.");
            var values = new object[reader.FieldCount];
            reader.GetValues(values);
            return values;
        }

        public async Task<int> CountAsync(string table)
        {
            if (table is not ("dbo.QA_OPENDATA_STAT_AUDIT_RESULT" or "verification_ext.ResponseHistory" or
                "verification_ext.AuditEvent" or "verification_ext.IdempotencyRecord"))
                throw new ArgumentException("Unexpected fixture table.");
            using var command = new SqlCommand("SELECT COUNT(*) FROM " + table, connection, transaction);
            return (int)(await command.ExecuteScalarAsync())!;
        }

        public async ValueTask DisposeAsync()
        {
            await transaction.RollbackAsync();
            await transaction.DisposeAsync();
            await connection.DisposeAsync();
        }

        private static async Task<object?> Scalar(SqlConnection connection, SqlTransaction transaction, string sql,
            params (string Name, object Value)[] parameters)
        {
            using var command = new SqlCommand(sql, connection, transaction);
            foreach (var parameter in parameters) command.Parameters.AddWithValue(parameter.Name, parameter.Value);
            return await command.ExecuteScalarAsync();
        }

        private static async Task Execute(SqlConnection connection, SqlTransaction transaction, string sql,
            params (string Name, object Value)[] parameters)
        {
            using var command = new SqlCommand(sql, connection, transaction);
            foreach (var parameter in parameters) command.Parameters.AddWithValue(parameter.Name, parameter.Value);
            await command.ExecuteNonQueryAsync();
        }
    }
}
