using ArchUnitNET.Domain;
using ArchUnitNET.Fluent;
using ArchUnitNET.Loader;
using ArchUnitNET.xUnit;
using IP.Report.Domain.Shared;
using IPWeb.AccountingImport.Cli.CommandLine;
using IPWeb.AccountingImport.Contracts.Accounting;
using static ArchUnitNET.Fluent.ArchRuleDefinition;

namespace IPWeb.AccountingImport.ArchitectureTests;

public sealed class DependencyDirectionTests
{
    private const string DomainAssemblyName = "IP.Report.Domain";
    private const string ContractsAssemblyName = "IPWeb.AccountingImport.Contracts";
    private const string CliAssemblyName = "IPWeb.AccountingImport.Cli";

    private static readonly Architecture Architecture = new ArchLoader()
        .LoadAssemblies(
            typeof(ReportDataSource).Assembly,
            typeof(ImportRequest).Assembly,
            typeof(CashFlowsCommand).Assembly)
        .Build();

    private static readonly IObjectProvider<IType> DomainAssembly =
        Types().That().ResideInAssembly(DomainAssemblyName).As(DomainAssemblyName);

    private static readonly IObjectProvider<IType> ContractsAssembly =
        Types().That().ResideInAssembly(ContractsAssemblyName).As(ContractsAssemblyName);

    private static readonly IObjectProvider<IType> CliAssembly =
        Types().That().ResideInAssembly(CliAssemblyName).As(CliAssemblyName);

    [Fact]
    public void Domain_does_not_depend_on_contracts_or_cli()
    {
        Types().That().Are(DomainAssembly).Should().NotDependOnAny(ContractsAssembly)
            .WithoutRequiringPositiveResults()
            .Check(Architecture);
        Types().That().Are(DomainAssembly).Should().NotDependOnAny(CliAssembly)
            .WithoutRequiringPositiveResults()
            .Check(Architecture);
    }

    [Fact]
    public void Contracts_do_not_depend_on_domain_or_cli()
    {
        Types().That().Are(ContractsAssembly).Should().NotDependOnAny(DomainAssembly)
            .WithoutRequiringPositiveResults()
            .Check(Architecture);
        Types().That().Are(ContractsAssembly).Should().NotDependOnAny(CliAssembly)
            .WithoutRequiringPositiveResults()
            .Check(Architecture);
    }

    [Fact]
    public void Cli_is_the_only_project_that_may_depend_on_domain_and_contracts()
    {
        Types().That().Are(DomainAssembly).Should().NotDependOnAny(CliAssembly)
            .WithoutRequiringPositiveResults()
            .Check(Architecture);
        Types().That().Are(ContractsAssembly).Should().NotDependOnAny(CliAssembly)
            .WithoutRequiringPositiveResults()
            .Check(Architecture);
    }
}
