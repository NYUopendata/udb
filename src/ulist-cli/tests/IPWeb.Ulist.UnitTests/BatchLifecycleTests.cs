using IPWeb.Ulist.Application;
using IPWeb.Ulist.Cli;
namespace IPWeb.Ulist.UnitTests;

public sealed class BatchLifecycleTests
{
    [Theory]
    [InlineData("remove")]
    [InlineData("approve")]
    public void HelpAndRequiredArgumentsDoNotAccessDatabase(string action)
    {
        using var output=new StringWriter();
        Assert.Equal(0,CliHost.Run([action,"--help"],output,TextWriter.Null));
        Assert.Contains("--batch",output.ToString());Assert.Contains("preview|commit",output.ToString());
        output.GetStringBuilder().Clear();
        Assert.Equal(3,CliHost.Run([action,"--batch","batch-a"],output,TextWriter.Null));
        Assert.Contains("InvalidArguments",output.ToString());
    }
    [Theory]
    [InlineData("", "remove")]
    [InlineData(" batch", "approve")]
    [InlineData("batch\n", "remove")]
    [InlineData("batch", "drop")]
    public void InvalidBoundaryRejected(string batch,string action)
        =>Assert.Throws<ArgumentException>(()=>new BatchLifecycleRequest(batch,action,true,Guid.NewGuid()).Validate());
    [Theory]
    [InlineData("--mode","delete")]
    [InlineData("--year","114")]
    [InlineData("--operation","Password=secret")]
    public void InvalidParametersRejectedWithoutEchoingValues(string option,string value)
    {
        using var output=new StringWriter();
        Assert.Equal(3,CliHost.Run(["remove","--batch","a","--mode","preview","--connection-env","MISSING",option,value],output,TextWriter.Null));
        Assert.DoesNotContain("secret",output.ToString());
    }
}
