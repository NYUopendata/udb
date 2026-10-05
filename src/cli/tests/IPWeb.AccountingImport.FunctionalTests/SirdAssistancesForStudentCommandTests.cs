using System.Text.Json;
using IPWeb.AccountingImport.Cli.CommandLine;
namespace IPWeb.AccountingImport.FunctionalTests;

public sealed class SirdAssistancesForStudentCommandTests
{
    /// <summary>測試目標：缺少output或不支援來源／target時在讀檔前明確失敗。</summary>
    [Theory]
    [InlineData("--target", "json", "MissingOutputPath")]
    [InlineData("--target", "sqlite", "InvalidPersistenceTarget")]
    [InlineData("--data-source", "invalid", "InvalidDataSource")]
    public void Invalid_options_stop_before_source_read(string option, string value, string code)
    {
        using var output = new StringWriter();
        using var error = new StringWriter();
        string[] args = option == "--data-source"
            ? ["student-sird-assistances-for-student", "import", "--file", "missing.xlsx", "--output", "unused.json", option, value]
            : ["student-sird-assistances-for-student", "import", "--file", "missing.xlsx", option, value];
        var exit = SirdAssistancesForStudentCommand.Run(args, output, error);
        Assert.Equal(2, exit);
        using var json = JsonDocument.Parse(output.ToString());
        Assert.Equal(code, json.RootElement.GetProperty("issues")[0].GetProperty("code").GetString());
    }
    /// <summary>測試目標：dry-run與mssql衝突不得lookup或讀檔。</summary>
    [Fact]
    public void Dry_run_cannot_write_mssql()
    {
        using var output = new StringWriter();
        using var error = new StringWriter();
        var exit = SirdAssistancesForStudentCommand.Run(["student-sird-assistances-for-student", "import", "--file", "missing.xlsx", "--dry-run", "--target", "mssql"], output, error);
        Assert.Equal(2, exit);
        using var json = JsonDocument.Parse(output.ToString());
        Assert.Equal("DryRunTargetConflict", json.RootElement.GetProperty("issues")[0].GetProperty("code").GetString());
    }
}
