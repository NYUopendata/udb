using System.Security.Cryptography;
using System.Text.Json;
using IPWeb.AccountingImport.Cli.Queries;

namespace IPWeb.AccountingImport.Cli.Teacher;

public sealed record TeacherWorkingAfterRetirementProcessRow(
    TeacherWorkingAfterRetirementSourceRow Original,
    TeacherWorkingAfterRetirementTargetRow Target, string Status, string Reason);

public sealed class TeacherWorkingAfterRetirementImporter(
    TeacherClassHourWorksheetReader reader,
    TeacherWorkingAfterRetirementContractBoundary boundary,
    IUniversityQueryService universities,
    SqlTeacherWorkingAfterRetirementPersistence? persistence)
{
    private const string ConfigSha =
        "93f2a2eeeb56d8f71ac7c457b30118d772493b9eb2558d5d0ed76b0d956d0a7f";
    private const string SourcePath =
        "/home/cys/external/plan-work/匯入資料/11410/資訊公開/教育部/人事室/教14.公立學校、政府機關(構)退休再任私立學校人數.xlsx";

    public (int Code, string Json) Import(
        (string File, string Manifest, string Config) source, string target)
    {
        if (target is not ("json" or "mssql"))
            throw new InvalidDataException("教14 target 只能是 json 或 mssql。");
        var originals = ReadSource(source);
        var schoolKeys = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var school in originals.Select(row => row.OriginalCells[3]).Distinct(StringComparer.Ordinal))
        {
            try
            {
                var key = universities.GetUniversityKeyByNormalizedId(school)?.UNIVERSITY_KEY;
                if (key is null || key.Length != 12)
                    throw new TeacherWorkingAfterRetirementValidationException(
                        $"教14校碼 {school} 查無唯一現行校鍵。",
                        originals.Where(x => x.OriginalCells[3] == school).ToArray());
                schoolKeys.Add(school, key);
            }
            catch (InvalidOperationException ex)
            {
                throw new TeacherWorkingAfterRetirementValidationException(
                    $"教14校碼 {school} 參照歧義：{ex.Message}",
                    originals.Where(x => x.OriginalCells[3] == school).ToArray());
            }
        }
        var targets = boundary.ReconcileSources(originals, schoolKeys);
        if (targets.Count != 300)
            throw new InvalidDataException("教14目標列數不符 100×3。");
        var rows = targets.Select((item, index) => new TeacherWorkingAfterRetirementProcessRow(
            originals[index / 3], item, "ready", "")).ToArray();
        if (target == "json") return (0, ResultJson(rows, "preview", 0));
        if (persistence is null) throw new InvalidOperationException("教14 SQL persistence 不可用。");
        var run = persistence.Commit(rows, boundary);
        return (run.ExitCode, ResultJson(run.Rows, run.TransactionStatus, run.Written));
    }

    private IReadOnlyList<TeacherWorkingAfterRetirementSourceRow> ReadSource(
        (string File, string Manifest, string Config) paths)
    {
        var manifestText = File.ReadAllText(paths.Manifest);
        using var manifestDoc = JsonDocument.Parse(manifestText);
        var manifest = manifestDoc.RootElement;
        var reportPath = paths.Manifest.Replace(
            ".manifest.json", ".validation-report.json", StringComparison.Ordinal);
        if (Get(manifest, "sourcePath") != SourcePath
            || Path.GetFullPath(Get(manifest, "outputPath")) != Path.GetFullPath(paths.File)
            || !File.Exists(reportPath) || Hash(paths.Config) != ConfigSha
            || manifest.GetProperty("sourceDataStartRow").GetInt32() != 2
            || manifest.GetProperty("sourceDataEndRow").GetInt32() != 101
            || !Ints(manifest, "sourceHeaderRows").SequenceEqual([1])
            || !Ints(manifest, "columnMapping").SequenceEqual(Enumerable.Range(1, 9))
            || manifest.GetProperty("allowedDataRowTransforms").GetArrayLength() != 0
            || manifest.GetProperty("appliedDataRowTransforms").GetArrayLength() != 0
            || Get(manifest, "dataChecksum") != Get(manifest, "expectedDataChecksum"))
            throw new InvalidDataException("教14 manifest、mapping 或來源範圍不符。");
        var flat = reader.Read(paths.File, "工作表1");
        boundary.VerifyNormalizedContract(Get(manifest, "sourceSha256"), Get(manifest, "configId"),
            Get(manifest, "sourceSheet"), flat.Headers, 2, flat.Rows.Count);
        var reportText = File.ReadAllText(reportPath);
        using var reportDoc = JsonDocument.Parse(reportText);
        var report = reportDoc.RootElement;
        if (Get(report, "schema") != "ipweb.teacher.normalization-validation.v1"
            || Get(report, "sourcePath") != SourcePath
            || Get(report, "sourceSheet") != "工作表1"
            || Get(report, "configSha256") != ConfigSha
            || report.GetProperty("isolatedRows").GetArrayLength() != 0)
            throw new InvalidDataException("教14轉換報告無效。");
        boundary.VerifyArtifactContract(manifestText, reportText,
            Hash(paths.Config), Hash(paths.File), Hash(reportPath),
            flat.Rows.Select(x => x.RowNumber).ToArray());
        var rows = new TeacherWorkingAfterRetirementSourceRow[100];
        for (var i = 0; i < rows.Length; i++)
        {
            var rowNumber = i + 2;
            if (flat.Rows[i].RowNumber != rowNumber || flat.Rows[i].Cells.Count != 9)
                throw new InvalidDataException($"教14平面第 {rowNumber} 列追溯無效。");
            rows[i] = new(rowNumber, flat.Rows[i].Cells);
        }
        return rows;
    }

    private static string ResultJson(IReadOnlyList<TeacherWorkingAfterRetirementProcessRow> rows,
        string status, int written)
        => JsonSerializer.Serialize(new
        {
            success = status is "preview" or "committed",
            report = "teacher-working-after-retirement", year = 114,
            source = "MOE", sourceSha256 = TeacherWorkingAfterRetirementContractBoundary.ApprovedSourceSha,
            transactionStatus = status,
            totals = new
            {
                original = rows.Select(row => row.Original.OriginalRowNumber).Distinct().Count(),
                expanded = rows.Count, written,
                ignored = rows.Count(row => row.Status == "ignored"),
                rejected = rows.Count(row => row.Status == "rejected"),
                rolledBack = rows.Count(row => row.Status == "rolled_back")
            },
            rows = rows.Select(row => new
            {
                sourceRowNumber = row.Original.OriginalRowNumber,
                originalCells = row.Original.OriginalCells,
                status = row.Status, reason = row.Reason, target = row.Target
            })
        });

    private static string Get(JsonElement element, string name)
        => element.GetProperty(name).GetString() ?? "";
    private static int[] Ints(JsonElement element, string name)
        => element.GetProperty(name).EnumerateArray().Select(item => item.GetInt32()).ToArray();
    private static string Hash(string path)
        => Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path))).ToLowerInvariant();
}
