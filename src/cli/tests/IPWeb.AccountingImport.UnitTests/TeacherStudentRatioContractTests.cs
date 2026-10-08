using IPWeb.AccountingImport.Cli.Teacher;
using IPWeb.AccountingImport.Contracts.Accounting;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Encodings.Web;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class TeacherStudentRatioContractTests
{
    [Fact]
    public void T5_03_unapproved_source_hash_is_rejected_before_lookup()
    {
        var accepted = new TeacherStudentRatioReadSourceStage().IsApprovedSource(
            new string('0', 64), "teacher-student-ratio-114-stat-summary", new string('a', 64));
        Assert.False(accepted);
    }

    [Fact]
    public void T5_03_manifest_verifies_source_config_output_and_original_rows()
    {
        var dir = Path.Combine(Path.GetTempPath(), "teacher5-manifest-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(dir);
        try
        {
            var source = Path.Combine(dir, "教5.日間學制生師比-以「校」統計.xlsx");
            var normalized = Path.Combine(dir, "normalized.xlsx");
            var config = Path.Combine(dir, "normalization.json");
            var manifest = Path.Combine(dir, "manifest.json");
            File.WriteAllText(source, "source snapshot");
            File.WriteAllText(normalized, "normalized snapshot");
            File.WriteAllText(config, "mapping snapshot");
            var sourceSha = Hash(source);
            var entry = new Dictionary<string, object?>
            {
                ["schema"] = "ipweb.teacher.normalized-sheet.v1",
                ["sourcePath"] = source, ["outputPath"] = normalized,
                ["sourceSha256"] = sourceSha, ["outputSha256"] = Hash(normalized),
                ["configSha256"] = Hash(config),
                ["configId"] = TeacherStudentRatioReadSourceStage.ApprovedConfigId,
                ["sourceSheet"] = "工作表1",
                ["headers"] = TeacherStudentRatioReadSourceStage.Headers,
                ["columnMapping"] = Enumerable.Range(1, 8).ToArray(),
                ["sourceDataStartRow"] = 2, ["sourceDataEndRow"] = 148,
                ["sourceHeaderRows"] = new[] { 1 },
                ["dataRowCount"] = 147,
                ["sourceRowMapping"] = new { kind = "contiguous", outputStartRow = 2, sourceStartRow = 2, count = 147 },
                ["sourceDataChecksum"] = "data", ["dataChecksum"] = "data", ["expectedDataChecksum"] = "data"
            };
            File.WriteAllText(manifest, JsonSerializer.Serialize(entry));
            var stage = new TeacherStudentRatioReadSourceStage(sourceSha, Hash(config));
            Assert.Equal(Enumerable.Range(2, 147), stage.VerifyManifest(normalized, manifest, config));
            File.WriteAllText(normalized, "tampered normalized snapshot");
            Assert.Throws<InvalidDataException>(() => stage.VerifyManifest(normalized, manifest, config));
            File.WriteAllText(normalized, "normalized snapshot");
            File.WriteAllText(config, "changed mapping snapshot");
            entry["configSha256"] = Hash(config);
            File.WriteAllText(manifest, JsonSerializer.Serialize(entry));
            Assert.Throws<InvalidDataException>(() => stage.VerifyManifest(normalized, manifest, config));
        }
        finally { Directory.Delete(dir, true); }
    }

    [Fact]
    public void T5_04_ratio_uses_source_value_and_rounds_away_from_zero()
    {
        var row = Assert.Single(new TeacherStudentRatioApplyBusinessRulesStage().Execute([
            SourceRow(ratio: "20.775", students: "100", teachers: "5")]));
        Assert.Equal(20.78m, row.Ratio);
        Assert.Equal(100, row.StudentCount);
        Assert.Equal(5, row.TeacherCount);
    }

    [Fact]
    public void T5_05_negative_student_count_rejects_whole_batch_with_source_row()
    {
        var error = Assert.Throws<InvalidDataException>(() =>
            new TeacherStudentRatioApplyBusinessRulesStage().Execute([
                SourceRow(), SourceRow(rowNumber: 3, school: "0002", students: "-1")]));
        Assert.Contains("3", error.Message);
    }

    [Fact]
    public void T5_05_duplicate_school_code_rejects_whole_batch()
    {
        Assert.Throws<InvalidDataException>(() =>
            new TeacherStudentRatioApplyBusinessRulesStage().Execute([
                SourceRow(), SourceRow(rowNumber: 3)]));
    }

    [Fact]
    public void T5_07_target_row_preserves_approved_inactive_flags()
    {
        var row = Assert.Single(new TeacherStudentRatioApplyBusinessRulesStage().Execute([SourceRow()]));
        Assert.Equal(114, row.Year);
        Assert.Equal("0001", row.UniversityId);
        Assert.Equal("STAT", row.DataSource);
        Assert.Equal("Y", row.HaveData);
        Assert.Equal("N", row.Active);
        Assert.Equal(2, row.OriginalRowNumber);
    }

    [Fact]
    public void T5_02_actual_flat_rows_must_match_original_and_checksum()
    {
        var headers = TeacherStudentRatioReadSourceStage.Headers;
        var cells = new[] { "114", "公立", "一般大學", "0001", "測試大學", "100", "5", "20.775" };
        var data = Enumerable.Range(2, 147).Select(n => new WorksheetRow(n, cells)).ToArray();
        var original = new SourceWorkbook("/original.xlsx", "工作表1", headers, data, null);
        var flat = new SourceWorkbook("/normalized.xlsx", "工作表1", headers, data, null);
        var json = JsonSerializer.Serialize(data.Select(r => r.Cells.ToArray()).ToArray(),
            new JsonSerializerOptions { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping });
        var checksum = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(json))).ToLowerInvariant();
        var stage = new TeacherStudentRatioReadSourceStage();
        stage.VerifyWorkbook(original, flat, checksum);
        var changed = data.ToArray();
        changed[30] = new WorksheetRow(32, ["114", "公立", "一般大學", "0001", "測試大學", "101", "5", "20.775"]);
        Assert.Throws<InvalidDataException>(() => stage.VerifyWorkbook(original,
            flat with { Rows = changed }, checksum));
        Assert.Throws<InvalidDataException>(() => stage.VerifyWorkbook(original, flat, new string('0', 64)));
    }

    private static TeacherStudentRatioSourceRow SourceRow(int rowNumber = 2, string school = "0001",
        string students = "100", string teachers = "5", string ratio = "20.775")
        => new(rowNumber, "114", "公立", "一般大學", school, "測試大學",
            students, teachers, ratio);

    private static string Hash(string path)
        => Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path))).ToLowerInvariant();
}
