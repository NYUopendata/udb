using System.Collections.Immutable;
using IPWeb.AccountingImport.Analyzers;
using IPWeb.AccountingImport.Contracts.Governance;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;

namespace IPWeb.AccountingImport.AnalyzerTests;

internal static class AnalyzerTestHost
{
    public static async Task<IReadOnlyList<Diagnostic>> RunAsync(string source)
    {
        var syntaxTree = CSharpSyntaxTree.ParseText(
            source,
            new CSharpParseOptions(LanguageVersion.Preview));

        var references = ((string?)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES") ?? string.Empty)
            .Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries)
            .Select(path => MetadataReference.CreateFromFile(path))
            .Concat([MetadataReference.CreateFromFile(typeof(DataContractAttribute).Assembly.Location)])
            .ToArray();

        var compilation = CSharpCompilation.Create(
            "AnalyzerSample",
            [syntaxTree],
            references,
            new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));

        var analyzers = ImmutableArray.Create<DiagnosticAnalyzer>(
            new ContractShapeAnalyzer(),
            new StageShapeAnalyzer(),
            new StageExecutionAnalyzer());

        return await compilation.WithAnalyzers(analyzers).GetAnalyzerDiagnosticsAsync();
    }
}
