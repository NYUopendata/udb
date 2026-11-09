using System.Text.Json;
using IPWeb.ReportImport.Cli.CommandLine;
namespace IPWeb.AccountingImport.FunctionalTests;
public sealed class StatAccommodationStatusCommandTests
{
    /// <summary>測試目標：學期不可預設；未帶或非 1/2 的 --semester 在讀檔前就拒絕。</summary>
    [Theory]
    [InlineData(null)]
    [InlineData("3")]
    [InlineData("")]
    public void Missing_or_invalid_semester_is_rejected_before_read(string? semester)
    {
        using var output = new StringWriter(); using var error = new StringWriter();
        var args = new List<string> { "student-stat-accommodation-status", "import", "--all-file", "absent.xlsx", "--target", "json", "--output", "out.json" };
        if (semester is not null) args.AddRange(["--semester", semester]);
        Assert.Equal(2, StatAccommodationStatusCommand.Run(args.ToArray(), output, error));
        using var json = JsonDocument.Parse(output.ToString());
        Assert.Equal("SemesterRequired", json.RootElement.GetProperty("issues")[0].GetProperty("code").GetString());
    }
    /// <summary>測試目標：single file須gradeprofile，禁止混合不同file模式的歧義。</summary>
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Ambiguous_source_profiles_stop_before_read(bool mixed)
    {
        using var output = new StringWriter(); using var error = new StringWriter();
        string[] args = mixed
            ? ["student-stat-accommodation-status", "import","--semester","1", "--file", "absent.xlsx", "--grade", "N", "--all-file", "other.xlsx"]
            : ["student-stat-accommodation-status", "import","--semester","1", "--file", "absent.xlsx", "--grade", "2"];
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
            ? ["student-stat-accommodation-status", "import","--semester","1", "--all-file", "absent.xlsx", "--target", "mssql", "--dry-run"]
            : ["student-stat-accommodation-status", "import","--semester","1", "--all-file", "absent.xlsx", "--target", "json"];
        Assert.Equal(2, StatAccommodationStatusCommand.Run(args, output, error));
        using var json = JsonDocument.Parse(output.ToString());
        Assert.Equal(code, json.RootElement.GetProperty("issues")[0].GetProperty("code").GetString());
    }
}
