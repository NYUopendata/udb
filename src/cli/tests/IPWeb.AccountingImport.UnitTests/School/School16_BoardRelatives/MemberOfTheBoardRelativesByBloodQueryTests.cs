using System.Data;
using IPWeb.AccountingImport.Cli.Queries;
using NSubstitute;
namespace IPWeb.AccountingImport.UnitTests;

public sealed class MemberOfTheBoardRelativesByBloodQueryTests
{
    [Theory]
    [InlineData(false, "HISTORY", " FIRST ")]
    [InlineData(true, "CURRENT", " OLD ")]
    [InlineData(false, null, " ")]
    public void Active_list_first_exact_preserves_old_rawkey_without_current_filter(bool old, string? state, string key) { var table = new DataTable(); table.Columns.Add("UniversityKey", typeof(string)); table.Columns.Add("UniversityId", typeof(string)); table.Columns.Add("IsOld", typeof(bool)); table.Columns.Add("State", typeof(string)); table.Rows.Add("OTHER", "1", false, "CURRENT"); table.Rows.Add(key, "0001", old, (object?)state ?? DBNull.Value); table.Rows.Add("SECOND", "0001", false, "CURRENT"); var factory = Substitute.For<IDbConnectionFactory>(); var connection = Substitute.For<IDbConnection>(); connection.State.Returns(ConnectionState.Open); factory.CreateConnection().Returns(connection); var commands = new List<string>(); connection.CreateCommand().Returns(_ => { var cmd = Substitute.For<IDbCommand>(); cmd.CreateParameter().Returns(_ => new Microsoft.Data.SqlClient.SqlParameter()); cmd.Parameters.Returns(Substitute.For<IDataParameterCollection>()); cmd.ExecuteReader(Arg.Any<CommandBehavior>()).Returns(_ => { commands.Add(cmd.CommandText); return table.CreateDataReader(); }); return cmd; }); var q = new DapperMemberOfTheBoardRelativesByBloodQueryService(factory); var result = q.FindUniversity("0001"); Assert.NotNull(result); Assert.Equal(key, result.UniversityKey); Assert.Equal(old, result.IsOld); Assert.Null(q.FindUniversity("0002")); var sql = Assert.Single(commands); Assert.Contains("WHERE u.ACTIVE='Y'", sql); Assert.Contains("ORDER BY UNIVERSITY_ID", sql); Assert.Contains("LEFT JOIN", sql); Assert.DoesNotContain("CURRENT", sql); Assert.DoesNotContain("SEQ_RPT", sql); }
}
