using System.Data;
using System.Diagnostics;
using System.Text.Json;
using Microsoft.Data.SqlClient;

namespace IPWeb.Ulist.IntegrationTests;

/// <summary>實際書冊CLI的依賴拒絕；不產出文件、不宣稱正式字型或完整授權已驗收。</summary>
public sealed class BookCliDependencyDatabaseTests : IAsyncLifetime
{
    private readonly BookDatabaseTests database=new();
    private string connection="",root="";
    private string Output=>Path.Combine(root,"books");
    private const string FontDirectory="/usr/share/fonts/truetype/dejavu";
    public async Task InitializeAsync()
    {
        // The existing open test font only lets failure cases reach SQL. Production layout stays PMingLiU.
        Assert.True(File.Exists(Path.Combine(FontDirectory,"DejaVuSans.ttf")),"DependencyTestFontRequired");
        await database.InitializeAsync();
        connection=await File.ReadAllTextAsync(Environment.GetEnvironmentVariable("ULIST_CONTAINER_CONNECTION_FILE")!);
        root=Path.Combine(Path.GetTempPath(),"ulist-book-dependency-"+Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
    }
    public async Task DisposeAsync()
    {
        await database.DisposeAsync();
        if(Directory.Exists(root))Directory.Delete(root,true);
    }
    private async Task<JsonElement> Run(int exit,string status,string? missing=null)
    {
        var layout=Path.Combine(root,"layout.json");
        await File.WriteAllTextAsync(layout,JsonSerializer.Serialize(new {SchemaVersion="ulist.book-layout.v1",
            FontName=missing=="font"?"MissingBookFont-"+Guid.NewGuid().ToString("N"):"DejaVu Sans"}));
        var dll=Environment.GetEnvironmentVariable("ULIST_CONTAINER_CLI_DLL")!;Assert.True(File.Exists(dll));
        var start=new ProcessStartInfo("dotnet"){RedirectStandardOutput=true,RedirectStandardError=true,UseShellExecute=false};
        foreach(var arg in new[]{dll,"creat-book","--year","114","--semester","1","--section","third","--source","TVEDB",
            "--batch","batch-a","--connection-env","ULIST_BOOK_TEST_CONNECTION","--license-env","ULIST_BOOK_TEST_LICENSE",
            "--layout",layout,"--font-dir",FontDirectory,"--output-dir",Output})start.ArgumentList.Add(arg);
        start.Environment["ULIST_BOOK_TEST_CONNECTION"]=connection;
        start.Environment["ULIST_BOOK_TEST_LICENSE"]=missing=="license"?"":"FREE-LIMITED-KEY";
        start.Environment["DOTNET_EnableDiagnostics"]="0";
        using var child=Process.Start(start)!;
        var stdout=child.StandardOutput.ReadToEndAsync();var stderr=child.StandardError.ReadToEndAsync();
        using var timeout=new CancellationTokenSource(TimeSpan.FromSeconds(60));
        try{await child.WaitForExitAsync(timeout.Token);}
        catch{child.Kill(entireProcessTree:true);await child.WaitForExitAsync();throw;}
        var text=await stdout;var errors=await stderr;
        Assert.False((text+errors).Contains(new SqlConnectionStringBuilder(connection).Password,StringComparison.Ordinal),"CredentialInProcessOutput");
        Assert.Equal("",errors);Assert.Equal(exit,child.ExitCode);
        var result=JsonSerializer.Deserialize<JsonElement>(text);Assert.Equal(status,result.GetProperty("Status").GetString());
        Assert.False(result.GetProperty("Committed").GetBoolean());Assert.False(Directory.Exists(Output));
        Assert.Empty(Directory.GetDirectories(root));Assert.Empty(Directory.GetFiles(root,"*.docx",SearchOption.AllDirectories));
        return result;
    }
    private static async Task AssertUnchanged(IReadOnlyDictionary<string,string> before)
    {
        var after=await ImportCliProcessDatabaseTests.Snapshot();Assert.Equal(before.Keys,after.Keys);
        foreach(var table in before.Keys)Assert.Equal(before[table],after[table]);
    }

    [Theory]
    [Trait("CaseId","B06")]
    [InlineData("UNIVERSITY_TYPE")]
    [InlineData("BUILD_TYPE")]
    public async Task MissingSelectionDictionaryReportsEmptyScopeAndNeverCreatesTruncatedBooks(string dictionary)
    {
        await using(var c=await ContainerDatabaseTests.OpenAsync())
        await using(var q=new SqlCommand("DELETE dbo.SSYS_COMBOBOX_LIST WHERE DATA_TYPE=@type",c))
        {q.Parameters.Add("@type",SqlDbType.NVarChar,50).Value=dictionary;Assert.True(await q.ExecuteNonQueryAsync()>0);}
        var before=await ImportCliProcessDatabaseTests.Snapshot();
        var result=await Run(3,"EmptyScope");Assert.Equal(1,result.GetProperty("SourceSchools").GetInt32());
        await AssertUnchanged(before);
    }

    [Theory]
    [Trait("CaseId","B06")]
    [InlineData(false,208)]
    [InlineData(true,207)]
    public async Task MissingTableOrRequiredColumnReportsSqlFailureWithoutWritingAnyData(bool column,int sqlError)
    {
        var before=await ImportCliProcessDatabaseTests.Snapshot();
        await using var c=await ContainerDatabaseTests.OpenAsync();
        var change=column?"EXEC sys.sp_rename N'dbo.ORAGAN_RELATION.SEQ',N'I23_MISSING_SEQ','COLUMN'"
            :"EXEC sys.sp_rename N'dbo.SYS_B_UNIVERSITY_AREA',N'I23_MISSING_CAMPUS'";
        var restore=column?"EXEC sys.sp_rename N'dbo.ORAGAN_RELATION.I23_MISSING_SEQ',N'SEQ','COLUMN'"
            :"EXEC sys.sp_rename N'dbo.I23_MISSING_CAMPUS',N'SYS_B_UNIVERSITY_AREA'";
        await using(var q=new SqlCommand(change,c))await q.ExecuteNonQueryAsync();
        try{var result=await Run(4,"BookDatabaseFailed");Assert.Equal(sqlError,result.GetProperty("SqlErrorNumber").GetInt32());}
        finally{await using var q=new SqlCommand(restore,c);await q.ExecuteNonQueryAsync();}
        await AssertUnchanged(before);
    }

    [Theory]
    [Trait("CaseId","B06")]
    [InlineData("license","BookLicenseMissing")]
    [InlineData("font","BookFontUnavailable")]
    public async Task MissingResourceIsExplicitlyRejectedAndDatabaseRemainsUnchanged(string resource,string status)
    {
        var before=await ImportCliProcessDatabaseTests.Snapshot();
        await Run(3,status,resource);await AssertUnchanged(before);
    }
}
