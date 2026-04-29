namespace IPWeb.AccountingImport.AnalyzerTests;

public sealed class StageAnalyzerTests
{
    [Fact]
    public async Task Pure_stage_with_forbidden_dependency_reports_diagnostic()
    {
        const string source = """
            using System.Net.Http;
            using IPWeb.AccountingImport.Contracts.Governance;

            [Stage("Bad")]
            public sealed class BadStage
            {
                private readonly HttpClient _client = new();
                public string Execute(string input) => input;
            }
            """;

        var diagnostics = await AnalyzerTestHost.RunAsync(source);

        Assert.Contains(diagnostics, diagnostic => diagnostic.Id == "IPAC012");
    }

    [Fact]
    public async Task Stage_no_longer_requires_local_istage_contract()
    {
        const string source = """
            using IPWeb.AccountingImport.Contracts.Governance;

            [Stage("Good")]
            public sealed class GoodStage
            {
                public string Execute(string input) => input;
            }
            """;

        var diagnostics = await AnalyzerTestHost.RunAsync(source);

        Assert.DoesNotContain(diagnostics, diagnostic => diagnostic.Id == "IPAC010");
    }

    [Fact]
    public async Task Direct_stage_execute_call_reports_diagnostic()
    {
        const string source = """
            using IPWeb.AccountingImport.Contracts.Governance;

            [Stage("Good")]
            public sealed class GoodStage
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
    public async Task Unsealed_stage_reports_diagnostic()
    {
        const string source = """
            using IPWeb.AccountingImport.Contracts.Governance;

            [Stage("Bad")]
            public class BadStage
            {
                public string Execute(string input) => input;
            }
            """;

        var diagnostics = await AnalyzerTestHost.RunAsync(source);

        Assert.Contains(diagnostics, diagnostic => diagnostic.Id == "IPAC010");
    }

    [Fact]
    public async Task Non_seed_executor_cannot_call_stage_behavior_directly()
    {
        const string source = """
            using IPWeb.AccountingImport.Contracts.Governance;

            [Stage("ProjectResult")]
            public sealed class ProjectResultBehaviorStage
            {
                public string Execute(string input) => input;
            }

            public sealed class ReportExecutor
            {
                public string Run(string input)
                    => new ProjectResultBehaviorStage().Execute(input);
            }
            """;

        var diagnostics = await AnalyzerTestHost.RunAsync(source);

        Assert.Contains(diagnostics, diagnostic => diagnostic.Id == "IPAC013");
    }

    [Fact]
    public async Task Seed_stage_adapter_wrapper_call_reports_diagnostic()
    {
        const string source = """
            using IPWeb.AccountingImport.Contracts.Governance;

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
                public sealed class ProjectResultBehaviorStage
                {
                    public string Execute(string input) => input;
                }

                public sealed class AdapterModeSeedProjectResultStage
                    : Infrastructure.Seed.DataPipeline.IProjectResultStage<string, string>
                {
                    public string Execute(string input)
                        => new ProjectResultBehaviorStage().Execute(input);
                }
            }
            """;

        var diagnostics = await AnalyzerTestHost.RunAsync(source);

        Assert.Contains(diagnostics, diagnostic => diagnostic.Id == "IPAC013");
    }

    [Fact]
    public async Task Direct_seed_stage_interface_implementation_does_not_report_direct_execute()
    {
        const string source = """
            using IPWeb.AccountingImport.Contracts.Governance;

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
                public sealed class ProjectResultStage
                    : Infrastructure.Seed.DataPipeline.IProjectResultStage<string, string>
                {
                    public string Execute(string input) => input;
                }
            }
            """;

        var diagnostics = await AnalyzerTestHost.RunAsync(source);

        Assert.DoesNotContain(diagnostics, diagnostic => diagnostic.Id == "IPAC013");
    }
}
