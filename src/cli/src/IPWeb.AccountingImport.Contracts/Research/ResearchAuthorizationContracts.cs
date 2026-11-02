using System.Collections.Immutable;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.Governance;
namespace IPWeb.AccountingImport.Contracts.Research;
[DataContract("research.research_authorization.cell")]
public sealed record ResearchAuthorizationCell(string RawValue, bool IsNumeric = false);
[DataContract("research.research_authorization.sourcerow")]
public sealed record ResearchAuthorizationSourceRow(int RowNumber, ImmutableArray<ResearchAuthorizationCell> Cells);
[DataContract("research.research_authorization.university")]
public sealed record ResearchAuthorizationUniversity(string UniversityId, string UniversityKey, string UniversityName);
[DataContract("research.research_authorization.source")]
public sealed record ResearchAuthorizationSource(string OriginalPath, ImmutableArray<string> Headers, ImmutableArray<ResearchAuthorizationSourceRow> Rows, ImmutableArray<ResearchAuthorizationUniversity> Universities);
[DataContract("research.research_authorization.validated")]
public sealed record ResearchAuthorizationValidated(ResearchAuthorizationSource Source);
[DataContract("research.research_authorization.issue")]
public sealed record ResearchAuthorizationIssue(string Code, string Message, string? SourceFile, int? SourceRow, int? SourceColumn, string? Field, string? RawValue);
[DataContract("research.research_authorization.businessrow")]
public sealed record ResearchAuthorizationBusinessRow(int Year, string UniversityCode, string UniversityKey, string RepresentativeUnit, ImmutableArray<int> Counts);
[DataContract("research.research_authorization.ruled")]
public sealed record ResearchAuthorizationRuled(string OriginalPath, string DataSource, ImmutableArray<ResearchAuthorizationBusinessRow> Rows);
[DataContract("research.research_authorization.targetrow")]
public sealed record ResearchAuthorizationTargetRow(int Year, string DataSource, string UniversityKey, string? RepresentativeUnit, string Investigate, string Type, int Count);
[DataContract("research.research_authorization.shaped")]
public sealed record ResearchAuthorizationShaped(string OriginalPath, ImmutableArray<ResearchAuthorizationTargetRow> Rows);
[DataContract("research.research_authorization.datamodel")]
public sealed record ResearchAuthorizationDataModel(int RPT_SEQ, string RESEARCH_AUTH_KEY, int RESEARCH_AUTH_SERIAL_KEY, string DATA_SOURCE, int YEAR, string UNIVERSITY_KEY, string INVESTIGATE, string TYPE, int COUNT, string HAVE_DATA, string ACTIVE, string TRX_DATE, string TRX_USER_KEY, int TRX_USER_SERIAL_KEY, string? REPRESENTATIVE_UNIT);
[DataContract("research.research_authorization.writeplan")]
public sealed record ResearchAuthorizationWritePlan(bool DryRun, string OriginalPath, ImmutableArray<ResearchAuthorizationDataModel> Rows);
[DataContract("research.research_authorization.persistenceresult")]
public sealed record ResearchAuthorizationPersistenceResult(string Provider, int PreparedRowCount, int CommittedRowCount, string? ArtifactPath, bool HasDatabaseSideEffects);
[DataContract("research.research_authorization.commitresult")]
public sealed record ResearchAuthorizationCommitResult(ResearchAuthorizationPersistenceResult Persistence);
[DataContract("research.research_authorization.outcome")]
public sealed record ResearchAuthorizationOutcome(bool Success, int SourceRowCount, int PreparedRowCount, IReadOnlyList<ResearchAuthorizationIssue> Issues, ImmutableArray<ResearchAuthorizationIssue> Warnings, IReadOnlyList<StageTrace> StageTraces, ResearchAuthorizationPersistenceResult? Persistence);
public interface IResearchAuthorizationPersistence { ResearchAuthorizationPersistenceResult Commit(ResearchAuthorizationWritePlan plan, ImportRequest request); }
