using System.Text.Json;
using System.Text.Json.Serialization;
using IPWeb.AccountingImport.Cli.Student;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

public sealed class JsonSirdCollegeGrandPeopleStatisticsAndDegreeInfoPersistence
    : ISirdCollegeGrandPeopleStatisticsAndDegreeInfoPersistence
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    };

    public SirdCollegeGrandPeopleStatisticsAndDegreeInfoPersistenceResult Commit(
        SirdCollegeGrandPeopleStatisticsAndDegreeInfoWritePlan writePlan,
        SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.OutputPath))
        {
            throw new SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportException(
            [
                new("MissingOutputPath", "--output is required when --target json is used.", null, null),
            ]);
        }

        var outputPath = Path.GetFullPath(request.OutputPath);
        var directory = Path.GetDirectoryName(outputPath);
        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }

        var result = new SirdCollegeGrandPeopleStatisticsAndDegreeInfoPersistenceResult(
            Provider: "json",
            TableName: writePlan.TableName,
            PreparedRowCount: writePlan.Rows.Count,
            CommittedRowCount: writePlan.Rows.Count,
            ArtifactPath: outputPath,
            HasDatabaseSideEffects: false);

        var artifact = new SirdCollegeGrandPeopleStatisticsAndDegreeInfoJsonArtifact(
            Schema: "ipweb.student.student-sird-college-grand-people-statistics-and-degree-info.persistence-artifact.v1",
            Persistence: result,
            WritePlan: writePlan);

        File.WriteAllText(outputPath, JsonSerializer.Serialize(artifact, JsonOptions));
        return result;
    }
}
