using System.Text.Json;
using System.Text.Json.Serialization;
using IPWeb.AccountingImport.Cli.Student;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

public sealed class JsonStatSuspendStudentStatisticsPersistence
    : IStatSuspendStudentStatisticsPersistence
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    };

    public StatSuspendStudentStatisticsPersistenceResult Commit(
        StatSuspendStudentStatisticsWritePlan writePlan,
        StatSuspendStudentStatisticsImportRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.OutputPath))
        {
            throw new StatSuspendStudentStatisticsImportException(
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

        var preparedRowCount = writePlan.DetailRows.Count + writePlan.UniversityRows.Count;
        var result = new StatSuspendStudentStatisticsPersistenceResult(
            Provider: "json",
            DetailTableName: writePlan.DetailTableName,
            UniversityTableName: writePlan.UniversityTableName,
            PreparedRowCount: preparedRowCount,
            CommittedRowCount: preparedRowCount,
            ArtifactPath: outputPath,
            HasDatabaseSideEffects: false);

        var artifact = new StatSuspendStudentStatisticsJsonArtifact(
            Schema: "ipweb.student.stat-suspend-student-statistics.persistence-artifact.v1",
            Persistence: result,
            WritePlan: writePlan);

        File.WriteAllText(outputPath, JsonSerializer.Serialize(artifact, JsonOptions));
        return result;
    }
}
