using IPWeb.AccountingImport.Cli.Teacher;
using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class StatTeacherIntegrationArchitectureTests
{
    [Fact]
    public void Importer_uses_existing_shared_request_and_no_parallel_seed_support()
    {
        var importer = typeof(StatTeacherIntegrationImporter);
        Assert.Equal(typeof(ImportRequest), Assert.Single(importer.GetMethod("Import")!.GetParameters()).ParameterType);
        Assert.Null(importer.Assembly.GetType("IPWeb.AccountingImport.Cli.Teacher.StatTeacherIntegrationSeedPipelineContext"));
        Assert.Null(importer.Assembly.GetType("IPWeb.AccountingImport.Cli.Teacher.StatTeacherIntegrationSeedStageExecution"));
        Assert.Null(importer.Assembly.GetType("IPWeb.AccountingImport.Cli.Teacher.StatTeacherIntegrationSeedErrorMapper"));
    }
}
