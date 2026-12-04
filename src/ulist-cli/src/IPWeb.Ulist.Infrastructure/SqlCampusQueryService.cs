using System.Data;
using Microsoft.Data.SqlClient;
using IPWeb.Ulist.Application;
using IPWeb.Ulist.Domain.Campuses;
namespace IPWeb.Ulist.Infrastructure;

/// <summary>唯讀載入最新公開SECOND；一個連線、一個參數化SELECT，不逐校查詢。</summary>
public sealed class SqlCampusQueryService(string connectionString) : ICampusQueryService
{
    public async Task<CampusSnapshot> ReadPublishedSecondAsync(CampusQueryScope scope, CancellationToken cancellationToken)
    {
        if (scope.Year is < 0 || scope.Semester is not (null or 1 or 2))
            throw new ArgumentException("InvalidCampusScope", nameof(scope));
        var builder = new SqlConnectionStringBuilder(connectionString)
        {
            ApplicationIntent = ApplicationIntent.ReadOnly,
            ApplicationName = "UlistCampusReadOnly",
            ConnectTimeout = 15
        };
        await using var connection = new SqlConnection(builder.ConnectionString);
        await connection.OpenAsync(cancellationToken);
        using var stream = typeof(SqlCampusQueryService).Assembly.GetManifestResourceStream(
            "IPWeb.Ulist.Infrastructure.Sql.ReadCampusBaseline.sql")!;
        using var text = new StreamReader(stream);
        await using var command = new SqlCommand(await text.ReadToEndAsync(cancellationToken), connection) { CommandTimeout = 30 };
        command.Parameters.Add("@Section", SqlDbType.NVarChar, 12).Value = "SECOND";
        command.Parameters.Add("@Year", SqlDbType.Int).Value = (object?)scope.Year ?? DBNull.Value;
        command.Parameters.Add("@Semester", SqlDbType.Int).Value = (object?)scope.Semester ?? DBNull.Value;
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        CampusSnapshot? snapshot = null;
        var rows = new List<CampusBaselineRow>();
        while (await reader.ReadAsync(cancellationToken))
        {
            var key = reader.GetString(0);
            var year = reader.GetInt32(1);
            var semester = reader.GetInt32(2);
            snapshot ??= new(year, semester, "second", key, rows.AsReadOnly());
            if (snapshot.PeriodKey != key || snapshot.Year != year || snapshot.Semester != semester)
                throw new InvalidOperationException("AmbiguousLatestCampusPeriod");
            if (!reader.IsDBNull(9))
                rows.Add(new(reader.GetString(3), reader.GetString(4), ReadNullable(reader, 5),
                    ReadNullable(reader, 6), ReadNullable(reader, 7), reader.GetString(8), reader.GetString(9), ReadNullable(reader, 10),
                    new(ReadNullable(reader, 11), ReadNullable(reader, 12), ReadNullable(reader, 13), ReadNullable(reader, 14),
                        ReadNullable(reader, 15), ReadNullable(reader, 16), ReadNullable(reader, 17), ReadNullable(reader, 18), ReadNullable(reader, 19))));
        }
        return snapshot ?? throw new InvalidOperationException("CampusBaselineNotFound");
    }

    private static string? ReadNullable(SqlDataReader reader, int ordinal) =>
        reader.IsDBNull(ordinal) ? null : Convert.ToString(reader.GetValue(ordinal), System.Globalization.CultureInfo.InvariantCulture);
}
