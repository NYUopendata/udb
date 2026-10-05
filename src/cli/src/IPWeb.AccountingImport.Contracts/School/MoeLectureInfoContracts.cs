using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.Contracts.School;
public sealed record MoeLectureInfoCell(int Column, string Value, bool IsBlank = false);
public sealed record MoeLectureInfoSourceRow(int RowNumber, IReadOnlyList<MoeLectureInfoCell> Cells, string UniversityKey, bool IsCurrent, string PeriodKey, string AuditDate, string? CurrentName = null);
public sealed record MoeLectureInfoSource(string OriginalPath, IReadOnlyDictionary<int, string> Headers, IReadOnlyList<MoeLectureInfoSourceRow> Rows, IReadOnlyList<ValidationIssue>? Issues = null);
public sealed record MoeLectureInfoValidated(MoeLectureInfoSource Source);
public sealed record MoeLectureInfoBusinessRow(string Year, string Semester, string PeriodKey, string DataSource, string UniversityKey, string SystemId, string SubjectType, string CourseType, int EachSemesterCount, int Between100And199Count, int Over200Count, string AuditDate);
public sealed record MoeLectureInfoRuled(string OriginalPath, IReadOnlyList<MoeLectureInfoBusinessRow> Rows, IReadOnlyList<ValidationIssue>? Issues = null);
public sealed record MoeLectureInfoTargetRow(string PeriodKey, string DataSource, string UniversityKey, string SystemId, string SubjectType, string CourseType, int EachSemesterCount, int Between100And199Count, int Over200Count, string AuditDate);
public sealed record MoeLectureInfoShaped(string OriginalPath, IReadOnlyList<MoeLectureInfoTargetRow> Rows, IReadOnlyList<ValidationIssue>? Issues = null);
public sealed record MoeLectureInfoPlanRow(int RptSeq, string LectureInfoKey, int LectureInfoSerialKey, string PeriodKey, string DataSource, string UniversityKey, string SystemId, string SubjectType, string CourseType, int EachSemesterCount, int Between100And199Count, int Over200Count, string HaveData, string Active, string TrxDate, string TrxUserKey, int TrxUserSerialKey);
public sealed record MoeLectureInfoWritePlan(bool DryRun, string OriginalPath, IReadOnlyList<MoeLectureInfoPlanRow> Rows, IReadOnlyList<ValidationIssue>? Issues = null);
public sealed record MoeLectureInfoPersistenceResult(string Provider, int PreparedRowCount, int CommittedRowCount, string? ArtifactPath, bool HasDatabaseSideEffects);
public sealed record MoeLectureInfoCommitResult(MoeLectureInfoPersistenceResult Persistence, IReadOnlyList<ValidationIssue>? Issues = null);
public sealed record MoeLectureInfoOutcome(bool Success, int SourceRowCount, int PreparedRowCount, IReadOnlyList<ValidationIssue> Issues, IReadOnlyList<StageTrace> StageTraces, MoeLectureInfoPersistenceResult? Persistence);
public interface IMoeLectureInfoPersistence
{
    MoeLectureInfoPersistenceResult Commit(MoeLectureInfoWritePlan plan, ImportRequest request);
}
