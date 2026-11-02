using System.Globalization;
using System.Security.Cryptography;
using System.Text.Json;
using IPWeb.Ulist.Application;
using IPWeb.Ulist.Documents;
using IPWeb.Ulist.Infrastructure;
namespace IPWeb.Ulist.Cli;

public static class BookCommand
{
    public static async Task<int> RunAsync(string[] args,TextWriter output)
    {
        try
        {
            var allowed=new[]{"--year","--semester","--section","--source","--batch","--layout","--universities-per-file","--connection-env","--output-dir","--license-env","--font-dir","--snapshot"};
            var options=new Dictionary<string,string>(StringComparer.Ordinal);
            for(var i=0;i<args.Length;i+=2)if(i+1>=args.Length||!allowed.Contains(args[i])||!options.TryAdd(args[i],args[i+1]))throw new ArgumentException("InvalidBookArguments");
            foreach(var key in new[]{"--year","--section","--source","--batch","--connection-env","--output-dir"})if(!options.ContainsKey(key))throw new ArgumentException("MissingBookArguments");
            var request=new BookRequest(new(int.Parse(options["--year"],CultureInfo.InvariantCulture),int.Parse(options.GetValueOrDefault("--semester","1"),CultureInfo.InvariantCulture),options["--section"],options["--batch"]),options["--source"]);
            var size=int.Parse(options.GetValueOrDefault("--universities-per-file","10"),CultureInfo.InvariantCulture);
            if(size<1)throw new ArgumentException("InvalidUniversitiesPerFile");
            var layout=options.TryGetValue("--layout",out var layoutFile)?JsonSerializer.Deserialize<BookLayout>(await File.ReadAllTextAsync(layoutFile))??throw new ArgumentException("InvalidBookLayout"):BookLayout.Legacy;
            var target=Path.GetFullPath(options["--output-dir"]);if(File.Exists(target)||Directory.Exists(target))throw new ArgumentException("BookOutputExists");
            var connection=Environment.GetEnvironmentVariable(options["--connection-env"]);
            if(string.IsNullOrWhiteSpace(connection))throw new ArgumentException("ConnectionEnvironmentMissing");
            var license=Environment.GetEnvironmentVariable(options.GetValueOrDefault("--license-env","ULIST_GEMBOX_LICENSE"));
            if(string.IsNullOrWhiteSpace(license))throw new ArgumentException("BookLicenseMissing");
            var fonts=options.GetValueOrDefault("--font-dir");var renderer=new GemBoxBookRenderer(layout,license,fonts);
            var snapshot=await new SqlBookQueryService(connection).ReadAsync(request);
            if(options.TryGetValue("--snapshot",out var expected)&&snapshot.ContentHash!=expected)throw new ImportConflictException("BookSnapshotChanged");
            var plan=new BookAssemblyService().Build(snapshot,size);
            if(plan.Files.Count==0){output.WriteLine(JsonSerializer.Serialize(new{Status="EmptyScope",Committed=false,SourceSchools=snapshot.SourceSchools.Count,snapshot.ContentHash}));return 3;}
            var fontHashes=new Dictionary<string,string>(StringComparer.Ordinal);
            if(fonts is not null)foreach(var path in Directory.EnumerateFiles(fonts,"*",SearchOption.AllDirectories).Where(p=>new[]{".ttf",".otf",".ttc"}.Contains(Path.GetExtension(p).ToLowerInvariant())))
                fontHashes.Add(Path.GetRelativePath(fonts,path),Convert.ToHexStringLower(SHA256.HashData(await File.ReadAllBytesAsync(path))));
            var result=new BookArtifactWriter().Write(plan,layout,target,renderer.Render,fontHashes);
            var issues=plan.Results.Count(r=>r.Reason!="Selected");
            output.WriteLine(JsonSerializer.Serialize(new{Status=issues==0?"Created":"CreatedWithIssues",Committed=false,result.ContentHash,result.Schools,Files=result.Files.Count,Issues=issues}));return issues==0?0:2;
        }
        catch(ImportConflictException e){output.WriteLine(JsonSerializer.Serialize(new{Status=e.Message,Committed=false}));return 6;}
        catch(Microsoft.Data.SqlClient.SqlException e){output.WriteLine(JsonSerializer.Serialize(new{Status="BookDatabaseFailed",Committed=false,SqlErrorNumber=e.Number}));return 4;}
        catch(Exception e)when(e.GetType().Name=="LicenseException"){output.WriteLine(JsonSerializer.Serialize(new{Status="BookLicenseRejected",Committed=false}));return 3;}
        catch(ArgumentException e)
        {
            var safe=new[]{"BookLicenseMissing","BookFontUnavailable","BookFontDirectoryMissing","BookFontMissingGlyph","BookOutputExists","InvalidBookLayout","InvalidUniversitiesPerFile"};
            output.WriteLine(JsonSerializer.Serialize(new{Status=safe.Contains(e.Message)?e.Message:"BookRejected",Committed=false}));return 3;
        }
        catch(Exception e)when(e is FormatException or JsonException){output.WriteLine(JsonSerializer.Serialize(new{Status="BookRejected",Committed=false}));return 3;}
        catch(Exception e)when(e is not OutOfMemoryException){output.WriteLine(JsonSerializer.Serialize(new{Status="BookFailed",Committed=false}));return 4;}
    }
}
