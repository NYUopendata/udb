using IPWeb.AccountingImport.Cli.CommandLine;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class TeacherPartTimeRecruitmentCommandTests
{
    [Fact]
    public void Unsupported_action_reports_teacher_15()
    {
        using var output = new StringWriter(); using var error = new StringWriter();
        var code = TeacherPartTimeRecruitmentCommand.Run(
            ["teacher-part-time-recruitment", "unknown"], output, error);
        Assert.Equal(64, code);
        Assert.Contains("teacher 15", error.ToString(), StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("teacher 16", error.ToString(), StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void T15_RED_C01_normalized_artifact_reaches_importer()
    {
        var dir = Fixture();
        try
        {
            var called = false;
            using var output = new StringWriter(); using var error = new StringWriter();
            var code = TeacherPartTimeRecruitmentCommand.Run(Args(dir), output, error, (source, target) =>
            {
                called = true;
                Assert.EndsWith(".normalized.xlsx", source.File);
                Assert.EndsWith(".manifest.json", source.Manifest);
                Assert.EndsWith(".csv", source.ErrorOutput);
                Assert.Equal("json", target);
                return (0, "{\"success\":true}");
            });
            Assert.Equal(0, code); Assert.True(called);
        }
        finally { Directory.Delete(dir, true); }
    }

    [Theory]
    [InlineData("raw", "normalized")]
    [InlineData("manifest", "manifest")]
    [InlineData("config", "config")]
    [InlineData("target", "target")]
    [InlineData("errors", "error-output")]
    public void T15_RED_C02_invalid_cli_artifact_rejects_before_importer(string defect, string diagnostic)
    {
        var dir = Fixture();
        try
        {
            var args = Args(dir); var called = false;
            if (defect == "raw") { args[Array.IndexOf(args, "--file") + 1] = Path.Combine(dir, "raw.xls"); File.WriteAllText(Path.Combine(dir, "raw.xls"), "raw"); }
            else if (defect == "manifest") File.Delete(Path.Combine(dir, "moe.manifest.json"));
            else if (defect == "config") File.Delete(Path.Combine(dir, "moe.config.json"));
            else args = args.Take(Array.IndexOf(args, defect == "target" ? "--target" : "--error-output")).ToArray();
            using var output = new StringWriter(); using var error = new StringWriter();
            var code = TeacherPartTimeRecruitmentCommand.Run(args, output, error,
                (_, _) => { called = true; return (0, "{}"); });
            Assert.Equal(64, code); Assert.False(called);
            Assert.Contains(diagnostic, error.ToString(), StringComparison.OrdinalIgnoreCase);
        }
        finally { Directory.Delete(dir, true); }
    }

    private static string Fixture()
    {
        var dir = Path.Combine(Path.GetTempPath(), "teacher15-red-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(dir);
        File.WriteAllText(Path.Combine(dir, "moe.normalized.xlsx"), "flat");
        File.WriteAllText(Path.Combine(dir, "moe.manifest.json"), "{}");
        File.WriteAllText(Path.Combine(dir, "moe.config.json"), "{}");
        return dir;
    }

    private static string[] Args(string dir) => ["teacher-part-time-recruitment", "import", "--file",
        Path.Combine(dir, "moe.normalized.xlsx"), "--manifest", Path.Combine(dir, "moe.manifest.json"),
        "--config", Path.Combine(dir, "moe.config.json"), "--target", "json", "--error-output",
        Path.Combine(dir, "errors.csv")];
}
