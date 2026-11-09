using System.Data;
using IPWeb.ReportImport.Cli.Infrastructure.Database;
using IPWeb.ReportImport.Cli.Infrastructure.Persistence;
using NSubstitute;
namespace IPWeb.AccountingImport.UnitTests;
public sealed class SequenceDatabaseRoutingTests
{
    [Fact]
    public void Default_allocator_uses_the_shared_IP_report_sequence()
    {
        Assert.Equal("[IP_114_PRODUCTION].dbo.SYS_SEQ", new DapperSysSequenceService().QualifiedTableName);
    }

    [Fact]
    public void Every_report_preflight_uses_the_same_route_as_its_allocator()
    {
        var source = CliSource();
        var files = Directory.GetFiles(source, "*.cs", SearchOption.AllDirectories)
            .Where(path => !path.Contains($"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}"))
            .Where(path => !path.EndsWith("ISysSequenceService.cs", StringComparison.Ordinal));
        Assert.All(files, path => Assert.DoesNotContain("FROM dbo.SYS_SEQ", File.ReadAllText(path), StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void Commands_do_not_override_the_shared_allocator_or_use_legacy_connection_fallbacks()
    {
        var commands = Directory.GetFiles(Path.Combine(CliSource(), "CommandLine"), "*.cs");
        Assert.All(commands, path =>
        {
            var source = File.ReadAllText(path);
            Assert.DoesNotContain("FromLegacySettings", source);
            Assert.DoesNotContain("FromSameServerConnections", source);
            foreach (System.Text.RegularExpressions.Match match in System.Text.RegularExpressions.Regex.Matches(source, @"new\s+DapperSysSequenceService\s*\(([^)]*)\)"))
                Assert.True(string.IsNullOrWhiteSpace(match.Groups[1].Value), path);
        });
    }

    private static string CliSource()
    {
        for (var directory = new DirectoryInfo(AppContext.BaseDirectory); directory is not null; directory = directory.Parent)
        {
            var candidate = Path.Combine(directory.FullName, "src", "IPWeb.ReportImport.Cli");
            if (File.Exists(Path.Combine(candidate, "IPWeb.ReportImport.Cli.csproj"))) return candidate;
        }
        throw new DirectoryNotFoundException("CLI source is required for the report-sequence routing guard.");
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Same_server_allocator_is_read_and_updated_in_target_transaction(bool useDefault)
    {
        var service=useDefault ? new DapperSysSequenceService() : DapperSysSequenceService.FromSameServerConnections("Server=server;Database=HEIP", "Server=server;Database=IP");
        var context=Substitute.For<IAccountingDbContext>();var connection=Substitute.For<IDbConnection>();var transaction=Substitute.For<IDbTransaction>();
        context.Connection.Returns(connection);context.Transaction.Returns(transaction);connection.State.Returns(ConnectionState.Open);
        var commands=new List<IDbCommand>();
        connection.CreateCommand().Returns(_=>{var command=Substitute.For<IDbCommand>();command.Parameters.Returns(Substitute.For<IDataParameterCollection>());command.CreateParameter().Returns(_=>new Microsoft.Data.SqlClient.SqlParameter());command.ExecuteScalar().Returns(10);commands.Add(command);return command;});
        Assert.Equal(new[]{"00000000000B","00000000000C"},service.GetsysKey(context,"SEQ_RPT",2));
        var table = useDefault ? "[IP_114_PRODUCTION].dbo.SYS_SEQ" : "[IP].dbo.SYS_SEQ";
        Assert.Equal(2,commands.Count);Assert.All(commands,c=>{Assert.Contains(table,c.CommandText);Assert.Same(transaction,c.Transaction);});
        Assert.Contains("UPDLOCK",commands[0].CommandText);Assert.Contains("UPDATE",commands[1].CommandText);
    }
    [Fact]
    public void Different_server_cannot_split_the_transaction()
    {Assert.Throws<InvalidOperationException>(()=>DapperSysSequenceService.FromSameServerConnections("Server=one;Database=HEIP","Server=two;Database=IP"));}
    [Theory]
    [InlineData("IP]; DROP TABLE X;--")][InlineData("")][InlineData("IP.other")]
    public void Database_identifier_cannot_inject_SQL(string database)
    {Assert.Throws<ArgumentException>(()=>new DapperSysSequenceService(database));}
}
