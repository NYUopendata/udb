import pathlib,subprocess,sys,json
root=pathlib.Path(sys.argv[1]).resolve(); dest=pathlib.Path(sys.argv[2]); dest.mkdir(parents=True,exist_ok=True)
for p in sorted((root/'src/cli/src').glob('*/*.csproj')):
 if p.parent.name.endswith('.Analyzers'): continue
 r=subprocess.run(['dotnet','msbuild',str(p),'-t:ResolveReferences,GenerateGlobalUsings,GenerateAssemblyInfo,GenerateTargetFrameworkMonikerAttribute','-getItem:Compile,ReferencePath,Analyzer','-getProperty:DefineConstants,LangVersion'],capture_output=True,text=True)
 if r.returncode: raise RuntimeError(r.stdout+r.stderr)
 json.loads(r.stdout)
 (dest/(p.stem+'.json')).write_text(r.stdout)
