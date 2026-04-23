using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace IPWeb.AccountingImport.Analyzers;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class StageShapeAnalyzer : DiagnosticAnalyzer
{
    private static readonly string[] ForbiddenPureDependencyNames =
    [
        "DbContext",
        "HttpClient",
        "SqlConnection",
        "Repository",
        "IRepository",
        "UnitOfWork",
        "FileStream",
        "StreamWriter",
        "StreamReader",
    ];

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics =>
        ImmutableArray.Create(
            ContractDiagnostics.StageShape,
            ContractDiagnostics.StageExecuteShape,
            ContractDiagnostics.PureStageDependency);

    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.EnableConcurrentExecution();
        context.RegisterSymbolAction(AnalyzeStage, SymbolKind.NamedType);
    }

    private static void AnalyzeStage(SymbolAnalysisContext context)
    {
        if (context.Symbol is not INamedTypeSymbol symbol || !HasAccountingAttribute(symbol, "StageAttribute"))
        {
            return;
        }

        if (!symbol.IsSealed || !ImplementsIStage(symbol))
        {
            context.ReportDiagnostic(Diagnostic.Create(
                ContractDiagnostics.StageShape,
                symbol.Locations.FirstOrDefault(),
                symbol.Name));
        }

        var executeMethods = symbol.GetMembers("Execute")
            .OfType<IMethodSymbol>()
            .Where(method => method.DeclaredAccessibility == Accessibility.Public && !method.IsStatic)
            .ToArray();

        if (executeMethods.Length != 1)
        {
            context.ReportDiagnostic(Diagnostic.Create(
                ContractDiagnostics.StageExecuteShape,
                symbol.Locations.FirstOrDefault(),
                symbol.Name));
        }

        if (IsPureStage(symbol))
        {
            foreach (var dependency in GetConstructorParameterTypes(symbol)
                         .Concat(GetInstanceMemberTypes(symbol))
                         .Where(IsForbiddenPureDependency))
            {
                context.ReportDiagnostic(Diagnostic.Create(
                    ContractDiagnostics.PureStageDependency,
                    symbol.Locations.FirstOrDefault(),
                    symbol.Name,
                    dependency));
            }
        }
    }

    private static bool ImplementsIStage(INamedTypeSymbol symbol)
        => symbol.AllInterfaces.Any(static item =>
            item.Name == "IStage" &&
            item.ContainingNamespace.ToDisplayString() == "IPWeb.AccountingImport.Contracts.Pipeline");

    private static bool IsPureStage(INamedTypeSymbol symbol)
    {
        var attribute = symbol.GetAttributes().FirstOrDefault(attribute =>
            attribute.AttributeClass?.Name == "StageAttribute");
        if (attribute is null || attribute.ConstructorArguments.Length < 2)
        {
            return true;
        }

        return attribute.ConstructorArguments[1].Value is 0;
    }

    private static IEnumerable<string> GetConstructorParameterTypes(INamedTypeSymbol symbol)
        => symbol.Constructors
            .SelectMany(static constructor => constructor.Parameters)
            .Select(static parameter => parameter.Type.Name);

    private static IEnumerable<string> GetInstanceMemberTypes(INamedTypeSymbol symbol)
        => symbol.GetMembers()
            .Where(static member => !member.IsStatic)
            .Select(member => member switch
            {
                IFieldSymbol field => field.Type.Name,
                IPropertySymbol property => property.Type.Name,
                _ => string.Empty,
            })
            .Where(static name => !string.IsNullOrWhiteSpace(name));

    private static bool IsForbiddenPureDependency(string typeName)
        => ForbiddenPureDependencyNames.Any(forbidden =>
            typeName.Contains(forbidden, StringComparison.OrdinalIgnoreCase));

    private static bool HasAccountingAttribute(INamedTypeSymbol symbol, string attributeName)
        => symbol.GetAttributes().Any(attribute =>
            attribute.AttributeClass?.Name == attributeName &&
            attribute.AttributeClass.ContainingNamespace.ToDisplayString()
                .StartsWith("IPWeb.AccountingImport.Contracts.Governance", StringComparison.Ordinal));
}
