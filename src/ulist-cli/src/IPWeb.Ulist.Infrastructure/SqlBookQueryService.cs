using System.Data;
using System.Globalization;
using IPWeb.Ulist.Application;
using Microsoft.Data.SqlClient;
namespace IPWeb.Ulist.Infrastructure;

/// <summary>以同一唯讀交易及一次批次命令取得書冊資料；沿用原ExportDoc的SQL格式與排序語意。</summary>
public sealed class SqlBookQueryService(string connectionString) : IBookQueryService
{
    public static IReadOnlyList<string> TableNames { get; } = Array.AsReadOnly(new[] {"Universities","History","Campuses","Administrators","Colleges","AcademicManagers","OtherUnits"});
    private static string Resource(string name)
    {
        using var stream=typeof(SqlBookQueryService).Assembly.GetManifestResourceStream("BookSql."+name+".sql")!;
        using var reader=new StreamReader(stream);return reader.ReadToEnd();
    }
    internal static string Sql => """
        SELECT REQUEST_FINGERPRINT FROM dbo.ULIST_IMPORT_BATCH
        WHERE BATCH_ID=@batch AND [YEAR]=@year AND SEMESTER=@semester AND SECTION=@section;
        SELECT DISTINCT R.PROVIDER,CASE WHEN S.BATCH_ID=@batch THEN 1 ELSE 0 END AS IsSelected
        FROM dbo.ULIST_IMPORT_SOURCE_RESULT R LEFT JOIN dbo.ULIST_IMPORT_SELECTION S
          ON S.PROVIDER=R.PROVIDER AND S.[YEAR]=@year AND S.SEMESTER=@semester AND S.SECTION=@section
        WHERE R.BATCH_ID=@batch AND (@source='all' OR R.PROVIDER=@source);
        SELECT CONVERT(nvarchar(128),DATABASEPROPERTYEX(DB_NAME(),'Collation'));
        SELECT U.UNIVERSITY_KEY,m.SOURCE_ROW_ID,m.PROVIDER,U.UNIVERSITY_ID,U.UNIVERSITY_NAME,U.UNIVERSITY_TYPE,U.UNIVERSITY_KIND,U.IMPORT_TYPE,U.RPT_MST_KEY
        FROM dbo.SYS_B_UNIVERSITY U JOIN dbo.ULIST_IMPORT_ROW_MAP m ON m.TARGET_TABLE='SYS_B_UNIVERSITY' AND m.TARGET_KEY=U.UNIVERSITY_KEY
        WHERE m.BATCH_ID=@batch AND (@source='all' OR m.PROVIDER=@source) ORDER BY U.UNIVERSITY_KEY;
        """ + string.Join('\n',TableNames.Select(name=>Resource("Scope")+Resource(name)));

    public async Task<BookSnapshot> ReadAsync(BookRequest request,CancellationToken cancellationToken=default)
    {
        SqlMaterialQueryService.Validate(new(request.Scope,request.Source));
        await using var connection=new SqlConnection(connectionString);await connection.OpenAsync(cancellationToken);
        await using var transaction=(SqlTransaction)await connection.BeginTransactionAsync(IsolationLevel.Serializable,cancellationToken);
        await using var command=new SqlCommand(Sql,connection,transaction){CommandTimeout=180};
        command.Parameters.Add("@batch",SqlDbType.NVarChar,128).Value=request.Scope.BatchId;
        command.Parameters.Add("@year",SqlDbType.Int).Value=request.Scope.Year;command.Parameters.Add("@semester",SqlDbType.Int).Value=request.Scope.Semester;
        command.Parameters.Add("@section",SqlDbType.VarChar,6).Value=request.Scope.Section;command.Parameters.Add("@source",SqlDbType.VarChar,8).Value=request.Source;
        BookSnapshot snapshot;
        await using (var reader=await command.ExecuteReaderAsync(cancellationToken))
        {
            if(!await reader.ReadAsync(cancellationToken))throw new ArgumentException("ImportBatchNotFoundForScope");var fingerprint=reader.GetString(0);
            await reader.NextResultAsync(cancellationToken);var providers=new List<string>();
            while(await reader.ReadAsync(cancellationToken)){if(reader.GetInt32(1)!=1)throw new ImportConflictException("ImportBatchNotSelected");providers.Add(reader.GetString(0));}
            if(providers.Count==0)throw new ArgumentException("ImportProviderMissing");providers.Sort(StringComparer.Ordinal);
            await reader.NextResultAsync(cancellationToken);await reader.ReadAsync(cancellationToken);var collation=reader.GetString(0);
            await reader.NextResultAsync(cancellationToken);var schools=await Rows(reader,cancellationToken);
            var tables=new Dictionary<string,IReadOnlyList<BookRow>>(StringComparer.Ordinal);
            foreach(var table in TableNames)
            {
                if(!await reader.NextResultAsync(cancellationToken))throw new InvalidOperationException("IncompleteBookSnapshot");
                tables.Add(table,BookSnapshotTableOrder.Apply(table,await Rows(reader,cancellationToken)));
            }
            var rules=ExpertisePlanner.Hash(new {Sql,SnapshotOrder=BookSnapshotTableOrder.Version});
            var hash=ExpertisePlanner.Hash(new {request,ImportFingerprint=fingerprint,Collation=collation,Providers=providers,SourceSchools=schools,Tables=tables,QueryRulesHash=rules});
            snapshot=new(request,fingerprint,collation,providers,schools,tables,hash,rules);
        }
        await transaction.CommitAsync(cancellationToken);return snapshot;
    }
    private static async Task<IReadOnlyList<BookRow>> Rows(SqlDataReader reader,CancellationToken ct)
    {
        var rows=new List<BookRow>();
        while(await reader.ReadAsync(ct))
        {
            var values=new Dictionary<string,string>(StringComparer.Ordinal);
            for(var i=0;i<reader.FieldCount;i++)values.Add(reader.GetName(i),reader.IsDBNull(i)?"":Convert.ToString(reader.GetValue(i),CultureInfo.InvariantCulture)!);
            rows.Add(new(values));
        }
        return rows;
    }
}
