using IPWeb.AccountingImport.Cli.CommandLine;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class TeacherNonRegularSalaryCommandTests
{
    [Fact]
    public void T10_RED_C01_public_import_forwards_flat_manifest_config_and_json_target()
    {
        var directory = Path.Combine(Path.GetTempPath(), $"t10-command-{Guid.NewGuid():N}");
        Directory.CreateDirectory(directory);
        var flat = Path.Combine(directory, "normalized.xlsx");
        var manifest = Path.Combine(directory, "normalized.manifest.json");
        var config = Path.Combine(directory, "normalization-tvedb.json");
        File.WriteAllText(flat, "test command routing fixture");
        File.WriteAllText(manifest, "{\"schema\":\"ipweb.teacher.normalized-sheet.v1\"}");
        File.WriteAllText(config, "{}");
        try
        {
        using var output = new StringWriter();
        using var error = new StringWriter();
        var calls = new List<(string Flat, string Manifest, string Config, string Target)>();
        var exit = TeacherNonRegularSalaryCommand.Run([
            "teacher-nonregular-salary", "import",
            "--file", flat, "--manifest", manifest,
            "--config", config, "--target", "json"
        ], output, error, (flat, manifest, config, target) =>
        {
            calls.Add((flat, manifest, config, target));
            return (0, "{\"success\":true,\"source\":\"TVEDB\"}");
        });
        Assert.Equal(0, exit);
        Assert.Equal((flat, manifest, config, "json"),
            Assert.Single(calls));
        Assert.Contains("\"source\":\"TVEDB\"", output.ToString());
        Assert.Empty(error.ToString());
        }
        finally { Directory.Delete(directory, true); }
    }

    [Fact]
    public void T10_RED_C02_bad_flat_format_is_rejected_before_import_callback()
    {
        using var output = new StringWriter();
        using var error = new StringWriter();
        var called = false;
        var exit = TeacherNonRegularSalaryCommand.Run([
            "teacher-nonregular-salary", "import", "--file", "flat.csv",
            "--manifest", "normalized.manifest.json", "--config", "normalization-tvedb.json",
            "--target", "json"
        ], output, error, (_, _, _, _) => { called = true; return (0, "{}"); });
        Assert.NotEqual(0, exit);
        Assert.False(called);
        Assert.Contains("xlsx", error.ToString(), StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void T10_RED_C03_missing_manifest_argument_is_rejected_before_import_callback()
    {
        using var output = new StringWriter();
        using var error = new StringWriter();
        var called = false;
        var exit = TeacherNonRegularSalaryCommand.Run([
            "teacher-nonregular-salary", "import", "--file", "normalized.xlsx",
            "--config", "normalization-hedb.json", "--target", "json"
        ], output, error, (_, _, _, _) => { called = true; return (0, "{}"); });
        Assert.NotEqual(0, exit);
        Assert.False(called);
        Assert.Contains("manifest", error.ToString(), StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void T10_RED_C04_malformed_manifest_json_is_rejected_before_import_callback()
    {
        var manifest = Path.GetTempFileName();
        try
        {
            File.WriteAllText(manifest, "{ malformed manifest");
            using var output = new StringWriter();
            using var error = new StringWriter();
            var called = false;
            var exit = TeacherNonRegularSalaryCommand.Run([
                "teacher-nonregular-salary", "import", "--file", "normalized.xlsx",
                "--manifest", manifest, "--config", "normalization-hedb.json",
                "--target", "json"
            ], output, error, (_, _, _, _) => { called = true; return (0, "{}"); });
            Assert.NotEqual(0, exit);
            Assert.False(called);
            Assert.Contains("manifest", error.ToString(), StringComparison.OrdinalIgnoreCase);
        }
        finally { File.Delete(manifest); }
    }

    [Fact]
    public void T10_C05_explicit_json_preview_rows_reaches_importer_without_changing_default()
    {
        var directory = Path.Combine(Path.GetTempPath(), $"t10-preview-{Guid.NewGuid():N}");
        Directory.CreateDirectory(directory);
        var flat = Path.Combine(directory, "normalized.xlsx");
        var manifest = Path.Combine(directory, "normalized.manifest.json");
        var config = Path.Combine(directory, "mapping.json");
        File.WriteAllText(flat, "routing fixture");
        File.WriteAllText(manifest, "{\"schema\":\"ipweb.teacher.normalized-sheet.v1\"}");
        File.WriteAllText(config, "{}");
        try
        {
            using var output = new StringWriter();
            using var error = new StringWriter();
            var called = false;
            var exit = TeacherNonRegularSalaryCommand.Run([
                "teacher-nonregular-salary", "import", "--file", flat,
                "--manifest", manifest, "--config", config,
                "--target", "json", "--preview-rows"
            ], output, error, (f, m, c, target, previewRows) =>
            {
                called = true;
                Assert.Equal((flat, manifest, config, "json", true), (f, m, c, target, previewRows));
                return (0, "{\"previewRows\":[]}");
            });
            Assert.Equal(0, exit);
            Assert.True(called);
            Assert.Contains("previewRows", output.ToString());
        }
        finally { Directory.Delete(directory, true); }
    }

    [Fact]
    public void T10_C06_preview_rows_is_rejected_for_mssql_before_importer()
    {
        using var output = new StringWriter();
        using var error = new StringWriter();
        var called = false;
        var exit = TeacherNonRegularSalaryCommand.Run([
            "teacher-nonregular-salary", "import", "--file", "normalized.xlsx",
            "--manifest", "normalized.manifest.json", "--config", "mapping.json",
            "--target", "mssql", "--preview-rows"
        ], output, error, (_, _, _, _, _) => { called = true; return (0, "{}"); });
        Assert.NotEqual(0, exit);
        Assert.False(called);
        Assert.Contains("--preview-rows", error.ToString());
    }
}
