using System.Diagnostics;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using IPWeb.Ulist.Application;
using IPWeb.Ulist.Infrastructure;
using IPWeb.Ulist.TestSupport;
using Microsoft.Data.SqlClient;

namespace IPWeb.Ulist.IntegrationTests;

public sealed class UrlInspectionReuseCliTests : IAsyncLifetime
{
    private readonly ImportCliProcessDatabaseTests fixture = new();
    private readonly LoopbackHttpServer http = new();
    private readonly string root = Path.Combine(Path.GetTempPath(), "ulist-reuse-cli-" + Guid.NewGuid().ToString("N"));
    private string connection = "";
    public async Task InitializeAsync()
    {
        await fixture.InitializeAsync(); Directory.CreateDirectory(root);
        connection = await File.ReadAllTextAsync(Environment.GetEnvironmentVariable("ULIST_CONTAINER_CONNECTION_FILE")!);
    }
    public async Task DisposeAsync()
    {
        await fixture.DisposeAsync(); await http.DisposeAsync();
        if (Directory.Exists(root)) Directory.Delete(root, true);
    }
    private async Task<JsonElement> Run(string mode, string destination, string? reuse = null)
    {
        var input = Path.Combine(AppContext.BaseDirectory, "Fixtures", "special-text-package");
        var start = new ProcessStartInfo("dotnet") { UseShellExecute = false, RedirectStandardOutput = true, RedirectStandardError = true };
        foreach (var arg in new[] { Environment.GetEnvironmentVariable("ULIST_CONTAINER_CLI_DLL")!, "import", "--mode", mode,
            "--input", Path.Combine(input, "standard.xlsx"), "--manifest", Path.Combine(input, "manifest.json"),
            "--year", "114", "--semester", "1", "--section", "third", "--source", "TVEDB", "--connection-env", "ULIST_REUSE_TEST", "--result-dir", destination })
            start.ArgumentList.Add(arg);
        if (reuse is not null) { start.ArgumentList.Add("--reuse-url-results"); start.ArgumentList.Add(reuse); }
        start.Environment["ULIST_REUSE_TEST"] = connection;
        start.Environment["ULIST_CONTAINER_HTTP_TEST_PROXY"] = http.BaseUrl;
        foreach (var key in new[] { "HTTP_PROXY", "HTTPS_PROXY", "ALL_PROXY", "http_proxy", "https_proxy", "all_proxy" }) start.Environment[key] = http.BaseUrl;
        start.Environment["NO_PROXY"] = ""; start.Environment["no_proxy"] = "";
        using var child = Process.Start(start)!;
        var stdout = child.StandardOutput.ReadToEndAsync(); var stderr = child.StandardError.ReadToEndAsync();
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(60));
        try { await child.WaitForExitAsync(timeout.Token); }
        catch { child.Kill(true); await child.WaitForExitAsync(); throw; }
        var text = await stdout; Assert.Equal("", await stderr);
        Assert.DoesNotContain(new SqlConnectionStringBuilder(connection).Password, text);
        Assert.Equal(2, child.ExitCode);
        return JsonSerializer.Deserialize<JsonElement>(text);
    }
    [Theory]
    [InlineData("valid", "Reused")]
    [InlineData("expired", "Fresh")]
    [InlineData("rules", "Fresh")]
    [InlineData("input", "Fresh")]
    public async Task RealValidateThenCommitReusesOnlyEligibleSnapshotAndReplayRemainsIdempotent(string variant, string expected)
    {
        var validation = Path.Combine(root, "validation"); var committed = Path.Combine(root, "commit");
        var before = await ImportCliProcessDatabaseTests.Snapshot();
        Assert.False((await Run("validate", validation)).GetProperty("Committed").GetBoolean());
        Assert.Equal(before, await ImportCliProcessDatabaseTests.Snapshot());
        var calls = http.Requests.Count; Assert.True(calls > 0);
        var file = Path.Combine(validation, "import-result.json");
        var original = JsonNode.Parse(await File.ReadAllTextAsync(file))!.AsObject();
        var originalUrls = original["UrlInspection"]!.ToJsonString();
        if (variant == "expired")
        {
            foreach (var row in original["UrlInspection"]!["Rows"]!.AsArray()) row!["Result"]!["CheckedAtUtc"] = DateTimeOffset.UtcNow.AddHours(-2);
            var snapshot = original["UrlInspection"].Deserialize<ImportUrlInspection>(new JsonSerializerOptions { Converters = { new JsonStringEnumConverter() } });
            original["UrlInspectionSha256"] = ImportCommitIdentity.Hash(snapshot);
        }
        if (variant == "rules") original["RulesSha256"] = new string('0', 64);
        if (variant == "input") original["ContentFingerprint"] = new string('0', 64);
        await File.WriteAllTextAsync(file, original.ToJsonString());
        Assert.True((await Run("commit", committed, validation)).GetProperty("Committed").GetBoolean());
        var result = JsonNode.Parse(await File.ReadAllTextAsync(Path.Combine(committed, "import-result.json")))!;
        Assert.Equal(expected, result["UrlInspectionReuse"]!["Status"]!.GetValue<string>());
        if (expected == "Reused")
        {
            Assert.Equal(calls, http.Requests.Count);
            Assert.Equal(originalUrls, result["UrlInspection"]!.ToJsonString());
        }
        else Assert.True(http.Requests.Count > calls);
        var after = await ImportCliProcessDatabaseTests.Snapshot(); calls = http.Requests.Count;
        Directory.Delete(validation, true);
        Assert.Equal("AlreadyImported", (await Run("commit", committed, validation)).GetProperty("Status").GetString());
        Assert.Equal(calls, http.Requests.Count);
        Assert.Equal(after, await ImportCliProcessDatabaseTests.Snapshot());
    }
}
