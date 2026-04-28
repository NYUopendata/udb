using IPWeb.AccountingImport.Cli.CommandLine;
using System.Reflection;

namespace IPWeb.AccountingImport.ArchitectureTests;

public sealed class MigratedImporterBoundaryTests
{
    private const string AccountingNamespace = "IPWeb.AccountingImport.Cli.Accounting";
    private const string LegacyExecutorName = AccountingNamespace + ".TrackedPipelineExecutor";
    private const BindingFlags MemberScope =
        BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static;

    private static readonly (string Importer, string SeedPipeline)[] MigratedImporters =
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
    ];

    [Fact]
    public void Migrated_importers_do_not_depend_on_legacy_pipeline_executor()
    {
        var cliAssembly = typeof(CashFlowsCommand).Assembly;
        var legacyExecutor = cliAssembly.GetType(LegacyExecutorName);

        Assert.True(
            legacyExecutor is not null,
            "Sunset reached: local TrackedPipelineExecutor no longer exists. Delete this transition boundary test together with the legacy pipeline removal batch.");

        var legacyBoundImporters = AccountingImporterTypes(cliAssembly)
            .Where(importerType => ReferencedTypes(importerType).Contains(legacyExecutor))
            .Select(static importerType => importerType.Name)
            .OrderBy(static name => name, StringComparer.Ordinal)
            .ToArray();

        Assert.True(
            legacyBoundImporters.Length > 0,
            "Sunset reached: no accounting importer references the local TrackedPipelineExecutor. Delete this transition boundary test in the same batch that removes the legacy pipeline components.");

        foreach (var migratedImporter in MigratedImporters)
        {
            var importerType = RequiredCliType(cliAssembly, migratedImporter.Importer);
            var seedPipelineType = RequiredCliType(cliAssembly, migratedImporter.SeedPipeline);
            var references = ReferencedTypes(importerType).ToArray();

            Assert.Contains(seedPipelineType, references);
            Assert.DoesNotContain(legacyExecutor, references);
        }
    }

    private static Type RequiredCliType(System.Reflection.Assembly cliAssembly, string typeName)
        => cliAssembly.GetType($"{AccountingNamespace}.{typeName}")
           ?? throw new InvalidOperationException($"Missing expected migrated importer type: {AccountingNamespace}.{typeName}");

    private static IEnumerable<Type> AccountingImporterTypes(System.Reflection.Assembly cliAssembly)
        => cliAssembly.GetTypes()
            .Where(static type =>
                type is { IsClass: true, IsAbstract: false }
                && type.Namespace == AccountingNamespace
                && type.Name.EndsWith("Importer", StringComparison.Ordinal));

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
