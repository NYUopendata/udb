using System.Text.Json;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;

var root = Path.GetFullPath(args[0]);
var inputs = args[1];
var output = args[2];
var types = new SortedDictionary<string, TypeNode>(StringComparer.Ordinal);
var methods = new SortedDictionary<string, MethodNode>(StringComparer.Ordinal);
var calls = new SortedDictionary<string, CallEdge>(StringComparer.Ordinal);
var bindings = new List<StageBinding>();
var diagnostics = new List<object>();
var projects = new List<object>();
var roles = new[] { "ReadSource", "Validate", "ApplyBusinessRules", "ShapeTarget", "PrepareWrite", "Commit", "ProjectResult" };
string TypeId(ITypeSymbol type) => type.ToDisplayString();
string MethodId(IMethodSymbol method) {
    method = (method.ReducedFrom ?? method).OriginalDefinition;
    return method.GetDocumentationCommentId() ?? method.ToDisplayString();
}
string? StageRole(INamedTypeSymbol? type) => type?.GetAttributes()
    .FirstOrDefault(a => a.AttributeClass?.ToDisplayString() == "IPWeb.AccountingImport.Contracts.Governance.StageAttribute")
    ?.ConstructorArguments.FirstOrDefault().Value as string;
MethodNode AddMethod(IMethodSymbol symbol, string? file = null, int? line = null) {
    symbol = (symbol.ReducedFrom ?? symbol).OriginalDefinition;
    var id = MethodId(symbol);
    if (!methods.TryGetValue(id, out var node)) {
        node = new MethodNode {
            Id = id, Name = symbol.Name, Type = symbol.ContainingType?.OriginalDefinition.ToDisplayString() ?? "<global>",
            Assembly = symbol.ContainingAssembly.Name, IsStatic = symbol.IsStatic,
            IsInterface = symbol.ContainingType?.TypeKind == TypeKind.Interface,
            Public = symbol.DeclaredAccessibility == Accessibility.Public,
            Kind = symbol.MethodKind.ToString(), StageRole = StageRole(symbol.ContainingType),
            Parameters = symbol.Parameters.Select(p => TypeId(p.Type)).ToArray(),
            ReturnType = TypeId(symbol.ReturnType), Signature = symbol.ToDisplayString()
        };
        methods[id] = node;
    }
    if (file is not null) { node.File = file; node.Line = line; node.HasBody = true; }
    return node;
}
string SourceId(SemanticModel model, SyntaxNode syntax, string file) {
    ISymbol? symbol = model.GetEnclosingSymbol(syntax.SpanStart);
    while (symbol is IMethodSymbol m && m.MethodKind == MethodKind.AnonymousFunction) symbol = m.ContainingSymbol;
    if (symbol is IMethodSymbol method) return AddMethod(method).Id;
    if (symbol is IFieldSymbol field) return field.GetDocumentationCommentId() ?? "field:" + field.ToDisplayString();
    var variable = syntax.Ancestors().OfType<VariableDeclaratorSyntax>().FirstOrDefault();
    if (variable is not null && model.GetDeclaredSymbol(variable) is IFieldSymbol f) return f.GetDocumentationCommentId() ?? "field:" + f.ToDisplayString();
    return "initializer:" + file + ":" + syntax.Ancestors().OfType<BaseTypeDeclarationSyntax>().FirstOrDefault()?.Identifier.ValueText;
}
foreach (var inputFile in Directory.GetFiles(inputs, "*.json").Order()) {
    var project = Path.GetFileNameWithoutExtension(inputFile);
    var json = JsonDocument.Parse(File.ReadAllText(inputFile)).RootElement;
    var props = json.GetProperty("Properties");
    LanguageVersionFacts.TryParse(props.GetProperty("LangVersion").GetString(), out var languageVersion);
    var parseOptions = new CSharpParseOptions(languageVersion, preprocessorSymbols: props.GetProperty("DefineConstants").GetString()!.Split(';', StringSplitOptions.RemoveEmptyEntries));
    var trees = json.GetProperty("Items").GetProperty("Compile").EnumerateArray().Select(i => i.GetProperty("FullPath").GetString()!).Distinct().Select(p => CSharpSyntaxTree.ParseText(File.ReadAllText(p), parseOptions, p)).ToArray();
    var references = json.GetProperty("Items").GetProperty("ReferencePath").EnumerateArray().Select(i => i.GetProperty("FullPath").GetString()!).Distinct().Select(p => MetadataReference.CreateFromFile(p));
    Compilation compilation = CSharpCompilation.Create(project, trees, references, new CSharpCompilationOptions(project.EndsWith(".Cli") ? OutputKind.ConsoleApplication : OutputKind.DynamicallyLinkedLibrary, nullableContextOptions: NullableContextOptions.Enable));
    var generators = new List<ISourceGenerator>();
    foreach (var item in json.GetProperty("Items").GetProperty("Analyzer").EnumerateArray()) {
        var path = item.GetProperty("FullPath").GetString()!;
        if (!path.EndsWith("System.Text.RegularExpressions.Generator.dll")) continue;
        Type[] loaded;
        try { loaded = System.Reflection.Assembly.LoadFrom(path).GetTypes(); }
        catch (System.Reflection.ReflectionTypeLoadException ex) { loaded = ex.Types.OfType<Type>().ToArray(); }
        generators.AddRange(loaded.Where(t => !t.IsAbstract && typeof(IIncrementalGenerator).IsAssignableFrom(t)).Select(t => ((IIncrementalGenerator)Activator.CreateInstance(t)!).AsSourceGenerator()));
    }
    CSharpGeneratorDriver.Create(generators, parseOptions: parseOptions).RunGeneratorsAndUpdateCompilation(compilation, out compilation, out var generatorDiagnostics);
    var errors = compilation.GetDiagnostics().Concat(generatorDiagnostics).Where(d => d.Severity == DiagnosticSeverity.Error).Distinct().ToArray();
    diagnostics.AddRange(errors.Select(d => (object)new { project, id = d.Id, message = d.GetMessage(), location = d.Location.ToString() }));
    var sourceTrees = trees.Where(t => !Path.GetRelativePath(root, t.FilePath).Split('/').Contains("obj")).ToArray();
    projects.Add(new { project, files = sourceTrees.Length, compilationErrors = errors.Length });
    foreach (var tree in sourceTrees) {
        var model = compilation.GetSemanticModel(tree);
        var syntax = tree.GetRoot();
        var file = Path.GetRelativePath(root, tree.FilePath);
        foreach (var declaration in syntax.DescendantNodes().OfType<BaseTypeDeclarationSyntax>()) {
            if (model.GetDeclaredSymbol(declaration) is not INamedTypeSymbol symbol) continue;
            var id = symbol.OriginalDefinition.ToDisplayString();
            var attribute = symbol.GetAttributes().FirstOrDefault(a => a.AttributeClass?.ToDisplayString() == "IPWeb.AccountingImport.Contracts.Governance.StageAttribute");
            types[id] = new TypeNode {
                Id = id, Project = project, File = file, Line = tree.GetLineSpan(declaration.Span).StartLinePosition.Line + 1,
                StageRole = StageRole(symbol), Boundary = attribute?.ConstructorArguments.Length > 1 ? attribute.ConstructorArguments[1].ToCSharpString().Split('.').Last() : null,
                Interfaces = symbol.AllInterfaces.Select(TypeId).ToArray(),
                IsImporter = symbol.DeclaredAccessibility == Accessibility.Public && symbol.Name.EndsWith("Importer"),
                IsStatic = symbol.IsStatic
            };
            foreach (var member in symbol.GetMembers().OfType<IMethodSymbol>().Where(m => !m.IsImplicitlyDeclared)) {
                var reference = member.DeclaringSyntaxReferences.FirstOrDefault();
                if (reference is null) continue;
                var memberSyntax = reference.GetSyntax();
                bool hasBody = memberSyntax switch {
                    BaseMethodDeclarationSyntax d => d.Body is not null || d.ExpressionBody is not null,
                    AccessorDeclarationSyntax d => d.Body is not null || d.ExpressionBody is not null,
                    PropertyDeclarationSyntax d => d.ExpressionBody is not null,
                    TypeDeclarationSyntax d => member.MethodKind == MethodKind.Constructor && d.ParameterList is not null,
                    _ => false
                };
                var node = AddMethod(member);
                if (hasBody) AddMethod(member, Path.GetRelativePath(root, memberSyntax.SyntaxTree.FilePath), memberSyntax.SyntaxTree.GetLineSpan(memberSyntax.Span).StartLinePosition.Line + 1);
            }
        }
        foreach (var local in syntax.DescendantNodes().OfType<LocalFunctionStatementSyntax>()) {
            if (model.GetDeclaredSymbol(local) is IMethodSymbol method) AddMethod(method, file, tree.GetLineSpan(local.Span).StartLinePosition.Line + 1);
        }
        foreach (var expression in syntax.DescendantNodes().Where(n => n is InvocationExpressionSyntax or ObjectCreationExpressionSyntax or ImplicitObjectCreationExpressionSyntax or MemberAccessExpressionSyntax or IdentifierNameSyntax)) {
            var operation = model.GetOperation(expression);
            IMethodSymbol? target = null; string? kind = null; string? receiver = null;
            if (operation is IInvocationOperation invocation && expression is InvocationExpressionSyntax) { target = invocation.TargetMethod; kind = "call"; receiver = invocation.Instance?.Type?.ToDisplayString(); }
            else if (operation is IObjectCreationOperation creation && expression is ObjectCreationExpressionSyntax or ImplicitObjectCreationExpressionSyntax) { target = creation.Constructor; kind = "construct"; }
            else if (operation is IMethodReferenceOperation reference) { target = reference.Method; kind = "delegate-binding"; receiver = reference.Instance?.Type?.ToDisplayString(); }
            if (target is null || kind is null) continue;
            var source = SourceId(model, expression, file);
            var targetNode = AddMethod(target);
            var locationSyntax = expression is InvocationExpressionSyntax invocationSyntax && invocationSyntax.Expression is MemberAccessExpressionSyntax accessSyntax ? accessSyntax.Name : expression;
            var line = tree.GetLineSpan(locationSyntax.Span).StartLinePosition.Line + 1;
            bool deferred = expression.Ancestors().Any(n => n is LambdaExpressionSyntax or AnonymousMethodExpressionSyntax);
            var key = source + "|" + targetNode.Id + "|" + kind + "|" + file + "|" + expression.SpanStart;
            string? traceLabel = operation is IObjectCreationOperation traceCreation && traceCreation.Type?.Name.EndsWith("StageTrace") == true
                ? traceCreation.Arguments.FirstOrDefault()?.Value.Syntax.ToString() : null;
            string? definitionArgument = null;
            if (operation is IInvocationOperation seedInvocation && target.ContainingType.ToDisplayString() == "Infrastructure.Seed.DataPipeline.TrackedPipelineExecutor" && target.Name == "Execute" && seedInvocation.Arguments.Length > 0) {
                IOperation definition = seedInvocation.Arguments[0].Value;
                while (definition is IConversionOperation conversion) definition = conversion.Operand;
                if (definition is IFieldReferenceOperation fieldReference) definitionArgument = fieldReference.Field.GetDocumentationCommentId();
                else if (definition is ILocalReferenceOperation localReference) definitionArgument = "local:" + localReference.Local.Name;
                else definitionArgument = "unresolved:" + definition.Kind;
            }
            calls[key] = new CallEdge(source, targetNode.Id, kind, file, line, deferred, receiver, traceLabel, definitionArgument);
            if (kind == "call" && target.ContainingNamespace.ToDisplayString() == "Infrastructure.Seed.DataPipeline" && roles.Contains(target.Name) && target.TypeArguments.Length == 2 && target.TypeArguments[0] is INamedTypeSymbol stage) {
                var owner = expression.Ancestors().OfType<BaseTypeDeclarationSyntax>().FirstOrDefault();
                if (owner is null || model.GetDeclaredSymbol(owner) is not INamedTypeSymbol pipeline) continue;
                var stageInterface = stage.AllInterfaces.FirstOrDefault(i => i.ContainingNamespace.ToDisplayString() == "Infrastructure.Seed.DataPipeline" && i.Name == "I" + target.Name + "Stage" && i.TypeArguments.Length == 2);
                bindings.Add(new StageBinding(pipeline.ToDisplayString(), source, target.Name, stage.ToDisplayString(), stageInterface?.TypeArguments[0].ToDisplayString(), target.TypeArguments[1].ToDisplayString(), file, line));
            }
        }
    }
}
var result = new { schemaVersion = 1, engine = "Roslyn IInvocationOperation / IObjectCreationOperation / IMethodReferenceOperation", roslynVersion = typeof(CSharpCompilation).Assembly.GetName().Version?.ToString(), projects, types = types.Values, methods = methods.Values, calls = calls.Values, stageBindings = bindings.OrderBy(b => b.File).ThenBy(b => b.Line), diagnostics };
File.WriteAllText(output, JsonSerializer.Serialize(result, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase }));
Console.WriteLine(JsonSerializer.Serialize(new { projects, types = types.Count, methods = methods.Count, calls = calls.Count, bindings = bindings.Count, errors = diagnostics.Count }));
return diagnostics.Count == 0 ? 0 : 1;

sealed class TypeNode {
    public string Id { get; set; } = "";
    public string Project { get; set; } = "";
    public string File { get; set; } = "";
    public int Line { get; set; }
    public string? StageRole { get; set; }
    public string? Boundary { get; set; }
    public string[] Interfaces { get; set; } = [];
    public bool IsImporter { get; set; }
    public bool IsStatic { get; set; }
}
sealed class MethodNode {
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
    public string Type { get; set; } = "";
    public string Assembly { get; set; } = "";
    public string Signature { get; set; } = "";
    public string[] Parameters { get; set; } = [];
    public string ReturnType { get; set; } = "";
    public string Kind { get; set; } = "";
    public bool IsStatic { get; set; }
    public bool IsInterface { get; set; }
    public bool Public { get; set; }
    public bool HasBody { get; set; }
    public string? StageRole { get; set; }
    public string? File { get; set; }
    public int? Line { get; set; }
}
sealed record CallEdge(string Source, string Target, string Kind, string File, int Line, bool Deferred, string? ReceiverType, string? StageTraceLabel, string? DefinitionArgument);
sealed record StageBinding(string PipelineType, string DefinitionSource, string Role, string StageType, string? InputType, string OutputType, string File, int Line);
