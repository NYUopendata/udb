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
        "AccountingSeedStageExecution",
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
        "WebAddress",
    ];

    private static readonly (string Importer, string SeedPipeline)[] MigratedImporterPipelines =
    [
        ("FinancialSituationImporter", "FinancialSituationSeedPipeline"),
        ("RelatedRatioImporter", "RelatedRatioSeedPipeline"),
        ("BalanceOfPaymentsImporter", "BalanceOfPaymentsSeedPipeline"),
        ("BalanceSheetImporter", "BalanceSheetSeedPipeline"),
        ("TuitionsFeesIncomeImporter", "TuitionsFeesIncomeSeedPipeline"),
        ("CashFlowsImporter", "CashFlowsSeedPipeline"),
        ("PrivateCurrentExpenditureImporter", "PrivateCurrentExpenditureSeedPipeline"),
        ("PrivateCapitalExpenditureImporter", "PrivateCapitalExpenditureSeedPipeline"),
        ("PrivateAllIncomesImporter", "PrivateAllIncomesSeedPipeline"),
        ("WebAddressImporter", "WebAddressSeedPipeline"),
    ];

    private static readonly string[] DirectSeedReportPrefixes =
    [
        "CashFlows",
        "TuitionsFeesIncome",
        "BalanceSheet",
        "BalanceOfPayments",
        "RelatedRatio",
        "FinancialSituation",
        "PrivateCurrentExpenditure",
        "PrivateCapitalExpenditure",
        "PrivateAllIncomes",
        "WebAddress",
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

    [Fact]
    public void Shared_accounting_seed_support_does_not_keep_adapter_bridge()
    {
        var cliAssembly = typeof(CashFlowsCommand).Assembly;

        Assert.Null(cliAssembly.GetType($"{AccountingNamespace}.AccountingSeedStageAdapter"));
    }

    [Fact]
    public void Public_accounting_importers_delegate_to_seed_pipeline_boundary()
    {
        var cliAssembly = typeof(CashFlowsCommand).Assembly;
        var mismatches = new List<string>();

        foreach (var (importer, seedPipeline) in MigratedImporterPipelines)
        {
            var importerType = RequiredCliType(cliAssembly, importer);
            var seedPipelineType = RequiredCliType(cliAssembly, seedPipeline);
            var hasSeedPipelineField = importerType
                .GetFields(BindingFlags.NonPublic | BindingFlags.Instance)
                .Any(field => field.FieldType == seedPipelineType);

            if (!hasSeedPipelineField)
            {
                mismatches.Add($"{importer} -> {seedPipeline}");
            }
        }

        Assert.Empty(mismatches);
    }

    [Fact]
    public void Direct_seed_importers_do_not_keep_adapter_stage_wrappers()
    {
        var cliAssembly = typeof(CashFlowsCommand).Assembly;
        var adapterWrappers = cliAssembly.GetTypes()
            .Where(static type => type.Namespace == AccountingNamespace)
            .Where(static type => DirectSeedReportPrefixes.Any(prefix =>
                type.Name.StartsWith(prefix, StringComparison.Ordinal) &&
                type.Name.StartsWith($"{prefix}Seed", StringComparison.Ordinal) &&
                type.Name.EndsWith("Stage", StringComparison.Ordinal)))
            .Select(static type => type.Name)
            .OrderBy(static name => name, StringComparer.Ordinal)
            .ToArray();

        Assert.Empty(adapterWrappers);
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
