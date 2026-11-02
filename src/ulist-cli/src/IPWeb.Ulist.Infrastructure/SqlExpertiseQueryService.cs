using System.Data;
using System.Security.Cryptography;
using IPWeb.Ulist.Application;
using Microsoft.Data.SqlClient;
namespace IPWeb.Ulist.Infrastructure;

/// <summary>一次批次SELECT依SQL collation完成關聯與相等判斷；回傳所有來源／歷史身份供純規則選差異。</summary>
public sealed class SqlExpertiseQueryService(string connectionString) : IExpertiseQueryService
{
    internal static string Sql
    {
        get { using var stream = typeof(SqlExpertiseQueryService).Assembly.GetManifestResourceStream("ReadExpertiseComparison.sql")!; using var reader = new StreamReader(stream); return reader.ReadToEnd(); }
    }
    public static string RulesHash => ExpertisePlanner.Hash(new { Version="expertise-diff.v1", Sql,
        Domain=Convert.ToHexStringLower(SHA256.HashData(File.ReadAllBytes(typeof(IPWeb.Ulist.Domain.Rules.ExpertiseDifference).Assembly.Location))),
        Application=Convert.ToHexStringLower(SHA256.HashData(File.ReadAllBytes(typeof(ExpertisePlanner).Assembly.Location))) });
    public async Task<ExpertiseSnapshot> ReadAsync(ExpertiseRequest request,CancellationToken cancellationToken=default)
    {
        await using var c=new SqlConnection(connectionString); await c.OpenAsync(cancellationToken);
        await using var t=(SqlTransaction)await c.BeginTransactionAsync(IsolationLevel.Serializable,cancellationToken);
        var snapshot=await ReadAsync(c,t,request,cancellationToken);
        await t.CommitAsync(cancellationToken); return snapshot;
    }
    internal static void Validate(ExpertiseRequest r)
    {
        if(r.Current.Year<0 || r.BaselineYear<0 || r.Current.Semester is not (1 or 2) || r.BaselineSemester is not (1 or 2) ||
            r.Current.Section is not ("first" or "second" or "third") || r.BaselineSection is not ("first" or "second" or "third") ||
            r.Source is not ("all" or "HEDB" or "TVEDB") || r.Current.BatchId.Length is <1 or >128 || r.Current.BatchId!=r.Current.BatchId.Trim() || r.Current.BatchId.Any(char.IsControl))
            throw new ArgumentException("InvalidExpertiseScope");
    }
    internal static async Task<ExpertiseSnapshot> ReadAsync(SqlConnection c,SqlTransaction t,ExpertiseRequest request,CancellationToken ct)
    {
        Validate(request);
        await using var query=new SqlCommand(Sql,c,t){CommandTimeout=120};
        query.Parameters.Add("@batch",SqlDbType.NVarChar,128).Value=request.Current.BatchId;
        query.Parameters.Add("@year",SqlDbType.Int).Value=request.Current.Year;
        query.Parameters.Add("@semester",SqlDbType.Int).Value=request.Current.Semester;
        query.Parameters.Add("@section",SqlDbType.VarChar,6).Value=request.Current.Section;
        query.Parameters.Add("@source",SqlDbType.VarChar,8).Value=request.Source;
        query.Parameters.Add("@baselineYear",SqlDbType.Int).Value=request.BaselineYear;
        query.Parameters.Add("@baselineSemester",SqlDbType.Int).Value=request.BaselineSemester;
        query.Parameters.Add("@baselineSection",SqlDbType.VarChar,6).Value=request.BaselineSection;
        await using var reader=await query.ExecuteReaderAsync(ct);
        if(!await reader.ReadAsync(ct)) throw new ArgumentException("ImportBatchNotFoundForScope");
        var importHash=reader.GetString(0);
        await reader.NextResultAsync(ct); await reader.ReadAsync(ct);
        if(reader.GetInt32(0)==0 || reader.GetInt32(0)!=reader.GetInt32(1)) throw new ImportConflictException("ImportBatchNotSelected");
        var schools=reader.GetInt32(2);
        if(schools==0 || reader.GetInt32(3)!=1) throw new ArgumentException("MissingOrAmbiguousPublishedBaseline");
        var collation=reader.GetString(4);
        await reader.NextResultAsync(ct);
        var current=new Dictionary<string,ExpertiseTeacher>(StringComparer.Ordinal);var baseline=new Dictionary<string,ExpertiseTeacher>(StringComparer.Ordinal);
        var pairs=new List<ExpertisePair>();
        string? Text(int i)=>reader.IsDBNull(i)?null:reader.GetString(i);
        ExpertiseTeacher? Row(int offset)=>reader.IsDBNull(offset)?null:new(Text(offset)!,Text(offset+1),Text(offset+2)!,Text(offset+3)!,Text(offset+4)!,
            Text(offset+5),Text(offset+6),Text(offset+7),Text(offset+8),Text(offset+9)!,Text(offset+10),Text(offset+11),Text(offset+12)!);
        static void Add(Dictionary<string,ExpertiseTeacher> target,ExpertiseTeacher? row)
        {
            if(row is null)return;
            if(target.TryGetValue(row.Id,out var existing) && existing!=row)throw new InvalidOperationException("ConflictingProjectionIdentity");
            target[row.Id]=row;
        }
        while(await reader.ReadAsync(ct))
        {
            var a=Row(0);var b=Row(13);Add(current,a);Add(baseline,b);
            if(a is not null)pairs.Add(new(a.Id,b?.Id,reader.IsDBNull(26)?null:reader.GetInt32(26)==1));
        }
        var currentRows=current.Values.OrderBy(r=>r.Id,StringComparer.Ordinal).ToArray();
        var baselineRows=baseline.Values.OrderBy(r=>r.Id,StringComparer.Ordinal).ToArray();
        if(baselineRows.Length==0)throw new ArgumentException("PublishedTeacherBaselineMissing");
        var orderedPairs=pairs.OrderBy(p=>p.CurrentId,StringComparer.Ordinal).ThenBy(p=>p.BaselineId,StringComparer.Ordinal).ToArray();
        var currentHash=ExpertisePlanner.Hash(new {request.Current,request.Source,ImportFingerprint=importHash,Rows=currentRows});
        var baselineHash=ExpertisePlanner.Hash(new {request.BaselineYear,request.BaselineSemester,request.BaselineSection,request.Source,Collation=collation,PublishedSchools=schools,Rows=baselineRows});
        return new(request,importHash,collation,schools,currentRows,baselineRows,orderedPairs,currentHash,baselineHash);
    }
}
