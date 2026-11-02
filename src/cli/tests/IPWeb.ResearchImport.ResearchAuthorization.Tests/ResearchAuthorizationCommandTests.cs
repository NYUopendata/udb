using IPWeb.AccountingImport.Cli.CommandLine;

namespace IPWeb.ResearchImport.ResearchAuthorization.Tests;

public sealed class ResearchAuthorizationCommandTests
{
    [Fact]
    public void GivenHelp_WhenCalled_ThenReturnUsageWithoutConnections()
    {
        using var output=new StringWriter();using var error=new StringWriter();
        Assert.Equal(0,ResearchAuthorizationCommand.Run([ResearchAuthorizationCommand.Name,"--help"],output,error));
        Assert.Contains("--manifest",output.ToString());
    }
    [Theory]
    [InlineData("--target","unknown","InvalidPersistenceTarget")]
    [InlineData("--format","text","InvalidFormat")]
    public void GivenInvalidOption_WhenCalled_ThenFailBeforeConnections(string key,string value,string code)
    {
        using var output=new StringWriter();using var error=new StringWriter();
        Assert.Equal(2,ResearchAuthorizationCommand.Run([ResearchAuthorizationCommand.Name,"import",key,value],output,error));
        Assert.Contains(code,output.ToString());
    }
    [Fact]
    public void GivenDryRunMssql_WhenCalled_ThenRejectBeforeConnections()
    {
        using var output=new StringWriter();using var error=new StringWriter();
        Assert.Equal(2,ResearchAuthorizationCommand.Run([ResearchAuthorizationCommand.Name,"import","--dry-run","--target","mssql"],output,error));
        Assert.Contains("DryRunTargetConflict",output.ToString());
    }
}
