using System.Text.Json;
using IPWeb.Ulist.Cli;
namespace IPWeb.Ulist.UnitTests;
public sealed class ExpertiseReviewCommandTests
{
    [Theory]
    [InlineData("prepare")]
    [InlineData("run")]
    [InlineData("status")]
    [InlineData("export")]
    public async Task HelpHasNoRemovedModelOrMethodFlags(string action)
    {
        var output=new StringWriter();var error=new StringWriter();
        Assert.Equal(0,await ExpertiseReviewCommand.RunAsync([action,"--help"],output,error));
        Assert.Contains("ulist expertise-review "+action,output.ToString());
        foreach(var flag in new[]{"--decision-method","--decision-model","--remark-method","--remark-model"})Assert.DoesNotContain(flag,output.ToString());
        Assert.Equal("",error.ToString());
    }
    [Theory]
    [InlineData("--decision-method")]
    [InlineData("--decision-model")]
    [InlineData("--remark-method")]
    [InlineData("--remark-model")]
    [InlineData("--semester")]
    [InlineData("--budget")]
    public async Task ForbiddenOptionsRejectedWithoutEchoingInput(string flag)
    {
        var output=new StringWriter();var error=new StringWriter();
        Assert.Equal(3,await ExpertiseReviewCommand.RunAsync(["prepare",flag,"synthetic-private-value"],output,error));
        using var json=JsonDocument.Parse(output.ToString());Assert.Equal("InvalidArguments",json.RootElement.GetProperty("Status").GetString());
        Assert.DoesNotContain("synthetic-private-value",output.ToString()+error.ToString());
    }
    [Theory]
    [InlineData("prepare")]
    [InlineData("run")]
    [InlineData("status")]
    [InlineData("unknown")]
    public async Task MissingOrUnknownActionArgumentsProduceSingleJson(string action)
    {
        var output=new StringWriter();var error=new StringWriter();
        Assert.Equal(3,await ExpertiseReviewCommand.RunAsync([action],output,error));
        using var json=JsonDocument.Parse(output.ToString());Assert.Equal("InvalidArguments",json.RootElement.GetProperty("Status").GetString());
    }
    [Fact]
    public async Task MissingConnectionIsStableAndDoesNotEchoEnvironmentName()
    {
        var output=new StringWriter();var error=new StringWriter();
        Assert.Equal(3,await ExpertiseReviewCommand.RunAsync(["status","--run-key",new string('a',64),"--connection-env","NO_SUCH_ULIST_ENV_"+Guid.NewGuid()],output,error));
        using var json=JsonDocument.Parse(output.ToString());Assert.Equal("ConfigurationUnavailable",json.RootElement.GetProperty("Status").GetString());
        Assert.DoesNotContain("NO_SUCH",output.ToString()+error.ToString());
    }
    [Fact]
    public async Task RootEntrypointListsReviewAndPreservesExistingHelp()
    {
        var output=new StringWriter();var error=new StringWriter();
        Assert.Equal(0,await CliEntrypoint.RunAsync(["--help"],output,error));
        Assert.Contains("expertise-review",output.ToString());Assert.Contains("expertise-diff",output.ToString());
        output.GetStringBuilder().Clear();
        Assert.Equal(0,await CliEntrypoint.RunAsync(["expertise-review","status","--help"],output,error));
        Assert.Contains("--run-key",output.ToString());
    }

}
