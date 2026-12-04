using Microsoft.Data.SqlClient;
namespace IPWeb.Ulist.IntegrationTests;

public sealed class ContainerTargetBoundaryTests
{
    [Theory]
    [Trait("CaseId","D06")]
    [InlineData("192.0.2.1,1","UlistSchemaAcceptance")]
    [InlineData("127.0.0.1,1","OtherDatabase")]
    [InlineData("localhost,1","UlistSchemaAcceptance")]
    public async Task AcceptanceConnectionRejectsNonAllowlistedTargetsBeforeConnecting(string server,string catalog)
    {
        var builder=new SqlConnectionStringBuilder {DataSource=server,InitialCatalog=catalog,ConnectTimeout=1};
        var error=await Assert.ThrowsAsync<InvalidOperationException>(()=>ContainerDatabaseTests.OpenAsync(builder.ConnectionString));
        Assert.Equal("IsolatedContainerRequired",error.Message);
    }

    [Fact]
    [Trait("CaseId","D06")]
    public async Task AcceptanceConnectionRequiresMarkerEvenOnAllowedLoopbackDatabase()
    {
        await using var verified=await ContainerDatabaseTests.OpenAsync();
        var direct=await File.ReadAllTextAsync(Environment.GetEnvironmentVariable("ULIST_CONTAINER_CONNECTION_FILE")!);
        await using(var remove=new SqlCommand("EXEC sys.sp_dropextendedproperty @name=N'UlistAcceptancePurpose'",verified))
            await remove.ExecuteNonQueryAsync();
        try
        {
            var error=await Assert.ThrowsAsync<InvalidOperationException>(()=>ContainerDatabaseTests.OpenAsync(direct));
            Assert.Equal("ContainerMarkerMissing",error.Message);
        }
        finally
        {
            await using var restore=new SqlCommand("EXEC sys.sp_addextendedproperty @name=N'UlistAcceptancePurpose',@value=N'schema-write'",verified);
            await restore.ExecuteNonQueryAsync();
        }
        await using var restored=await ContainerDatabaseTests.OpenAsync();
        Assert.Equal(System.Data.ConnectionState.Open,restored.State);
    }
}
