using IP.Verification.Application;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Catalog;
using IP.Verification.Application.Persistence;

namespace IP.Verification.Api.Tests;

public sealed class ReportConfigCreationTests
{
    private const string Parent = "verificationPeriods/p115";
    private static readonly VerificationActor Actor = new("https://identity.example.invalid", Guid.NewGuid(), "user1");
    private static CreateReportConfig Request(string section = "first") => new(Parent, "c1", "reports/r1", section, 7, Guid.NewGuid());

    [Theory]
    [InlineData("first")]
    [InlineData("second")]
    public async Task Trusted_catalog_binds_period_report_and_stage_before_create(string stage)
    {
        var (service, source, repo) = Setup(); var request = Request(stage);
        var result = await service.CreateAsync(Actor, request);
        Assert.Equal(ConfigCreationOutcome.Success, result.Outcome); Assert.Equal(1, source.Calls); Assert.Equal(1, repo.Writes);
        Assert.Equal(Parent + "/reportConfigs/c1", repo.Request!.Name); Assert.Equal("r1", repo.Request.ReportId);
        Assert.Equal(stage, repo.Request.Section); Assert.Equal(7, repo.Request.DisplayOrder); Assert.Equal("catalog-v1", repo.Revision);
        Assert.Equal(Actor, repo.Actor);
    }

    [Theory]
    [InlineData("no-grant")]
    [InlineData("school")]
    [InlineData("read-only")]
    [InlineData("other-period")]
    public async Task Denied_caller_never_probes_catalog_or_receipt(string scenario)
    {
        var access = Access(); var g = access.Grants[0];
        access.Grants = scenario switch
        {
            "school" => [g with { Role = BusinessRole.School }],
            "read-only" => [g with { Operation = VerificationOperation.ReadReportConfig }],
            "other-period" => [g with { ResourceName = "verificationPeriods/p114" }], _ => []
        };
        var (service, source, repo) = Setup(access); var result = await service.CreateAsync(Actor, Request());
        Assert.Equal(ConfigCreationOutcome.Denied, result.Outcome); Assert.Equal(0, source.Calls); Assert.Equal(0, repo.Reads); Assert.Equal(0, repo.Writes);
    }

    [Theory]
    [InlineData("missing", ConfigCreationOutcome.CatalogNotFound)]
    [InlineData("unavailable", ConfigCreationOutcome.CatalogUnavailable)]
    [InlineData("period-mismatch", ConfigCreationOutcome.CatalogUnavailable)]
    [InlineData("report-mismatch", ConfigCreationOutcome.CatalogUnavailable)]
    [InlineData("no-revision", ConfigCreationOutcome.CatalogUnavailable)]
    [InlineData("inactive", ConfigCreationOutcome.CatalogIneligible)]
    [InlineData("unselectable", ConfigCreationOutcome.CatalogIneligible)]
    [InlineData("wrong-stage", ConfigCreationOutcome.CatalogIneligible)]
    public async Task Untrusted_or_ineligible_catalog_never_creates(string variant, ConfigCreationOutcome expected)
    {
        var (service, source, repo) = Setup(); source.Variant = variant;
        Assert.Equal(expected, (await service.CreateAsync(Actor, Request())).Outcome); Assert.Equal(0, repo.Writes);
    }

    [Theory]
    [InlineData("parent")]
    [InlineData("report")]
    [InlineData("id")]
    [InlineData("stage")]
    [InlineData("request-id")]
    public async Task Invalid_input_is_rejected_without_source_or_repository(string field)
    {
        var (service, source, repo) = Setup(); var request = Request();
        request = field switch
        {
            "parent" => request with { Parent = Parent + "/schoolVerifications/s1" },
            "report" => request with { Report = "reports/../r1" },
            "id" => request with { ReportConfigId = "C1" },
            "stage" => request with { Section = "third" }, _ => request with { RequestId = Guid.Empty }
        };
        Assert.Equal(ConfigCreationOutcome.InvalidRequest, (await service.CreateAsync(Actor, request)).Outcome);
        Assert.Equal(0, source.Calls); Assert.Equal(0, repo.Reads); Assert.Equal(0, repo.Writes);
    }

    [Theory]
    [InlineData(ConfigCreateStatus.Replayed, ConfigCreationOutcome.Success)]
    [InlineData(ConfigCreateStatus.RequestIdReused, ConfigCreationOutcome.RequestIdReused)]
    public async Task Historical_receipt_is_resolved_before_changed_or_unavailable_catalog(ConfigCreateStatus status, ConfigCreationOutcome expected)
    {
        var (service, source, repo) = Setup(); source.Variant = "unavailable";
        repo.Replay = new(status, new(Parent + "/reportConfigs/c1", "r1", "first", "OPEN", "\"AAAAAAAAAAE=\"", null));
        Assert.Equal(expected, (await service.CreateAsync(Actor, Request())).Outcome);
        Assert.Equal(0, source.Calls); Assert.Equal(0, repo.Writes);
    }

    [Fact]
    public async Task Omitted_id_has_stable_server_name_for_same_request_id()
    {
        var (service, _, repo) = Setup(); var request = Request() with { ReportConfigId = null };
        await service.CreateAsync(Actor, request); var first = repo.Request!.Name;
        await service.CreateAsync(Actor, request); Assert.Equal(first, repo.Request!.Name);
    }

    private static FakeAccessSource Access() => new()
    { Grants = [new(BusinessRole.SystemAdministrator, VerificationOperation.CreateReportConfig, Parent, true)] };
    private static (ReportConfigCreationService, CatalogProbe, CreationProbe) Setup(FakeAccessSource? access = null)
    {
        var source = new CatalogProbe(); var repo = new CreationProbe();
        return (new(new(access ?? Access()), source, repo), source, repo);
    }
    private sealed class CatalogProbe : IConfigurationCatalog
    {
        public int Calls; public string Variant = "ok";
        public Task<ConfigurationCatalogEntry?> FindAsync(string periodName, string reportName, CancellationToken cancellationToken)
        {
            Calls++; if (Variant == "unavailable") throw new CatalogUnavailableException();
            ConfigurationCatalogEntry? result = new(periodName, reportName, "catalog-v1", true, true, ["first", "second"]);
            result = Variant switch
            {
                "missing" => null, "period-mismatch" => result with { PeriodName = "verificationPeriods/other" },
                "report-mismatch" => result with { ReportName = "reports/other" }, "no-revision" => result with { Revision = "" },
                "inactive" => result with { PeriodActive = false }, "unselectable" => result with { ReportSelectable = false },
                "wrong-stage" => result with { AllowedStages = ["second"] }, _ => result
            };
            return Task.FromResult(result);
        }
    }
    private sealed class CreationProbe : IReportConfigCreationRepository
    {
        public int Reads; public int Writes; public ReportConfigCreationWrite? Request; public string? Revision; public VerificationActor? Actor;
        public ConfigCreateResult? Replay;
        public Task<ConfigCreateResult?> FindReplayAsync(VerificationActor actor, ReportConfigCreationWrite request, CancellationToken cancellationToken)
        { Reads++; return Task.FromResult(Replay); }
        public Task<ConfigCreateResult> CreateAsync(VerificationActor actor, ReportConfigCreationWrite request, string catalogRevision, CancellationToken cancellationToken)
        {
            Writes++; Request = request; Revision = catalogRevision; Actor = actor;
            return Task.FromResult(new ConfigCreateResult(ConfigCreateStatus.Committed,
                new(request.Name, request.ReportId, request.Section, "OPEN", "\"AAAAAAAAAAE=\"", null)));
        }
    }
}
