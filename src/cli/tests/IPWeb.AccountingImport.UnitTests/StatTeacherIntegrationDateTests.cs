using System.Globalization;
using System.Text.Json;
using IPWeb.AccountingImport.Cli.Infrastructure.Persistence;
using IPWeb.AccountingImport.Contracts.Teacher;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class StatTeacherIntegrationDateTests
{
    [Fact]
    public void Audit_date_uses_invariant_gregorian_19_character_format()
    {
        var prior = CultureInfo.CurrentCulture;
        var dir = Directory.CreateTempSubdirectory("teacher-date-").FullName;
        try
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("th-TH");
            var path = Path.Combine(dir, "new.json");
            var target = new StatTeacherIntegrationTargetRow("p", "STAT", "u", "d", "name", "TW", "In", 2530, "Full", "D", "Normal", "AP", "Male", 1);
            var plan = new StatTeacherIntegrationWritePlan("STAT_TEACHER_INTEGATION_STATISTICS", true, [new(0, "000000000001", 1, target, "Y", "N", "Robot", 1)]);
            new JsonStatTeacherIntegrationPersistence(() => new DateTime(2026, 10, 3, 12, 34, 56)).Commit(plan, new("normalized.xlsx", null, true, "json", "manifest.json", OutputPath: path));
            using var artifact = JsonDocument.Parse(File.ReadAllText(path));
            Assert.Equal("2026/10/03 12:34:56", artifact.RootElement.GetProperty("writePlan").GetProperty("rows")[0].GetProperty("TRX_DATE").GetString());
        }
        finally { CultureInfo.CurrentCulture = prior; Directory.Delete(dir, true); }
    }
}
