using System.Text.Json;
using IPWeb.Ulist.Cli;
namespace IPWeb.Ulist.UnitTests;

public sealed class PeriodCommandTests
{
    [Theory]
    [InlineData("period", "--help")]
    [InlineData("period", "create", "--help")]
    public void HelpDescribesYearSemesterAndExplicitCommit(params string[] args)
    {
        using var output = new StringWriter();
        Assert.Equal(0, CliHost.Run(args, output, TextWriter.Null));
        Assert.Contains("period create", output.ToString());
        Assert.Contains("--year", output.ToString());
        Assert.Contains("0|1|2|all", output.ToString());
        Assert.Contains("preview|commit", output.ToString());
    }

    [Theory]
    [InlineData("--year", "-1")]
    [InlineData("--year", "2147483648")]
    [InlineData("--semester", "3")]
    [InlineData("--mode", "delete")]
    [InlineData("--operator", "longer-than-twelve")]
    [InlineData("--connection", "Password=do-not-print")]
    public void InvalidOptionsAreRejectedWithoutConnectingOrEchoingValues(string option, string value)
    {
        var args = new List<string> { "period", "create", "--connection-env", "ULIST_MISSING_PERIOD_CONNECTION" };
        if (option != "--year") args.AddRange(["--year", "115"]);
        args.AddRange([option, value]);
        using var output = new StringWriter();
        Assert.Equal(3, CliHost.Run(args.ToArray(), output, TextWriter.Null));
        using var json = JsonDocument.Parse(output.ToString());
        Assert.False(json.RootElement.GetProperty("Committed").GetBoolean());
        Assert.DoesNotContain("do-not-print", output.ToString());
    }

    [Theory]
    [InlineData("period")]
    [InlineData("period", "delete")]
    [InlineData("period", "create")]
    [InlineData("period", "create", "--year")]
    [InlineData("period", "create", "--year", "115", "--year", "116")]
    public void IncompleteOrDuplicateArgumentsAreRejected(params string[] args)
    {
        using var output = new StringWriter();
        Assert.Equal(3, CliHost.Run(args, output, TextWriter.Null));
        Assert.Contains("PeriodInvalidArguments", output.ToString());
    }
}
