using System.Data;
using System.Text.Json;
using System.Text.Json.Serialization;
using IPWeb.Ulist.Application.ExpertiseReview;
using IPWeb.Ulist.Domain.ExpertiseReview;
using Microsoft.Data.SqlClient;

namespace IPWeb.Ulist.Infrastructure.ExpertiseReview;

public sealed class SqlReviewRunStore(string connectionString) : IReviewRunStore
{
    private static readonly JsonSerializerOptions Json = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow
    };
    private sealed record LocalSnapshot(int SchemaVersion, FrozenReviewCase FrozenCase, LengthCheck LengthCheck);

    public async Task<StoredReviewRun> SaveAsync(PreparedReview snapshot, string actor, CancellationToken cancellationToken = default)
    {
        Validate(snapshot, actor);
        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var transaction = (SqlTransaction)await connection.BeginTransactionAsync(IsolationLevel.RepeatableRead, cancellationToken);
        var saved = await SaveInTransactionAsync(connection, transaction, snapshot, actor, cancellationToken);
        await CommitAsync(transaction, snapshot.RunKey, cancellationToken);
        return saved;
    }

    internal static async Task<StoredReviewRun> SaveInTransactionAsync(SqlConnection connection, SqlTransaction transaction,
        PreparedReview snapshot, string actor, CancellationToken cancellationToken)
    {
        Validate(snapshot, actor);
        await using (var gate = new SqlCommand("""
            DECLARE @result int;
            EXEC @result=sys.sp_getapplock @Resource=@resource, @LockMode='Exclusive', @LockOwner='Transaction', @LockTimeout=10000;
            IF @result<0 THROW 51090, 'ExpertiseReview.PrepareLockUnavailable', 1;
            EXEC @result=sys.sp_getapplock @Resource=N'ulist:ai:prepare:persist', @LockMode='Exclusive', @LockOwner='Transaction', @LockTimeout=10000;
            IF @result<0 THROW 51092, 'ExpertiseReview.PersistenceLockUnavailable', 1;
            """, connection, transaction))
        {
            gate.Parameters.Add("@resource", SqlDbType.NVarChar, 255).Value = "ulist:ai:prepare:" + snapshot.RunKey;
            try { await gate.ExecuteNonQueryAsync(cancellationToken); }
            catch (SqlException ex) when (cancellationToken.IsCancellationRequested)
            { throw new OperationCanceledException("ExpertiseReview.PrepareCancelled", ex, cancellationToken); }
        }
        var saved = await ReadAsync(connection, transaction, snapshot.RunKey, cancellationToken);
        if (saved is null)
        {
            var id = Guid.NewGuid();
            await using var insert = new SqlCommand("""
                INSERT dbo.QC_EXPERTISE_AI_RUN
                  (RUN_ID,RUN_KEY,SCOPE_JSON,INPUT_HASH,RULES_HASH,RULES_SNAPSHOT,SETTINGS_JSON,STATUS,CREATED_BY,SCHEMA_VERSION)
                VALUES(@id,@key,@scope,@input,@rulesHash,@rules,@settings,'Prepared',@actor,1);
                INSERT dbo.QC_EXPERTISE_AI_RESULT
                  (RUN_ID,QC_RPT_SEQ,INPUT_HASH,PREVIOUS_TEXT,CURRENT_TEXT,DECISION_STATUS,REMARK_STATUS,
                   LOCAL_CHECK_JSON,MODEL_RESULT_JSON,FINAL_CODES_JSON,OPTION_REMARKS_JSON,NEEDS_REVIEW,UPDATED_AT)
                SELECT @id,qc,inputHash,previousText,currentText,'pending','pending',localJson,NULL,N'[]',N'[]',1,SYSDATETIMEOFFSET()
                FROM OPENJSON(@cases) WITH
                  (qc int '$.qc', inputHash char(64) '$.inputHash', previousText nvarchar(max) '$.previousText',
                   currentText nvarchar(max) '$.currentText', localJson nvarchar(max) '$.localJson');
                """, connection, transaction);
            insert.Parameters.Add("@id", SqlDbType.UniqueIdentifier).Value = id;
            insert.Parameters.Add("@key", SqlDbType.Char, 64).Value = snapshot.RunKey;
            insert.Parameters.Add("@input", SqlDbType.Char, 64).Value = snapshot.InputHash;
            insert.Parameters.Add("@rulesHash", SqlDbType.Char, 64).Value = snapshot.RulesHash;
            insert.Parameters.Add("@actor", SqlDbType.NVarChar, 12).Value = actor;
            AddJson(insert, "@scope", snapshot.ScopeJson); AddJson(insert, "@rules", snapshot.RulesJson);
            AddJson(insert, "@settings", snapshot.SettingsJson);
            AddJson(insert, "@cases", ReviewPreparation.CanonicalJson(snapshot.Cases.Select(c => new
            {
                Qc = c.Source.QcRptSeq, c.InputHash, c.Source.PreviousText, c.Source.CurrentText,
                LocalJson = ReviewPreparation.CanonicalJson(new LocalSnapshot(1,c,ExpertiseReviewRules.CheckLength(c.Source.CurrentText)))
            })));
            await insert.ExecuteNonQueryAsync(cancellationToken);
            saved = await ReadAsync(connection, transaction, snapshot.RunKey, cancellationToken) ?? throw Corrupt();
        }
        return saved;
    }

    internal static async Task CommitAsync(SqlTransaction transaction, string runKey, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        // Only an attempted commit is uncertain; earlier failures roll back on disposal.
        try { await transaction.CommitAsync(cancellationToken); }
        catch (Exception ex) { throw new ReviewCommitOutcomeUnknownException(runKey, ex); }
    }

    internal static void ValidateActor(string actor)
    {
        if (string.IsNullOrWhiteSpace(actor) || actor.Length > 12 || actor != actor.Trim() || actor.Any(char.IsControl))
            throw new ArgumentException("ExpertiseReview.ActorInvalid");
    }
    private static void Validate(PreparedReview snapshot, string actor)
    {
        ValidateActor(actor);
        try
        {
            var rebuilt = Rebuild(snapshot.ScopeJson, snapshot.RulesJson, snapshot.SettingsJson, snapshot.Cases.Select(c => c.Source));
            if (ReviewPreparation.CanonicalJson(snapshot) != ReviewPreparation.CanonicalJson(rebuilt)) throw Corrupt();
        }
        catch (Exception ex) when (IsSnapshotError(ex))
        { throw new ArgumentException("ExpertiseReview.SnapshotInvalid"); }

    }

    public async Task<StoredReviewRun?> FindByKeyAsync(string runKey, CancellationToken cancellationToken = default)
    {
        if (runKey.Length != 64 || runKey.Any(c => c is not (>= '0' and <= '9' or >= 'a' and <= 'f')))
            throw new ArgumentException("ExpertiseReview.RunKeyInvalid");
        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var transaction = (SqlTransaction)await connection.BeginTransactionAsync(IsolationLevel.RepeatableRead, cancellationToken);
        var result = await ReadAsync(connection, transaction, runKey, cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return result;
    }

    private static async Task<StoredReviewRun?> ReadAsync(SqlConnection connection, SqlTransaction transaction, string key, CancellationToken ct)
    {
        await using var query = new SqlCommand("""
            SELECT RUN_ID,STATUS,SCHEMA_VERSION,SCOPE_JSON,INPUT_HASH,RULES_HASH,RULES_SNAPSHOT,SETTINGS_JSON,JSON_VALUE(SCOPE_JSON,'$.origin')
            FROM dbo.QC_EXPERTISE_AI_RUN WHERE RUN_KEY=@key;
            SELECT r.RESULT_ID,r.QC_RPT_SEQ,r.INPUT_HASH,r.PREVIOUS_TEXT,r.CURRENT_TEXT,r.LOCAL_CHECK_JSON,
                   r.DECISION_STATUS,r.REMARK_STATUS,r.ROW_VERSION
            FROM dbo.QC_EXPERTISE_AI_RESULT r JOIN dbo.QC_EXPERTISE_AI_RUN n ON n.RUN_ID=r.RUN_ID
            WHERE n.RUN_KEY=@key ORDER BY r.QC_RPT_SEQ;
            """, connection, transaction);
        query.Parameters.Add("@key", SqlDbType.Char, 64).Value = key;
        await using var reader = await query.ExecuteReaderAsync(ct);
        if (!await reader.ReadAsync(ct)) return null;
        var id=reader.GetGuid(0); var status=reader.GetString(1); var version=reader.GetInt32(2);
        var scope=reader.GetString(3); var inputHash=reader.GetString(4); var rulesHash=reader.GetString(5);
        var rules=reader.GetString(6); var settings=reader.GetString(7);
        if(!reader.IsDBNull(8)&&reader.GetString(8)==LegacyPythonImportSnapshots.Origin)
            throw new ArgumentException("ExpertiseReview.LegacyRunNotExecutable");
        try
        {
            if (version != 1) throw Corrupt();
            var cases = new List<FrozenReviewCase>(); var results = new List<StoredReviewCase>();
            await reader.NextResultAsync(ct);
            while (await reader.ReadAsync(ct))
            {
                var local = JsonSerializer.Deserialize<LocalSnapshot>(reader.GetString(5), Json) ?? throw Corrupt();
                var frozen = local.FrozenCase;
                if (local.SchemaVersion != 1 || frozen.Source.QcRptSeq != reader.GetInt32(1)
                    || frozen.InputHash != reader.GetString(2) || frozen.Source.PreviousText != reader.GetString(3)
                    || frozen.Source.CurrentText != reader.GetString(4)
                    || local.LengthCheck != ExpertiseReviewRules.CheckLength(frozen.Source.CurrentText)) throw Corrupt();
                cases.Add(frozen);
                results.Add(new(reader.GetInt64(0),reader.GetInt32(1),reader.GetString(6),reader.GetString(7),(byte[])reader.GetValue(8)));
            }
            var rebuilt = Rebuild(scope,rules,settings,cases.Select(c=>c.Source));
            if (rebuilt.RunKey != key || rebuilt.InputHash != inputHash || rebuilt.RulesHash != rulesHash
                || rebuilt.ScopeJson != scope || rebuilt.RulesJson != rules || rebuilt.SettingsJson != settings
                || ReviewPreparation.CanonicalJson(rebuilt.Cases) != ReviewPreparation.CanonicalJson(cases)) throw Corrupt();
            return new(id,status,rebuilt,results.AsReadOnly());
        }
        catch (Exception ex) when (IsSnapshotError(ex)) { throw Corrupt(); }
    }
    private static PreparedReview Rebuild(string scope, string rules, string settings, IEnumerable<ReviewCase> cases)
        => ReviewPreparation.Prepare(JsonSerializer.Deserialize<ReviewScope>(scope,Json) ?? throw Corrupt(), cases,
            ReviewPreparation.ParseSettings(settings), JsonSerializer.Deserialize<ReviewRules>(rules,Json) ?? throw Corrupt());
    private static bool IsSnapshotError(Exception ex)
        => ex is JsonException or ArgumentException or InvalidDataException or NullReferenceException or InvalidOperationException;
    private static InvalidDataException Corrupt() => new("ExpertiseReview.SnapshotCorrupt");
    private static void AddJson(SqlCommand command, string name, string value)
        => command.Parameters.Add(name,SqlDbType.NVarChar,-1).Value=value;
}
