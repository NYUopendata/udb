using IPWeb.AccountingImport.Cli.CommandLine;
using System.Reflection;

namespace IPWeb.AccountingImport.ArchitectureTests;

public sealed class AccountingSeedSupportBoundaryTests
{
    private const string AccountingNamespace = "IPWeb.AccountingImport.Cli.Accounting";
    private const BindingFlags MemberScope =
        BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static;

    private static readonly string[] SupportTypeNames =
    [
        "AccountingSeedPipelineContext",
        "AccountingSeedStageAdapter",
        "AccountingSeedErrorMapper",
        "AccountingSeedValidationError",
        "AccountingSeedUnexpectedError",
    ];

    private static readonly string[] MigratedReportPrefixes =
    [
        "FinancialSituation",
        "RelatedRatio",
        "BalanceOfPayments",
        "BalanceSheet",
        "TuitionsFeesIncome",
        "CashFlows",
        "PrivateCurrentExpenditure",
        "PrivateCapitalExpenditure",
        "PrivateAllIncomes",
    ];

    [Fact]
    public void Shared_accounting_seed_support_does_not_reference_report_specific_types()
    {
        var cliAssembly = typeof(CashFlowsCommand).Assembly;
        var supportTypes = SupportTypeNames
            .Select(typeName => RequiredCliType(cliAssembly, typeName))
            .ToArray();

        var reportSpecificReferences = supportTypes
            .SelectMany(static type => ReferencedTypes(type).Select(referenced => (Source: type, Referenced: referenced)))
            .Where(static dependency => dependency.Referenced.Namespace == AccountingNamespace)
            .Where(static dependency => MigratedReportPrefixes.Any(prefix =>
                dependency.Referenced.Name.StartsWith(prefix, StringComparison.Ordinal)))
            .Select(static dependency => $"{dependency.Source.Name} -> {dependency.Referenced.Name}")
            .OrderBy(static reference => reference, StringComparer.Ordinal)
            .ToArray();

        Assert.Empty(reportSpecificReferences);
    }

    private static Type RequiredCliType(System.Reflection.Assembly cliAssembly, string typeName)
        => cliAssembly.GetType($"{AccountingNamespace}.{typeName}")
           ?? throw new InvalidOperationException($"Missing expected accounting Seed support type: {AccountingNamespace}.{typeName}");

    private static IEnumerable<Type> ReferencedTypes(Type type)
    {
        foreach (var field in type.GetFields(MemberScope))
        {
            yield return field.FieldType;
        }

        foreach (var property in type.GetProperties(MemberScope))
        {
            yield return property.PropertyType;
        }

        foreach (var constructor in type.GetConstructors(MemberScope))
        {
            foreach (var parameter in constructor.GetParameters())
            {
                yield return parameter.ParameterType;
            }
        }

        foreach (var method in type.GetMethods(MemberScope))
        {
            yield return method.ReturnType;
            foreach (var parameter in method.GetParameters())
            {
                yield return parameter.ParameterType;
            }
        }
    }
}
