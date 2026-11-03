using IPWeb.AccountingImport.Cli.CommandLine;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class TeacherPartTimeHourlyFareCommandTests
{
    [Fact]
    public void T13_RED_C01_two_normalized_sources_with_manifest_and_config_reach_import_delegate()
    {
        var dir = Fixture();
        try
        {
            var called = false;
            using var output = new StringWriter();
            using var error = new StringWriter();
            var exit = TeacherPartTimeHourlyFareCommand.Run(Args(dir), output, error,
                (sources, target) =>
                {
                    called = true;
                    Assert.Equal(2, sources.Count);
                    Assert.All(sources, source =>
                    {
                        Assert.EndsWith(".normalized.xlsx", source.File);
                        Assert.EndsWith(".manifest.json", source.Manifest);
                        Assert.EndsWith(".config.json", source.Config);
                    });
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
    [InlineData("source", "hedb")]
    public void T13_RED_C02_raw_or_missing_manifest_or_missing_source_rejects_without_delegate(
        string defect, string expectedDiagnostic)
    {
        var dir = Fixture();
        try
        {
            var args = Args(dir);
            if (defect == "raw")
            {
                var option = Array.IndexOf(args, "--tvedb-file");
                args[option + 1] = Path.Combine(dir, "raw.xls");
                File.WriteAllText(args[option + 1], "raw-fixture");
            }
            else if (defect == "manifest")
                File.Delete(Path.Combine(dir, "tvedb.manifest.json"));
            else
            {
                var option = Array.IndexOf(args, "--hedb-file");
                args = args.Take(option).Concat(args.Skip(option + 2)).ToArray();
            }
            var called = false;
            using var output = new StringWriter();
            using var error = new StringWriter();
            var exit = TeacherPartTimeHourlyFareCommand.Run(args, output, error,
                (_, _) => { called = true; return (0, "{}"); });
            Assert.Equal(64, exit);
            Assert.False(called);
            Assert.Contains(expectedDiagnostic, error.ToString(), StringComparison.OrdinalIgnoreCase);
        }
        finally { Directory.Delete(dir, recursive: true); }
    }

    private static string Fixture()
    {
        var dir = Path.Combine(Path.GetTempPath(), "teacher13-red-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(dir);
        foreach (var prefix in new[] { "tvedb", "hedb" })
        {
            File.WriteAllText(Path.Combine(dir, prefix + ".normalized.xlsx"), "normalized-fixture");
            File.WriteAllText(Path.Combine(dir, prefix + ".manifest.json"),
                "{\"schema\":\"ipweb.teacher.normalized-sheet.v1\"}");
            File.WriteAllText(Path.Combine(dir, prefix + ".config.json"),
                "{\"schema\":\"ipweb.teacher.normalization-config.v1\"}");
        }
        return dir;
    }

    private static string[] Args(string dir)
    {
        var args = new List<string> { "teacher-part-time-hourly-fare", "import" };
        foreach (var prefix in new[] { "tvedb", "hedb" })
            args.AddRange([
                $"--{prefix}-file", Path.Combine(dir, prefix + ".normalized.xlsx"),
                $"--{prefix}-manifest", Path.Combine(dir, prefix + ".manifest.json"),
                $"--{prefix}-config", Path.Combine(dir, prefix + ".config.json")
            ]);
        args.AddRange(["--target", "json"]);
        return [.. args];
    }
}
