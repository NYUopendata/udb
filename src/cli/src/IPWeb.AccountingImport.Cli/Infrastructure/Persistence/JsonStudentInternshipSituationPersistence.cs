using System.Text.Json;
using System.Text.Json.Serialization;
using IPWeb.AccountingImport.Cli.Student;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

public sealed class JsonStudentInternshipSituationPersistence : IStudentInternshipSituationPersistence
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    };

    public StudentInternshipSituationPersistenceResult Commit(
        StudentInternshipSituationWritePlan writePlan,
        StudentInternshipSituationImportRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.OutputPath))
        {
            throw new StudentInternshipSituationImportException(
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

        var preparedRowCount = writePlan.SituationRows.Count + writePlan.StatRows.Count + writePlan.HourRows.Count;
        var result = new StudentInternshipSituationPersistenceResult(
            Provider: "json",
            PrimaryTableName: writePlan.PrimaryTableName,
            StatsTableName: writePlan.StatsTableName,
            HoursTableName: writePlan.HoursTableName,
            PreparedRowCount: preparedRowCount,
            CommittedRowCount: preparedRowCount,
            ArtifactPath: outputPath,
            HasDatabaseSideEffects: false);

        var artifact = new StudentInternshipSituationJsonArtifact(
            Schema: "ipweb.student.student-internship-situation.persistence-artifact.v1",
            Persistence: result,
            WritePlan: writePlan);

        File.WriteAllText(outputPath, JsonSerializer.Serialize(artifact, JsonOptions));
        return result;
    }
}

