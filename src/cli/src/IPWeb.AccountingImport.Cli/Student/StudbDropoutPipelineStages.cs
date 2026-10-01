using System.Globalization;
using IP.Report.Domain.Shared;
using IPWeb.AccountingImport.Contracts.Governance;
using Infrastructure.Contract.Pipeline;
using Infrastructure.Seed.DataPipeline;
using Infrastructure.Seed.Errors.ServiceErrors;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Queries;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.Student;
namespace IPWeb.AccountingImport.Cli.Student;

[Stage("ReadSource", StageBoundary.Effect)]
public sealed class StudbDropoutReadSourceStage(OpenXmlWorksheetReader reader, StudbDropoutSeedPipelineContext? context = null) : IReadSourceStage<StudbDropoutImportRequest, StudbDropoutSourceWorkbook>
{
    public StudbDropoutSourceWorkbook Execute(StudbDropoutImportRequest input)
    {
        return new(reader.Read(new ImportRequest(input.FilePath, input.SheetName, input.Target == ReportPersistenceTarget.Json,
            "json", null, input.Target, input.OutputPath)), input.AcademicYear);
    }
    ErrorCollection<StudbDropoutSourceWorkbook> IStage<StudbDropoutImportRequest, ErrorCollection<StudbDropoutSourceWorkbook>>.Execute(StudbDropoutImportRequest input)
        => StudbDropoutSeedStageExecution.Execute("ReadSource", Execute, input, RequiredContext(),
            static input => 1, static output => output.Source.Rows.Count, output => RequiredContext().SetSourceRowCount(output.Source.Rows.Count) );
    private StudbDropoutSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required.");
}

[Stage("Validate")]
public sealed class StudbDropoutValidateStage(StudbDropoutSeedPipelineContext? context = null) : IValidateStage<StudbDropoutSourceWorkbook, StudbDropoutValidatedSource>
{
    public StudbDropoutValidatedSource Execute(StudbDropoutSourceWorkbook input)
    {
        var issues = new List<ValidationIssue>();
        if (input.Source.Rows.Count == 0) issues.Add(new("MissingDataRows", "At least one row is required.", null, null));
        var headers = new Dictionary<string,int>(StringComparer.Ordinal);
        for (var i=0; i<input.Source.Headers.Count; i++)
            if (!headers.TryAdd(input.Source.Headers[i].Trim(),i)) issues.Add(new("DuplicateHeader", "Duplicate header.", null, input.Source.Headers[i]));
        string[] required = ["學校代碼", "學位", "該學年度至學期底總退學人數", "次學年度第1學期原校在學", "次學年度第1學期他校在學", "次學年度第1學期未在學者", "原校在學同學位", "原校在學不同學位", "他校在學同學位", "他校在學不同學位"];
        foreach (var header in required)
            if (!headers.ContainsKey(header)) issues.Add(new("MissingRequiredHeader", $"Missing {header}.", null, header));
        if (required.All(headers.ContainsKey))
            foreach (var row in input.Source.Rows)
                if (required.Any(h=>headers[h]>=row.Cells.Count)) issues.Add(new("MissingCell", "Required cell is missing.", row.RowNumber, null));
        if (issues.Count>0) throw new AccountingImportException(issues);
        return new(input, headers);
    }
    ErrorCollection<StudbDropoutValidatedSource> IStage<StudbDropoutSourceWorkbook, ErrorCollection<StudbDropoutValidatedSource>>.Execute(StudbDropoutSourceWorkbook input)
        => StudbDropoutSeedStageExecution.Execute("Validate", Execute, input, RequiredContext(),
            static input => input.Source.Rows.Count, static output => output.Source.Source.Rows.Count );
    private StudbDropoutSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required.");
}

[Stage("ApplyBusinessRules", StageBoundary.Effect)]
public sealed class StudbDropoutApplyBusinessRulesStage(IUniversityKeyResolver university, IStudbSuspensionReferenceQueryService references, StudbDropoutSeedPipelineContext? context = null) : IApplyBusinessRulesStage<StudbDropoutValidatedSource, IReadOnlyList<StudbDropoutRuledRow>>
{
    public IReadOnlyList<StudbDropoutRuledRow> Execute(StudbDropoutValidatedSource input)
    {
        ValidateAcademicYear(input.Source.AcademicYear);
        var result = new List<StudbDropoutRuledRow>();
        foreach (var row in input.Source.Source.Rows)
        {
            string Cell(string header) => row.Cells[input.Headers[header]].Trim();
            int Count(string header)
            {
                if (!int.TryParse(Cell(header), NumberStyles.Integer, CultureInfo.CurrentCulture, out var number))
                    throw new AccountingImportException([new("InvalidInteger", "Expected a signed Int32 integer.", row.RowNumber, header)]);
                return number;
            }
            var counts = new StudbDropoutCounts(Count("該學年度至學期底總退學人數"), Count("次學年度第1學期原校在學"), Count("次學年度第1學期他校在學"), Count("次學年度第1學期未在學者"), Count("原校在學同學位"), Count("原校在學不同學位"), Count("他校在學同學位"), Count("他校在學不同學位"));
            var universityKey = university.Resolve(UniversityCode.FromText(Cell("學校代碼")).Value, row.RowNumber);
            if (string.IsNullOrWhiteSpace(universityKey)) throw new AccountingImportException([new("UniversityKeyNotFound", "University key is required.", row.RowNumber, "UniversityId")]);
            string educationSystem;
            try { educationSystem = references.GetEducationSystemId(Cell("學位"))?.Id.Trim() ?? string.Empty; }
            catch (Exception ex) when (ex is not OutOfMemoryException)
            { throw new AccountingImportException([new("ReferenceLookupUnavailable", ex.Message, row.RowNumber, "EducationSystem")]); }
            result.Add(new(row.RowNumber, input.Source.AcademicYear, "STUDB", universityKey.Trim(), educationSystem, counts));
        }
        return result;
    }
    private static void ValidateAcademicYear(int year)
    {
        if (year <= 0)
            throw new AccountingImportException([new("InvalidYear", "Academic year must be positive.", null, "Year")]);
    }
    ErrorCollection<IReadOnlyList<StudbDropoutRuledRow>> IStage<StudbDropoutValidatedSource, ErrorCollection<IReadOnlyList<StudbDropoutRuledRow>>>.Execute(StudbDropoutValidatedSource input)
        => StudbDropoutSeedStageExecution.Execute("ApplyBusinessRules", Execute, input, RequiredContext(),
            static input => input.Source.Source.Rows.Count, static output => output.Count );
    private StudbDropoutSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required.");
}

[Stage("ShapeTarget")]
public sealed class StudbDropoutShapeTargetStage(StudbDropoutSeedPipelineContext? context = null) : IShapeTargetStage<IReadOnlyList<StudbDropoutRuledRow>, IReadOnlyList<StudbDropoutRow>>
{
    public IReadOnlyList<StudbDropoutRow> Execute(IReadOnlyList<StudbDropoutRuledRow> input)
    {
        var result = new List<StudbDropoutRow>();
        foreach (var row in input)
        {
            EnsureLength(row.DataSource, nameof(row.DataSource), row.SourceRowNumber);
            EnsureLength(row.UniversityKey, nameof(row.UniversityKey), row.SourceRowNumber);
            EnsureLength(row.EducationSystemId, nameof(row.EducationSystemId), row.SourceRowNumber);
            result.Add(new StudbDropoutRow(row.SourceRowNumber, row.Year, row.DataSource, row.UniversityKey, row.EducationSystemId, row.Counts.TotalDropOutByYear, row.Counts.OriginalSchool, row.Counts.OtherSchool, row.Counts.NotStudying, row.Counts.OriginalSameDegree, row.Counts.OriginalDifferentDegree, row.Counts.OtherSameDegree, row.Counts.OtherDifferentDegree));
        }
        return result;
    }
    private static void EnsureLength(string value, string field, int sourceRowNumber)
    {
        if (value.Length > 12)
            throw new AccountingImportException([new("FieldTooLong", $"{field} exceeds 12 characters.", sourceRowNumber, field)]);
    }
    ErrorCollection<IReadOnlyList<StudbDropoutRow>> IStage<IReadOnlyList<StudbDropoutRuledRow>, ErrorCollection<IReadOnlyList<StudbDropoutRow>>>.Execute(IReadOnlyList<StudbDropoutRuledRow> input)
        => StudbDropoutSeedStageExecution.Execute("ShapeTarget", Execute, input, RequiredContext(),
            static input => input.Count, static output => output.Count );
    private StudbDropoutSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required.");
}

[Stage("PrepareWrite")]
public sealed class StudbDropoutPrepareWriteStage(StudbDropoutSeedPipelineContext? context = null) : IPrepareWriteStage<IReadOnlyList<StudbDropoutRow>, StudbDropoutWritePlan>
{
    public StudbDropoutWritePlan Execute(IReadOnlyList<StudbDropoutRow> input)
    {
        var rows = new List<StudbDropoutWriteRow>();
        foreach (var row in input)
            rows.Add(new(rows.Count, row.Year, row.DataSource, row.UniversityKey, row.EducationSystemId, row.TotalDropOutByYear, row.OriginalSchool, row.OtherSchool, row.NotStudying, row.OriginalSameDegree, row.OriginalDifferentDegree, row.OtherSameDegree, row.OtherDifferentDegree, "N", "Robot", 1));
        return new("STUDB_FOLLOW_UP_THE_STATUS_OF_CHINESE_DEGREE_DROP_UP_STUDENT", context?.Request.Target != ReportPersistenceTarget.Mssql, rows);
    }
    ErrorCollection<StudbDropoutWritePlan> IStage<IReadOnlyList<StudbDropoutRow>, ErrorCollection<StudbDropoutWritePlan>>.Execute(IReadOnlyList<StudbDropoutRow> input)
        => StudbDropoutSeedStageExecution.Execute("PrepareWrite", Execute, input, RequiredContext(),
            static input => input.Count, static output => output.Rows.Count );
    private StudbDropoutSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required.");
}

[Stage("Commit", StageBoundary.Effect)]
public sealed class StudbDropoutCommitStage(IStudbDropoutPersistence persistence, StudbDropoutSeedPipelineContext? context = null) : ICommitStage<StudbDropoutWritePlan, StudbDropoutCommitResult>
{
    public StudbDropoutCommitResult Execute(StudbDropoutWritePlan input)
    {
        return new(input, persistence.Commit(input, RequiredContext().Request));
    }
    ErrorCollection<StudbDropoutCommitResult> IStage<StudbDropoutWritePlan, ErrorCollection<StudbDropoutCommitResult>>.Execute(StudbDropoutWritePlan input)
        => StudbDropoutSeedStageExecution.Execute("Commit", Execute, input, RequiredContext(),
            static input => input.Rows.Count, static output => output.WritePlan.Rows.Count );
    private StudbDropoutSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required.");
}

[Stage("ProjectResult")]
public sealed class StudbDropoutProjectResultStage(StudbDropoutSeedPipelineContext context)
    : IProjectResultStage<StudbDropoutCommitResult, StudbDropoutImportOutcome>
{
    public StudbDropoutImportOutcome Execute(StudbDropoutCommitResult input) => Project(input);
    private StudbDropoutImportOutcome Project(StudbDropoutCommitResult input)
        => new(true, input.WritePlan.TableName, context.SourceRowCount, input.Persistence.PreparedRowCount,
            context.SnapshotStageTraces(), [], input.Persistence);
    StudbDropoutImportOutcome IStage<StudbDropoutCommitResult, StudbDropoutImportOutcome>.Execute(StudbDropoutCommitResult input)
    {
        var result = Project(input);
        context.RecordSuccess("ProjectResult", input.WritePlan.Rows.Count, result.PreparedRowCount);
        return result with { StageTraces = context.SnapshotStageTraces() };
    }
}
