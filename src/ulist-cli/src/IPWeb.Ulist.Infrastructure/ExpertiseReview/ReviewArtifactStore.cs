using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using IPWeb.Ulist.Application.ExpertiseReview;

namespace IPWeb.Ulist.Infrastructure.ExpertiseReview;

/// <summary>Only explicitly configured private artifacts; never overwrite conflicting evidence.</summary>
public sealed class ReviewArtifactStore : IReviewArtifactStore
{
    private readonly string root;
    private static readonly JsonSerializerOptions Json=new()
    {
        PropertyNamingPolicy=JsonNamingPolicy.CamelCase,UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow
    };
    public ReviewArtifactStore(string rootDirectory)
    {
        if(!Path.IsPathFullyQualified(rootDirectory) || !Directory.Exists(rootDirectory))
            throw new ArgumentException("ExpertiseReview.ArtifactRootRequired");
        root=Path.TrimEndingDirectorySeparator(Path.GetFullPath(rootDirectory));
        if(root==Path.GetPathRoot(root))throw new ArgumentException("ExpertiseReview.ArtifactRootRequired");
        RejectLinks(new DirectoryInfo(root));
    }
    public Task<ReviewArtifactRef> WriteJsonAsync<T>(string relativePath,T value,CancellationToken ct=default)
        => WriteAsync(relativePath,Encoding.UTF8.GetBytes(ReviewPreparation.CanonicalJson(value)),ct);
    public async Task<ReviewArtifactRef?> FindAsync(string relativePath,CancellationToken ct=default)
    {
        ct.ThrowIfCancellationRequested();
        var path=Resolve(relativePath);
        try
        {
            await using var stream=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.Read,81920,FileOptions.Asynchronous);
            return new(relativePath,Convert.ToHexStringLower(await SHA256.HashDataAsync(stream,ct)));
        }
        catch(FileNotFoundException){return null;}
        catch(DirectoryNotFoundException){return null;}
    }
    public async Task<ReviewArtifactRef> WriteAsync(string relativePath,ReadOnlyMemory<byte> bytes,CancellationToken ct=default)
    {
        ct.ThrowIfCancellationRequested();
        var data=bytes.ToArray();
        var path=Resolve(relativePath);
        var parent=Path.GetDirectoryName(path)!;
        // Create each missing level separately: the mode overload only protects the final level.
        var directory=root;
        foreach(var segment in relativePath.Split('/').SkipLast(1))
        {
            directory=Path.Combine(directory,segment);
            RejectLinks(new DirectoryInfo(directory));
            if(OperatingSystem.IsWindows())Directory.CreateDirectory(directory);
            else Directory.CreateDirectory(directory,UnixFileMode.UserRead|UnixFileMode.UserWrite|UnixFileMode.UserExecute);
        }
        Resolve(relativePath);
        var hash=Convert.ToHexStringLower(SHA256.HashData(data));
        if(File.Exists(path))return await ExistingAsync(relativePath,hash,ct);
        var temp=Path.Combine(parent,".pending-"+Guid.NewGuid().ToString("N"));
        try
        {
            var options=new FileStreamOptions{Mode=FileMode.CreateNew,Access=FileAccess.Write,Share=FileShare.None,Options=FileOptions.Asynchronous|FileOptions.WriteThrough};
            if(!OperatingSystem.IsWindows())options.UnixCreateMode=UnixFileMode.UserRead|UnixFileMode.UserWrite;
            await using(var stream=new FileStream(temp,options))
            {
                await stream.WriteAsync(data,ct);await stream.FlushAsync(ct);stream.Flush(true);
            }
            ct.ThrowIfCancellationRequested();Resolve(relativePath);
            try{ReviewFilePublication.PublishNew(temp,path);}
            catch(IOException) when(File.Exists(path)){return await ExistingAsync(relativePath,hash,ct);}
            return new(relativePath,hash);
        }
        finally{if(File.Exists(temp))File.Delete(temp);}
    }
    private async Task<ReviewArtifactRef> ExistingAsync(string relativePath,string hash,CancellationToken ct)
    {
        var reference=new ReviewArtifactRef(relativePath,hash);
        try{await ReadAsync(reference,ct);return reference;}
        catch(InvalidDataException){throw new InvalidDataException("ExpertiseReview.ArtifactConflict");}
    }
    public async Task<byte[]> ReadAsync(ReviewArtifactRef reference,CancellationToken ct=default)
    {
        if(reference.Sha256.Length!=64 || reference.Sha256.Any(c=>c is not (>= '0' and <= '9' or >= 'a' and <= 'f')))
            throw new ArgumentException("ExpertiseReview.ArtifactHashInvalid");
        var path=Resolve(reference.Path);
        await using var stream=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.Read,81920,FileOptions.Asynchronous);
        using var bytes=new MemoryStream();await stream.CopyToAsync(bytes,ct);var data=bytes.ToArray();
        if(Convert.ToHexStringLower(SHA256.HashData(data))!=reference.Sha256)
            throw new InvalidDataException("ExpertiseReview.ArtifactHashMismatch");
        return data;
    }
    public async Task<T> ReadJsonAsync<T>(ReviewArtifactRef reference,CancellationToken ct=default) where T:class
    {
        var bytes=await ReadAsync(reference,ct);
        try
        {
            var value=JsonSerializer.Deserialize<T>(bytes,Json)??throw new JsonException();
            // Canonical receipts reject duplicate/unknown fields and alternate ambiguous representations.
            if(!bytes.AsSpan().SequenceEqual(Encoding.UTF8.GetBytes(ReviewPreparation.CanonicalJson(value))))throw new JsonException();
            return value;
        }
        catch(JsonException){throw new InvalidDataException("ExpertiseReview.ArtifactReceiptInvalid");}
    }
    private string Resolve(string relativePath)
    {
        if(string.IsNullOrWhiteSpace(relativePath) || relativePath.Length>1024 || Path.IsPathRooted(relativePath)
            || relativePath.Contains('\\') || relativePath.Contains(':') || relativePath.Split('/').Any(p=>p is "" or "." or "..")
            || relativePath.Any(char.IsControl))throw new ArgumentException("ExpertiseReview.ArtifactPathInvalid");
        var path=Path.GetFullPath(Path.Combine(root,relativePath));
        if(!path.StartsWith(root+Path.DirectorySeparatorChar,StringComparison.Ordinal))throw new ArgumentException("ExpertiseReview.ArtifactPathInvalid");
        RejectLinks(new FileInfo(path));return path;
    }
    private static void RejectLinks(FileSystemInfo entry)
    {
        for(FileSystemInfo? current=entry;current is not null;current=current is DirectoryInfo d?d.Parent:((FileInfo)current).Directory)
            if(current.LinkTarget is not null)throw new ArgumentException("ExpertiseReview.ArtifactSymlinkForbidden");
    }
}
