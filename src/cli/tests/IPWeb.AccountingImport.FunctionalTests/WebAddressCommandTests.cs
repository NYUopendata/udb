using System.Text.Json;
using IPWeb.AccountingImport.Cli.CommandLine;

namespace IPWeb.AccountingImport.FunctionalTests;

public sealed class WebAddressCommandTests
{
    [Fact]
    public void Json_target_without_output_returns_structured_failure()
    {
        var path = TestWorkbookFactory.CreateWorkbook(
            "會計國立財1-4.normalized.xlsx",
            "財1-4",
            [
                ["學校代碼", "財務公告網址"],
                ["1", "https://public.example.edu"],
            ]);
        using var output = new StringWriter();
        using var error = new StringWriter();

        var exitCode = WebAddressCommand.Run(
            ["web-address", "import", "--file", path, "--sheet", "財1-4", "--target", "json"],
            output,
            error);

        Assert.Equal(2, exitCode);
        Assert.Equal(string.Empty, error.ToString());

        using var document = JsonDocument.Parse(output.ToString());
        var root = document.RootElement;
        Assert.False(root.GetProperty("success").GetBoolean());
        Assert.Equal("ACCOUNTING_WEB_ADDRESS", root.GetProperty("tableName").GetString());
        Assert.Equal("MissingOutputPath", root.GetProperty("issues")[0].GetProperty("code").GetString());
    }
}
