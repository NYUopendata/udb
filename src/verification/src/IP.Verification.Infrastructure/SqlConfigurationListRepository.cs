using System.Data;
using System.Text.Json;
using IP.Verification.Application.Persistence;
using IP.Verification.Contracts;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Infrastructure;

public sealed class SqlConfigurationListRepository(IsolatedSqlDatabase database) : IConfigurationListRepository
{
    public Task<IReadOnlyList<StageSnapshot>> ReadStagesAsync(string parent, IReadOnlyList<string> names, CancellationToken cancellationToken)
        => Read(parent, names, true, """
            SELECT s.Stage,s.OpenTimeUtc,s.CloseTimeUtc,s.Version,s.CreatedAtUtc
            FROM verification.VerificationStage s
            WHERE s.PeriodId=@period AND s.Stage IN (SELECT value COLLATE Latin1_General_100_BIN2 FROM OPENJSON(@ids))
            """, reader => new StageSnapshot(parent + "/stages/" + reader.GetString(0), Utc(reader.GetDateTime(1)), Utc(reader.GetDateTime(2)),
                Etag((byte[])reader[3]), reader.IsDBNull(4) ? null : Utc(reader.GetDateTime(4))), cancellationToken);
    public Task<IReadOnlyList<ReportConfigSnapshot>> ReadConfigsAsync(string parent, IReadOnlyList<string> names, CancellationToken cancellationToken)
        => Read(parent, names, false, """
            SELECT c.ConfigId,c.ReportId,c.Stage,c.State,c.Version,c.ClosedAtUtc,c.DisplayOrder,c.CreatedAtUtc,c.UpdatedAtUtc
            FROM verification.ReportConfig c
            WHERE c.PeriodId=@period AND c.ConfigId IN (SELECT value COLLATE Latin1_General_100_BIN2 FROM OPENJSON(@ids))
            """, reader => new ReportConfigSnapshot(parent + "/reportConfigs/" + reader.GetString(0), reader.GetString(1), reader.GetString(2), reader.GetString(3),
                Etag((byte[])reader[4]), reader.IsDBNull(5) ? null : Utc(reader.GetDateTime(5)), reader.IsDBNull(6) ? null : reader.GetInt32(6),
                reader.IsDBNull(7) ? null : Utc(reader.GetDateTime(7)), reader.IsDBNull(8) ? null : Utc(reader.GetDateTime(8))), cancellationToken);

    private async Task<IReadOnlyList<T>> Read<T>(string parent, IReadOnlyList<string> names, bool stages, string sql,
        Func<SqlDataReader, T> map, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested(); ArgumentNullException.ThrowIfNull(names);
        if (!VerificationResourceName.TryParse(parent, out var parsed) || parsed!.School is not null)
            throw new ArgumentException("Invalid collection parent.");
        var ids = new SortedSet<string>(StringComparer.Ordinal);
        foreach (var name in names)
        {
            if (stages)
            {
                if (!VerificationStageName.TryParse(name, out var stage) || stage!.Period != parsed.Period) throw new ArgumentException("Invalid readable stage scope.");
                ids.Add(stage.Stage);
            }
            else
            {
                if (!ReportConfigName.TryParse(name, out var config) || config!.Period != parsed.Period) throw new ArgumentException("Invalid readable configuration scope.");
                ids.Add(config.Config);
            }
        }
        if (ids.Count == 0) return [];
        await using var connection = await database.OpenAsync(cancellationToken);
        await using var transaction = (SqlTransaction)await connection.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
        using var command = new SqlCommand(sql, connection, transaction);
        command.Parameters.Add("@period", SqlDbType.VarChar, 63).Value = parsed.Period;
        command.Parameters.Add("@ids", SqlDbType.NVarChar, -1).Value = JsonSerializer.Serialize(ids);
        var results = new List<T>();
        await using (var reader = await command.ExecuteReaderAsync(cancellationToken))
            while (await reader.ReadAsync(cancellationToken)) results.Add(map(reader));
        await transaction.CommitAsync(cancellationToken); return results;
    }
    private static DateTimeOffset Utc(DateTime value) => new(DateTime.SpecifyKind(value, DateTimeKind.Utc));
    private static string Etag(byte[] version) => "\"" + Convert.ToBase64String(version) + "\"";
}
