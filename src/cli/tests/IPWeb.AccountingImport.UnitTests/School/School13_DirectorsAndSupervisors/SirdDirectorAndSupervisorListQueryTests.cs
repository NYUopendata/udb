using System.Data;
using IPWeb.AccountingImport.Cli.Queries;
using NSubstitute;
namespace IPWeb.AccountingImport.UnitTests;

public sealed class SirdDirectorAndSupervisorListQueryTests
{
    [Theory]
    [InlineData("CURRENT")]
    [InlineData("current")]
    [InlineData(" CURRENT ")]
    [InlineData("\u00a0CURRENT\u00a0")]
    public void Current_uses_CSharp_ToUpper_Trim_and_returns_raw_key(string state) { var f = Db([("  RAWKEY  ", "0001", false, state)]); Assert.Equal("  RAWKEY  ", new DapperSirdDirectorAndSupervisorListQueryService(f.Factory).GetUniversityKey("0001")); }
    [Theory]
    [InlineData(null, false, "0001")]
    [InlineData("OLD", false, "0001")]
    [InlineData("CURRENT", true, "0001")]
    [InlineData("CURRENT", false, "1")]
    public void Missing_state_old_or_nonexact_ID_has_no_match(string? state, bool old, string id) { var f = Db([("U", id, old, state)]); Assert.Null(new DapperSirdDirectorAndSupervisorListQueryService(f.Factory).GetUniversityKey("0001")); }
    [Fact] public void First_current_duplicate_and_one_snapshot_are_preserved() { var f = Db([("old", "0001", false, "OLD"), (" FIRST ", "0001", false, "CURRENT"), ("SECOND", "0001", false, "CURRENT"), ("OTHER", "0002", false, "CURRENT")]); var q = new DapperSirdDirectorAndSupervisorListQueryService(f.Factory); Assert.Equal(" FIRST ", q.GetUniversityKey("0001")); Assert.Equal("OTHER", q.GetUniversityKey("0002")); Assert.Equal(1, f.Reads()); Assert.Contains("ACTIVE", f.Command.CommandText); Assert.Contains("ORDER BY", f.Command.CommandText, StringComparison.OrdinalIgnoreCase); Assert.Contains("OPENDATA_B_SBRD_UNIVERSITY_MTL", f.Command.CommandText); Assert.Equal(2, System.Text.RegularExpressions.Regex.Matches(f.Command.CommandText, "SSYS_COMBOBOX_LIST").Count); Assert.DoesNotContain("DISTINCT", f.Command.CommandText, StringComparison.OrdinalIgnoreCase); }
    private static (IDbConnectionFactory Factory, IDbCommand Command, Func<int> Reads) Db((string Key, string Id, bool Old, string? State)[] rows)
    {
        var table = new DataTable(); table.Columns.Add("UniversityKey", typeof(string)); table.Columns.Add("UniversityId", typeof(string)); table.Columns.Add("IsOld", typeof(bool)); table.Columns.Add("State", typeof(string)); foreach (var r in rows) table.Rows.Add(r.Key, r.Id, r.Old, (object?)r.State ?? DBNull.Value);
        var factory = Substitute.For<IDbConnectionFactory>(); var connection = Substitute.For<IDbConnection>(); connection.State.Returns(ConnectionState.Open); factory.CreateConnection().Returns(connection); var command = Substitute.For<IDbCommand>(); connection.CreateCommand().Returns(command); var count = 0; command.ExecuteReader(Arg.Any<CommandBehavior>()).Returns(_ => { count++; return table.CreateDataReader(); }); return (factory, command, () => count);
    }
}
