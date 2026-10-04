using System.Collections.Immutable;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.Governance;

namespace IPWeb.AccountingImport.Contracts.Research;

[DataContract("research.intellectual_property.source_row")]
public sealed record IntellectualPropertySourceRow(int RowNumber, ImmutableArray<string> Cells);
[DataContract("research.intellectual_property.source")]
public sealed record IntellectualPropertySource(string OriginalPath, ImmutableArray<string> Headers,
    ImmutableArray<IntellectualPropertySourceRow> Rows, ImmutableDictionary<string, string?> UniversityKeys);
[DataContract("research.intellectual_property.validated")]
public sealed record IntellectualPropertyValidated(IntellectualPropertySource Source);
[DataContract("research.intellectual_property.warning")]
public sealed record IntellectualPropertyWarning(string Code, string Message, ImmutableArray<int> SourceRows,
    int Year, string UniversityCode, string RepresentativeUnit, string Organization);
[DataContract("research.intellectual_property.metrics")]
public sealed record IntellectualPropertyOrganization(string Organization, decimal Cash, decimal Shares,
    decimal SharePrice, decimal OtherAmount, string OtherComment, ImmutableArray<int> SourceRows);
[DataContract("research.intellectual_property.group")]
public sealed record IntellectualPropertyGroup(int Year, string UniversityCode, string UniversityKey,
    string RepresentativeUnit, ImmutableArray<IntellectualPropertyOrganization> Organizations);
[DataContract("research.intellectual_property.ruled")]
public sealed record IntellectualPropertyRuled(string DataSource, ImmutableArray<IntellectualPropertyGroup> Groups,
    ImmutableArray<IntellectualPropertyWarning> Warnings);
[DataContract("research.intellectual_property.target_row")]
public sealed record IntellectualPropertyTargetRow(int Year, string DataSource, string UniversityKey,
    string RepresentativeUnit, string Organization, string Kind, decimal Amount, string Comment);
[DataContract("research.intellectual_property.shaped")]
public sealed record IntellectualPropertyShaped(ImmutableArray<IntellectualPropertyTargetRow> Rows,
    ImmutableArray<IntellectualPropertyWarning> Warnings);
[DataContract("research.intellectual_property.persistence_row")]
public sealed record IntellectualPropertyDataModel(int RPT_SEQ, string INTELLECTUAL_KEY,
    int INTELLECTUAL_SERIAL_KEY, string DATA_SOURCE, int YEAR, string UNIVERSITY_KEY, string? ORGANIZE,
    decimal DOLLAR, string HAVE_DATA, string ACTIVE, string TRX_DATE, string TRX_USER_KEY,
    int TRX_USER_SERIAL_KEY, string KIND, string? COMMENT, string? REPRESENTATIVE_UNIT);
[DataContract("research.intellectual_property.write_plan")]
public sealed record IntellectualPropertyWritePlan(bool DryRun, ImmutableArray<IntellectualPropertyDataModel> Rows,
    ImmutableArray<IntellectualPropertyWarning> Warnings);
[DataContract("research.intellectual_property.persistence_result")]
public sealed record IntellectualPropertyPersistenceResult(string Provider, int PreparedRowCount,
    int CommittedRowCount, string? ArtifactPath, bool HasDatabaseSideEffects);
[DataContract("research.intellectual_property.commit_result")]
public sealed record IntellectualPropertyCommitResult(IntellectualPropertyPersistenceResult Persistence,
    ImmutableArray<IntellectualPropertyWarning> Warnings);
[DataContract("research.intellectual_property.outcome")]
public sealed record IntellectualPropertyOutcome(bool Success, int SourceRowCount, int PreparedRowCount,
    IReadOnlyList<ValidationIssue> Issues, ImmutableArray<IntellectualPropertyWarning> Warnings,
    IReadOnlyList<StageTrace> StageTraces, IntellectualPropertyPersistenceResult? Persistence,
    string TableName = "dbo.SIRD_INTELLECTUAL_PROPERTY_STATISTICS");

public interface IIntellectualPropertyPersistence
{
    IntellectualPropertyPersistenceResult Commit(IntellectualPropertyWritePlan plan, ImportRequest request);
}
