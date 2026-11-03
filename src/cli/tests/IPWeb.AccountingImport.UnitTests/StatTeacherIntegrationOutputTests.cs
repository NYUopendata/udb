using IPWeb.AccountingImport.Cli.Infrastructure.Persistence;
using IPWeb.AccountingImport.Contracts.Teacher;
namespace IPWeb.AccountingImport.UnitTests;

public sealed class StatTeacherIntegrationOutputTests
{
    [Fact]
    public void Json_provider_atomically_refuses_existing_artifact_without_changing_it()
    {
        var dir = Directory.CreateTempSubdirectory("teacher-json-").FullName;
        try
        {
            var output = Path.Combine(dir, "existing.json"); File.WriteAllText(output, "keep");
            Assert.Throws<IOException>(() => new JsonStatTeacherIntegrationPersistence().Commit(new("STAT_TEACHER_INTEGATION_STATISTICS", true, []), new("normalized.xlsx", null, true, "json", "manifest.json", OutputPath: output)));
            Assert.Equal("keep", File.ReadAllText(output));
        }
        finally { Directory.Delete(dir, true); }
    }
}
