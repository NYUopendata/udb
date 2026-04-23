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
            !ImplementsIStage(invocation.TargetMethod.ContainingType))
        {
            return;
        }

        var containingType = context.ContainingSymbol?.ContainingType;
        if (containingType is null ||
            containingType.Name.Contains("PipelineExecutor", StringComparison.Ordinal) ||
            containingType.Name.EndsWith("Executor", StringComparison.Ordinal))
        {
            return;
        }

        context.ReportDiagnostic(Diagnostic.Create(
            ContractDiagnostics.DirectStageExecute,
            invocation.Syntax.GetLocation(),
            containingType.Name));
    }

    private static bool ImplementsIStage(INamedTypeSymbol? symbol)
        => symbol is not null && symbol.AllInterfaces.Any(static item =>
            item.Name == "IStage" &&
            item.ContainingNamespace.ToDisplayString() == "IPWeb.AccountingImport.Contracts.Pipeline");
}
