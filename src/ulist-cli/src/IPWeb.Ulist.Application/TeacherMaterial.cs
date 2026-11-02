using System.Globalization;
using IPWeb.Ulist.Domain.Rules;
namespace IPWeb.Ulist.Application;

public sealed record MaterialRequest(ImportScope Scope, string Source);
public sealed record MaterialTeacher(string Id, string SourceRowId, string Provider, TeacherMaterialFacts Facts, IReadOnlyDictionary<string,string> Fields);
public sealed record MaterialReference(int RowId, string Type, string Code, string Name, string Active);
public sealed record MaterialSnapshot(MaterialRequest Request, string ImportFingerprint, string Collation, IReadOnlyList<string> Providers,
    IReadOnlyList<MaterialTeacher> Rows, string ContentHash, IReadOnlyList<MaterialReference> References);
public sealed record MaterialDisposition(string Id, string SourceRowId, string Status, string Reason);
public sealed record MaterialPlan(MaterialSnapshot Snapshot, string RulesHash, string OperationId, IReadOnlyList<MaterialDisposition> Results,
    IReadOnlyList<DatabaseCandidate> Candidates, IReadOnlyList<CandidateIssue> Issues);
public sealed record MaterialReceipt(string OperationId, MaterialRequest Request, string ContentHash, string RulesHash, string CommittedAtUtc,
    int SourceRows, int Projections, int WrittenRows, int Issues, IReadOnlyDictionary<string,int> Dispositions);
public sealed record StoredMaterial(MaterialReceipt Receipt, byte[] ReportArchive, string ArchiveSha256, bool AlreadyCommitted);
public interface IMaterialQueryService
{
    Task<MaterialSnapshot> ReadAsync(MaterialRequest request, CancellationToken cancellationToken = default);
}
public interface IMaterialStore
{
    Task<StoredMaterial?> FindAsync(string operationId, MaterialRequest request, CancellationToken cancellationToken = default);
    Task<StoredMaterial> CommitAsync(MaterialPlan plan, string? replaceOperation,
        Func<MaterialReceipt,IReadOnlyList<ImportRowMap>,CancellationToken,Task<byte[]>> buildReport, CancellationToken cancellationToken = default);
}

public sealed class TeacherMaterialPlanner(IImportStorageContract storage)
{
    // Exact legacy DataRow.ToString projection columns; SQL NULL becomes empty text.
    public static IReadOnlyList<string> TextColumns { get; } = Array.AsReadOnly(new[] {
        "UKIND","UTYPE","UNIVERSITY_ID","UNIVERSITY_KIND","UNIVERSITY_TYPE","UNIVERSITY_NAME","DEPARTMENT_ID","DEPARTMENT_NAME",
        "TEACHER_KEY","TEACHER_NAME","REGULAR","POSITION","TRANSFER","RANKNO","RANK","EXPERTISE","WEB_ADDRESS","IMPORT_TYPE","isced_id","university_key" });
    public MaterialPlan Build(MaterialSnapshot snapshot, string rulesHash, DateTimeOffset now)
    {
        var results = new List<MaterialDisposition>(); var candidates = new List<DatabaseCandidate>(); var issues = new List<CandidateIssue>();
        var ids = new HashSet<string>(StringComparer.Ordinal);
        foreach (var row in snapshot.Rows)
        {
            if (!ids.Add(row.Id) || string.IsNullOrEmpty(row.SourceRowId)) throw new ArgumentException("InvalidMaterialIdentity");
            var decision = TeacherMaterialEligibility.Apply(row.Facts);
            if (decision.Status != "Selected")
            {
                results.Add(new(row.Id,row.SourceRowId,decision.Status,decision.Reason));
                continue;
            }
            if (!TextColumns.ToHashSet(StringComparer.Ordinal).SetEquals(row.Fields.Keys)) throw new ArgumentException("InvalidMaterialFieldContract");
            if (decision.Reason == "LegacyDictionaryVariants")
                issues.Add(new(row.SourceRowId,"LegacyDictionaryVariants","Dictionary","原SQL字典有不同投影值，各組合獨立保留，對照快照可查全部字典候選","QualityIssue",CheckId:row.Id));
            var key = new CandidateKey(row.Id);
            var values = row.Fields.ToDictionary(p=>p.Key,p=>(object?)p.Value,StringComparer.Ordinal);
            values.Add("TEACHER_QUERY_KEY",key); values.Add("TEACHER_QUERY_SERIAL_KEY",1); values.Add("YEAR",snapshot.Request.Scope.Year);
            values.Add("CHECK_STATUS","N"); values.Add("ACTIVE","N"); values.Add("TRX_DATE",now.ToString("yyyy/MM/dd HH:mm:ss",CultureInfo.InvariantCulture));
            values.Add("TRX_USER_KEY","Robot"); values.Add("TRX_USER_SERIAL_KEY",1);
            var candidate = new DatabaseCandidate(row.SourceRowId,"SYS_RPT_TEACHER_QUERY","TEACHER_QUERY_KEY",key,values);
            var errors = storage.Validate(candidate);
            if (errors.Count != 0)
            {
                results.Add(new(row.Id,row.SourceRowId,"Rejected","MaterialStorageLimit"));
                issues.AddRange(errors.Select(e=>new CandidateIssue(row.SourceRowId,e.Code,e.Column,e.Message,"Rejected",CheckId:row.Id)));
            }
            else { candidates.Add(candidate); results.Add(new(row.Id,row.SourceRowId,"Selected",decision.Reason)); }
        }
        var id = ExpertisePlanner.Hash(new { Kind="teacher-material.v1",snapshot.Request,snapshot.ContentHash,RulesHash=rulesHash });
        return new(snapshot,rulesHash,id,results.AsReadOnly(),candidates.AsReadOnly(),issues.AsReadOnly());
    }
}
