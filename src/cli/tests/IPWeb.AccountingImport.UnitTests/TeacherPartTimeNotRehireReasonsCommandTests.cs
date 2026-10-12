using IPWeb.AccountingImport.Cli.CommandLine;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class TeacherPartTimeNotRehireReasonsCommandTests
{
    [Fact]
    public void T16_RED_C01_normalized_artifacts_and_error_path_reach_importer()
    {
        var dir = Fixture();
        try
        {
            var called = false;
            using var output = new StringWriter();
            using var error = new StringWriter();
            var exit = TeacherPartTimeNotRehireReasonsCommand.Run(Args(dir), output, error,
                (source, target) =>
                {
                    called = true;
                    Assert.EndsWith(".normalized.xlsx", source.File);
                    Assert.EndsWith(".manifest.json", source.Manifest);
                    Assert.EndsWith(".json", source.Config);
                    Assert.EndsWith(".csv", source.ErrorOutput);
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
    [InlineData("errors", "error-output")]
    public void T16_RED_C02_bad_cli_input_rejects_before_importer_with_diagnostic(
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
            else if (defect == "manifest") File.Delete(Path.Combine(dir, "moe.manifest.json"));
            else if (defect == "config") File.Delete(Path.Combine(dir, "moe.config.json"));
            else
            {
                var option = defect == "target" ? "--target" : "--error-output";
                args = args.Take(Array.IndexOf(args, option)).ToArray();
            }
            var called = false;
            using var output = new StringWriter();
            using var error = new StringWriter();
            var exit = TeacherPartTimeNotRehireReasonsCommand.Run(args, output, error,
                (_, _) => { called = true; return (0, "{}"); });
            Assert.Equal(64, exit);
            Assert.False(called);
            Assert.Contains(diagnostic, error.ToString(), StringComparison.OrdinalIgnoreCase);
        }
        finally { Directory.Delete(dir, recursive: true); }
    }

    private static string Fixture()
    {
        var dir = Path.Combine(Path.GetTempPath(), "teacher16-red-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(dir);
        File.WriteAllText(Path.Combine(dir, "moe.normalized.xlsx"), "normalized-fixture");
        File.WriteAllText(Path.Combine(dir, "moe.manifest.json"),
            "{\"schema\":\"ipweb.teacher.normalized-sheet.v1\"}");
        File.WriteAllText(Path.Combine(dir, "moe.config.json"),
            "{\"schema\":\"ipweb.teacher.normalization-config.v1\"}");
        return dir;
    }

    private static string[] Args(string dir)
        => ["teacher-part-time-not-rehire-reasons", "import",
            "--file", Path.Combine(dir, "moe.normalized.xlsx"),
            "--manifest", Path.Combine(dir, "moe.manifest.json"),
            "--config", Path.Combine(dir, "moe.config.json"),
            "--target", "json", "--error-output", Path.Combine(dir, "issues.csv")];
}
