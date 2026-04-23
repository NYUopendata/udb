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

    [Fact]
    public void Accounting_pipeline_does_not_depend_on_infrastructure_adapters()
    {
        var dependencies = typeof(CashFlowsCommand).Assembly.GetTypes()
            .Where(static type => type.Namespace?.StartsWith("IPWeb.AccountingImport.Cli.Accounting", StringComparison.Ordinal) == true)
            .SelectMany(static type => ReferencedTypes(type).Select(referenced => (Source: type, Referenced: referenced)))
            .Where(static dependency => dependency.Referenced.Namespace?.StartsWith("IPWeb.AccountingImport.Cli.Infrastructure", StringComparison.Ordinal) == true)
            .Select(static dependency => $"{dependency.Source.FullName} -> {dependency.Referenced.FullName}")
            .ToArray();

        Assert.Empty(dependencies);
    }

    private static IEnumerable<System.Type> ReferencedTypes(System.Type type)
    {
        foreach (var field in type.GetFields())
        {
            yield return field.FieldType;
        }

        foreach (var property in type.GetProperties())
        {
            yield return property.PropertyType;
        }

        foreach (var constructor in type.GetConstructors())
        {
            foreach (var parameter in constructor.GetParameters())
            {
                yield return parameter.ParameterType;
            }
        }

        foreach (var method in type.GetMethods())
        {
            yield return method.ReturnType;
            foreach (var parameter in method.GetParameters())
            {
                yield return parameter.ParameterType;
            }
        }
    }
}
