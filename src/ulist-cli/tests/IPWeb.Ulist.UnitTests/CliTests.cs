using System.Text.Json;
using IPWeb.Ulist.Cli;
namespace IPWeb.Ulist.UnitTests;

public sealed class CliTests
{
    [Theory]
    [InlineData("import")]
    public void UnimplementedCommand_NeverClaimsSuccess(string command)
    {
        using var output = new StringWriter();
        Assert.Equal(4, CliHost.Run([command], output, TextWriter.Null));
        using var json = JsonDocument.Parse(output.ToString());
        Assert.Equal("NotImplemented", json.RootElement.GetProperty("Status").GetString());
        Assert.False(json.RootElement.GetProperty("Committed").GetBoolean());
    }
    [Fact]
    public void ExpertiseMissingArgumentsIsRejectedWithoutDatabaseAccess()
    {
        using var output = new StringWriter();
        Assert.Equal(3, CliHost.Run(["expertise-diff"], output, TextWriter.Null));
        using var json = JsonDocument.Parse(output.ToString());
        Assert.Equal("ExpertiseRejected", json.RootElement.GetProperty("Status").GetString());
        Assert.False(json.RootElement.GetProperty("Committed").GetBoolean());
    }
    [Fact]
    public void MaterialMissingArgumentsIsRejectedWithoutDatabaseAccess()
    {
        using var output = new StringWriter();
        Assert.Equal(3, CliHost.Run(["create-material-view"], output, TextWriter.Null));
        using var json = JsonDocument.Parse(output.ToString());
        Assert.Equal("MaterialRejected", json.RootElement.GetProperty("Status").GetString());
        Assert.False(json.RootElement.GetProperty("Committed").GetBoolean());
    }
    [Fact]
    public void BookMissingArgumentsIsRejectedWithoutDatabaseOrLicenseAccess()
    {
        using var output=new StringWriter();
        Assert.Equal(3,CliHost.Run(["creat-book"],output,TextWriter.Null));
        using var json=JsonDocument.Parse(output.ToString());
        Assert.Equal("BookRejected",json.RootElement.GetProperty("Status").GetString());
        Assert.False(json.RootElement.GetProperty("Committed").GetBoolean());
    }
    [Fact]
    public void BookMissingExternalLicenseIsExplicitAndNeverConnectsOrPublishes()
    {
        var connectionName="ULIST_BOOK_TEST_CONNECTION_"+Guid.NewGuid().ToString("N");
        var licenseName="ULIST_BOOK_TEST_LICENSE_"+Guid.NewGuid().ToString("N");
        var destination=Path.Combine(Path.GetTempPath(),"ulist-book-missing-license-"+Guid.NewGuid().ToString("N"));
        Environment.SetEnvironmentVariable(connectionName,"Server=127.0.0.1,1;Database=unused;User ID=unused;Password=do-not-echo");
        try
        {
            using var output=new StringWriter();
            Assert.Equal(3,CliHost.Run(["creat-book","--year","114","--section","third","--source","all","--batch","fixture",
                "--connection-env",connectionName,"--license-env",licenseName,"--output-dir",destination],output,TextWriter.Null));
            Assert.Contains("BookLicenseMissing",output.ToString());Assert.DoesNotContain("do-not-echo",output.ToString());Assert.False(Directory.Exists(destination));
        }
        finally{Environment.SetEnvironmentVariable(connectionName,null);}
    }
    [Fact]
    public void UnknownCommand_DoesNotEchoInput()
    {
        using var output = new StringWriter();
        Assert.Equal(3, CliHost.Run(["Password=do-not-log"], output, TextWriter.Null));
        Assert.DoesNotContain("do-not-log", output.ToString());
    }
    [Fact]
    public void Help_ListsFourCommands()
    {
        using var output = new StringWriter();
        Assert.Equal(0, CliHost.Run(["--help"], output, TextWriter.Null));
        foreach (var command in new[] { "import", "expertise-diff", "create-material-view", "creat-book" })
            Assert.Contains(command, output.ToString());
    }

    [Fact]
    public void CampusComparison_MissingArgumentsFailsWithoutEchoingSecrets()
    {
        using var output = new StringWriter();
        Assert.Equal(3, CliHost.Run(["import", "--compare-campuses-only", "--connection", "Password=secret"], output, TextWriter.Null));
        Assert.DoesNotContain("secret", output.ToString());
        using var json = JsonDocument.Parse(output.ToString());
        Assert.False(json.RootElement.GetProperty("Committed").GetBoolean());
    }
}
