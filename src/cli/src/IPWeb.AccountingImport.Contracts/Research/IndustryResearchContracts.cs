using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.Governance;

namespace IPWeb.AccountingImport.Contracts.Research;

[DataContract("research.industry.source")]
public sealed record IndustryResearchSource(string FilePath, IReadOnlyList<string> Headers, IReadOnlyList<WorksheetRow> Rows,
    IReadOnlyDictionary<string, string?> UniversityKeys);

[DataContract("research.industry.validated")]
public sealed record IndustryResearchValidated(IndustryResearchSource Source);

[DataContract("research.industry.metrics")]
public sealed record IndustryResearchMetrics(decimal Total, decimal GovernmentCooperation, decimal GovernmentInfrastructure,
    decimal GovernmentResearch, decimal GovernmentTraining, decimal GovernmentOther, decimal EnterpriseCooperation,
    decimal EnterpriseInfrastructure, decimal EnterpriseTraining, decimal OtherCooperation, decimal OtherInfrastructure, decimal OtherTraining);

[DataContract("research.industry.business_row")]
public sealed record IndustryResearchBusinessRow(int SourceRowNumber, int Year, string UniversityKey,
    string RepresentativeUnit, IndustryResearchMetrics Metrics);

[DataContract("research.industry.ruled")]
public sealed record IndustryResearchRuled(string DataSource, IReadOnlyList<IndustryResearchBusinessRow> Rows);

[DataContract("research.industry.target_row")]
public sealed record IndustryResearchTargetRow(int Year, string DataSource, string UniversityKey, string RepresentativeUnit,
    string FundCategory, string ProjectCategory, decimal Amount);

[DataContract("research.industry.shaped")]
public sealed record IndustryResearchShaped(IReadOnlyList<IndustryResearchTargetRow> Rows);

[DataContract("research.industry.write_plan")]
public sealed record IndustryResearchWritePlan(bool DryRun, string TransactionDate, IReadOnlyList<IndustryResearchDataModel> Rows);

[DataContract("research.industry.persistence_row")]
public sealed record IndustryResearchDataModel(int RPT_SEQ, string RESEARCH_PROJECT_KEY, int RESEARCH_PROJECT_SERIAL_KEY,
    string DATA_SOURCE, int YEAR, string UNIVERSITY_KEY, string FUND_CATEGORY, string PROJECT_CATEGORY,
    decimal NT, string HAVE_DATA, string ACTIVE, string TRX_DATE, string TRX_USER_KEY, int TRX_USER_SERIAL_KEY, string? REPRESENTATIVE_UNIT);

[DataContract("research.industry.persistence_result")]
public sealed record IndustryResearchPersistenceResult(string Provider, string TableName, int PreparedRowCount,
    int CommittedRowCount, string? ArtifactPath, bool HasDatabaseSideEffects);

[DataContract("research.industry.commit_result")]
public sealed record IndustryResearchCommitResult(IndustryResearchPersistenceResult Persistence);

[DataContract("research.industry.outcome")]
public sealed record IndustryResearchOutcome(bool Success, string TableName, int SourceRowCount, int PreparedRowCount,
    IReadOnlyList<StageTrace> StageTraces, IReadOnlyList<ValidationIssue> Issues, IndustryResearchPersistenceResult? Persistence);

public interface IIndustryResearchPersistence
{
    IndustryResearchPersistenceResult Commit(IndustryResearchWritePlan plan, ImportRequest request);
}
