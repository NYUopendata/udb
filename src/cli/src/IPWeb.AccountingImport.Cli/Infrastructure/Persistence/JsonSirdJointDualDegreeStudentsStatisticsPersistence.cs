using System.Text.Json;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

public sealed class JsonSirdJointDualDegreeStudentsStatisticsPersistence
    : ISirdJointDualDegreeStudentsStatisticsPersistence
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = true,
    };

    public SirdJointDualDegreeStudentsStatisticsPersistenceResult Commit(
        SirdJointDualDegreeStudentsStatisticsWritePlan writePlan,
        SirdJointDualDegreeStudentsStatisticsImportRequest request)
    {
        var outputPath = request.OutputPath;
        if (string.IsNullOrWhiteSpace(outputPath))
        {
            throw new InvalidOperationException("OutputPath is required for JSON persistence.");
        }

        var artifact = new SirdJointDualDegreeStudentsStatisticsJsonArtifact(
            Schema: "ipweb.student.student-sird-joint-dual-degree-students-statistics.persistence-artifact.v1",
            Persistence: new SirdJointDualDegreeStudentsStatisticsPersistenceResult(
                Provider: "json",
                TableName: writePlan.TableName,
                PreparedRowCount: writePlan.Rows.Count,
                CommittedRowCount: writePlan.Rows.Count,
                ArtifactPath: outputPath,
                HasDatabaseSideEffects: false),
            WritePlan: writePlan);

        var directory = Path.GetDirectoryName(outputPath);
        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }

        File.WriteAllText(outputPath, JsonSerializer.Serialize(artifact, JsonOptions));
        return artifact.Persistence;
    }
}
