using Microsoft.Data.SqlClient;
namespace IPWeb.Ulist.IntegrationTests;

public sealed class ImportBatchCoreSchemaTests : IAsyncLifetime
{
    private readonly MaterialDatabaseTests fixture = new();
    public Task InitializeAsync() => fixture.InitializeAsync();
    public Task DisposeAsync() => fixture.DisposeAsync();

    [Fact]
    public async Task PersistentCoreSurvivesReconnectAndInstallerRerunPreservesCommittedData()
    {
        // Fixture commits and closes its connection before this independent connection reads it.
        var before = await ImportCliProcessDatabaseTests.Snapshot();
        await using var connection = await ContainerDatabaseTests.OpenAsync();
        await using (var query = new SqlCommand("""
            SELECT (SELECT COUNT(*) FROM dbo.ULIST_IMPORT_BATCH),
                   (SELECT COUNT(*) FROM dbo.ULIST_IMPORT_SELECTION),
                   (SELECT COUNT(*) FROM dbo.ULIST_IMPORT_ROW_MAP);
            """, connection))
        await using (var reader = await query.ExecuteReaderAsync())
        {
            Assert.True(await reader.ReadAsync());
            Assert.Equal(1, reader.GetInt32(0)); Assert.Equal(1, reader.GetInt32(1)); Assert.True(reader.GetInt32(2) > 0);
        }
        var sql = await File.ReadAllTextAsync(Path.Combine(AppContext.BaseDirectory, "Fixtures", "create-import-batch-core.sql"));
        await using (var install = new SqlCommand(sql, connection))
        {
            var error = await Assert.ThrowsAsync<SqlException>(() => install.ExecuteNonQueryAsync());
            Assert.Equal(51041, error.Number);
        }
        await using (var transaction = new SqlCommand("SELECT @@TRANCOUNT", connection))
            Assert.Equal(0, Convert.ToInt32(await transaction.ExecuteScalarAsync()));
        Assert.Equal(before, await ImportCliProcessDatabaseTests.Snapshot());
    }

    [Fact]
    public async Task CoreHasExpectedCompositeKeysAndTrustedNonCascadingBatchForeignKeys()
    {
        await using var connection = await ContainerDatabaseTests.OpenAsync();
        await using var query = new SqlCommand("""
            SELECT T.name,C.name FROM sys.tables T JOIN sys.indexes I ON I.object_id=T.object_id AND I.is_primary_key=1
            JOIN sys.index_columns IC ON IC.object_id=I.object_id AND IC.index_id=I.index_id
            JOIN sys.columns C ON C.object_id=IC.object_id AND C.column_id=IC.column_id
            WHERE SCHEMA_NAME(T.schema_id)='dbo' AND T.name IN ('ULIST_IMPORT_BATCH','ULIST_IMPORT_SELECTION','ULIST_IMPORT_ROW_MAP')
            ORDER BY T.name,IC.key_ordinal;
            SELECT OBJECT_NAME(parent_object_id),OBJECT_NAME(referenced_object_id),delete_referential_action,
                   update_referential_action,is_disabled,is_not_trusted FROM sys.foreign_keys
            WHERE OBJECT_SCHEMA_NAME(parent_object_id)='dbo' AND OBJECT_NAME(parent_object_id) IN ('ULIST_IMPORT_SELECTION','ULIST_IMPORT_ROW_MAP')
            ORDER BY OBJECT_NAME(parent_object_id);
            """, connection);
        await using var reader = await query.ExecuteReaderAsync();
        var keys = new List<string>(); while (await reader.ReadAsync()) keys.Add(reader.GetString(0) + ":" + reader.GetString(1));
        Assert.Equal(new[] { "ULIST_IMPORT_BATCH:BATCH_ID", "ULIST_IMPORT_ROW_MAP:BATCH_ID", "ULIST_IMPORT_ROW_MAP:TARGET_TABLE", "ULIST_IMPORT_ROW_MAP:TARGET_KEY",
            "ULIST_IMPORT_SELECTION:YEAR", "ULIST_IMPORT_SELECTION:SEMESTER", "ULIST_IMPORT_SELECTION:SECTION", "ULIST_IMPORT_SELECTION:PROVIDER" }, keys);
        Assert.True(await reader.NextResultAsync()); var count = 0;
        while (await reader.ReadAsync())
        {
            count++; Assert.Equal("ULIST_IMPORT_BATCH", reader.GetString(1));
            Assert.Equal((byte)0, reader.GetByte(2)); Assert.Equal((byte)0, reader.GetByte(3));
            Assert.False(reader.GetBoolean(4)); Assert.False(reader.GetBoolean(5));
        }
        Assert.Equal(2, count);
    }

    [Fact]
    public async Task UnknownBatchReferencesAndDuplicateSelectionAreRejected()
    {
        await using var connection = await ContainerDatabaseTests.OpenAsync();
        foreach (var sql in new[]
        {
            "INSERT dbo.ULIST_IMPORT_SELECTION([YEAR],SEMESTER,SECTION,PROVIDER,BATCH_ID) VALUES(115,1,'first','HEDB','missing-batch')",
            "INSERT dbo.ULIST_IMPORT_ROW_MAP(BATCH_ID,SOURCE_ROW_ID,PROVIDER,TARGET_TABLE,KEY_COLUMN,TARGET_KEY,TOKEN) VALUES('missing-batch','source','HEDB','SYS_B_TEACHER','TEACHER_KEY','test','token')"
        })
        {
            await using var query = new SqlCommand(sql, connection);
            var error = await Assert.ThrowsAsync<SqlException>(() => query.ExecuteNonQueryAsync());
            Assert.Equal(547, error.Number);
        }
        await using var duplicate = new SqlCommand("INSERT dbo.ULIST_IMPORT_SELECTION SELECT * FROM dbo.ULIST_IMPORT_SELECTION", connection);
        var duplicateError = await Assert.ThrowsAsync<SqlException>(() => duplicate.ExecuteNonQueryAsync());
        Assert.Equal(2627, duplicateError.Number);
    }
}
