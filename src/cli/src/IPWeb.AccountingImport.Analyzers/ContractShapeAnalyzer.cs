using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace IPWeb.AccountingImport.Analyzers;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class ContractShapeAnalyzer : DiagnosticAnalyzer
{
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics =>
        ImmutableArray.Create(
            ContractDiagnostics.DataContractShape,
            ContractDiagnostics.DataContractMutableMember);

    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.EnableConcurrentExecution();
        context.RegisterSyntaxNodeAction(
            AnalyzeType,
            SyntaxKind.ClassDeclaration,
            SyntaxKind.StructDeclaration,
            SyntaxKind.RecordDeclaration,
            SyntaxKind.RecordStructDeclaration,
            SyntaxKind.EnumDeclaration);
    }

    private static void AnalyzeType(SyntaxNodeAnalysisContext context)
    {
        if (context.SemanticModel.GetDeclaredSymbol(context.Node, context.CancellationToken) is not INamedTypeSymbol symbol ||
            !HasAccountingAttribute(symbol, "DataContractAttribute"))
        {
            return;
        }

        if (!IsAllowedDataContractShape(context.Node, symbol))
        {
            context.ReportDiagnostic(Diagnostic.Create(
                ContractDiagnostics.DataContractShape,
                symbol.Locations.FirstOrDefault(),
                symbol.Name));
        }

        foreach (var member in symbol.GetMembers())
        {
            if (member is IFieldSymbol field &&
                field.DeclaredAccessibility == Accessibility.Public &&
                !field.IsReadOnly &&
                !field.IsConst)
            {
                context.ReportDiagnostic(Diagnostic.Create(
                    ContractDiagnostics.DataContractMutableMember,
                    field.Locations.FirstOrDefault(),
                    field.Name));
            }

            if (member is IPropertySymbol property &&
                property.SetMethod is { DeclaredAccessibility: Accessibility.Public } setter &&
                !setter.IsInitOnly)
            {
                context.ReportDiagnostic(Diagnostic.Create(
                    ContractDiagnostics.DataContractMutableMember,
                    property.Locations.FirstOrDefault(),
                    property.Name));
            }
        }
    }

    private static bool IsAllowedDataContractShape(SyntaxNode node, INamedTypeSymbol symbol)
    {
        if (symbol.TypeKind == TypeKind.Enum)
        {
            return true;
        }

        if (node is RecordDeclarationSyntax recordDeclaration)
        {
            if (recordDeclaration.Kind() == SyntaxKind.RecordStructDeclaration)
            {
                return recordDeclaration.Modifiers.Any(SyntaxKind.ReadOnlyKeyword);
            }

            return symbol.IsSealed;
        }

        return false;
    }

    private static bool HasAccountingAttribute(INamedTypeSymbol symbol, string attributeName)
        => symbol.GetAttributes().Any(attribute =>
            attribute.AttributeClass?.Name == attributeName &&
            attribute.AttributeClass.ContainingNamespace.ToDisplayString()
                .StartsWith("IPWeb.AccountingImport.Contracts.Governance", StringComparison.Ordinal));
}
