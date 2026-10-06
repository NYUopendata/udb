using System.Text.Json;
using IPWeb.AccountingImport.Cli.CommandLine;
namespace IPWeb.AccountingImport.FunctionalTests;

public sealed class ForeignLanguageTeacherAndStudentCommandTests
{
    [Theory]
    [InlineData("--target", "sqlite", "InvalidPersistenceTarget")]
    [InlineData("--format", "text", "InvalidFormat")]
    [InlineData("--target", "json", "FileRequired")]
    public void Invalid_options_return_structured_issue(string option, string value, string code)
    { using var output = new StringWriter(); using var error = new StringWriter(); var exit = ForeignLanguageTeacherAndStudentCommand.Run([ForeignLanguageTeacherAndStudentCommand.Name, "import", option, value], output, error); Assert.Equal(2, exit); using var json = JsonDocument.Parse(output.ToString()); Assert.Equal(code, json.RootElement.GetProperty("issues")[0].GetProperty("code").GetString()); }
    [Fact]
    public void Dry_run_mssql_is_rejected_before_any_lookup()
    { using var output = new StringWriter(); using var error = new StringWriter(); var exit = ForeignLanguageTeacherAndStudentCommand.Run([ForeignLanguageTeacherAndStudentCommand.Name, "import", "--target", "mssql", "--dry-run"], output, error); Assert.Equal(2, exit); using var json = JsonDocument.Parse(output.ToString()); Assert.Equal("DryRunTargetConflict", json.RootElement.GetProperty("issues")[0].GetProperty("code").GetString()); }
    [Theory]
    [InlineData("--sheet")]
    [InlineData("--data-source")]
    [InlineData("--unknown")]
    public void Unsupported_sheet_or_source_override_is_rejected(string option)
    { using var output = new StringWriter(); using var error = new StringWriter(); Assert.Equal(64, ForeignLanguageTeacherAndStudentCommand.Run([ForeignLanguageTeacherAndStudentCommand.Name, "import", option, "override"], output, error)); }
    [Fact]
    public void Help_names_manifest_and_this_command()
    { using var output = new StringWriter(); using var error = new StringWriter(); Assert.Equal(0, ForeignLanguageTeacherAndStudentCommand.Run([ForeignLanguageTeacherAndStudentCommand.Name, "--help"], output, error)); Assert.Contains(ForeignLanguageTeacherAndStudentCommand.Name, output.ToString()); Assert.Contains("--manifest", output.ToString()); }
}
