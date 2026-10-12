using IPWeb.AccountingImport.Cli.CommandLine;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class TeacherUnqualifiedAcadDirectorCommandTests
{
    [Fact]
    public void T12_RED_C01_two_normalized_inputs_reach_import_boundary()
    {
        // The minimal fixture proves option dispatch only; the importer owns manifest content validation.
        var dir = Path.Combine(Path.GetTempPath(), "teacher12-red-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(dir);
        try
        {
            foreach (var prefix in new[] { "tvedb", "hedb" })
            {
                File.WriteAllText(Path.Combine(dir, prefix + ".xlsx"), "normalized-fixture");
                File.WriteAllText(Path.Combine(dir, prefix + ".manifest.json"),
                    "{\"schema\":\"ipweb.teacher.normalized-sheet.v1\"}");
                File.WriteAllText(Path.Combine(dir, prefix + ".config.json"),
                    "{\"schema\":\"ipweb.teacher.normalization-config.v1\"}");
            }
            var called = false;
            using var output = new StringWriter();
            using var error = new StringWriter();
            var code = TeacherUnqualifiedAcadDirectorCommand.Run(Args(dir), output, error,
                (sources, target) =>
                {
                    called = true;
                    Assert.Equal(2, sources.Count);
                    Assert.Equal("json", target);
                    return (0, "{\"success\":true}");
                });
            Assert.Equal(0, code);
            Assert.True(called);
        }
        finally { Directory.Delete(dir, recursive: true); }
    }

    [Fact]
    public void T12_RED_C03_invalid_manifest_schema_is_rejected_before_import()
    {
        var dir = Path.Combine(Path.GetTempPath(), "teacher12-red-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(dir);
        try
        {
            foreach (var prefix in new[] { "tvedb", "hedb" })
            {
                File.WriteAllText(Path.Combine(dir, prefix + ".xlsx"), "normalized-fixture");
                File.WriteAllText(Path.Combine(dir, prefix + ".manifest.json"),
                    "{\"schema\":\"wrong-schema\"}");
                File.WriteAllText(Path.Combine(dir, prefix + ".config.json"),
                    "{\"schema\":\"ipweb.teacher.normalization-config.v1\"}");
            }
            var called = false;
            using var output = new StringWriter();
            using var error = new StringWriter();
            var code = TeacherUnqualifiedAcadDirectorCommand.Run(Args(dir), output, error,
                (_, _) => { called = true; return (0, "{}"); });
            Assert.Equal(64, code);
            Assert.False(called);
        }
        finally { Directory.Delete(dir, recursive: true); }
    }

    [Fact]
    public void T12_RED_C02_missing_manifest_or_raw_xls_is_rejected_before_import()
    {
        var called = false;
        using var output = new StringWriter();
        using var error = new StringWriter();
        var code = TeacherUnqualifiedAcadDirectorCommand.Run([
            "teacher-unqualified-acad-director", "import", "--tvedb-file", "raw.xls",
            "--hedb-file", "other.xlsx", "--target", "json"
        ], output, error, (_, _) => { called = true; return (0, "{}"); });
        Assert.Equal(64, code);
        Assert.False(called);
        Assert.Contains("manifest", error.ToString(), StringComparison.OrdinalIgnoreCase);
    }

    private static string[] Args(string dir)
    {
        var args = new List<string> { "teacher-unqualified-acad-director", "import" };
        foreach (var prefix in new[] { "tvedb", "hedb" })
            args.AddRange([
                $"--{prefix}-file", Path.Combine(dir, prefix + ".xlsx"),
                $"--{prefix}-manifest", Path.Combine(dir, prefix + ".manifest.json"),
                $"--{prefix}-config", Path.Combine(dir, prefix + ".config.json")
            ]);
        args.AddRange(["--target", "json"]);
        return [.. args];
    }
}
