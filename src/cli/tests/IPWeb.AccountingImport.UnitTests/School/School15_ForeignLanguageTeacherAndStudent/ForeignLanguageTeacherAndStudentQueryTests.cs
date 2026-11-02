using System.Data;
using IPWeb.AccountingImport.Cli.Queries;
using NSubstitute;
namespace IPWeb.AccountingImport.UnitTests;

public sealed class ForeignLanguageTeacherAndStudentQueryTests
{
    [Theory]
    [InlineData("university", " FIRST ", "FIRST")]
    [InlineData("code", " FIRST ", "FIRST")]
    [InlineData("name", " FIRST ", "FIRST")]
    [InlineData("master", " FIRST ", " FIRST ")]
    [InlineData("university", null, "")]
    [InlineData("code", null, "")]
    [InlineData("name", null, "")]
    [InlineData("master", null, "")]
    public void Public_first_result_trim_rules_and_missing_defaults(string method, string? key, string expected)
    { var f = Substitute.For<IDbConnectionFactory>(); var c = Substitute.For<IDbConnection>(); c.State.Returns(ConnectionState.Open); f.CreateConnection().Returns(c); var cmd = Substitute.For<IDbCommand>(); c.CreateCommand().Returns(cmd); cmd.CreateParameter().Returns(_ => new Microsoft.Data.SqlClient.SqlParameter()); var parameters = new List<object>(); var collection = Substitute.For<IDataParameterCollection>(); collection.Add(Arg.Any<object>()).Returns(x => { parameters.Add(x[0]); return parameters.Count - 1; }); cmd.Parameters.Returns(collection); cmd.ExecuteScalar().Returns(key); var q = new DapperForeignLanguageTeacherAndStudentQueryService(f, f); var actual = method switch { "university" => q.GetUniversityKey("0001"), "code" => q.GetSystemKeyByCode("RD1"), "name" => q.GetSystemKeyByName("博士班"), _ => q.GetReportMasterKey("0113", "1") }; Assert.Equal(expected, actual); var sql = cmd.CommandText; Assert.DoesNotContain("ORDER BY", sql, StringComparison.OrdinalIgnoreCase); Assert.DoesNotContain("DISTINCT", sql, StringComparison.OrdinalIgnoreCase); if (method == "master") { Assert.Contains("ACTIVE='Y'", sql); Assert.Contains("YEAR=@Year", sql); Assert.Contains("SEMESTER=@Semester", sql); Assert.Equal("0113", parameters.OfType<IDbDataParameter>().Single(x => x.ParameterName == "Year").Value); } else { Assert.DoesNotContain("ACTIVE", sql, StringComparison.OrdinalIgnoreCase); Assert.DoesNotContain("IS_OLD", sql, StringComparison.OrdinalIgnoreCase); Assert.DoesNotContain("CURRENT", sql, StringComparison.OrdinalIgnoreCase); Assert.Contains(method == "university" ? "RIGHT('00'+CAST(UNIVERSITY_ID AS VARCHAR),4)=@Id" : method == "code" ? "SCHOOL_SYSTEM=@Code" : "SYSTEM_NAME=@Name", sql); } }
}
