using System.Data;
using Microsoft.Data.SqlClient;
using IPWeb.Ulist.Infrastructure;

[assembly: CollectionBehavior(DisableTestParallelization = true)]
namespace IPWeb.Ulist.IntegrationTests;

/// <summary>只能由test-full-schema.py啟動；缺少隔離容器設定直接失敗，不略過測試。</summary>
public sealed class ContainerDatabaseTests
{
    internal static async Task<SqlConnection> OpenAsync()
    {
        var path = Environment.GetEnvironmentVariable("ULIST_CONTAINER_CONNECTION_FILE")
            ?? throw new InvalidOperationException("IsolatedContainerRequired");
        return await OpenAsync(await File.ReadAllTextAsync(path));
    }

    internal static async Task<SqlConnection> OpenAsync(string connectionString)
    {
        var builder = new SqlConnectionStringBuilder(connectionString);
        if (!builder.DataSource.StartsWith("127.0.0.1,", StringComparison.Ordinal) ||
            builder.InitialCatalog != "UlistSchemaAcceptance")
            throw new InvalidOperationException("IsolatedContainerRequired");
        var connection = new SqlConnection(builder.ConnectionString);
        await connection.OpenAsync();
        try
        {
            using var marker = new SqlCommand("SELECT CONVERT(nvarchar(50),value) FROM sys.extended_properties WHERE class=0 AND name=N'UlistAcceptancePurpose'", connection);
            if (!Equals(await marker.ExecuteScalarAsync(), "schema-write"))
                throw new InvalidOperationException("ContainerMarkerMissing");
            return connection;
        }
        catch { await connection.DisposeAsync(); throw; }
    }

    private static async Task ResetSequenceAsync(long value)
    {
        await using var connection = await OpenAsync();
        await using var command = new SqlCommand("DELETE dbo.SYS_SEQ WHERE ID='SEQ_RPT'; INSERT dbo.SYS_SEQ(ID,NOW_VALUE) VALUES ('SEQ_RPT',@Value)", connection);
        command.Parameters.Add("@Value", SqlDbType.BigInt).Value = value;
        await command.ExecuteNonQueryAsync();
    }

    private static async Task<long> CurrentSequenceAsync()
    {
        await using var connection = await OpenAsync();
        await using var command = new SqlCommand("SELECT NOW_VALUE FROM dbo.SYS_SEQ WHERE ID='SEQ_RPT'", connection);
        return (long)(await command.ExecuteScalarAsync())!;
    }

    [Fact]
    public async Task Reservation_UsesLegacyHexFormat_AndRollsBackWithBusinessRow()
    {
        await ResetSequenceAsync(254);
        await using (var connection = await OpenAsync())
        await using (var transaction = (SqlTransaction)await connection.BeginTransactionAsync())
        {
            var keys = await new SqlReportKeyAllocator().ReserveAsync(connection, transaction, 3);
            Assert.Equal(new[] { "0000000000FF", "000000000100", "000000000101" }, keys);
            await using var insert = new SqlCommand("INSERT dbo.SYS_B_COLLEGE(COLLEGE_KEY,COLLEGE_SERIAL_KEY,UNIVERSITY_KEY,CUSTOMIEZ_COLLEGE_ID,COLLEGE_NAME,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY) VALUES (@Key,1,'parent','college',N'測試學院','N','2026/11/02 00:00:00','test',1)", connection, transaction);
            insert.Parameters.Add("@Key", SqlDbType.NVarChar, 12).Value = keys[0];
            await insert.ExecuteNonQueryAsync();
            await transaction.RollbackAsync();
        }
        Assert.Equal(254, await CurrentSequenceAsync());
        await using var verify = await OpenAsync();
        await using var query = new SqlCommand("SELECT COUNT(*) FROM dbo.SYS_B_COLLEGE", verify);
        Assert.Equal(0, (int)(await query.ExecuteScalarAsync())!);
    }

    [Fact]
    public async Task ConcurrentReservations_HaveNoOverlappingKeys()
    {
        await ResetSequenceAsync(0);
        async Task<IReadOnlyList<string>> Reserve()
        {
            await using var connection = await OpenAsync();
            await using var transaction = (SqlTransaction)await connection.BeginTransactionAsync();
            var keys = await new SqlReportKeyAllocator().ReserveAsync(connection, transaction, 100);
            await transaction.CommitAsync();
            return keys;
        }
        var results = await Task.WhenAll(Enumerable.Range(0, 8).Select(_ => Reserve()));
        var actual = results.SelectMany(r => r).OrderBy(k => k, StringComparer.Ordinal).ToArray();
        Assert.Equal(Enumerable.Range(1, 800).Select(i => i.ToString("X12")), actual);
        Assert.Equal(800, await CurrentSequenceAsync());
    }

    [Fact]
    public async Task Int32CapacityExceeded_DoesNotAdvanceSequence()
    {
        await ResetSequenceAsync(int.MaxValue - 1);
        await using var connection = await OpenAsync();
        await using var transaction = (SqlTransaction)await connection.BeginTransactionAsync();
        var error = await Assert.ThrowsAsync<SqlException>(() => new SqlReportKeyAllocator().ReserveAsync(connection, transaction, 2));
        Assert.Equal(51002, error.Number);
        await transaction.RollbackAsync();
        Assert.Equal(int.MaxValue - 1, await CurrentSequenceAsync());
    }

    [Fact]
    public async Task ZeroCount_ReturnsNoKeys_WithoutAdvancingSequence()
    {
        await ResetSequenceAsync(99);
        await using var connection = await OpenAsync();
        await using var transaction = (SqlTransaction)await connection.BeginTransactionAsync();
        Assert.Empty(await new SqlReportKeyAllocator().ReserveAsync(connection, transaction, 0));
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => new SqlReportKeyAllocator().ReserveAsync(connection, transaction, -1));
        await transaction.CommitAsync();
        Assert.Equal(99, await CurrentSequenceAsync());
    }

    [Fact]
    public async Task MissingSequence_FailsWithoutCreatingIt()
    {
        await using var connection = await OpenAsync();
        await using var transaction = (SqlTransaction)await connection.BeginTransactionAsync();
        await using (var delete = new SqlCommand("DELETE dbo.SYS_SEQ WHERE ID='SEQ_RPT'", connection, transaction))
            await delete.ExecuteNonQueryAsync();
        var error = await Assert.ThrowsAsync<SqlException>(() => new SqlReportKeyAllocator().ReserveAsync(connection, transaction, 1));
        Assert.Equal(51001, error.Number);
        await transaction.RollbackAsync();
    }

    [Fact]
    public async Task TransactionFromAnotherConnection_IsRejected()
    {
        await using var first = await OpenAsync();
        await using var second = await OpenAsync();
        await using var transaction = (SqlTransaction)await first.BeginTransactionAsync();
        await Assert.ThrowsAsync<ArgumentException>(() => new SqlReportKeyAllocator().ReserveAsync(second, transaction, 1));
        await transaction.RollbackAsync();
    }

    [Theory]
    [InlineData("teacher", 450)]
    [InlineData("material", 250)]
    public async Task ExpertiseStorage_AcceptsBoundary_RejectsOverflowWithoutTruncation(string target, int length)
    {
        await using var connection = await OpenAsync();
        await using var transaction = (SqlTransaction)await connection.BeginTransactionAsync();
        var sql = target switch
        {
            "teacher" => "INSERT dbo.SYS_B_TEACHER(TEACHER_KEY,TEACHER_SERIAL_KEY,RPT_MST_KEY,TEACHER_TYPE,TEACHER_NAME,EXPERTISE,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY) VALUES ('probe',1,'period','Teacher',N'測試人員',@Expertise,'N','2026/11/02 00:00:00','test',1); SELECT EXPERTISE FROM dbo.SYS_B_TEACHER WHERE TEACHER_KEY='probe'",
            "material" => "INSERT dbo.SYS_RPT_TEACHER_QUERY(TEACHER_QUERY_KEY,TEACHER_QUERY_SERIAL_KEY,EXPERTISE,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY) VALUES ('probe',1,@Expertise,'N','2026/11/02 00:00:00','test',1); SELECT EXPERTISE FROM dbo.SYS_RPT_TEACHER_QUERY WHERE TEACHER_QUERY_KEY='probe'",
            _ => throw new ArgumentException("UnknownTestTarget")
        };
        await using var command = new SqlCommand(sql, connection, transaction);
        // Unbounded parameter deliberately prevents the client from silently
        // shortening the value before SQL Server checks the actual column.
        var parameter = command.Parameters.Add("@Expertise", SqlDbType.NVarChar, -1);
        parameter.Value = new string('文', length);
        Assert.Equal(parameter.Value, await command.ExecuteScalarAsync());
        transaction.Save("before_overflow");
        await using (var clear = new SqlCommand(target == "teacher"
            ? "DELETE dbo.SYS_B_TEACHER WHERE TEACHER_KEY='probe'"
            : "DELETE dbo.SYS_RPT_TEACHER_QUERY WHERE TEACHER_QUERY_KEY='probe'", connection, transaction))
            await clear.ExecuteNonQueryAsync();
        parameter.Value = new string('文', length + 1);
        var error = await Assert.ThrowsAsync<SqlException>(() => command.ExecuteScalarAsync());
        Assert.Contains(error.Number, new[] { 2628, 8152 });
        transaction.Rollback("before_overflow");
        await using var verify = new SqlCommand(target == "teacher"
            ? "SELECT EXPERTISE FROM dbo.SYS_B_TEACHER WHERE TEACHER_KEY='probe'"
            : "SELECT EXPERTISE FROM dbo.SYS_RPT_TEACHER_QUERY WHERE TEACHER_QUERY_KEY='probe'", connection, transaction);
        Assert.Equal(new string('文', length), await verify.ExecuteScalarAsync());
        await transaction.RollbackAsync();
    }

    [Theory]
    [InlineData("1.25", "1")]
    [InlineData("1.50", "2")]
    [InlineData("-1.50", "-2")]
    public async Task BulkCopyDecimal_ToLegacyScaleZero_RecordsActualStorage(string source, string expected)
    {
        await using var connection = await OpenAsync();
        await using var transaction = (SqlTransaction)await connection.BeginTransactionAsync();
        var table = new DataTable();
        foreach (var name in new[] { "DEP_DET_KEY", "CUSTOMIEZ_SYSTEM_ID", "DEPARTMENT_KEY", "DEP_DET_ID", "ACTIVE", "TRX_DATE", "TRX_USER_KEY" })
            table.Columns.Add(name, typeof(string));
        table.Columns.Add("DEP_DET_SERIAL_KEY", typeof(int));
        table.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
        table.Columns.Add("REQUIRED_YEAR", typeof(decimal));
        table.Rows.Add("probe", "system", "department", "edusystem", "N", "2026/11/02 00:00:00", "test", 1, 1,
            decimal.Parse(source, System.Globalization.CultureInfo.InvariantCulture));
        using var bulk = new SqlBulkCopy(connection, SqlBulkCopyOptions.Default, transaction) { DestinationTableName = "dbo.SYS_B_DEP_DET" };
        foreach (DataColumn column in table.Columns) bulk.ColumnMappings.Add(column.ColumnName, column.ColumnName);
        await bulk.WriteToServerAsync(table);
        await using var query = new SqlCommand("SELECT REQUIRED_YEAR FROM dbo.SYS_B_DEP_DET WHERE DEP_DET_KEY='probe'", connection, transaction);
        Assert.Equal(decimal.Parse(expected, System.Globalization.CultureInfo.InvariantCulture), (decimal)(await query.ExecuteScalarAsync())!);
        await transaction.RollbackAsync();
    }
}
