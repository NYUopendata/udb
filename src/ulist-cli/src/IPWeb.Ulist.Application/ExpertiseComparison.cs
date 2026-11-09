using System.Globalization;
using System.Security.Cryptography;
using System.Text.Json;
using IPWeb.Ulist.Domain.Rules;
namespace IPWeb.Ulist.Application;

public sealed record ExpertiseCurrentScope(int Year, string Section, string BatchId);
public sealed record ExpertiseRequest(ExpertiseCurrentScope Current, string Source, int BaselineYear, string BaselineSection);
public sealed record ExpertiseTeacher(string Id, string? SourceRowId, string Provider, string Path, string PeriodKey,
    string? UniversityKey, string? UniversityCode, string? UniversityName, string? Unit,
    string TeacherKey, string? Name, string? Expertise, string Role);
public sealed record ExpertisePair(string CurrentId, string? BaselineId, bool? EqualUnderDatabaseCollation);
public sealed record ExpertiseSnapshot(ExpertiseRequest Request, string CurrentImportFingerprint, string Collation,
    int PublishedSchools, IReadOnlyList<ExpertiseTeacher> Current, IReadOnlyList<ExpertiseTeacher> Baseline,
    IReadOnlyList<ExpertisePair> Pairs, string CurrentHash, string BaselineHash);
public sealed record ExpertiseDisposition(string PairId, string CurrentId, string? BaselineId, string Status, string Reason);
public sealed record ExpertisePlan(ExpertiseSnapshot Snapshot, string RulesHash, string OperationId,
    IReadOnlyList<ExpertiseDisposition> Results, IReadOnlyList<DatabaseCandidate> Candidates, IReadOnlyList<CandidateIssue> Issues);
public sealed record ExpertiseReceipt(string OperationId, ExpertiseRequest Request, string CurrentHash, string BaselineHash, string RulesHash,
    string CommittedAtUtc, int SourceRows, int ComparisonPairs, int QcRows, int Issues, IReadOnlyDictionary<string,int> Dispositions);
public sealed record StoredExpertise(ExpertiseReceipt Receipt, byte[] ReportArchive, string ArchiveSha256, bool AlreadyCommitted);
public interface IExpertiseQueryService
{
    Task<ExpertiseSnapshot> ReadAsync(ExpertiseRequest request, CancellationToken cancellationToken = default);
}
public interface IExpertiseStore
{
    Task<StoredExpertise?> FindAsync(string operationId, ExpertiseRequest request, CancellationToken cancellationToken = default);
    Task<StoredExpertise> CommitAsync(ExpertisePlan plan,
        Func<ExpertiseReceipt, IReadOnlyList<ImportRowMap>, CancellationToken, Task<byte[]>> buildReport, CancellationToken cancellationToken = default);
}

/// <summary>批次讀取的比較事實轉為獨立差異結果與QC候選；不處理人工QC生命週期。</summary>
public sealed class ExpertisePlanner(IImportStorageContract storage)
{
    public static string Hash<T>(T value) => Convert.ToHexStringLower(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(value)));
    public ExpertisePlan Build(ExpertiseSnapshot snapshot, string rulesHash, DateTimeOffset now)
    {
        var current = snapshot.Current.ToDictionary(r=>r.Id,StringComparer.Ordinal);
        var baseline = snapshot.Baseline.ToDictionary(r=>r.Id,StringComparer.Ordinal);
        if (!snapshot.Pairs.Select(p=>p.CurrentId).ToHashSet().SetEquals(current.Keys)) throw new ArgumentException("IncompleteExpertisePairs");
        var results = new List<ExpertiseDisposition>(); var candidates = new List<DatabaseCandidate>(); var issues = new List<CandidateIssue>();
        var pairIds = new HashSet<string>(StringComparer.Ordinal);
        foreach(var pair in snapshot.Pairs)
        {
            var row = current[pair.CurrentId];
            var previous = pair.BaselineId is null ? null : baseline[pair.BaselineId];
            var id = Hash(new {pair.CurrentId,pair.BaselineId});
            if (!pairIds.Add(id)) throw new ArgumentException("RepeatedExpertisePairIdentity");
            var source = row.SourceRowId ?? throw new ArgumentException("MissingExpertiseSourceIdentity");
            if (row.Role != "Teacher") { results.Add(new(id,row.Id,previous?.Id,"Excluded","NotTeacherRole")); continue; }
            if (row.UniversityKey is null || row.Path == "Detached") { results.Add(new(id,row.Id,previous?.Id,"Excluded","LegacyUniversityOrRelationJoinMissing")); continue; }
            var decision = ExpertiseDifference.Apply(row.Expertise,previous?.Expertise,pair.EqualUnderDatabaseCollation);
            if (!decision.Selected) { results.Add(new(id,row.Id,previous?.Id,"Excluded",decision.Reason)); continue; }
            var key = new CandidateKey(id);
            var values = new Dictionary<string,object?>
            {
                ["QC_TEACHER_KEY"]=key,["QC_TEACHER_SERIAL_KEY"]=1,["PERIOD_KEY"]=row.PeriodKey,
                ["UNIVERSITY_KEY"]=row.UniversityKey,["UNIT_NAME"]=row.Unit ?? "",["TEACHER_KEY"]=row.TeacherKey,
                ["HIS_EXPERTISE"]=previous?.Expertise ?? "",["CHECK_STATUS"]="N",["ACTIVE"]="Y",
                ["TRX_DATE"]=now.ToString("yyyy/MM/dd HH:mm:ss",CultureInfo.InvariantCulture),["TRX_USER_KEY"]="Robot",["TRX_USER_SERIAL_KEY"]=1,
                ["DATA_SOURCE"]=row.Path == "Wrong" ? "SYS_B_TEACHER_WRONG" : "SYS_B_TEACHER"
            };
            var candidate = new DatabaseCandidate(source,"QC_TEACHER_EXPERTISE","QC_TEACHER_KEY",key,values);
            var errors = storage.Validate(candidate);
            if (errors.Count != 0)
            {
                results.Add(new(id,row.Id,previous?.Id,"Rejected","QcStorageLimit"));
                issues.AddRange(errors.Select(e=>new CandidateIssue(source,e.Code,e.Column,e.Message,"Rejected",CheckId:id)));
                continue;
            }
            candidates.Add(candidate); results.Add(new(id,row.Id,previous?.Id,"Selected",decision.Reason));
        }
        var operationId = Hash(new {Kind="expertise-diff.v1",snapshot.Request,snapshot.CurrentHash,snapshot.BaselineHash,RulesHash=rulesHash});
        return new(snapshot,rulesHash,operationId,results.AsReadOnly(),candidates.AsReadOnly(),issues.AsReadOnly());
    }
}
