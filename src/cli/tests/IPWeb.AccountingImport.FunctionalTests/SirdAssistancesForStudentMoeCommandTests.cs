using System.Text.Json;
using IPWeb.AccountingImport.Cli.CommandLine;
namespace IPWeb.AccountingImport.FunctionalTests;

public sealed class SirdAssistancesForStudentMoeCommandTests
{
    [Fact]
    public void Moe_option_passes_source_validation_before_invalid_lookup_mode()
    {
        using var output = new StringWriter(); using var error = new StringWriter();
        var exit = SirdAssistancesForStudentCommand.Run(["student-sird-assistances-for-student", "import", "--file", "missing.xlsx", "--output", "unused.json", "--data-source", "MOE", "--university-lookup", "invalid"], output, error);
        Assert.Equal(2, exit); using var json = JsonDocument.Parse(output.ToString());
        Assert.Equal("InvalidUniversityLookupMode", json.RootElement.GetProperty("issues")[0].GetProperty("code").GetString());
    }
}
