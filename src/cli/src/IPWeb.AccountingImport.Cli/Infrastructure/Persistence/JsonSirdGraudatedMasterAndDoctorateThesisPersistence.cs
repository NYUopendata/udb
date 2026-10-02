using System.Text.Json;
using System.Text.Json.Serialization;
using IPWeb.AccountingImport.Cli.Student;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

public sealed class JsonSirdGraudatedMasterAndDoctorateThesisPersistence : ISirdGraudatedMasterAndDoctorateThesisPersistence
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    };

    public SirdGraudatedMasterAndDoctorateThesisPersistenceResult Commit(
        SirdGraudatedMasterAndDoctorateThesisWritePlan writePlan,
        SirdGraudatedMasterAndDoctorateThesisImportRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.OutputPath))
        {
            throw new SirdGraudatedMasterAndDoctorateThesisImportException(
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

        var preparedRowCount = writePlan.MasterRows.Count + writePlan.DetailRows.Count;
        var result = new SirdGraudatedMasterAndDoctorateThesisPersistenceResult(
            Provider: "json",
            PrimaryTableName: writePlan.PrimaryTableName,
            DetailTableName: writePlan.DetailTableName,
            PreparedRowCount: preparedRowCount,
            CommittedRowCount: preparedRowCount,
            ArtifactPath: outputPath,
            HasDatabaseSideEffects: false);

        var artifact = new SirdGraudatedMasterAndDoctorateThesisJsonArtifact(
            Schema: "ipweb.student.student-sird-graudated-master-and-doctorate-thesis.persistence-artifact.v1",
            Persistence: result,
            WritePlan: writePlan);

        File.WriteAllText(outputPath, JsonSerializer.Serialize(artifact, JsonOptions));
        return result;
    }
}
