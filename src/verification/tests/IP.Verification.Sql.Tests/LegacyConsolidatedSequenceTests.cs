using System.Data;
using System.Globalization;
using IP.Verification.Infrastructure;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Sql.Tests;

public sealed class LegacyConsolidatedSequenceTests
{
    [Fact]
    public async Task Concurrent_committed_allocations_return_distinct_legacy_keys()
    {
        var keys = await Task.WhenAll(Allocate(true), Allocate(true));
        Assert.Equal(12, keys[0].Length);
        Assert.Equal(12, keys[1].Length);
        Assert.NotEqual(keys[0], keys[1]);
        Assert.Equal(1, Math.Abs(long.Parse(keys[0], NumberStyles.HexNumber, CultureInfo.InvariantCulture)
            - long.Parse(keys[1], NumberStyles.HexNumber, CultureInfo.InvariantCulture)));
    }

    [Fact]
    public async Task Rolled_back_reservation_is_available_to_the_next_transaction()
    {
        var abandoned = await Allocate(false);
        var next = await Allocate(false);
        Assert.Equal(abandoned, next);
    }

    [Fact]
    public async Task Exhausted_sequence_fails_without_advancing_or_wrapping()
    {
        await using var connection = await Database().OpenAsync();
        await using var transaction = (SqlTransaction)await connection.BeginTransactionAsync(IsolationLevel.Serializable);
        using var limit = new SqlCommand("UPDATE dbo.SYS_SEQ SET MAX_VAL=NOW_VALUE WHERE ID=@id", connection, transaction);
        limit.Parameters.Add("@id", SqlDbType.VarChar, 20).Value = Sequence();
        await limit.ExecuteNonQueryAsync();
        var error = await Record.ExceptionAsync(() => new LegacySequenceAllocator().AllocateAsync(connection, transaction, Sequence()));
        using var check = new SqlCommand("SELECT NOW_VALUE,MAX_VAL FROM dbo.SYS_SEQ WHERE ID=@id", connection, transaction);
        check.Parameters.Add("@id", SqlDbType.VarChar, 20).Value = Sequence();
        await using var reader = await check.ExecuteReaderAsync();
        var found = await reader.ReadAsync();
        Assert.IsType<InvalidOperationException>(error);
        Assert.True(found);
        Assert.Equal(reader.GetInt64(1), reader.GetInt64(0));
    }

    private LegacyConsolidatedSqlDatabase Database() => new(
        Environment.GetEnvironmentVariable("VERIFICATION_CONSOLIDATED_CONNECTION") ?? throw new InvalidOperationException("SQL connection required."),
        Environment.GetEnvironmentVariable("VERIFICATION_SQL_MACHINE") ?? throw new InvalidOperationException("SQL machine required."));

    private string Sequence() => Environment.GetEnvironmentVariable("VERIFICATION_CONSOLIDATED_SEQUENCE")
        ?? throw new InvalidOperationException("Guarded sequence fixture required.");

    private async Task<string> Allocate(bool commit)
    {
        await using var connection = await Database().OpenAsync();
        await using var transaction = (SqlTransaction)await connection.BeginTransactionAsync(IsolationLevel.Serializable);
        var key = await new LegacySequenceAllocator().AllocateAsync(connection, transaction, Sequence());
        if (commit) await transaction.CommitAsync();
        else await transaction.RollbackAsync();
        return key;
    }
}
