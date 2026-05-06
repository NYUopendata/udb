namespace IPWeb.AccountingImport.AnalyzerTests;

public sealed class ContractShapeAnalyzerTests
{
    [Fact]
    public async Task DataContract_with_mutable_public_setter_reports_diagnostic()
    {
        const string source = """
            using IPWeb.AccountingImport.Contracts.Governance;

            [DataContract("bad.mutable")]
            public sealed record BadContract
            {
                public string Name { get; set; } = "";
            }
            """;

        var diagnostics = await AnalyzerTestHost.RunAsync(source);

        Assert.Contains(diagnostics, diagnostic => diagnostic.Id == "IPAC002");
    }

    [Fact]
    public async Task DataContract_class_that_is_not_record_reports_diagnostic()
    {
        const string source = """
            using IPWeb.AccountingImport.Contracts.Governance;

            [DataContract("bad.class")]
            public sealed class BadContract
            {
                public string Name { get; init; } = "";
            }
            """;

        var diagnostics = await AnalyzerTestHost.RunAsync(source);

        Assert.Contains(diagnostics, diagnostic => diagnostic.Id == "IPAC001");
    }
}
