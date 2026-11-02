using System.Text.Json;
using IPWeb.Ulist.Cli;
namespace IPWeb.Ulist.UnitTests;

public sealed class CliTests
{
    [Theory]
    [InlineData("import")]
    [InlineData("creat-book")]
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
