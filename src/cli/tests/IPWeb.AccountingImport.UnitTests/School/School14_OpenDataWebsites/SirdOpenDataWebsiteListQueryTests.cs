using System.Data;
using IPWeb.AccountingImport.Cli.Queries;
using NSubstitute;
namespace IPWeb.AccountingImport.UnitTests;

public sealed class SirdOpenDataWebsiteListQueryTests
{
    [Theory]
    [InlineData("  FIRST  ", "FIRST")]
    [InlineData(null, "")]
    [InlineData("", "")]
    public void Unfiltered_first_scalar_key_is_trimmed_and_missing_empty(string? key, string expected)
    { var f = Substitute.For<IDbConnectionFactory>(); var c = Substitute.For<IDbConnection>(); c.State.Returns(ConnectionState.Open); f.CreateConnection().Returns(c); var cmd = Substitute.For<IDbCommand>(); c.CreateCommand().Returns(cmd); cmd.CreateParameter().Returns(_ => new Microsoft.Data.SqlClient.SqlParameter()); var parameters = new List<object>(); var collection = Substitute.For<IDataParameterCollection>(); collection.Add(Arg.Any<object>()).Returns(x => { parameters.Add(x[0]); return parameters.Count - 1; }); cmd.Parameters.Returns(collection); cmd.ExecuteScalar().Returns(key); Assert.Equal(expected, new DapperSirdOpenDataWebsiteListQueryService(f).GetUniversityKey("0001")); Assert.Contains("RIGHT('00'+CAST(UNIVERSITY_ID AS VARCHAR),4)=@Id", cmd.CommandText); foreach (var forbidden in new[] { "ACTIVE", "IS_OLD", "CURRENT", "ORDER BY", "DISTINCT" }) Assert.DoesNotContain(forbidden, cmd.CommandText, StringComparison.OrdinalIgnoreCase); Assert.Equal("0001", Assert.Single(parameters.OfType<IDbDataParameter>()).Value); }
}
