using System.Collections.Immutable;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.Governance;
namespace IPWeb.AccountingImport.Contracts.Research;
[DataContract("research.teacher_research_sponsor.source_row")]
public sealed record TeacherResearchSponsorSourceRow(int RowNumber, ImmutableArray<string> Cells);
[DataContract("research.teacher_research_sponsor.source")]
public sealed record TeacherResearchSponsorSource(string OriginalPath, ImmutableArray<string> Headers, ImmutableArray<TeacherResearchSponsorSourceRow> Rows, ImmutableDictionary<string,string?> UniversityKeys);
[DataContract("research.teacher_research_sponsor.validated")]
public sealed record TeacherResearchSponsorValidated(TeacherResearchSponsorSource Source);
[DataContract("research.teacher_research_sponsor.warning")]
public sealed record TeacherResearchSponsorWarning(string Code, string Message, int SourceRow, int Year, string UniversityCode, string ProjectName, string Field);
[DataContract("research.teacher_research_sponsor.sponsor")]
public sealed record TeacherResearchSponsorSponsor(string Code, int Amount);
[DataContract("research.teacher_research_sponsor.project")]
public sealed record TeacherResearchSponsorProject(int Year, string UniversityKey, string DepartmentId, string DepartmentName, string DirectorType, string ProjectName, ImmutableArray<TeacherResearchSponsorSponsor> Sponsors);
[DataContract("research.teacher_research_sponsor.ruled")]
public sealed record TeacherResearchSponsorRuled(string DataSource, ImmutableArray<TeacherResearchSponsorProject> Projects, ImmutableArray<TeacherResearchSponsorWarning> Warnings);
[DataContract("research.teacher_research_sponsor.target_row")]
public sealed record TeacherResearchSponsorTargetRow(int Year, string DataSource, string UniversityKey, string DepartmentId, string DepartmentName, string DirectorType, string ProjectName, string Sponsor, int Amount);
[DataContract("research.teacher_research_sponsor.shaped")]
public sealed record TeacherResearchSponsorShaped(ImmutableArray<TeacherResearchSponsorTargetRow> Rows, ImmutableArray<TeacherResearchSponsorWarning> Warnings);
[DataContract("research.teacher_research_sponsor.persistence_row")]
public sealed record TeacherResearchSponsorDataModel(int RPT_SEQ, string RESEARCH_SPONSOR_KEY, int RESEARCH_SPONSOR_SERIAL_KEY, int YEAR, string DATA_SOURCE, string UNIVERSITY_KEY, string? DEPARTMENT_ID, string? ISCED_ID, string DEPARTMENT_NAME, string DIRECTOR_TYPE, string? DIRECTOR, string? PROJECT_ID, string PROJECT_NAME, string SPONSOR, int DOLLAR, string HAVE_DATA, string ACTIVE, string TRX_DATE, string TRX_USER_KEY, int TRX_USER_SERIAL_KEY);
[DataContract("research.teacher_research_sponsor.write_plan")]
public sealed record TeacherResearchSponsorWritePlan(bool DryRun, ImmutableArray<TeacherResearchSponsorDataModel> Rows, ImmutableArray<TeacherResearchSponsorWarning> Warnings);
[DataContract("research.teacher_research_sponsor.persistence_result")]
public sealed record TeacherResearchSponsorPersistenceResult(string Provider, int PreparedRowCount, int CommittedRowCount, string? ArtifactPath, bool HasDatabaseSideEffects);
[DataContract("research.teacher_research_sponsor.commit_result")]
public sealed record TeacherResearchSponsorCommitResult(TeacherResearchSponsorPersistenceResult Persistence, ImmutableArray<TeacherResearchSponsorWarning> Warnings);
[DataContract("research.teacher_research_sponsor.outcome")]
public sealed record TeacherResearchSponsorOutcome(bool Success, int SourceRowCount, int PreparedRowCount, IReadOnlyList<ValidationIssue> Issues, ImmutableArray<TeacherResearchSponsorWarning> Warnings, IReadOnlyList<StageTrace> StageTraces, TeacherResearchSponsorPersistenceResult? Persistence, string TableName="dbo.SIRD_TEACHER_RESEARCH_SPONSOR");
public interface ITeacherResearchSponsorPersistence { TeacherResearchSponsorPersistenceResult Commit(TeacherResearchSponsorWritePlan plan, ImportRequest request); }
