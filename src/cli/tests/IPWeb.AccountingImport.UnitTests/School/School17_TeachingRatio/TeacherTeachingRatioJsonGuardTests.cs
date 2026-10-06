using IPWeb.AccountingImport.Cli.Infrastructure.Persistence;
using IPWeb.AccountingImport.Cli.School;
using IPWeb.AccountingImport.Contracts.School;
namespace IPWeb.AccountingImport.UnitTests;

public sealed class TeacherTeachingRatioJsonGuardTests
{
    [Theory]
    [InlineData(false, TeacherTeachingRatioPersistenceTarget.Json)]
    [InlineData(true, TeacherTeachingRatioPersistenceTarget.Mssql)]
    public void JSON_checks_request_provider_and_preview_before_file_effect(bool dry, TeacherTeachingRatioPersistenceTarget target) { var output = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".json"); try { var e = Assert.Throws<SchoolImportException>(() => new JsonTeacherTeachingRatioPersistence().Commit(TeacherTeachingRatioGuardTests.Plan(), new("in.xlsx", null, dry, "json", target, output))); Assert.Contains(e.Issues, x => x.Code == "PersistenceTargetMismatch"); Assert.False(File.Exists(output)); } finally { File.Delete(output); } }
    [Theory]
    [InlineData("existing")]
    [InlineData("input")]
    [InlineData("manifest")]
    [InlineData("link")]
    public void JSON_never_overwrites_source_manifest_or_existing_artifact(string mode) { var folder = Path.Combine(Path.GetTempPath(), "school17-" + Guid.NewGuid()); Directory.CreateDirectory(folder); var source = Path.Combine(folder, "source.xlsx"); var manifest = Path.Combine(folder, "manifest.json"); var output = Path.Combine(folder, "out.json"); File.WriteAllText(source, "source-sentinel"); File.WriteAllText(manifest, "manifest-sentinel"); if (mode == "existing") File.WriteAllText(output, "artifact-sentinel"); if (mode == "input") output = source; if (mode == "manifest") output = manifest; if (mode == "link") File.CreateSymbolicLink(output, source); try { var e = Record.Exception(() => new JsonTeacherTeachingRatioPersistence().Commit(TeacherTeachingRatioGuardTests.Plan(), new(source, null, true, "json", TeacherTeachingRatioPersistenceTarget.Json, output, manifest))); Assert.NotNull(e); Assert.Equal("source-sentinel", File.ReadAllText(source)); Assert.Equal("manifest-sentinel", File.ReadAllText(manifest)); if (mode == "existing") Assert.Equal("artifact-sentinel", File.ReadAllText(output)); } finally { Directory.Delete(folder, true); } }
}
