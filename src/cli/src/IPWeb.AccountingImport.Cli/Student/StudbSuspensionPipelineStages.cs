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
public sealed class StudbSuspensionReadSourceStage(OpenXmlWorksheetReader reader, StudbSuspensionSeedPipelineContext? context = null) : IReadSourceStage<StudbSuspensionImportRequest, StudbSuspensionSourceWorkbook>
{
    public StudbSuspensionSourceWorkbook Execute(StudbSuspensionImportRequest input)
    {
        return new(reader.Read(new ImportRequest(input.FilePath, input.SheetName, input.Target == ReportPersistenceTarget.Json,
            "json", null, input.Target, input.OutputPath)), input.AcademicYear);
    }
    ErrorCollection<StudbSuspensionSourceWorkbook> IStage<StudbSuspensionImportRequest, ErrorCollection<StudbSuspensionSourceWorkbook>>.Execute(StudbSuspensionImportRequest input)
        => StudbSuspensionSeedStageExecution.Execute("ReadSource", Execute, input, RequiredContext(),
            static input => 1, static output => output.Source.Rows.Count, output => RequiredContext().SetSourceRowCount(output.Source.Rows.Count) );
    private StudbSuspensionSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required.");
}

[Stage("Validate")]
public sealed class StudbSuspensionValidateStage(StudbSuspensionSeedPipelineContext? context = null) : IValidateStage<StudbSuspensionSourceWorkbook, StudbSuspensionValidatedSource>
{
    public StudbSuspensionValidatedSource Execute(StudbSuspensionSourceWorkbook input)
    {
        var issues = new List<ValidationIssue>();
        if (input.Source.Rows.Count == 0) issues.Add(new("MissingDataRows", "At least one row is required.", null, null));
        var headers = new Dictionary<string,int>(StringComparer.Ordinal);
        for (var i=0; i<input.Source.Headers.Count; i++)
            if (!headers.TryAdd(input.Source.Headers[i].Trim(),i)) issues.Add(new("DuplicateHeader", "Duplicate header.", null, input.Source.Headers[i]));
        string[] required = ["學校代碼", "學位", "該學年度至學期底總休學人數", "次學年度第1學期原校在學", "次學年度第1學期他校在學", "次學年度第1學期未在學者", "原校在學同學位", "原校在學不同學位", "他校在學同學位", "他校在學不同學位"];
        foreach (var header in required)
            if (!headers.ContainsKey(header)) issues.Add(new("MissingRequiredHeader", $"Missing {header}.", null, header));
        if (required.All(headers.ContainsKey))
            foreach (var row in input.Source.Rows)
                if (required.Any(h=>headers[h]>=row.Cells.Count)) issues.Add(new("MissingCell", "Required cell is missing.", row.RowNumber, null));
        if (issues.Count>0) throw new AccountingImportException(issues);
        return new(input, headers);
    }
    ErrorCollection<StudbSuspensionValidatedSource> IStage<StudbSuspensionSourceWorkbook, ErrorCollection<StudbSuspensionValidatedSource>>.Execute(StudbSuspensionSourceWorkbook input)
        => StudbSuspensionSeedStageExecution.Execute("Validate", Execute, input, RequiredContext(),
            static input => input.Source.Rows.Count, static output => output.Source.Source.Rows.Count );
    private StudbSuspensionSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required.");
}

[Stage("ApplyBusinessRules", StageBoundary.Effect)]
public sealed class StudbSuspensionApplyBusinessRulesStage(IUniversityKeyResolver university, IStudbSuspensionReferenceQueryService references, StudbSuspensionSeedPipelineContext? context = null) : IApplyBusinessRulesStage<StudbSuspensionValidatedSource, IReadOnlyList<StudbSuspensionRuledRow>>
{
    public IReadOnlyList<StudbSuspensionRuledRow> Execute(StudbSuspensionValidatedSource input)
    {
        ValidateAcademicYear(input.Source.AcademicYear);
        var result = new List<StudbSuspensionRuledRow>();
        foreach (var row in input.Source.Source.Rows)
        {
            string Cell(string header) => row.Cells[input.Headers[header]].Trim();
            int Count(string header)
            {
                if (!int.TryParse(Cell(header), NumberStyles.Integer, CultureInfo.CurrentCulture, out var number))
                    throw new AccountingImportException([new("InvalidInteger", "Expected a signed Int32 integer.", row.RowNumber, header)]);
                return number;
            }
            var counts = new StudbSuspensionCounts(Count("該學年度至學期底總休學人數"), Count("次學年度第1學期原校在學"), Count("次學年度第1學期他校在學"), Count("次學年度第1學期未在學者"), Count("原校在學同學位"), Count("原校在學不同學位"), Count("他校在學同學位"), Count("他校在學不同學位"));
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
    ErrorCollection<IReadOnlyList<StudbSuspensionRuledRow>> IStage<StudbSuspensionValidatedSource, ErrorCollection<IReadOnlyList<StudbSuspensionRuledRow>>>.Execute(StudbSuspensionValidatedSource input)
        => StudbSuspensionSeedStageExecution.Execute("ApplyBusinessRules", Execute, input, RequiredContext(),
            static input => input.Source.Source.Rows.Count, static output => output.Count );
    private StudbSuspensionSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required.");
}

[Stage("ShapeTarget")]
public sealed class StudbSuspensionShapeTargetStage(StudbSuspensionSeedPipelineContext? context = null) : IShapeTargetStage<IReadOnlyList<StudbSuspensionRuledRow>, IReadOnlyList<StudbSuspensionRow>>
{
    public IReadOnlyList<StudbSuspensionRow> Execute(IReadOnlyList<StudbSuspensionRuledRow> input)
    {
        var result = new List<StudbSuspensionRow>();
        foreach (var row in input)
        {
            EnsureLength(row.DataSource, nameof(row.DataSource), row.SourceRowNumber);
            EnsureLength(row.UniversityKey, nameof(row.UniversityKey), row.SourceRowNumber);
            EnsureLength(row.EducationSystemId, nameof(row.EducationSystemId), row.SourceRowNumber);
            result.Add(new StudbSuspensionRow(row.SourceRowNumber, row.Year, row.DataSource, row.UniversityKey, row.EducationSystemId, row.Counts.TotalSuspensionByYear, row.Counts.OriginalSchool, row.Counts.OtherSchool, row.Counts.NotStudying, row.Counts.OriginalSameDegree, row.Counts.OriginalDifferentDegree, row.Counts.OtherSameDegree, row.Counts.OtherDifferentDegree));
        }
        return result;
    }
    private static void EnsureLength(string value, string field, int sourceRowNumber)
    {
        if (value.Length > 12)
            throw new AccountingImportException([new("FieldTooLong", $"{field} exceeds 12 characters.", sourceRowNumber, field)]);
    }
    ErrorCollection<IReadOnlyList<StudbSuspensionRow>> IStage<IReadOnlyList<StudbSuspensionRuledRow>, ErrorCollection<IReadOnlyList<StudbSuspensionRow>>>.Execute(IReadOnlyList<StudbSuspensionRuledRow> input)
        => StudbSuspensionSeedStageExecution.Execute("ShapeTarget", Execute, input, RequiredContext(),
            static input => input.Count, static output => output.Count );
    private StudbSuspensionSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required.");
}

[Stage("PrepareWrite")]
public sealed class StudbSuspensionPrepareWriteStage(StudbSuspensionSeedPipelineContext? context = null) : IPrepareWriteStage<IReadOnlyList<StudbSuspensionRow>, StudbSuspensionWritePlan>
{
    public StudbSuspensionWritePlan Execute(IReadOnlyList<StudbSuspensionRow> input)
    {
        var rows = new List<StudbSuspensionWriteRow>();
        foreach (var row in input)
            rows.Add(new(rows.Count, row.Year, row.DataSource, row.UniversityKey, row.EducationSystemId, row.TotalSuspensionByYear, row.OriginalSchool, row.OtherSchool, row.NotStudying, row.OriginalSameDegree, row.OriginalDifferentDegree, row.OtherSameDegree, row.OtherDifferentDegree, "N", "Robot", 1));
        return new("STUDB_FOLLOW_UP_THE_STATUS_OF_CHINESE_DEGREE_SUSPENSION_STUDENT", context?.Request.Target != ReportPersistenceTarget.Mssql, rows);
    }
    ErrorCollection<StudbSuspensionWritePlan> IStage<IReadOnlyList<StudbSuspensionRow>, ErrorCollection<StudbSuspensionWritePlan>>.Execute(IReadOnlyList<StudbSuspensionRow> input)
        => StudbSuspensionSeedStageExecution.Execute("PrepareWrite", Execute, input, RequiredContext(),
            static input => input.Count, static output => output.Rows.Count );
    private StudbSuspensionSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required.");
}

[Stage("Commit", StageBoundary.Effect)]
public sealed class StudbSuspensionCommitStage(IStudbSuspensionPersistence persistence, StudbSuspensionSeedPipelineContext? context = null) : ICommitStage<StudbSuspensionWritePlan, StudbSuspensionCommitResult>
{
    public StudbSuspensionCommitResult Execute(StudbSuspensionWritePlan input)
    {
        return new(input, persistence.Commit(input, RequiredContext().Request));
    }
    ErrorCollection<StudbSuspensionCommitResult> IStage<StudbSuspensionWritePlan, ErrorCollection<StudbSuspensionCommitResult>>.Execute(StudbSuspensionWritePlan input)
        => StudbSuspensionSeedStageExecution.Execute("Commit", Execute, input, RequiredContext(),
            static input => input.Rows.Count, static output => output.WritePlan.Rows.Count );
    private StudbSuspensionSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required.");
}

[Stage("ProjectResult")]
public sealed class StudbSuspensionProjectResultStage(StudbSuspensionSeedPipelineContext context)
    : IProjectResultStage<StudbSuspensionCommitResult, StudbSuspensionImportOutcome>
{
    public StudbSuspensionImportOutcome Execute(StudbSuspensionCommitResult input) => Project(input);
    private StudbSuspensionImportOutcome Project(StudbSuspensionCommitResult input)
        => new(true, input.WritePlan.TableName, context.SourceRowCount, input.Persistence.PreparedRowCount,
            context.SnapshotStageTraces(), [], input.Persistence);
    StudbSuspensionImportOutcome IStage<StudbSuspensionCommitResult, StudbSuspensionImportOutcome>.Execute(StudbSuspensionCommitResult input)
    {
        var result = Project(input);
        context.RecordSuccess("ProjectResult", input.WritePlan.Rows.Count, result.PreparedRowCount);
        return result with { StageTraces = context.SnapshotStageTraces() };
    }
}
