using System.Data;
using Microsoft.Data.SqlClient;
using IPWeb.Ulist.Application;

namespace IPWeb.Ulist.Infrastructure;

/// <summary>一批一次查詢期間、學制與縣市字典；不篩ACTIVE、不逐列查詢。</summary>
public sealed class SqlImportReferenceQueryService(string connectionString) : IImportReferenceQueryService
{
    public async Task<ImportReferenceSnapshot> ReadAsync(ImportScope scope, CancellationToken cancellationToken)
    {
        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT PERIOD_KEY FROM dbo.SYS_B_PERIOD WHERE [YEAR]=@year AND SEMESTER=@semester;
            SELECT SYSTEM_DET_KEY,SCHOOL_SYSTEM,DATABASE_DATA_CODE FROM dbo.SYS_SYSTEM_DET;
            SELECT DATA_ID,DATA_NAME FROM dbo.SSYS_COMBOBOX_LIST WHERE DATA_TYPE=N'CITY';
            """;
        command.Parameters.Add("@year", SqlDbType.Int).Value = scope.Year;
        command.Parameters.Add("@semester", SqlDbType.Int).Value = scope.Semester;
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        var periods = new List<string>();
        while (await reader.ReadAsync(cancellationToken)) periods.Add(reader.GetString(0));
        if (periods.Count != 1) throw new InvalidOperationException("ImportPeriodMissingOrAmbiguous");
        await reader.NextResultAsync(cancellationToken);
        var systems = new List<SchoolSystemReference>();
        while (await reader.ReadAsync(cancellationToken)) systems.Add(new(reader.GetString(0), reader.IsDBNull(1) ? null : reader.GetString(1), reader.IsDBNull(2) ? null : reader.GetString(2)));
        await reader.NextResultAsync(cancellationToken);
        var cities = new List<CityReference>();
        while (await reader.ReadAsync(cancellationToken))
            if (!reader.IsDBNull(0) && !reader.IsDBNull(1)) cities.Add(new(reader.GetString(0), reader.GetString(1)));
        return new(periods[0], systems, cities);
    }
}
