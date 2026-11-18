using System.Data;
using System.Security.Cryptography;
using System.Text.Json;
using IP.Verification.Application;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Catalog;
using IP.Verification.Application.Persistence;
using IP.Verification.Contracts;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Infrastructure;

public sealed class SqlInitialSchoolAssignmentRepository : IInitialSchoolAssignmentRepository
{
    private const string Operation = "InitializeSchoolAssignments";
    private readonly IsolatedSqlDatabase database;
    private readonly TimeSpan retention;
    public SqlInitialSchoolAssignmentRepository(IsolatedSqlDatabase database, TimeSpan idempotencyRetention)
    {
        if (idempotencyRetention <= TimeSpan.Zero) throw new ArgumentOutOfRangeException(nameof(idempotencyRetention));
        this.database = database; retention = idempotencyRetention;
    }

    public async Task<InitialSchoolAssignmentResult?> FindReplayAsync(VerificationActor actor,
        InitializeSchoolAssignments request, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested(); Validate(actor, request);
        if (request.RequestId is null) return null;
        return await SqlBoundary(async () =>
        {
            await using var c = await database.OpenAsync(cancellationToken);
            return await ReadReceipt(c, null, actor, request, cancellationToken);
        }, cancellationToken);
    }

    public Task<InitialSchoolAssignmentResult> CreateAsync(VerificationActor actor,
        InitialSchoolAssignmentWrite write, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested(); ArgumentNullException.ThrowIfNull(write);
        var parent = Validate(actor, write.Request);
        var plan = InitialSchoolAssignmentValidation.CopyValidated(write.Plan, parent.Name);
        if (plan is null || write.MaximumSourceAge <= TimeSpan.Zero) throw new ArgumentException("A complete initial assignment plan and explicit source age are required.");
        return SqlBoundary(async () =>
        {
            await using var c = await database.OpenAsync(cancellationToken);
            await using var t = (SqlTransaction)await c.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
            // Existing audit/receipt tables have no period index. Serialize this infrequent setup
            // operation before acquiring any data locks; other product operations retain their own locks.
            using (var gate = new SqlCommand("""
                SET XACT_ABORT ON;
                DECLARE @result int;
                EXEC @result=sys.sp_getapplock @Resource='verification-initial-school-assignment',
                    @LockMode='Exclusive',@LockOwner='Transaction',@LockTimeout=10000;
                SELECT @result;
                """, c, t))
            {
                var locked = (int)(await gate.ExecuteScalarAsync(cancellationToken))!;
                if (locked < 0)
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    if (locked is -1 or -2 or -3) throw new VerificationPersistenceUnavailableException();
                    throw new InvalidOperationException("Invalid initialization transaction lock result.");
                }
            }
            // The First-stage key/range serializes initialization and matches response/Close lock order.
            DateTimeOffset? close = null; string? stageETag = null;
            using (var stage = Command(c, t, parent.Period, """
                SET XACT_ABORT ON;
                SELECT CloseTimeUtc,Version FROM verification.VerificationStage WITH(XLOCK,HOLDLOCK)
                WHERE PeriodId=@period AND Stage='first'
                """))
            {
                await using var r = await stage.ExecuteReaderAsync(cancellationToken);
                if (await r.ReadAsync(cancellationToken)) { close = Utc(r.GetDateTime(0)); stageETag = ETag((byte[])r[1]); }
            }
            var replay = await ReadReceipt(c, t, actor, write.Request, cancellationToken);
            if (replay is not null) return replay;
            var configs = await Configurations(c, t, parent.Period, cancellationToken);
            if (await HasExistingFacts(c, t, parent, cancellationToken)) return new(InitialSchoolAssignmentStatus.AlreadyInitialized);
            if (close is null) return new(InitialSchoolAssignmentStatus.StageMissing);
            if (stageETag != plan.FirstStageETag) return new(InitialSchoolAssignmentStatus.ConfigurationChanged);
            foreach (var report in plan.Schools.SelectMany(s => s.Reports))
                if (!configs.TryGetValue(report.ReportConfigName, out var config) || config.ReportId != report.ReportId
                    || config.ETag != report.ReportConfigETag || config.State != "OPEN")
                    return new(InitialSchoolAssignmentStatus.ConfigurationChanged);
            var now = await Now(c, t, cancellationToken);
            var condition = TimeCondition(now, close.Value, plan, write.MaximumSourceAge);
            if (condition is not null) return new(condition.Value);
            var expires = now.Add(retention);
            var schoolsJson = JsonSerializer.Serialize(plan.Schools.Select(s => new
            {
                SchoolId = s.Name[(s.Name.LastIndexOf('/') + 1)..], s.StatisticalCode, s.ExpectedReportCount,
                Reports = s.Reports.Select(r => new { r.ReportId, r.DataRevision })
            }));
            byte[] version;
            using (var insert = Command(c, t, parent.Period, """
                INSERT verification.SchoolVerification(PeriodId,SchoolId,RequirementRevision,HasSubmittedSignature)
                    SELECT @period,SchoolId,1,0 FROM OPENJSON(@schools) WITH(SchoolId varchar(63));
                INSERT verification.ReportCheck(PeriodId,SchoolId,CheckId,ReportId,DataRevision,ResponseRevision,State)
                    SELECT @period,s.SchoolId,r.ReportId,r.ReportId,r.DataRevision,0,'PENDING'
                    FROM OPENJSON(@schools) WITH(SchoolId varchar(63),Reports nvarchar(max) AS JSON) s
                    CROSS APPLY OPENJSON(s.Reports) WITH(ReportId varchar(63),DataRevision nvarchar(max)) r;
                INSERT verification.SchoolApplicabilityRevision(PeriodId,SchoolId,ApplicabilityRevision,ExpectedReportCount,EstablishedAtUtc,SourceRevision)
                    SELECT @period,SchoolId,1,ExpectedReportCount,@now,@source
                    FROM OPENJSON(@schools) WITH(SchoolId varchar(63),ExpectedReportCount int);
                INSERT verification.SchoolApplicabilityMember(PeriodId,SchoolId,ApplicabilityRevision,CheckId)
                    SELECT PeriodId,SchoolId,1,CheckId FROM verification.ReportCheck WHERE PeriodId=@period;
                UPDATE verification.SchoolVerification SET CurrentApplicabilityRevision=1 WHERE PeriodId=@period;
                INSERT verification.PeriodSchoolRoster(PeriodId) VALUES(@period);
                INSERT verification.PeriodSchoolRosterRevision(PeriodId,RosterRevision,ExpectedSchoolCount,EstablishedAtUtc,SourceRevision)
                    VALUES(@period,1,@count,@now,@source);
                INSERT verification.PeriodSchoolRosterMember(PeriodId,RosterRevision,SchoolId,StatisticalCode)
                    SELECT @period,1,SchoolId,StatisticalCode FROM OPENJSON(@schools) WITH(SchoolId varchar(63),StatisticalCode nvarchar(max));
                UPDATE verification.PeriodSchoolRoster SET CurrentRosterRevision=1 OUTPUT INSERTED.Version WHERE PeriodId=@period;
                """))
            {
                Put(insert, "@schools", SqlDbType.NVarChar, schoolsJson, -1);
                Put(insert, "@source", SqlDbType.NVarChar, plan.SourceRevision, -1);
                Put(insert, "@count", SqlDbType.Int, plan.ExpectedSchoolCount);
                Put(insert, "@now", SqlDbType.DateTime2, now.UtcDateTime);
                version = (byte[])(await insert.ExecuteScalarAsync(cancellationToken))!;
            }
            var summary = new InitializedSchoolAssignments(parent.Name, 1, plan.ExpectedSchoolCount,
                plan.Schools.Sum(s => (long)s.Reports.Count), plan.SourceRevision, now, ETag(version));
            await Audit(c, t, actor, write.Request, plan, version, now, cancellationToken);
            if (write.Request.RequestId is not null)
                await Receipt(c, t, actor, write.Request, summary, now, expires, cancellationToken);
            // A blocked insert/trigger must not commit work past the deadline or with an expired source.
            condition = TimeCondition(await Now(c, t, cancellationToken), close.Value, plan, write.MaximumSourceAge);
            if (condition is not null) return new(condition.Value); // Dispose rolls back every row, including receipt/audit.
            await t.CommitAsync(cancellationToken);
            return new(InitialSchoolAssignmentStatus.Committed, summary);
        }, cancellationToken);
    }

    private sealed record Configuration(string ReportId, string State, string ETag);
    private static async Task<Dictionary<string, Configuration>> Configurations(SqlConnection c, SqlTransaction t, string period, CancellationToken ct)
    {
        using var cmd = Command(c, t, period, "SELECT ConfigId,ReportId,State,Version FROM verification.ReportConfig WITH(HOLDLOCK) WHERE PeriodId=@period AND Stage='first' ORDER BY ConfigId");
        var result = new Dictionary<string, Configuration>(StringComparer.Ordinal);
        await using var r = await cmd.ExecuteReaderAsync(ct);
        while (await r.ReadAsync(ct)) result.Add("verificationPeriods/" + period + "/reportConfigs/" + r.GetString(0), new(r.GetString(1), r.GetString(2), ETag((byte[])r[3])));
        return result;
    }
    private static async Task<bool> HasExistingFacts(SqlConnection c, SqlTransaction t, VerificationResourceName parent, CancellationToken ct)
    {
        // Child/history FKs require these roots. Independent audit/receipt facts also prohibit reinitialization.
        using var cmd = Command(c, t, parent.Period, """
            SELECT CASE WHEN EXISTS(SELECT 1 FROM verification.PeriodSchoolRoster WITH(UPDLOCK,HOLDLOCK) WHERE PeriodId=@period)
                OR EXISTS(SELECT 1 FROM verification.SchoolVerification WITH(UPDLOCK,HOLDLOCK) WHERE PeriodId=@period)
                OR EXISTS(SELECT 1 FROM verification.AuditEvent WHERE (ResourceName=@parent AND Operation='InitializeSchoolAssignments') OR ResourceName LIKE @prefix)
                OR EXISTS(SELECT 1 FROM verification.IdempotencyRecord WHERE ResourceName=@parent AND Operation='InitializeSchoolAssignments')
                THEN 1 ELSE 0 END
            """);
        Put(cmd, "@parent", SqlDbType.VarChar, parent.Name, 256); Put(cmd, "@prefix", SqlDbType.VarChar, parent.Name + "/schoolVerifications/%", 256);
        return (int)(await cmd.ExecuteScalarAsync(ct))! == 1;
    }
    private static InitialSchoolAssignmentStatus? TimeCondition(DateTimeOffset now, DateTimeOffset close,
        InitialSchoolAssignmentPlan plan, TimeSpan age)
    {
        if (now >= close) return InitialSchoolAssignmentStatus.PeriodEnded;
        var elapsed = now - plan.ObservedAt;
        return elapsed < TimeSpan.Zero || elapsed > age ? InitialSchoolAssignmentStatus.SourceExpired : null;
    }
    private static async Task<DateTimeOffset> Now(SqlConnection c, SqlTransaction t, CancellationToken ct)
    {
        using var cmd = new SqlCommand("SELECT SYSUTCDATETIME()", c, t);
        return Utc((DateTime)(await cmd.ExecuteScalarAsync(ct))!);
    }
    private static async Task Audit(SqlConnection c, SqlTransaction t, VerificationActor actor, InitializeSchoolAssignments request,
        InitialSchoolAssignmentPlan plan, byte[] version, DateTimeOffset now, CancellationToken ct)
    {
        using var cmd = new SqlCommand("""
            INSERT verification.AuditEvent(AuditId,ActorIssuer,ActorSubject,LegacyUserKey,Operation,ResourceName,BeforeVersion,AfterVersion,Reason,RequestId,OccurredAtUtc)
            VALUES(@id,@issuer,@subject,@user,'InitializeSchoolAssignments',@parent,NULL,@version,@reason,@request,@now)
            """, c, t);
        Identity(cmd, actor, request); Put(cmd, "@id", SqlDbType.UniqueIdentifier, Guid.NewGuid());
        Put(cmd, "@user", SqlDbType.NVarChar, actor.LegacyUserKey, -1); Put(cmd, "@version", SqlDbType.Binary, version, 8);
        Put(cmd, "@reason", SqlDbType.NVarChar, JsonSerializer.Serialize(new { plan.SourceRevision, plan.ObservedAt, plan.FirstStageETag, plan.ExpectedSchoolCount }), -1);
        Put(cmd, "@now", SqlDbType.DateTime2, now.UtcDateTime); await cmd.ExecuteNonQueryAsync(ct);
    }
    private static async Task Receipt(SqlConnection c, SqlTransaction t, VerificationActor actor, InitializeSchoolAssignments request,
        InitializedSchoolAssignments summary, DateTimeOffset now, DateTimeOffset expires, CancellationToken ct)
    {
        using var cmd = new SqlCommand("""
            INSERT verification.IdempotencyRecord(KeyHash,ActorIssuer,ActorSubject,Operation,ResourceName,RequestId,PayloadHash,ResponseJson,CreatedAtUtc,ExpiresAtUtc)
            VALUES(@key,@issuer,@subject,'InitializeSchoolAssignments',@parent,@request,@payload,@response,@now,@expires)
            """, c, t);
        Identity(cmd, actor, request); Put(cmd, "@key", SqlDbType.Binary, Key(actor, request), 32);
        Put(cmd, "@payload", SqlDbType.Binary, Payload(request), 32); Put(cmd, "@response", SqlDbType.NVarChar, JsonSerializer.Serialize(summary), -1);
        Put(cmd, "@now", SqlDbType.DateTime2, now.UtcDateTime); Put(cmd, "@expires", SqlDbType.DateTime2, expires.UtcDateTime);
        await cmd.ExecuteNonQueryAsync(ct);
    }
    private static async Task<InitialSchoolAssignmentResult?> ReadReceipt(SqlConnection c, SqlTransaction? t,
        VerificationActor actor, InitializeSchoolAssignments request, CancellationToken ct)
    {
        if (request.RequestId is null) return null;
        // Serialize receipt gaps in write transactions; the preliminary read uses ordinary committed isolation.
        var sql = t is null
            ? "SELECT ActorIssuer,ActorSubject,Operation,ResourceName,RequestId,PayloadHash,ResponseJson FROM verification.IdempotencyRecord WHERE KeyHash=@key AND ExpiresAtUtc>SYSUTCDATETIME()"
            : "SELECT ActorIssuer,ActorSubject,Operation,ResourceName,RequestId,PayloadHash,ResponseJson FROM verification.IdempotencyRecord WITH(UPDLOCK,HOLDLOCK) WHERE KeyHash=@key AND ExpiresAtUtc>SYSUTCDATETIME()";
        using var cmd = new SqlCommand(sql, c, t); Put(cmd, "@key", SqlDbType.Binary, Key(actor, request), 32);
        await using var r = await cmd.ExecuteReaderAsync(ct);
        if (!await r.ReadAsync(ct)) return null;
        if (r.GetString(0) != actor.Issuer || r.GetGuid(1) != actor.Subject || r.GetString(2) != Operation
            || r.GetString(3) != request.Parent || r.GetGuid(4) != request.RequestId
            || !CryptographicOperations.FixedTimeEquals((byte[])r[5], Payload(request)))
            throw new InvalidOperationException("Initialization receipt scope integrity failure.");
        var summary = JsonSerializer.Deserialize<InitializedSchoolAssignments>(r.GetString(6));
        if (summary is null || summary.Parent != request.Parent || summary.RosterRevision != 1 || summary.SchoolCount < 0
            || summary.ReportCheckCount < 0 || (summary.SchoolCount == 0 && summary.ReportCheckCount != 0)
            || string.IsNullOrWhiteSpace(summary.SourceRevision) || string.IsNullOrWhiteSpace(summary.ETag) || summary.EstablishedAt == default)
            throw new InvalidOperationException("Initialization receipt content integrity failure.");
        return new(InitialSchoolAssignmentStatus.Replayed, summary);
    }
    private static VerificationResourceName Validate(VerificationActor actor, InitializeSchoolAssignments request)
    {
        ArgumentNullException.ThrowIfNull(actor); ArgumentNullException.ThrowIfNull(request);
        if (actor.Subject == Guid.Empty || string.IsNullOrWhiteSpace(actor.Issuer) || string.IsNullOrWhiteSpace(actor.LegacyUserKey)
            || !VerificationResourceName.TryParse(request.Parent, out var parent) || parent!.School is not null
            || !ReportConfigCreationWrite.ValidRequestId(request.RequestId)) throw new ArgumentException("Invalid initialization identity or request.");
        return parent;
    }
    private static SqlCommand Command(SqlConnection c, SqlTransaction t, string period, string sql)
    { var cmd = new SqlCommand(sql, c, t); Put(cmd, "@period", SqlDbType.VarChar, period, 63); return cmd; }
    private static void Identity(SqlCommand cmd, VerificationActor actor, InitializeSchoolAssignments request)
    {
        Put(cmd, "@issuer", SqlDbType.NVarChar, actor.Issuer, -1); Put(cmd, "@subject", SqlDbType.UniqueIdentifier, actor.Subject);
        Put(cmd, "@parent", SqlDbType.VarChar, request.Parent, 256); Put(cmd, "@request", SqlDbType.UniqueIdentifier, request.RequestId ?? Guid.NewGuid());
    }
    private static void Put(SqlCommand cmd, string name, SqlDbType type, object value, int size = 0)
        => (size == 0 ? cmd.Parameters.Add(name, type) : cmd.Parameters.Add(name, type, size)).Value = value;
    private static string ETag(byte[] version) => "\"" + Convert.ToBase64String(version) + "\"";
    private static DateTimeOffset Utc(DateTime value) => new(DateTime.SpecifyKind(value, DateTimeKind.Utc));
    private static byte[] Key(VerificationActor actor, InitializeSchoolAssignments request) => SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(
        new[] { actor.Issuer, actor.Subject.ToString("D"), Operation, request.Parent, request.RequestId!.Value.ToString("D") }));
    // The client payload is only the period. Changed source versions do not change the original idempotent request.
    private static byte[] Payload(InitializeSchoolAssignments request) => SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(new { request.Parent }));
    private static async Task<T> SqlBoundary<T>(Func<Task<T>> operation, CancellationToken ct)
    {
        try { return await operation(); }
        catch (SqlException) when (ct.IsCancellationRequested) { throw new OperationCanceledException(ct); }
        catch (SqlException e) when (e.Errors.Cast<SqlError>().Any(x => x.Number is -2 or 1205 or 1222 || x.Class >= 20))
        { throw new VerificationPersistenceUnavailableException(); }
    }
}
