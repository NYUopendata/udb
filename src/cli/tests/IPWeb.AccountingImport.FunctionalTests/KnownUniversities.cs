using IPWeb.ReportImport.Cli.Queries;
using NSubstitute;
namespace IPWeb.AccountingImport.FunctionalTests;

/// <summary>
/// University query test double that resolves every school code. School pipelines now reject unresolved schools
/// (no empty UNIVERSITY_KEY is persisted), so fixtures that are not about lookup failure must supply a key.
/// Specific per-code setups made afterwards still take precedence.
/// </summary>
internal static class KnownUniversities
{
    public static IUniversityQueryService Create()
    {
        var universities = Substitute.For<IUniversityQueryService>();
        universities.GetUniversityKey(Arg.Any<string>()).Returns(call => new UniversityKeyDto("UNI-" + call.Arg<string>(), "fixture"));
        return universities;
    }
}
