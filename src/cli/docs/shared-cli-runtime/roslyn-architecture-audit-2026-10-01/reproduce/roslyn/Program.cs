using System.Text.Json;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

var root = Path.GetFullPath(args[0]);
var inputDir = args[1];
var output = args[2];
var nodes = new SortedDictionary<string, object>(StringComparer.Ordinal);
var edges = new SortedDictionary<string, object>(StringComparer.Ordinal);
var diagnostics = new List<object>();
var projects = new List<object>();
string Id(INamedTypeSymbol s) => s.OriginalDefinition.ToDisplayString();
foreach(var inputFile in Directory.GetFiles(inputDir, "*.json").Order()) {
 var json = JsonDocument.Parse(File.ReadAllText(inputFile)).RootElement;
 var project = Path.GetFileNameWithoutExtension(inputFile);
 var props = json.GetProperty("Properties");
 LanguageVersionFacts.TryParse(props.GetProperty("LangVersion").GetString(), out var languageVersion);
 var options = new CSharpParseOptions(languageVersion, preprocessorSymbols: props.GetProperty("DefineConstants").GetString()!.Split(';', StringSplitOptions.RemoveEmptyEntries));
 var trees = json.GetProperty("Items").GetProperty("Compile").EnumerateArray().Select(i => i.GetProperty("FullPath").GetString()!).Distinct().Select(p => CSharpSyntaxTree.ParseText(File.ReadAllText(p), options, p)).ToArray();
 var refs = json.GetProperty("Items").GetProperty("ReferencePath").EnumerateArray().Select(i => i.GetProperty("FullPath").GetString()!).Distinct().Select(p => MetadataReference.CreateFromFile(p));
 Compilation compilation = CSharpCompilation.Create(project, trees, refs, new CSharpCompilationOptions(project.EndsWith(".Cli") ? OutputKind.ConsoleApplication : OutputKind.DynamicallyLinkedLibrary, nullableContextOptions: NullableContextOptions.Enable));
 var generators = new List<ISourceGenerator>();
 foreach(var item in json.GetProperty("Items").GetProperty("Analyzer").EnumerateArray()) {
  var path=item.GetProperty("FullPath").GetString()!;
  if(!path.EndsWith("System.Text.RegularExpressions.Generator.dll")) continue;
  var assembly=System.Reflection.Assembly.LoadFrom(path);
  Type[] types;
  try { types=assembly.GetTypes(); } catch(System.Reflection.ReflectionTypeLoadException ex) { types=ex.Types.OfType<Type>().ToArray(); }
  foreach(var type in types.Where(t=>!t.IsAbstract && typeof(IIncrementalGenerator).IsAssignableFrom(t))) generators.Add(((IIncrementalGenerator)Activator.CreateInstance(type)!).AsSourceGenerator());
 }
 CSharpGeneratorDriver.Create(generators,parseOptions:options).RunGeneratorsAndUpdateCompilation(compilation,out compilation,out var generatorDiagnostics);
 var errors = compilation.GetDiagnostics().Where(d=>d.Severity==DiagnosticSeverity.Error).ToArray();
 diagnostics.AddRange(errors.Select(d=>(object)new {project, id=d.Id, message=d.GetMessage(), location=d.Location.ToString()}));
 var sourceTrees = trees.Where(t=>!Path.GetRelativePath(root,t.FilePath).Split('/').Contains("obj")).ToArray();
 projects.Add(new {project, files=sourceTrees.Length, compilationErrors=errors.Length});
 foreach(var tree in sourceTrees) {
  var model=compilation.GetSemanticModel(tree);
  var syntax=tree.GetRoot();
  foreach(var declaration in syntax.DescendantNodes().OfType<BaseTypeDeclarationSyntax>()) {
   if(model.GetDeclaredSymbol(declaration) is not INamedTypeSymbol symbol) continue;
   var id=Id(symbol); var span=tree.GetLineSpan(declaration.Span);
   nodes[id]=new {id, project, file=Path.GetRelativePath(root,tree.FilePath), line=span.StartLinePosition.Line+1, lines=span.EndLinePosition.Line-span.StartLinePosition.Line+1, kind=symbol.TypeKind.ToString(), isPublic=symbol.DeclaredAccessibility==Accessibility.Public, attributes=symbol.GetAttributes().Select(a=>new {name=a.AttributeClass?.ToDisplayString(),arguments=a.ConstructorArguments.Select(v=>v.ToCSharpString()).ToArray()}).ToArray(), methods=symbol.GetMembers().OfType<IMethodSymbol>().Where(m=>!m.IsImplicitlyDeclared).Select(m=>m.ToDisplayString()).ToArray(), interfaces=symbol.Interfaces.Select(Id).ToArray()};
  }
  foreach(var expression in syntax.DescendantNodes().Where(n=>n is SimpleNameSyntax or ObjectCreationExpressionSyntax or ImplicitObjectCreationExpressionSyntax or InvocationExpressionSyntax)) {
   var owner=expression.Ancestors().OfType<BaseTypeDeclarationSyntax>().FirstOrDefault();
   var source=owner is null ? project+".<entrypoint>" : model.GetDeclaredSymbol(owner) is INamedTypeSymbol st ? Id(st) : null;
   if(source is null) continue;
   var sym=model.GetSymbolInfo(expression).Symbol;
   var target=sym switch {INamedTypeSymbol t=>t, IMethodSymbol m=>m.ContainingType, IPropertySymbol p=>p.ContainingType, IFieldSymbol f=>f.ContainingType, IEventSymbol e=>e.ContainingType, ILocalSymbol l=>l.Type as INamedTypeSymbol, IParameterSymbol p=>p.Type as INamedTypeSymbol, _=>null};
   if(target is null || target.TypeKind==TypeKind.Error) continue;
   var targetId=Id(target); if(targetId==source) continue;
   var line=tree.GetLineSpan(expression.Span).StartLinePosition.Line+1;
   var kind=expression is InvocationExpressionSyntax ? "call" : expression is ObjectCreationExpressionSyntax or ImplicitObjectCreationExpressionSyntax ? "construct" : "reference";
   var key=source+"|"+targetId+"|"+kind+"|"+tree.FilePath+"|"+line;
   edges[key]=new {source,target=targetId,kind,member=sym?.ToDisplayString(),file=Path.GetRelativePath(root,tree.FilePath),line};
  }
 }
}
var result=new {schemaVersion=1,engine="Roslyn CSharpCompilation with MSBuild Compile/ReferencePath inputs",roslynVersion=typeof(CSharpCompilation).Assembly.GetName().Version?.ToString(),projects,nodes=nodes.Values,edges=edges.Values,diagnostics};
File.WriteAllText(output,JsonSerializer.Serialize(result,new JsonSerializerOptions {WriteIndented=true}));
Console.WriteLine(JsonSerializer.Serialize(new {projects,nodes=nodes.Count,edges=edges.Count,errors=diagnostics.Count}));
return diagnostics.Count==0 ? 0 : 1;
