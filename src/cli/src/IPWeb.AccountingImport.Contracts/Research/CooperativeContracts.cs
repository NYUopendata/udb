using System.Collections.Immutable;
using IPWeb.AccountingImport.Contracts.Governance;
namespace IPWeb.AccountingImport.Contracts.Research;
[DataContract("research.cooperative.validated")]
public sealed record CooperativeValidated(SpinOutSource Source);
[DataContract("research.cooperative.company")]
public sealed record CooperativeCompany(int SourceRow, int Year, string UniversityId, string UniversityKey, int Count, decimal FeedbackFund, ImmutableArray<int> EmployeeCounts, bool IsZeroFill);
[DataContract("research.cooperative.ruled")]
public sealed record CooperativeRuled(string DataSource, ImmutableArray<CooperativeCompany> Companies, ImmutableArray<SpinOutWarning> Warnings, string OriginalPath);
[DataContract("research.cooperative.mainrow")]
public sealed record CooperativeMainRow(string Id, int Year, string DataSource, string UniversityKey, int Count, decimal FeedbackFund);
[DataContract("research.cooperative.shaped")]
public sealed record CooperativeShaped(ImmutableArray<CooperativeMainRow> Main, ImmutableArray<SpinOutEmployeeRow> Employees, ImmutableArray<SpinOutWarning> Warnings, string OriginalPath);
