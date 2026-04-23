using Microsoft.CodeAnalysis;

namespace IPWeb.AccountingImport.Analyzers;

internal static class ContractDiagnostics
{
    public static readonly DiagnosticDescriptor DataContractShape = new(
        "IPAC001",
        "Data contracts must be immutable records or enums",
        "Type '{0}' marked with DataContract must be a sealed record class, readonly record struct, or enum",
        "Contract",
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    public static readonly DiagnosticDescriptor DataContractMutableMember = new(
        "IPAC002",
        "Data contracts must not expose mutable members",
        "Data contract member '{0}' must not expose mutable public state",
        "Contract",
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    public static readonly DiagnosticDescriptor StageShape = new(
        "IPAC010",
        "Pipeline stages must be sealed IStage implementations",
        "Stage '{0}' must be sealed and implement IStage<TInput,TOutput>",
        "Pipeline",
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    public static readonly DiagnosticDescriptor StageExecuteShape = new(
        "IPAC011",
        "Pipeline stages must expose exactly one Execute method",
        "Stage '{0}' must expose exactly one public Execute method",
        "Pipeline",
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    public static readonly DiagnosticDescriptor PureStageDependency = new(
        "IPAC012",
        "Pure stages must not depend on external resources",
        "Pure stage '{0}' must not depend on '{1}'",
        "Pipeline",
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    public static readonly DiagnosticDescriptor DirectStageExecute = new(
        "IPAC013",
        "Stage Execute must be invoked through the pipeline executor",
        "Stage Execute must be invoked through a pipeline executor, not directly from '{0}'",
        "Pipeline",
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);
}
