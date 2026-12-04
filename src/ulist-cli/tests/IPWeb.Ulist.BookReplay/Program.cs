using System.Text.Json;
using IPWeb.Ulist.Application;
using IPWeb.Ulist.Infrastructure;
using Microsoft.Data.SqlClient;

try
{
    if(args.Length!=2)throw new ArgumentException();
    var connection=Environment.GetEnvironmentVariable("ULIST_BOOK_REPLAY_CONNECTION")??throw new ArgumentException();
    var parsed=new SqlConnectionStringBuilder(connection);
    if(!parsed.DataSource.StartsWith("127.0.0.1,",StringComparison.Ordinal)||parsed.InitialCatalog!="UlistImportCommit")throw new ArgumentException();
    await using(var c=new SqlConnection(connection))
    {
        await c.OpenAsync();await using var q=new SqlCommand("SELECT COUNT(*) FROM sys.extended_properties WHERE class=0 AND name=N'UlistAcceptancePurpose' AND CONVERT(nvarchar(80),value)=N'book-query'",c);
        if(Convert.ToInt32(await q.ExecuteScalarAsync())!=1)throw new ArgumentException();
    }
    var request=JsonSerializer.Deserialize<BookRequest>(await File.ReadAllTextAsync(args[0]))??throw new ArgumentException();
    var target=Path.GetFullPath(args[1]);if(Directory.Exists(target)||File.Exists(target))throw new ArgumentException();
    var snapshot=await new SqlBookQueryService(connection).ReadAsync(request);var model=new BookAssemblyService().Build(snapshot);
    if(OperatingSystem.IsWindows())Directory.CreateDirectory(target);else Directory.CreateDirectory(target,UnixFileMode.UserRead|UnixFileMode.UserWrite|UnixFileMode.UserExecute);
    await File.WriteAllTextAsync(Path.Combine(target,"snapshot.json"),JsonSerializer.Serialize(snapshot));
    await File.WriteAllTextAsync(Path.Combine(target,"book-model.json"),JsonSerializer.Serialize(model));
    foreach(var path in Directory.EnumerateFiles(target))if(!OperatingSystem.IsWindows())File.SetUnixFileMode(path,UnixFileMode.UserRead|UnixFileMode.UserWrite);
    Console.WriteLine(JsonSerializer.Serialize(new{Status="BookModelReplayed",snapshot.ContentHash,Schools=model.Files.Sum(f=>f.Schools.Count),Files=model.Files.Count,DocumentRendered=false}));return 0;
}
catch(SqlException e){Console.WriteLine(JsonSerializer.Serialize(new{Status="BookReplayFailed",SqlErrorNumber=e.Number}));return 1;}
catch(Exception e){Console.WriteLine(JsonSerializer.Serialize(new{Status="BookReplayFailed",ErrorType=e.GetType().Name}));return 1;}
