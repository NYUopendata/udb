using IPWeb.AccountingImport.Cli.CommandLine;
using IPWeb.AccountingImport.Cli.Teacher;
using System.Text.Json;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class TeacherNonRegularCountCommandTests
{
    [Fact]
    public void T11_RED_C01_three_normalized_inputs_reach_import_boundary()
    {
        var directory = Path.Combine(Path.GetTempPath(), "teacher11-red-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(directory);
        try
        {
        foreach (var file in new[] { "t.xlsx", "h.xlsx", "c.xlsx" })
            File.WriteAllText(Path.Combine(directory, file), "normalized-test-fixture");
        foreach (var file in new[] { "t.json", "h.json", "c.json" })
            File.WriteAllText(Path.Combine(directory, file), "{\"schema\":\"ipweb.teacher.normalized-sheet.v1\"}");
        foreach (var file in new[] { "t-map.json", "h-map.json", "c-map.json" })
            File.WriteAllText(Path.Combine(directory, file), "{\"schema\":\"ipweb.teacher.normalization-config.v1\"}");
        var called = false;
        using var output = new StringWriter();
        using var error = new StringWriter();
        var code = TeacherNonRegularCountCommand.Run([
            "teacher-nonregular-count", "import",
            "--tvedb-file", Path.Combine(directory, "t.xlsx"),
            "--tvedb-manifest", Path.Combine(directory, "t.json"),
            "--tvedb-config", Path.Combine(directory, "t-map.json"),
            "--hedb-main-file", Path.Combine(directory, "h.xlsx"),
            "--hedb-main-manifest", Path.Combine(directory, "h.json"),
            "--hedb-main-config", Path.Combine(directory, "h-map.json"),
            "--hedb-correction-file", Path.Combine(directory, "c.xlsx"),
            "--hedb-correction-manifest", Path.Combine(directory, "c.json"),
            "--hedb-correction-config", Path.Combine(directory, "c-map.json"), "--target", "json"
        ], output, error, (sources, target) =>
        {
            called = true;
            Assert.Equal(3, sources.Count);
            Assert.Equal("json", target);
            return (0, "{\"success\":true}");
        });
        Assert.Equal(0, code);
        Assert.True(called);
        }
        finally { Directory.Delete(directory, recursive: true); }
    }

    [Fact]
    public void T11_RED_C02_raw_excel_or_missing_manifest_is_rejected_before_import()
    {
        var called = false;
        using var output = new StringWriter();
        using var error = new StringWriter();
        var code = TeacherNonRegularCountCommand.Run([
            "teacher-nonregular-count", "import", "--tvedb-file", "original.xls",
            "--hedb-main-file", "h.xlsx", "--hedb-correction-file", "c.xlsx", "--target", "json"
        ], output, error, (_, _) => { called = true; return (0, "{}"); });
        Assert.Equal(64, code);
        Assert.False(called);
        Assert.Contains("normalized", error.ToString(), StringComparison.OrdinalIgnoreCase);
        Assert.Contains("tvedb", error.ToString());
    }

    [Fact]
    public void Prewrite_validation_failure_projects_original_cells_as_issues()
    {
        var directory = Path.Combine(Path.GetTempPath(), "teacher11-issues-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(directory);
        try
        {
            var args = new List<string> { "teacher-nonregular-count", "import" };
            foreach (var prefix in new[] { "tvedb", "hedb-main", "hedb-correction" })
            {
                var file = Path.Combine(directory, prefix + ".xlsx");
                var manifest = Path.Combine(directory, prefix + ".manifest.json");
                var config = Path.Combine(directory, prefix + ".config.json");
                File.WriteAllText(file, "flat-fixture");
                File.WriteAllText(manifest, "{\"schema\":\"ipweb.teacher.normalized-sheet.v1\"}");
                File.WriteAllText(config, "{}");
                args.AddRange([$"--{prefix}-file", file, $"--{prefix}-manifest", manifest,
                    $"--{prefix}-config", config]);
            }
            args.AddRange(["--target", "json"]);
            using var output = new StringWriter();
            using var error = new StringWriter();
            var cells = new[] { "114", "私立", "一般大學", "0022", "測試學校",
                "專案教學人員", "bad", "2", "1", "0", "1", "0", "1.47" };
            var code = TeacherNonRegularCountCommand.Run(args.ToArray(), output, error, (_, _) =>
                throw new TeacherNonRegularCountValidationException("第七欄非整數",
                    [new("tvedb", 2, cells)]));
            Assert.Equal(2, code);
            using var result = JsonDocument.Parse(output.ToString());
            var issue = Assert.Single(result.RootElement.GetProperty("issues").EnumerateArray());
            Assert.Equal("tvedb", issue.GetProperty("source").GetString());
            Assert.Equal(2, issue.GetProperty("sourceRowNumber").GetInt32());
            Assert.Equal("bad", issue.GetProperty("originalCells")[6].GetString());
            Assert.Equal(13, issue.GetProperty("originalCells").GetArrayLength());
        }
        finally { Directory.Delete(directory, recursive: true); }
    }
}
