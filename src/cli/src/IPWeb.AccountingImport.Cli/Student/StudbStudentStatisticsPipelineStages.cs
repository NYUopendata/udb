using System.ComponentModel;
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
public sealed class StudbStudentStatisticsReadSourceStage(OpenXmlWorksheetReader reader, StudbStudentStatisticsSeedPipelineContext? context = null) : IReadSourceStage<StudbStudentStatisticsImportRequest, StudbStudentStatisticsSourceWorkbook>
{
    public StudbStudentStatisticsSourceWorkbook Execute(StudbStudentStatisticsImportRequest input)
    {
        return new(reader.Read(new ImportRequest(input.FilePath, input.SheetName, input.Target == ReportPersistenceTarget.Json,
            "json", null, input.Target, input.OutputPath)), input.AcademicYear);
    }
    ErrorCollection<StudbStudentStatisticsSourceWorkbook> IStage<StudbStudentStatisticsImportRequest, ErrorCollection<StudbStudentStatisticsSourceWorkbook>>.Execute(StudbStudentStatisticsImportRequest input)
        => StudbStudentStatisticsSeedStageExecution.Execute("ReadSource", Execute, input, RequiredContext(),
            static input => 1, static output => output.Source.Rows.Count, output => RequiredContext().SetSourceRowCount(output.Source.Rows.Count) );
    private StudbStudentStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required.");
}

[Stage("Validate")]
public sealed class StudbStudentStatisticsValidateStage(StudbStudentStatisticsSeedPipelineContext? context = null) : IValidateStage<StudbStudentStatisticsSourceWorkbook, StudbStudentStatisticsValidatedSource>
{
    public StudbStudentStatisticsValidatedSource Execute(StudbStudentStatisticsSourceWorkbook input)
    {
        var issues = new List<ValidationIssue>();
        if (input.Source.Rows.Count == 0) issues.Add(new("MissingDataRows", "At least one row is required.", null, null));
        var headers = new Dictionary<string,int>(StringComparer.Ordinal);
        for (var i=0; i<input.Source.Headers.Count; i++)
            if (!headers.TryAdd(input.Source.Headers[i].Trim(),i)) issues.Add(new("DuplicateHeader", "Duplicate header.", null, input.Source.Headers[i]));
        string[] required = ["學校代碼"];
        foreach (var header in required)
            if (!headers.ContainsKey(header)) issues.Add(new("MissingRequiredHeader", $"Missing {header}.", null, header));
        if (required.All(headers.ContainsKey))
            foreach (var row in input.Source.Rows)
                if (required.Any(h=>headers[h]>=row.Cells.Count)) issues.Add(new("MissingCell", "Required cell is missing.", row.RowNumber, null));
        if (issues.Count>0) throw new AccountingImportException(issues);
        return new(input, headers);
    }
    ErrorCollection<StudbStudentStatisticsValidatedSource> IStage<StudbStudentStatisticsSourceWorkbook, ErrorCollection<StudbStudentStatisticsValidatedSource>>.Execute(StudbStudentStatisticsSourceWorkbook input)
        => StudbStudentStatisticsSeedStageExecution.Execute("Validate", Execute, input, RequiredContext(),
            static input => input.Source.Rows.Count, static output => output.Source.Source.Rows.Count );
    private StudbStudentStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required.");
}

[Stage("ApplyBusinessRules", StageBoundary.Effect)]
public sealed class StudbStudentStatisticsApplyBusinessRulesStage(IUniversityKeyResolver university, StudbStudentStatisticsSeedPipelineContext? context = null) : IApplyBusinessRulesStage<StudbStudentStatisticsValidatedSource, IReadOnlyList<StudbStudentStatisticsRuledRow>>
{
    public IReadOnlyList<StudbStudentStatisticsRuledRow> Execute(StudbStudentStatisticsValidatedSource input)
    {
        ValidateAcademicYear(input.Source.AcademicYear);
        var result = new List<StudbStudentStatisticsRuledRow>();
        foreach (var row in input.Source.Source.Rows)
        {
            string Cell(string header) => input.Headers.TryGetValue(header, out var index) && index < row.Cells.Count ? row.Cells[index].Trim('"').Trim() : string.Empty;
            int Count(string header)
            {
                var text = Cell(header);
                if (text.Length == 0) return 0;
                try { return (int)TypeDescriptor.GetConverter(typeof(int)).ConvertFrom(text)!; }
                catch (Exception ex) when (ex is not OutOfMemoryException)
                { throw new AccountingImportException([new("InvalidInteger", "Expected a legacy Int32 value.", row.RowNumber, header)]); }
            }
            var universityKey = university.Resolve(UniversityCode.FromText(Cell("學校代碼")).Value, row.RowNumber);
            if (string.IsNullOrWhiteSpace(universityKey)) throw new AccountingImportException([new("UniversityKeyNotFound", "University key is required.", row.RowNumber, "UniversityId")]);
            var programs = new StudbStudentStatisticsProgramCount[]
            {
                new("博士班", Count("博士班")), new("碩士班(日間)", Count("碩士班(日間)")), new("碩士在職專班", Count("碩士在職專班")),
                new("學士班(日間)", Count("學士班(日間)")), new("學士班(進修)", Count("學士班(進修)")),
                new("二專(日間)", Count("二專(日間)")), new("二專(進修)", Count("二專(進修)")), new("五專", Count("五專")),
            };
            result.Add(new(row.RowNumber, input.Source.AcademicYear, "STUDB", universityKey.Trim(), programs));
        }
        return result;
    }
    private static void ValidateAcademicYear(int year)
    {
        if (year <= 0)
            throw new AccountingImportException([new("InvalidYear", "Academic year must be positive.", null, "Year")]);
    }
    ErrorCollection<IReadOnlyList<StudbStudentStatisticsRuledRow>> IStage<StudbStudentStatisticsValidatedSource, ErrorCollection<IReadOnlyList<StudbStudentStatisticsRuledRow>>>.Execute(StudbStudentStatisticsValidatedSource input)
        => StudbStudentStatisticsSeedStageExecution.Execute("ApplyBusinessRules", Execute, input, RequiredContext(),
            static input => input.Source.Source.Rows.Count, static output => output.Count );
    private StudbStudentStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required.");
}

[Stage("ShapeTarget")]
public sealed class StudbStudentStatisticsShapeTargetStage(StudbStudentStatisticsSeedPipelineContext? context = null) : IShapeTargetStage<IReadOnlyList<StudbStudentStatisticsRuledRow>, IReadOnlyList<StudbStudentStatisticsRow>>
{
    public IReadOnlyList<StudbStudentStatisticsRow> Execute(IReadOnlyList<StudbStudentStatisticsRuledRow> input)
    {
        var result = new List<StudbStudentStatisticsRow>();
        foreach (var row in input)
        {
            EnsureLength(row.DataSource, nameof(row.DataSource), row.SourceRowNumber);
            EnsureLength(row.UniversityKey, nameof(row.UniversityKey), row.SourceRowNumber);
            foreach (var program in row.Programs)
            {
                var educationSystemId = EducationSystemId(program.SourceHeader, row.SourceRowNumber);
                EnsureLength(educationSystemId, nameof(StudbStudentStatisticsRow.EducationSystemId), row.SourceRowNumber);
                result.Add(new StudbStudentStatisticsRow(row.SourceRowNumber, row.Year, row.DataSource, row.UniversityKey, educationSystemId, program.Count));
            }
        }
        return result;
    }
    private static void EnsureLength(string value, string field, int sourceRowNumber)
    {
        if (value.Length > 12)
            throw new AccountingImportException([new("FieldTooLong", $"{field} exceeds 12 characters.", sourceRowNumber, field)]);
    }
    private static string EducationSystemId(string sourceHeader, int sourceRowNumber) => sourceHeader switch
    {
        "博士班" => "D",
        "碩士班(日間)" => "MR",
        "碩士在職專班" => "MT",
        "學士班(日間)" => "4R",
        "學士班(進修)" => "4T",
        "二專(日間)" => "2R",
        "二專(進修)" => "2T",
        "五專" => "5",
        _ => throw new AccountingImportException([new("InvalidProgram", "Unknown source program header.", sourceRowNumber, "SourceHeader")]),
    };
    ErrorCollection<IReadOnlyList<StudbStudentStatisticsRow>> IStage<IReadOnlyList<StudbStudentStatisticsRuledRow>, ErrorCollection<IReadOnlyList<StudbStudentStatisticsRow>>>.Execute(IReadOnlyList<StudbStudentStatisticsRuledRow> input)
        => StudbStudentStatisticsSeedStageExecution.Execute("ShapeTarget", Execute, input, RequiredContext(),
            static input => input.Count, static output => output.Count );
    private StudbStudentStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required.");
}

[Stage("PrepareWrite")]
public sealed class StudbStudentStatisticsPrepareWriteStage(StudbStudentStatisticsSeedPipelineContext? context = null) : IPrepareWriteStage<IReadOnlyList<StudbStudentStatisticsRow>, StudbStudentStatisticsWritePlan>
{
    public StudbStudentStatisticsWritePlan Execute(IReadOnlyList<StudbStudentStatisticsRow> input)
    {
        var rows = new List<StudbStudentStatisticsWriteRow>();
        foreach (var row in input)
            rows.Add(new(rows.Count, (rows.Count+1).ToString("X12"), 1, row.Year, row.DataSource, row.UniversityKey, row.EducationSystemId, row.Count, "Y", "N", "Robot", 1));
        return new("STUDB_STUDENT_STATISTICS", context?.Request.Target != ReportPersistenceTarget.Mssql, rows);
    }
    ErrorCollection<StudbStudentStatisticsWritePlan> IStage<IReadOnlyList<StudbStudentStatisticsRow>, ErrorCollection<StudbStudentStatisticsWritePlan>>.Execute(IReadOnlyList<StudbStudentStatisticsRow> input)
        => StudbStudentStatisticsSeedStageExecution.Execute("PrepareWrite", Execute, input, RequiredContext(),
            static input => input.Count, static output => output.Rows.Count );
    private StudbStudentStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required.");
}

[Stage("Commit", StageBoundary.Effect)]
public sealed class StudbStudentStatisticsCommitStage(IStudbStudentStatisticsPersistence persistence, StudbStudentStatisticsSeedPipelineContext? context = null) : ICommitStage<StudbStudentStatisticsWritePlan, StudbStudentStatisticsCommitResult>
{
    public StudbStudentStatisticsCommitResult Execute(StudbStudentStatisticsWritePlan input)
    {
        return new(input, persistence.Commit(input, RequiredContext().Request));
    }
    ErrorCollection<StudbStudentStatisticsCommitResult> IStage<StudbStudentStatisticsWritePlan, ErrorCollection<StudbStudentStatisticsCommitResult>>.Execute(StudbStudentStatisticsWritePlan input)
        => StudbStudentStatisticsSeedStageExecution.Execute("Commit", Execute, input, RequiredContext(),
            static input => input.Rows.Count, static output => output.WritePlan.Rows.Count );
    private StudbStudentStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required.");
}

[Stage("ProjectResult")]
public sealed class StudbStudentStatisticsProjectResultStage(StudbStudentStatisticsSeedPipelineContext context)
    : IProjectResultStage<StudbStudentStatisticsCommitResult, StudbStudentStatisticsImportOutcome>
{
    public StudbStudentStatisticsImportOutcome Execute(StudbStudentStatisticsCommitResult input) => Project(input);
    private StudbStudentStatisticsImportOutcome Project(StudbStudentStatisticsCommitResult input)
        => new(true, input.WritePlan.TableName, context.SourceRowCount, input.Persistence.PreparedRowCount,
            context.SnapshotStageTraces(), [], input.Persistence);
    StudbStudentStatisticsImportOutcome IStage<StudbStudentStatisticsCommitResult, StudbStudentStatisticsImportOutcome>.Execute(StudbStudentStatisticsCommitResult input)
    {
        var result = Project(input);
        context.RecordSuccess("ProjectResult", input.WritePlan.Rows.Count, result.PreparedRowCount);
        return result with { StageTraces = context.SnapshotStageTraces() };
    }
}
