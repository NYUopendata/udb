using IPWeb.AccountingImport.Cli.CommandLine;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class TeacherWorkingAfterRetirementCommandTests
{
    [Fact]
    public void T14_RED_C01_normalized_file_manifest_config_reach_import_delegate()
    {
        var dir = Fixture();
        try
        {
            var called = false;
            using var output = new StringWriter();
            using var error = new StringWriter();
            var exit = TeacherWorkingAfterRetirementCommand.Run(Args(dir), output, error,
                (source, target) =>
                {
                    called = true;
                    Assert.EndsWith(".normalized.xlsx", source.File);
                    Assert.EndsWith(".manifest.json", source.Manifest);
                    Assert.EndsWith(".json", source.Config);
                    Assert.Equal("json", target);
                    return (0, "{\"success\":true}");
                });
            Assert.Equal(0, exit);
            Assert.True(called);
        }
        finally { Directory.Delete(dir, recursive: true); }
    }

    [Theory]
    [InlineData("raw", "normalized")]
    [InlineData("manifest", "manifest")]
    [InlineData("config", "config")]
    [InlineData("target", "target")]
    public void T14_RED_C02_raw_or_missing_artifact_or_target_rejects_before_delegate(
        string defect, string diagnostic)
    {
        var dir = Fixture();
        try
        {
            var args = Args(dir);
            if (defect == "raw")
            {
                args[Array.IndexOf(args, "--file") + 1] = Path.Combine(dir, "raw.xls");
                File.WriteAllText(args[Array.IndexOf(args, "--file") + 1], "raw-fixture");
            }
            else if (defect == "manifest")
                File.Delete(Path.Combine(dir, "moe.manifest.json"));
            else if (defect == "config")
                File.Delete(Path.Combine(dir, "moe.config.json"));
            else
                args = args.Take(Array.IndexOf(args, "--target")).ToArray();

            var called = false;
            using var output = new StringWriter();
            using var error = new StringWriter();
            var exit = TeacherWorkingAfterRetirementCommand.Run(args, output, error,
                (_, _) => { called = true; return (0, "{}"); });
            Assert.Equal(64, exit);
            Assert.False(called);
            Assert.Contains(diagnostic, error.ToString(), StringComparison.OrdinalIgnoreCase);
        }
        finally { Directory.Delete(dir, recursive: true); }
    }

    private static string Fixture()
    {
        var dir = Path.Combine(Path.GetTempPath(), "teacher14-red-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(dir);
        File.WriteAllText(Path.Combine(dir, "moe.normalized.xlsx"), "normalized-fixture");
        File.WriteAllText(Path.Combine(dir, "moe.manifest.json"),
            "{\"schema\":\"ipweb.teacher.normalized-sheet.v1\"}");
        File.WriteAllText(Path.Combine(dir, "moe.config.json"),
            "{\"schema\":\"ipweb.teacher.normalization-config.v1\"}");
        return dir;
    }

    private static string[] Args(string dir)
        => ["teacher-working-after-retirement", "import",
            "--file", Path.Combine(dir, "moe.normalized.xlsx"),
            "--manifest", Path.Combine(dir, "moe.manifest.json"),
            "--config", Path.Combine(dir, "moe.config.json"),
            "--target", "json"];
}
