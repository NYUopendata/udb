namespace IPWeb.AccountingImport.AnalyzerTests;

public sealed class StageAnalyzerTests
{
    [Fact]
    public async Task Pure_stage_with_forbidden_dependency_reports_diagnostic()
    {
        const string source = """
            using System.Net.Http;
            using IPWeb.AccountingImport.Contracts.Governance;
            using IPWeb.AccountingImport.Contracts.Pipeline;

            [Stage("Bad")]
            public sealed class BadStage : IStage<string, string>
            {
                private readonly HttpClient _client = new();
                public string Execute(string input) => input;
            }
            """;

        var diagnostics = await AnalyzerTestHost.RunAsync(source);

        Assert.Contains(diagnostics, diagnostic => diagnostic.Id == "IPAC012");
    }

    [Fact]
    public async Task Stage_without_istage_reports_diagnostic()
    {
        const string source = """
            using IPWeb.AccountingImport.Contracts.Governance;

            [Stage("Bad")]
            public sealed class BadStage
            {
                public string Execute(string input) => input;
            }
            """;

        var diagnostics = await AnalyzerTestHost.RunAsync(source);

        Assert.Contains(diagnostics, diagnostic => diagnostic.Id == "IPAC010");
    }

    [Fact]
    public async Task Direct_stage_execute_call_reports_diagnostic()
    {
        const string source = """
            using IPWeb.AccountingImport.Contracts.Governance;
            using IPWeb.AccountingImport.Contracts.Pipeline;

            [Stage("Good")]
            public sealed class GoodStage : IStage<string, string>
            {
                public string Execute(string input) => input;
            }

            public sealed class BadCaller
            {
                public string Run(GoodStage stage) => stage.Execute("x");
            }
            """;

        var diagnostics = await AnalyzerTestHost.RunAsync(source);

        Assert.Contains(diagnostics, diagnostic => diagnostic.Id == "IPAC013");
    }

    [Fact]
    public async Task Interface_typed_direct_stage_execute_call_reports_diagnostic()
    {
        const string source = """
            using IPWeb.AccountingImport.Contracts.Pipeline;

            public sealed class BadCaller
            {
                public string Run(IStage<string, string> stage) => stage.Execute("x");
            }
            """;

        var diagnostics = await AnalyzerTestHost.RunAsync(source);

        Assert.Contains(diagnostics, diagnostic => diagnostic.Id == "IPAC013");
    }

    [Fact]
    public async Task Infrastructure_seed_stage_adapter_can_call_legacy_stage()
    {
        const string source = """
            using IPWeb.AccountingImport.Contracts.Governance;
            using IPWeb.AccountingImport.Contracts.Pipeline;

            namespace Infrastructure.Seed.DataPipeline
            {
                public interface IProjectResultStage<TInput, TOutput>
                {
                    TOutput Execute(TInput input);
                }
            }

            namespace IPWeb.AccountingImport.Cli.Accounting
            {
                [Stage("ProjectResult")]
                public sealed class LegacyProjectResultStage : IStage<string, string>
                {
                    public string Execute(string input) => input;
                }

                public sealed class FinancialSituationSeedProjectResultStage
                    : Infrastructure.Seed.DataPipeline.IProjectResultStage<string, string>
                {
                    public string Execute(string input)
                        => new LegacyProjectResultStage().Execute(input);
                }
            }
            """;

        var diagnostics = await AnalyzerTestHost.RunAsync(source);

        Assert.DoesNotContain(diagnostics, diagnostic => diagnostic.Id == "IPAC013");
    }
}
