using IPWeb.Ulist.Cli;
namespace IPWeb.Ulist.UnitTests;
public sealed class LegacyPythonCommandTests
{
    [Theory]
    [InlineData("report")][InlineData("commit")]
    public async Task HelpHasExplicitBoundaryWithoutRemovedFlags(string action)
    {
        var output=new StringWriter();Assert.Equal(0,await ExpertiseReviewCommand.RunAsync(["import-python",action,"--help"],output,new StringWriter()));
        Assert.Contains("--manifest",output.ToString());Assert.DoesNotContain("--decision-model",output.ToString());
        Assert.Equal(action=="commit",output.ToString().Contains("--report-hash",StringComparison.Ordinal));
    }
    [Theory]
    [InlineData("unknown")][InlineData("report")][InlineData("commit")]
    public async Task IncompleteInvocationIsRejected(string action)
    {
        var output=new StringWriter();Assert.Equal(3,await ExpertiseReviewCommand.RunAsync(["import-python",action],output,new StringWriter()));
        Assert.Contains("InvalidArguments",output.ToString());
    }
    [Theory]
    [InlineData("--decision-method")][InlineData("--decision-model")][InlineData("--remark-method")][InlineData("--remark-model")][InlineData("--unknown")]
    public async Task RemovedOrUnknownFlagsAreRejected(string option)
    {
        var output=new StringWriter();Assert.Equal(3,await ExpertiseReviewCommand.RunAsync(["import-python","report",option,"sensitive-value"],output,new StringWriter()));
        Assert.DoesNotContain("sensitive-value",output.ToString());
    }
}
