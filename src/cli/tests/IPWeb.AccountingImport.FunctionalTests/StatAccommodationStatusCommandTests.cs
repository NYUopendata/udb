using System.Text.Json;
using IPWeb.AccountingImport.Cli.CommandLine;
namespace IPWeb.AccountingImport.FunctionalTests;
public sealed class StatAccommodationStatusCommandTests
{
    /// <summary>測試目標：single file須gradeprofile，禁止混合不同file模式的歧義。</summary>
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Ambiguous_source_profiles_stop_before_read(bool mixed)
    {
        using var output = new StringWriter(); using var error = new StringWriter();
        string[] args = mixed
            ? ["student-stat-accommodation-status", "import", "--file", "absent.xlsx", "--grade", "N", "--all-file", "other.xlsx"]
            : ["student-stat-accommodation-status", "import", "--file", "absent.xlsx", "--grade", "2"];
        Assert.Equal(2, StatAccommodationStatusCommand.Run(args, output, error));
        using var json = JsonDocument.Parse(output.ToString());
        Assert.Equal("InvalidSourceProfile", json.RootElement.GetProperty("issues")[0].GetProperty("code").GetString());
    }
    /// <summary>測試目標：dry-run／mssql矛盾与JSON缺output不能走reader/query。</summary>
    [Theory]
    [InlineData(true, "DryRunTargetConflict")]
    [InlineData(false, "MissingOutputPath")]
    public void Invalid_write_options_stop_before_read(bool dryRunConflict, string code)
    {
        using var output = new StringWriter(); using var error = new StringWriter();
        string[] args = dryRunConflict
            ? ["student-stat-accommodation-status", "import", "--all-file", "absent.xlsx", "--target", "mssql", "--dry-run"]
            : ["student-stat-accommodation-status", "import", "--all-file", "absent.xlsx", "--target", "json"];
        Assert.Equal(2, StatAccommodationStatusCommand.Run(args, output, error));
        using var json = JsonDocument.Parse(output.ToString());
        Assert.Equal(code, json.RootElement.GetProperty("issues")[0].GetProperty("code").GetString());
    }
}
