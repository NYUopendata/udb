using System.Data;
using IP.Verification.Application;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using IP.Verification.Contracts;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Infrastructure;

// Application authorization precedes every call, including replay. Local guarded database only.
public sealed class LegacyConsolidatedCreationRepository : IReportConfigCreationRepository
{
    private readonly LegacyConsolidatedSqlDatabase database;
    private readonly LegacyFormCreationReceiptReader receipts;
    private readonly string sequence;
    public LegacyConsolidatedCreationRepository(LegacyConsolidatedSqlDatabase database, TimeSpan retention)
        : this(database, retention, "SEQ_RPT") { }
    internal LegacyConsolidatedCreationRepository(LegacyConsolidatedSqlDatabase database, TimeSpan retention, string sequence)
    {
        this.database = database;
        receipts = new(retention);
        this.sequence = sequence;
    }

    public async Task<ConfigCreateResult?> FindReplayAsync(VerificationActor actor, ReportConfigCreationWrite request, CancellationToken cancellationToken)
    {
        Validate(actor, request);
        if (request.RequestId is null) return null;
        await using var connection = await database.OpenAsync(cancellationToken);
        await using var transaction = (SqlTransaction)await connection.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
        var result = await receipts.ReadAsync(connection, transaction, actor, request, cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return result;
    }

    public async Task<ConfigCreateResult> CreateAsync(VerificationActor actor, ReportConfigCreationWrite request,
        string catalogRevision, CancellationToken cancellationToken)
    {
        Validate(actor, request);
        if (string.IsNullOrWhiteSpace(catalogRevision)) throw new ArgumentException("Trusted catalog revision required.");
        ReportConfigName.TryParse(request.Name, out var resource);
        var ids = new LegacyResourceIdentifier();
        if (!ids.TryDecode(resource!.Period, out var period) || !ids.TryDecode(request.ReportId, out var report))
            throw new ArgumentException("Canonical legacy references required.");
        await using var connection = await database.OpenAsync(cancellationToken);
        await using var transaction = (SqlTransaction)await connection.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
        // Serialize creates per period, including different resource IDs sharing a request ID.
        using (var gate = new SqlCommand("SELECT PERIOD_KEY FROM dbo.SYS_B_PERIOD WITH(UPDLOCK,HOLDLOCK) WHERE PERIOD_KEY=@period", connection, transaction))
        {
            gate.Parameters.Add("@period", SqlDbType.VarChar, 12).Value = period;
            if (await gate.ExecuteScalarAsync(cancellationToken) is not string actual || actual != period)
                throw new VerificationPersistenceUnavailableException();
        }
        var replay = await receipts.ReadAsync(connection, transaction, actor, request, cancellationToken);
        if (replay is not null) return replay;
        var catalog = await new LegacyConsolidatedConfigurationCatalog(database).ReadAsync(connection, transaction,
            request.Parent, "reports/" + request.ReportId, cancellationToken);
        if (catalog is null || catalog.Revision != catalogRevision || !catalog.PeriodActive || !catalog.ReportSelectable ||
            !catalog.AllowedStages.Contains(request.Section, StringComparer.Ordinal))
            throw new VerificationPersistenceUnavailableException();
        var stage = request.Section == "first" ? "First" : "Second";
        using (var window = new SqlCommand("""
            SELECT CASE WHEN CLOSED_AT_UTC IS NOT NULL OR CLOSE_AT_UTC<=SYSUTCDATETIME() THEN 0 ELSE 1 END
            FROM dbo.QA_OPENDATA_STAT_AUDIT_STAGE_WINDOW WITH(UPDLOCK,HOLDLOCK)
            WHERE PERIOD_KEY=@period AND SECTION=@section
            """, connection, transaction))
        {
            window.Parameters.Add("@period", SqlDbType.VarChar, 12).Value = period;
            window.Parameters.Add("@section", SqlDbType.NVarChar, 12).Value = stage;
            var open = await window.ExecuteScalarAsync(cancellationToken);
            if (open is null) return new(ConfigCreateStatus.StageMissing);
            if ((int)open == 0) return new(ConfigCreateStatus.PeriodClosed);
        }
        var existing = await Existing(connection, transaction, period, resource.Config, report, stage, request.Parent, cancellationToken);
        if (existing is not null) return new(ConfigCreateStatus.AlreadyExists, existing);
        var userSerial = await new LegacyAuditUserReader().ReadAsync(connection, transaction, actor.LegacyUserKey, cancellationToken);
        await new LegacyFormCreationWriter().CreateAsync(connection, transaction, actor, userSerial, request, catalog.Revision,
            sequence, cancellationToken);
        var result = await new LegacyFormResourceReader().ReadAsync(connection, transaction, request.Name, cancellationToken)
            ?? throw new InvalidOperationException("Created FORM snapshot is missing.");
        await transaction.CommitAsync(cancellationToken);
        return new(ConfigCreateStatus.Committed, result);
    }

    private void Validate(VerificationActor actor, ReportConfigCreationWrite request)
    {
        ArgumentNullException.ThrowIfNull(actor);
        ArgumentNullException.ThrowIfNull(request);
        if (!request.IsValid() || actor.Subject == Guid.Empty || string.IsNullOrWhiteSpace(actor.Issuer) || actor.Issuer.Length > 512 ||
            string.IsNullOrWhiteSpace(actor.LegacyUserKey) || actor.LegacyUserKey.Length > 12)
            throw new ArgumentException("Complete creation request and actor required.");
    }

    private async Task<ReportConfigSnapshot?> Existing(SqlConnection connection, SqlTransaction transaction,
        string period, string resource, string report, string stage, string parent, CancellationToken token)
    {
        using var query = new SqlCommand("""
            SELECT TOP(1) RESOURCE_ID,FORM_KEY,SECTION,CHECK_STATUS,ROW_VERSION,CLOSED_AT_UTC,
                DISPLAY_ORDER,CREATED_AT_UTC,UPDATED_AT_UTC
            FROM dbo.QA_OPENDATA_STAT_AUDIT_FORM WITH(UPDLOCK,HOLDLOCK)
            WHERE PERIOD_KEY=@period AND (RESOURCE_ID=@resource OR (ACTIVE=N'Y' AND SECTION=@section AND FORM_KEY=@report))
            ORDER BY CASE WHEN RESOURCE_ID=@resource THEN 0 ELSE 1 END
            """, connection, transaction);
        query.Parameters.Add("@period", SqlDbType.NVarChar, 12).Value = period;
        query.Parameters.Add("@resource", SqlDbType.VarChar, 63).Value = resource;
        query.Parameters.Add("@report", SqlDbType.NVarChar, 12).Value = report;
        query.Parameters.Add("@section", SqlDbType.NVarChar, 12).Value = stage;
        await using var reader = await query.ExecuteReaderAsync(token);
        if (!await reader.ReadAsync(token)) return null;
        var section = reader.GetString(2) switch { "First" => "first", "Second" => "second", _ => throw new InvalidOperationException("Unsupported FORM section.") };
        var status = reader.GetString(3) switch { "Processing" => "OPEN", "Finished" => "CLOSED", _ => throw new InvalidOperationException("Unsupported FORM state.") };
        return new(parent + "/reportConfigs/" + reader.GetString(0), new LegacyResourceIdentifier().Encode(reader.GetString(1)),
            section, status, "\"" + Convert.ToBase64String((byte[])reader[4]) + "\"", Time(reader, 5),
            reader.IsDBNull(6) ? null : reader.GetInt32(6), Time(reader, 7), Time(reader, 8));
    }
    private DateTimeOffset? Time(SqlDataReader reader, int column) => reader.IsDBNull(column) ? null
        : new DateTimeOffset(DateTime.SpecifyKind(reader.GetDateTime(column), DateTimeKind.Utc));
}
