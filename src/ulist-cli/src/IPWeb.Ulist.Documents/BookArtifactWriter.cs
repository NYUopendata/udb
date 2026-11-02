using System.Security.Cryptography;
using System.Text.Json;
using IPWeb.Ulist.Application;
namespace IPWeb.Ulist.Documents;

public sealed record BookArtifact(string Name,string Sha256,IReadOnlyList<long> SchoolRowIds);
public sealed record BookExportResult(string Status,string ContentHash,int Schools,IReadOnlyList<BookArtifact> Files);

/// <summary>在同一私人暫存目錄完成全套書冊、模型與manifest後才發布；不覆寫既有結果。</summary>
public sealed class BookArtifactWriter
{
    public BookExportResult Write(BookPlan plan,BookLayout layout,string destination,Action<BookFilePlan,string> render)
    {
        if(plan.Files.Count==0)throw new ArgumentException("EmptyBookScope");
        destination=Path.GetFullPath(destination);
        if(File.Exists(destination)||Directory.Exists(destination))throw new ArgumentException("BookOutputExists");
        var parent=Path.GetDirectoryName(destination)!;Directory.CreateDirectory(parent);
        var temporary=Path.Combine(parent,".ulist-book-"+Guid.NewGuid().ToString("N"));
        if(OperatingSystem.IsWindows())Directory.CreateDirectory(temporary);else Directory.CreateDirectory(temporary,UnixFileMode.UserRead|UnixFileMode.UserWrite|UnixFileMode.UserExecute);
        try
        {
            var artifacts=new List<BookArtifact>();
            foreach(var file in plan.Files)
            {
                if(Path.GetFileName(file.FileName)!=file.FileName || !file.FileName.EndsWith(".docx",StringComparison.Ordinal))throw new ArgumentException("InvalidBookFilename");
                var path=Path.Combine(temporary,file.FileName);render(file,path);
                artifacts.Add(new(file.FileName,Hash(path),file.Schools.Select(s=>s.RowId).ToArray()));
            }
            var result=new BookExportResult("Created",plan.Snapshot.ContentHash,plan.Files.Sum(f=>f.Schools.Count),artifacts);
            Json("book-model.json",plan.Files);Json("snapshot.json",plan.Snapshot);
            Json("manifest.json",new {SchemaVersion="ulist.book-result.v2",Committed=false,plan.Snapshot.Request,plan.Snapshot.ContentHash,plan.Snapshot.ImportFingerprint,plan.Snapshot.QueryRulesHash,
                Layout=layout,LayoutHash=ExpertisePlanner.Hash(layout),FontRenderingVerified=false,Renderer="DocumentFormat.OpenXml",RendererVersion=typeof(DocumentFormat.OpenXml.Packaging.WordprocessingDocument).Assembly.GetName().Version?.ToString(),
                DocumentRulesHash=Hash(typeof(OpenXmlBookRenderer).Assembly.Location),ApplicationRulesHash=Hash(typeof(BookAssemblyService).Assembly.Location),
                plan.UniversitiesPerFile,SourceSchools=plan.Snapshot.SourceSchools.Count,Schools=result.Schools,Results=plan.Results,Files=artifacts,
                ModelSha256=Hash(Path.Combine(temporary,"book-model.json")),SnapshotSha256=Hash(Path.Combine(temporary,"snapshot.json"))});
            foreach(var path in Directory.EnumerateFiles(temporary))if(!OperatingSystem.IsWindows())File.SetUnixFileMode(path,UnixFileMode.UserRead|UnixFileMode.UserWrite);
            Directory.Move(temporary,destination);return result;
            void Json(string name,object value){using var stream=File.Create(Path.Combine(temporary,name));JsonSerializer.Serialize(stream,value);}
        }
        finally{if(Directory.Exists(temporary))Directory.Delete(temporary,true);}
    }
    private static string Hash(string path)=>Convert.ToHexStringLower(SHA256.HashData(File.ReadAllBytes(path)));
}
