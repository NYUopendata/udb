using System.Data;
using IP.Verification.Application;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using IP.Verification.Contracts;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Infrastructure;

public sealed class LegacyStageRepository : IStageRepository
{
    private readonly LegacyConsolidatedSqlDatabase database;
    private readonly TimeSpan retention;
    public LegacyStageRepository(LegacyConsolidatedSqlDatabase database, TimeSpan retention)
    {
        if (retention <= TimeSpan.Zero) throw new ArgumentOutOfRangeException(nameof(retention));
        this.database = database;
        this.retention = retention;
    }

    public async Task<StageSnapshot?> ReadAsync(string name, CancellationToken cancellationToken)
    {
        var (period, section) = Scope(name);
        await using var c = await database.OpenAsync(cancellationToken);
        return await Read(c, null, name, period, section, cancellationToken);
    }

    public async Task<StageCreateResult?> FindReplayAsync(VerificationActor actor, StageCreationWrite request, CancellationToken cancellationToken)
    {
        Validate(actor, request);
        if (request.RequestId is null) return null;
        var (period, _) = Scope(request.Name);
        await using var c = await database.OpenAsync(cancellationToken);
        return await Replay(c, null, actor, request, period, cancellationToken);
    }

    public async Task<StageCreateResult> CreateAsync(VerificationActor actor, StageCreationWrite request,
        string catalogRevision, CancellationToken cancellationToken)
    {
        Validate(actor, request);
        var (period, section) = Scope(request.Name);
        await using var c = await database.OpenAsync(cancellationToken);
        await using var t = (SqlTransaction)await c.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
        using (var gate = new SqlCommand("SELECT PERIOD_KEY FROM dbo.SYS_B_PERIOD WITH(UPDLOCK,HOLDLOCK) WHERE PERIOD_KEY=@period", c, t))
        {
            gate.Parameters.Add("@period", SqlDbType.VarChar, 12).Value = period;
            if (await gate.ExecuteScalarAsync(cancellationToken) is not string actual || actual != period)
                throw new VerificationPersistenceUnavailableException();
        }
        var replay = await Replay(c, t, actor, request, period, cancellationToken);
        if (replay is not null) return replay;
        var catalog = await new LegacyPeriodCatalog(database).ReadAsync(c, t, request.Parent, cancellationToken);
        if (catalog is null || !catalog.Active || catalog.Revision != catalogRevision)
            throw new VerificationPersistenceUnavailableException();
        var existing = await Read(c, t, request.Name, period, section, cancellationToken);
        if (existing is not null) return new(StageCreateStatus.AlreadyExists, existing);
        var userSerial = await new LegacyAuditUserReader().ReadAsync(c, t, actor.LegacyUserKey, cancellationToken);
        using (var write = new SqlCommand("""
            SET XACT_ABORT ON;
            DECLARE @now datetime2(7)=SYSUTCDATETIME();
            INSERT dbo.QA_OPENDATA_STAT_AUDIT_STAGE_WINDOW(PERIOD_KEY,SECTION,OPEN_AT_UTC,CLOSE_AT_UTC,CREATED_AT_UTC)
            VALUES(@period,@section,@open,@close,@now);
            INSERT dbo.QA_OPENDATA_STAT_AUDIT_STAGE_LOG(PERIOD_KEY,SECTION,OPEN_AT_UTC,CLOSE_AT_UTC,CREATED_AT_UTC,
                AFTER_VERSION,TRX_MODE,TRX_USER_KEY,TRX_USER_SERIAL_KEY,ACTOR_ISSUER,ACTOR_SUBJECT,REQUEST_ID,CATALOG_REVISION)
            SELECT PERIOD_KEY,SECTION,OPEN_AT_UTC,CLOSE_AT_UTC,CREATED_AT_UTC,ROW_VERSION,'Add',@user,@serial,@issuer,@subject,@request,@catalog
            FROM dbo.QA_OPENDATA_STAT_AUDIT_STAGE_WINDOW WHERE PERIOD_KEY=@period AND SECTION=@section;
            """, c, t))
        {
            Bind(write, period, section);
            write.Parameters.Add("@open", SqlDbType.DateTime2).Value = request.OpenTime.UtcDateTime;
            write.Parameters.Add("@close", SqlDbType.DateTime2).Value = request.CloseTime.UtcDateTime;
            write.Parameters.Add("@user", SqlDbType.VarChar, 12).Value = actor.LegacyUserKey;
            write.Parameters.Add("@serial", SqlDbType.Int).Value = userSerial;
            write.Parameters.Add("@issuer", SqlDbType.NVarChar, 512).Value = actor.Issuer;
            write.Parameters.Add("@subject", SqlDbType.UniqueIdentifier).Value = actor.Subject;
            write.Parameters.Add("@request", SqlDbType.UniqueIdentifier).Value = (object?)request.RequestId ?? DBNull.Value;
            write.Parameters.Add("@catalog", SqlDbType.VarChar, 64).Value = catalogRevision;
            await write.ExecuteNonQueryAsync(cancellationToken);
        }
        var created = await Read(c, t, request.Name, period, section, cancellationToken)
            ?? throw new InvalidOperationException("Created stage missing.");
        await t.CommitAsync(cancellationToken);
        return new(StageCreateStatus.Committed, created);
    }

    private async Task<StageSnapshot?> Read(SqlConnection c, SqlTransaction? t, string name, string period, string section, CancellationToken token)
    {
        using var command = new SqlCommand("SELECT OPEN_AT_UTC,CLOSE_AT_UTC,ROW_VERSION,CREATED_AT_UTC FROM dbo.QA_OPENDATA_STAT_AUDIT_STAGE_WINDOW WHERE PERIOD_KEY=@period AND SECTION=@section", c, t);
        Bind(command, period, section);
        await using var reader = await command.ExecuteReaderAsync(token);
        if (!await reader.ReadAsync(token)) return null;
        return new(name, Utc(reader.GetDateTime(0)), Utc(reader.GetDateTime(1)),
            "\"" + Convert.ToBase64String((byte[])reader[2]) + "\"", reader.IsDBNull(3) ? null : Utc(reader.GetDateTime(3)));
    }

    private async Task<StageCreateResult?> Replay(SqlConnection c, SqlTransaction? t, VerificationActor actor,
        StageCreationWrite request, string period, CancellationToken token)
    {
        if (request.RequestId is null) return null;
        // Immutable audit rows; the period gate serializes creates. Avoid LOG range locks preceding stage writes.
        using var command = new SqlCommand("""
            SELECT SECTION,OPEN_AT_UTC,CLOSE_AT_UTC,AFTER_VERSION,CREATED_AT_UTC
            FROM dbo.QA_OPENDATA_STAT_AUDIT_STAGE_LOG WITH(READCOMMITTEDLOCK)
            WHERE PERIOD_KEY=@period AND REQUEST_ID=@request AND ACTOR_SUBJECT=@subject
                AND CONVERT(varbinary(max),ACTOR_ISSUER)=CONVERT(varbinary(max),@issuer)
                AND CREATED_AT_UTC<=SYSUTCDATETIME() AND DATEDIFF_BIG(millisecond,CREATED_AT_UTC,SYSUTCDATETIME())<@retention
            """, c, t);
        command.Parameters.Add("@period", SqlDbType.VarChar, 12).Value = period;
        command.Parameters.Add("@request", SqlDbType.UniqueIdentifier).Value = request.RequestId.Value;
        command.Parameters.Add("@subject", SqlDbType.UniqueIdentifier).Value = actor.Subject;
        command.Parameters.Add("@issuer", SqlDbType.NVarChar, 512).Value = actor.Issuer;
        command.Parameters.Add("@retention", SqlDbType.BigInt).Value = checked((long)retention.TotalMilliseconds);
        await using var reader = await command.ExecuteReaderAsync(token);
        if (!await reader.ReadAsync(token)) return null;
        var stage = reader.GetString(0) == "First" ? "first" : "second";
        var snapshot = new StageSnapshot(request.Parent + "/stages/" + stage, Utc(reader.GetDateTime(1)), Utc(reader.GetDateTime(2)),
            "\"" + Convert.ToBase64String((byte[])reader[3]) + "\"", Utc(reader.GetDateTime(4)));
        if (await reader.ReadAsync(token)) throw new InvalidOperationException("Ambiguous stage receipt.");
        return snapshot.Name != request.Name || snapshot.OpenTime != request.OpenTime || snapshot.CloseTime != request.CloseTime
            ? new(StageCreateStatus.RequestIdReused) : new(StageCreateStatus.Replayed, snapshot);
    }

    private (string Period, string Section) Scope(string name)
    {
        if (!VerificationStageName.TryParse(name, out var parsed) ||
            !new LegacyResourceIdentifier().TryDecode(parsed!.Period, out var period))
            throw new ArgumentException("Canonical legacy stage name required.");
        return (period, parsed.Stage == "first" ? "First" : "Second");
    }
    private void Validate(VerificationActor actor, StageCreationWrite request)
    {
        ArgumentNullException.ThrowIfNull(actor); ArgumentNullException.ThrowIfNull(request);
        if (!request.IsValid() || actor.Subject == Guid.Empty || string.IsNullOrWhiteSpace(actor.Issuer) || actor.Issuer.Length > 512 ||
            string.IsNullOrWhiteSpace(actor.LegacyUserKey) || actor.LegacyUserKey.Length > 12)
            throw new ArgumentException("Complete stage request and actor required.");
    }
    private void Bind(SqlCommand command, string period, string section)
    {
        command.Parameters.Add("@period", SqlDbType.VarChar, 12).Value = period;
        command.Parameters.Add("@section", SqlDbType.NVarChar, 12).Value = section;
    }
    private DateTimeOffset Utc(DateTime value) => new(DateTime.SpecifyKind(value, DateTimeKind.Utc));
}
