using System.Data;
using System.Security.Cryptography;
using IPWeb.Ulist.Application;
using IPWeb.Ulist.Domain.Rules;
using Microsoft.Data.SqlClient;
namespace IPWeb.Ulist.Infrastructure;

/// <summary>一次SELECT批次載入指定匯入批次的三路聘任、字典資格與未投影來源。</summary>
public sealed class SqlMaterialQueryService(string connectionString) : IMaterialQueryService
{
    internal static string Sql
    {
        get { using var stream=typeof(SqlMaterialQueryService).Assembly.GetManifestResourceStream("ReadTeacherMaterial.sql")!;using var reader=new StreamReader(stream);return reader.ReadToEnd(); }
    }
    public static string RulesHash => ExpertisePlanner.Hash(new {Version="teacher-material.v1",Sql,
        Domain=Convert.ToHexStringLower(SHA256.HashData(File.ReadAllBytes(typeof(TeacherMaterialEligibility).Assembly.Location))),
        Application=Convert.ToHexStringLower(SHA256.HashData(File.ReadAllBytes(typeof(TeacherMaterialPlanner).Assembly.Location))) });
    internal static void Validate(MaterialRequest request)
        =>SqlExpertiseQueryService.Validate(new(request.Scope,request.Source,request.Scope.Year,request.Scope.Semester,request.Scope.Section));
    public async Task<MaterialSnapshot> ReadAsync(MaterialRequest request,CancellationToken cancellationToken=default)
    {
        Validate(request);await using var c=new SqlConnection(connectionString);await c.OpenAsync(cancellationToken);
        await using var t=(SqlTransaction)await c.BeginTransactionAsync(IsolationLevel.Serializable,cancellationToken);
        var result=await ReadAsync(c,t,request,cancellationToken);await t.CommitAsync(cancellationToken);return result;
    }
    internal static async Task<MaterialSnapshot> ReadAsync(SqlConnection c,SqlTransaction t,MaterialRequest request,CancellationToken ct)
    {
        Validate(request);await using var q=new SqlCommand(Sql,c,t){CommandTimeout=120};
        q.Parameters.Add("@batch",SqlDbType.NVarChar,128).Value=request.Scope.BatchId;
        q.Parameters.Add("@year",SqlDbType.Int).Value=request.Scope.Year;q.Parameters.Add("@semester",SqlDbType.Int).Value=request.Scope.Semester;
        q.Parameters.Add("@section",SqlDbType.VarChar,6).Value=request.Scope.Section;q.Parameters.Add("@source",SqlDbType.VarChar,8).Value=request.Source;
        await using var r=await q.ExecuteReaderAsync(ct);
        if(!await r.ReadAsync(ct))throw new ArgumentException("ImportBatchNotFoundForScope");var importHash=r.GetString(0);
        await r.NextResultAsync(ct);var providers=new List<string>();
        while(await r.ReadAsync(ct)){if(r.GetInt32(1)!=1)throw new ImportConflictException("ImportBatchNotSelected");providers.Add(r.GetString(0));}
        if(providers.Count==0)throw new ArgumentException("ImportProviderMissing");
        await r.NextResultAsync(ct);await r.ReadAsync(ct);var collation=r.GetString(0);
        await r.NextResultAsync(ct);var references=new List<MaterialReference>();
        while(await r.ReadAsync(ct))references.Add(new(r.GetInt32(0),r.GetString(1),r.GetString(2),r.GetString(3),r.GetString(4)));
        await r.NextResultAsync(ct);var sources=new List<MaterialTeacher>();
        while(await r.ReadAsync(ct))
        {
            var fields=TeacherMaterialPlanner.TextColumns.ToDictionary(column=>column,_=>"",StringComparer.Ordinal);
            string Text(int column)=>r.IsDBNull(column)?"":r.GetString(column);
            fields["TEACHER_KEY"]=Text(4);fields["TEACHER_NAME"]=Text(5);fields["DEPARTMENT_NAME"]=Text(6);
            fields["TRANSFER"]=Text(7);fields["RANK"]=Text(8);fields["EXPERTISE"]=Text(9);fields["IMPORT_TYPE"]=Text(10);
            sources.Add(new(r.GetString(0),r.GetString(1),r.GetString(2),new(r.GetString(3),"Detached",false,false,0,0,0),fields));
        }
        await r.NextResultAsync(ct);var rows=new List<MaterialTeacher>();
        while(await r.ReadAsync(ct))
        {
            var fields=new Dictionary<string,string>(StringComparer.Ordinal);
            for(var i=0;i<TeacherMaterialPlanner.TextColumns.Count;i++)fields.Add(TeacherMaterialPlanner.TextColumns[i],r.IsDBNull(10+i)?"":r.GetString(10+i));
            var projectionId=r.GetString(0)+":"+ExpertisePlanner.Hash(new {Kind=fields["UNIVERSITY_KIND"],Type=fields["UNIVERSITY_TYPE"],Rank=fields["RANKNO"]});
            rows.Add(new(projectionId,r.GetString(1),r.GetString(2),new(r.GetString(4),r.GetString(3),r.GetInt32(5)==1,r.GetInt32(6)==1,r.GetInt32(7),r.GetInt32(8),r.GetInt32(9)),fields));
        }
        var represented=rows.Select(row=>row.SourceRowId).ToHashSet(StringComparer.Ordinal);
        rows.AddRange(sources.Where(source=>!represented.Contains(source.SourceRowId)));
        providers.Sort(StringComparer.Ordinal);
        // Preserve SQL output order in the report; identity hash uses stable source identities.
        var hash=ExpertisePlanner.Hash(new {request,ImportFingerprint=importHash,Collation=collation,Providers=providers,References=references,Rows=rows.OrderBy(x=>x.Id,StringComparer.Ordinal)});
        return new(request,importHash,collation,providers,rows,hash,references);
    }
}
