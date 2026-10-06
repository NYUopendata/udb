using IPWeb.AccountingImport.Cli.CommandLine;
namespace IPWeb.AccountingImport.FunctionalTests;

public sealed class MemberOfTheBoardRelativesByBloodCommandTests
{
    [Fact] public void Help_exposes_manifest_and_targets() { var o = new StringWriter(); Assert.Equal(0, MemberOfTheBoardRelativesByBloodCommand.Run([MemberOfTheBoardRelativesByBloodCommand.Name, "--help"], o, new StringWriter())); Assert.Contains("--manifest", o.ToString()); Assert.Contains("json|mssql", o.ToString()); }
    [Theory]
    [InlineData("wrong")]
    [InlineData("--unknown")]
    public void Invalid_syntax_is_usage_exit(string value) { Assert.Equal(64, MemberOfTheBoardRelativesByBloodCommand.Run([MemberOfTheBoardRelativesByBloodCommand.Name, value], new StringWriter(), new StringWriter())); }
    [Theory]
    [InlineData("--format", "xml", "InvalidFormat")]
    [InlineData("--target", "other", "InvalidPersistenceTarget")]
    public void Invalid_semantic_options_are_structured(string key, string value, string code) { var o = new StringWriter(); Assert.Equal(2, MemberOfTheBoardRelativesByBloodCommand.Run([MemberOfTheBoardRelativesByBloodCommand.Name, "import", key, value], o, new StringWriter())); Assert.Contains(code, o.ToString()); }
}
