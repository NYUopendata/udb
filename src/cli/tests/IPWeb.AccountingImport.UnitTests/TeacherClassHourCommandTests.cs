using System.Data.Common;
using System.Text.Json;
using IPWeb.AccountingImport.Cli.CommandLine;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class TeacherClassHourCommandTests
{
    [Fact]
    public void Help_exposes_normalized_file_manifest_and_source_profile()
    {
        using var output = new StringWriter(); using var error = new StringWriter();
        Assert.Equal(0, TeacherClassHourCommand.Run(["teacher-class-hour", "--help"], output, error));
        Assert.Contains("--source tvedb|hedb", output.ToString());
        Assert.Contains("--manifest", output.ToString());
    }

    [Fact]
    public void Invalid_source_is_rejected_before_reference_lookup_or_write()
    {
        using var output = new StringWriter(); using var error = new StringWriter();
        var code = TeacherClassHourCommand.Run(["teacher-class-hour", "import", "--source", "other", "--file", "normalized.xlsx", "--manifest", "manifest.json", "--target", "json", "--output", "out.json"], output, error);
        Assert.Equal(64, code);
        Assert.Contains("--source must be tvedb or hedb", error.ToString());
    }

    [Fact]
    public void Provider_error_is_reported_as_stable_import_failure()
    {
        using var output = new StringWriter();
        var code = TeacherClassHourCommand.RunImport(
            () => throw new ProviderFailure("reference lookup failed"), "json", "preview.json", output);

        Assert.Equal(2, code);
        using var result = JsonDocument.Parse(output.ToString());
        Assert.False(result.RootElement.GetProperty("success").GetBoolean());
        Assert.Equal("TeacherClassHourImportFailed", result.RootElement.GetProperty("code").GetString());
        Assert.Contains("reference lookup failed", result.RootElement.GetProperty("message").GetString());
    }

    private sealed class ProviderFailure(string message) : DbException(message);
}
