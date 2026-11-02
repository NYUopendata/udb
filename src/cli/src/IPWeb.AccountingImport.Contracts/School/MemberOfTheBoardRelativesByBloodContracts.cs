using IPWeb.AccountingImport.Contracts.Accounting;
namespace IPWeb.AccountingImport.Contracts.School;

public sealed record MemberOfTheBoardRelativesByBloodCell(int Column, string Value, bool IsBlank = false);
public sealed record MemberOfTheBoardRelativesByBloodSourceRow(int RowNumber, IReadOnlyList<MemberOfTheBoardRelativesByBloodCell> Cells);
public sealed record MemberOfTheBoardRelativesByBloodSource(string OriginalPath, string DataSource, IReadOnlyDictionary<int, string> Headers, IReadOnlyList<MemberOfTheBoardRelativesByBloodSourceRow> Rows);
public sealed record MemberOfTheBoardRelativesByBloodValidated(MemberOfTheBoardRelativesByBloodSource Source);
public sealed record MemberOfTheBoardRelativesByBloodDiagnostic(string Code, int SourceRowNumber, string Field);
public sealed record MemberOfTheBoardRelativesByBloodBusinessRow(int SourceRowNumber, int Year, string UniversityKey, int Count);
public sealed record MemberOfTheBoardRelativesByBloodRuled(string OriginalPath, IReadOnlyList<MemberOfTheBoardRelativesByBloodBusinessRow> Rows, IReadOnlyList<MemberOfTheBoardRelativesByBloodDiagnostic> Diagnostics);
public sealed record MemberOfTheBoardRelativesByBloodTargetRow(int Year, string UniversityKey, int Count);
public sealed record MemberOfTheBoardRelativesByBloodShaped(string OriginalPath, IReadOnlyList<MemberOfTheBoardRelativesByBloodTargetRow> Rows, IReadOnlyList<MemberOfTheBoardRelativesByBloodDiagnostic> Diagnostics);
public sealed record MemberOfTheBoardRelativesByBloodPlanRow(int RptSeq, int SerialNumber, string DataSource, int Year, string UniversityKey, int Count, string Active, string TrxUser, int TrxUserSerialKey);
public sealed record MemberOfTheBoardRelativesByBloodWritePlan(bool DryRun, string OriginalPath, IReadOnlyList<MemberOfTheBoardRelativesByBloodPlanRow> Rows, IReadOnlyList<MemberOfTheBoardRelativesByBloodDiagnostic> Diagnostics);
public sealed record MemberOfTheBoardRelativesByBloodPersistenceResult(string Provider, int PreparedRowCount, int CommittedRowCount, string? ArtifactPath, bool HasDatabaseSideEffects);
public sealed record MemberOfTheBoardRelativesByBloodCommitResult(MemberOfTheBoardRelativesByBloodPersistenceResult Persistence, IReadOnlyList<MemberOfTheBoardRelativesByBloodDiagnostic> Diagnostics);
public sealed record MemberOfTheBoardRelativesByBloodOutcome(bool Success, int SourceRowCount, int PreparedRowCount, IReadOnlyList<ValidationIssue> Issues, IReadOnlyList<StageTrace> StageTraces, MemberOfTheBoardRelativesByBloodPersistenceResult? Persistence, IReadOnlyList<MemberOfTheBoardRelativesByBloodDiagnostic> Diagnostics);
public interface IMemberOfTheBoardRelativesByBloodPersistence { MemberOfTheBoardRelativesByBloodPersistenceResult Commit(MemberOfTheBoardRelativesByBloodWritePlan plan, ImportRequest request); }
