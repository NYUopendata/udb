using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;

namespace IPWeb.AccountingImport.Analyzers;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class StageExecutionAnalyzer : DiagnosticAnalyzer
{
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics =>
        ImmutableArray.Create(ContractDiagnostics.DirectStageExecute);

    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.EnableConcurrentExecution();
        context.RegisterOperationAction(AnalyzeInvocation, OperationKind.Invocation);
    }

    private static void AnalyzeInvocation(OperationAnalysisContext context)
    {
        var invocation = (IInvocationOperation)context.Operation;
        if (invocation.TargetMethod.Name != "Execute" ||
            !IsPipelineStageExecute(invocation.TargetMethod.ContainingType))
        {
            return;
        }

        var containingType = context.ContainingSymbol?.ContainingType;
        if (containingType is null ||
            IsInfrastructureSeedStageAdapter(containingType))
        {
            return;
        }

        context.ReportDiagnostic(Diagnostic.Create(
            ContractDiagnostics.DirectStageExecute,
            invocation.Syntax.GetLocation(),
            containingType.Name));
    }

    private static bool IsPipelineStageExecute(INamedTypeSymbol? symbol)
        => symbol is not null && HasStageAttribute(symbol);

    private static bool HasStageAttribute(INamedTypeSymbol symbol)
        => symbol.GetAttributes().Any(static attribute =>
            attribute.AttributeClass?.Name == "StageAttribute" &&
            attribute.AttributeClass.ContainingNamespace.ToDisplayString()
                .StartsWith("IPWeb.AccountingImport.Contracts.Governance", StringComparison.Ordinal));

    private static bool IsInfrastructureSeedStageAdapter(INamedTypeSymbol symbol)
        => symbol.Name.Contains("Seed", StringComparison.Ordinal) &&
           symbol.AllInterfaces.Any(static item =>
               item.ContainingNamespace.ToDisplayString() == "Infrastructure.Seed.DataPipeline" &&
               item.Name.EndsWith("Stage", StringComparison.Ordinal));
}
