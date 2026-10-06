using System.Text.Json;
using System.Security.Cryptography;
using System.Globalization;
using Infrastructure.Contract.Pipeline;
using Infrastructure.Seed.DataPipeline;
using Infrastructure.Seed.Errors.ServiceErrors;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Queries;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.Student;
using IPWeb.AccountingImport.Contracts.Governance;
using IP.Report.Domain.Shared;
namespace IPWeb.AccountingImport.Cli.Student;

[Stage("ReadSource", StageBoundary.Effect)]
public sealed class SirdAssistancesForStudentReadSourceStage(OpenXmlWorksheetReader reader, SirdAssistancesForStudentSeedPipelineContext? context = null)
    : IReadSourceStage<SirdAssistancesForStudentImportRequest, SourceWorkbook>
{
    public SourceWorkbook Execute(SirdAssistancesForStudentImportRequest input)
    {
        if (input.DataSource is not ("HEDB" or "TVEDB"))
            throw new AccountingImportException([new("InvalidDataSource", "Use higher-a/HEDB or technical-a/TVEDB; MOE is no longer a persisted sector.", null, "DataSource")]);
        var profile = input.SourceProfile;
        if (input.Target == ReportPersistenceTarget.Mssql && string.IsNullOrWhiteSpace(profile))
            throw Failure("SourceProfileRequired", "MSSQL requires an approved source profile and manifest.");
        string? manifestYear = null, manifestSemester = null;
        if (profile is not null)
        {
            var sector = profile switch { "higher-a" or "higher-non-a" => "HEDB", "technical-a" or "technical-non-a" => "TVEDB", _ => null };
            if (sector != input.DataSource) throw Failure("SourceProfileMismatch", "Profile and sector must agree.");
            if (string.IsNullOrWhiteSpace(input.SourceManifestPath)) throw Failure("SourceManifestRequired", "Approved profile requires a v2 manifest.");
            try
            {
                var file = Path.GetFullPath(input.FilePath); var manifest = Path.GetFullPath(input.SourceManifestPath);
                RejectSymlink(file); RejectSymlink(manifest);
                using var doc = JsonDocument.Parse(File.ReadAllText(manifest)); var m = doc.RootElement;
                var original = Path.GetFullPath(m.GetProperty("sourcePath").GetString()!); RejectSymlink(original);
                if (new[] { file, manifest, original }.Distinct(StringComparer.Ordinal).Count() != 3 ||
                    m.GetProperty("schema").GetString() != "ipweb.school.assistances.source-manifest.v2" ||
                    m.GetProperty("profile").GetString() != profile || m.GetProperty("dataSource").GetString() != sector ||
                    Path.GetFullPath(m.GetProperty("outputPath").GetString()!) != file ||
                    Hash(file) != m.GetProperty("outputSha256").GetString() || Hash(original) != m.GetProperty("sourceSha256").GetString())
                    throw new InvalidDataException("Source provenance does not match.");
                var period = m.GetProperty("period"); manifestYear = period.GetProperty("year").GetString(); manifestSemester = period.GetProperty("semester").GetString();
                if (!int.TryParse(manifestYear, out var year) || year <= 0 || manifestSemester is not ("1" or "2")) throw new InvalidDataException("Manifest period is invalid.");
            }
            catch (Exception ex) when (ex is not OutOfMemoryException) { throw Failure("SourceManifestMismatch", ex.Message); }
        }
        else if (input.SourceManifestPath is not null) throw Failure("SourceProfileRequired", "Manifest requires its source profile.");
        var workbook = reader.Read(new ImportRequest(input.FilePath, input.SheetName,
            input.Target == ReportPersistenceTarget.Json, "json", null, input.Target, input.OutputPath));
        if (profile is not null)
        {
            var yearIndex = workbook.Headers.ToList().IndexOf("學年度"); var semesterIndex = workbook.Headers.ToList().IndexOf("學期");
            if (yearIndex < 0 || semesterIndex < 0 || workbook.Rows.Any(r => r.Cells.Count <= Math.Max(yearIndex, semesterIndex) ||
                r.Cells[yearIndex].Trim() != manifestYear || (r.Cells[semesterIndex].Trim() switch { "上" => "1", "下" => "2", var raw => raw }) != manifestSemester))
                throw Failure("SourceManifestMismatch", "Workbook period differs from the explicit manifest period.");
        }
        return workbook with { SourceManifestPath = input.SourceManifestPath };
    }
    private static string Hash(string path) => Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path))).ToLowerInvariant();
    private static void RejectSymlink(string path)
    {
        for (var current = path; current is not null; current = Path.GetDirectoryName(current))
            if ((File.Exists(current) || Directory.Exists(current)) && (File.GetAttributes(current) & FileAttributes.ReparsePoint) != 0)
                throw new InvalidDataException("Symlink source paths are not supported.");
    }
    private static AccountingImportException Failure(string code, string message) => new([new(code, message, null, null)]);

    ErrorCollection<SourceWorkbook> IStage<SirdAssistancesForStudentImportRequest, ErrorCollection<SourceWorkbook>>.Execute(SirdAssistancesForStudentImportRequest input)
        => SirdAssistancesForStudentSeedStageExecution.Execute("ReadSource", Execute, input, RequiredContext(),
            static input => 1, static output => output.Rows.Count, output => RequiredContext().SetSourceRowCount(output.Rows.Count));
    private SirdAssistancesForStudentSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required.");
}

[Stage("Validate")]
public sealed class SirdAssistancesForStudentValidateStage(SirdAssistancesForStudentSeedPipelineContext? context = null)
    : IValidateStage<SourceWorkbook, SirdAssistancesForStudentValidatedSource>
{
    private static readonly string[] RequiredHeaders =
    ["學年度", "學期", "學校代碼", "助學措施類別", "補助人數(次)男", "補助人數(次)女",
     "教育部補助經費(A)男", "教育部補助經費(A)女", "學校自籌經費(B)男", "學校自籌經費(B)女"];

    public SirdAssistancesForStudentValidatedSource Execute(SourceWorkbook input)
    {
        var issues = new List<ValidationIssue>();
        if (input.Rows.Count == 0) issues.Add(new("MissingDataRows", "At least one data row is required.", null, null));
        var headers = new Dictionary<string, int>(StringComparer.Ordinal);
        for (var i = 0; i < input.Headers.Count; i++)
        {
            var header = input.Headers[i].Trim();
            if (!headers.TryAdd(header, i)) issues.Add(new("DuplicateHeader", $"Duplicate header {header}.", null, header));
        }
        foreach (var header in RequiredHeaders)
            if (!headers.ContainsKey(header)) issues.Add(new("MissingRequiredHeader", $"Missing header {header}.", null, header));
        if (issues.Count > 0) throw new AccountingImportException(issues);
        foreach (var row in input.Rows)
        {
            if (RequiredHeaders.Any(h => headers[h] >= row.Cells.Count))
                issues.Add(new("MissingCell", "Required cell is missing.", row.RowNumber, null));
        }
        if (issues.Count > 0) throw new AccountingImportException(issues);
        return new(input, headers);
    }
    ErrorCollection<SirdAssistancesForStudentValidatedSource> IStage<SourceWorkbook, ErrorCollection<SirdAssistancesForStudentValidatedSource>>.Execute(SourceWorkbook input)
        => SirdAssistancesForStudentSeedStageExecution.Execute("Validate", Execute, input, RequiredContext(),
            static input => input.Rows.Count, static output => output.Source.Rows.Count);
    private SirdAssistancesForStudentSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required.");
}

[Stage("ApplyBusinessRules", StageBoundary.Effect)]
public sealed class SirdAssistancesForStudentApplyBusinessRulesStage(IUniversityKeyResolver university, ISirdAssistancesForStudentReportMasterQueryService report, SirdAssistancesForStudentSeedPipelineContext? context = null)
    : IApplyBusinessRulesStage<SirdAssistancesForStudentValidatedSource, IReadOnlyList<SirdAssistancesForStudentRuledRow>>
{
    public IReadOnlyList<SirdAssistancesForStudentRuledRow> Execute(SirdAssistancesForStudentValidatedSource input)
    {
        ValidatePeriods(input);
        var rows = new List<SirdAssistancesForStudentRuledRow>();
        foreach (var row in input.Source.Rows)
        {
            string Cell(string name) => row.Cells[input.Headers[name]].Trim();
            var year = Cell("學年度");
            var semester = Cell("學期") switch { "上" => "1", "下" => "2", var raw => raw };
            var kind = Cell("助學措施類別") switch
            {
                "大專校院弱勢學生助學金" => "A",
                "工讀助學金" => "E",
                "生活助學金" => "B",
                "研究生獎助學金" => "F",
                "緊急紓困助學金" => "C",
                "住宿優惠" or "校內住宿優惠" => "D",
                var raw => raw,
            };
            var profile = context?.Request.SourceProfile;
            if (profile is "higher-a" or "technical-a" && kind != "A")
                throw new AccountingImportException([new("SourceKindMismatch", "Official profiles contain only A.", row.RowNumber, "助學措施類別")]);
            if (profile is "higher-non-a" or "technical-non-a" && kind == "A") continue;
            string? key;
            try { key = report.GetKey(year, semester)?.Key; }
            catch (Exception ex) when (ex is not OutOfMemoryException)
            { throw new AccountingImportException([new("ReportMasterLookupUnavailable", ex.Message, row.RowNumber, "Year")]); }
            if (string.IsNullOrWhiteSpace(key))
                throw new AccountingImportException([new("ReportMasterLookupNotFound", $"Cannot resolve report master key for {year}/{semester}.", row.RowNumber, "Year")]);
            var universityKey = university.Resolve(UniversityCode.FromText(Cell("學校代碼")).Value, row.RowNumber);
            if (string.IsNullOrWhiteSpace(universityKey))
                throw new AccountingImportException([new("UniversityKeyNotFound", "Cannot resolve university key.", row.RowNumber, "UniversityId")]);
            rows.Add(new(row.RowNumber, key.Trim(), context?.Request.DataSource ?? "TVEDB", universityKey.Trim(), kind,
                new(ParseLegacyInt(Cell("補助人數(次)男")), ParseLegacyInt(Cell("教育部補助經費(A)男")), ParseLegacyInt(Cell("學校自籌經費(B)男"))),
                new(ParseLegacyInt(Cell("補助人數(次)女")), ParseLegacyInt(Cell("教育部補助經費(A)女")), ParseLegacyInt(Cell("學校自籌經費(B)女")))));
        }
        if (context?.Request.SourceProfile is not null)
        {
            try
            {
                return rows.GroupBy(r => (r.DataSource, r.ReportMasterKey, r.UniversityKey, r.MeasuresKind))
                    .Select(g => g.First() with
                    {
                        Male = new(checked(g.Sum(r => r.Male.Count)), g.Sum(r => r.Male.MoeDollar), g.Sum(r => r.Male.SchoolDollar)),
                        Female = new(checked(g.Sum(r => r.Female.Count)), g.Sum(r => r.Female.MoeDollar), g.Sum(r => r.Female.SchoolDollar))
                    }).ToArray();
            }
            catch (OverflowException) { throw new AccountingImportException([new("AggregateOverflow", "Aggregated count or money exceeds its supported domain.", null, null)]); }
        }
        return rows;
    }
    private static void ValidatePeriods(SirdAssistancesForStudentValidatedSource input)
    {
        var issues = new List<ValidationIssue>();
        string? firstPeriod = null;
        foreach (var row in input.Source.Rows)
        {
            var year = row.Cells[input.Headers["學年度"]].Trim();
            var semester = row.Cells[input.Headers["學期"]].Trim() switch { "上" => "1", "下" => "2", var raw => raw };
            if (!int.TryParse(year, out var parsedYear) || parsedYear <= 0 || semester is not ("1" or "2"))
                issues.Add(new("InvalidPeriod", "A valid year and semester are required.", row.RowNumber, "Year"));
            var period = $"{year}/{semester}";
            firstPeriod ??= period;
            if (period != firstPeriod) issues.Add(new("MixedPeriod", "All rows must use the same report period.", row.RowNumber, "Year"));
        }
        if (issues.Count > 0) throw new AccountingImportException(issues);
    }
    private static int ParseLegacyInt(string value)
        => int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result) ? result : 0;
    ErrorCollection<IReadOnlyList<SirdAssistancesForStudentRuledRow>> IStage<SirdAssistancesForStudentValidatedSource, ErrorCollection<IReadOnlyList<SirdAssistancesForStudentRuledRow>>>.Execute(SirdAssistancesForStudentValidatedSource input)
        => SirdAssistancesForStudentSeedStageExecution.Execute("ApplyBusinessRules", Execute, input, RequiredContext(),
            static input => input.Source.Rows.Count, static output => output.Count);
    private SirdAssistancesForStudentSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required.");
}

[Stage("ShapeTarget")]
public sealed class SirdAssistancesForStudentShapeTargetStage(SirdAssistancesForStudentSeedPipelineContext? context = null)
    : IShapeTargetStage<IReadOnlyList<SirdAssistancesForStudentRuledRow>, IReadOnlyList<SirdAssistancesForStudentRow>>
{
    public IReadOnlyList<SirdAssistancesForStudentRow> Execute(IReadOnlyList<SirdAssistancesForStudentRuledRow> input)
    {
        var rows = new List<SirdAssistancesForStudentRow>();
        foreach (var row in input) rows.Add(Shape(row, "Male", row.Male));
        foreach (var row in input) rows.Add(Shape(row, "Female", row.Female));
        return rows;
    }
    private static SirdAssistancesForStudentRow Shape(SirdAssistancesForStudentRuledRow row, string gender, SirdAssistancesForStudentValues values)
        => new(row.SourceRowNumber, row.ReportMasterKey, row.DataSource, row.UniversityKey, row.MeasuresKind,
            gender, values.Count, values.MoeDollar, values.SchoolDollar);
    ErrorCollection<IReadOnlyList<SirdAssistancesForStudentRow>> IStage<IReadOnlyList<SirdAssistancesForStudentRuledRow>, ErrorCollection<IReadOnlyList<SirdAssistancesForStudentRow>>>.Execute(IReadOnlyList<SirdAssistancesForStudentRuledRow> input)
        => SirdAssistancesForStudentSeedStageExecution.Execute("ShapeTarget", Execute, input, RequiredContext(),
            static input => input.Count, static output => output.Count);
    private SirdAssistancesForStudentSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required.");
}

[Stage("PrepareWrite")]
public sealed class SirdAssistancesForStudentPrepareWriteStage(SirdAssistancesForStudentSeedPipelineContext? context = null)
    : IPrepareWriteStage<IReadOnlyList<SirdAssistancesForStudentRow>, SirdAssistancesForStudentWritePlan>
{
    public SirdAssistancesForStudentWritePlan Execute(IReadOnlyList<SirdAssistancesForStudentRow> input)
        => new("SIRD_ASSISTANCES_FOR_STUDENT", context?.Request.Target != ReportPersistenceTarget.Mssql,
            input.Select((row, index) => new SirdAssistancesForStudentWriteRow(index, $"AS{index + 1:0000000000}", 1,
                row.ReportMasterKey, row.DataSource, row.UniversityKey, row.MeasuresKind, row.Gender,
                row.Count, row.MoeDollar, row.SchoolDollar, "Y", "N", "Robot", 1)).ToArray());
    ErrorCollection<SirdAssistancesForStudentWritePlan> IStage<IReadOnlyList<SirdAssistancesForStudentRow>, ErrorCollection<SirdAssistancesForStudentWritePlan>>.Execute(IReadOnlyList<SirdAssistancesForStudentRow> input)
        => SirdAssistancesForStudentSeedStageExecution.Execute("PrepareWrite", Execute, input, RequiredContext(),
            static input => input.Count, static output => output.Rows.Count);
    private SirdAssistancesForStudentSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required.");
}

[Stage("Commit", StageBoundary.Effect)]
public sealed class SirdAssistancesForStudentCommitStage(ISirdAssistancesForStudentPersistence persistence, SirdAssistancesForStudentSeedPipelineContext? context = null)
    : ICommitStage<SirdAssistancesForStudentWritePlan, SirdAssistancesForStudentCommitResult>
{
    public SirdAssistancesForStudentCommitResult Execute(SirdAssistancesForStudentWritePlan input)
        => new(input, persistence.Commit(input, RequiredContext().Request));
    ErrorCollection<SirdAssistancesForStudentCommitResult> IStage<SirdAssistancesForStudentWritePlan, ErrorCollection<SirdAssistancesForStudentCommitResult>>.Execute(SirdAssistancesForStudentWritePlan input)
        => SirdAssistancesForStudentSeedStageExecution.Execute("Commit", Execute, input, RequiredContext(),
            static input => input.Rows.Count, static output => output.WritePlan.Rows.Count);
    private SirdAssistancesForStudentSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required.");
}

[Stage("ProjectResult")]
public sealed class SirdAssistancesForStudentProjectResultStage(SirdAssistancesForStudentSeedPipelineContext context)
    : IProjectResultStage<SirdAssistancesForStudentCommitResult, SirdAssistancesForStudentImportOutcome>
{
    public SirdAssistancesForStudentImportOutcome Execute(SirdAssistancesForStudentCommitResult input) => Project(input);
    private SirdAssistancesForStudentImportOutcome Project(SirdAssistancesForStudentCommitResult input)
        => new(true, input.WritePlan.TableName, context.SourceRowCount, input.Persistence.PreparedRowCount,
            context.SnapshotStageTraces(), [], input.Persistence);
    SirdAssistancesForStudentImportOutcome IStage<SirdAssistancesForStudentCommitResult, SirdAssistancesForStudentImportOutcome>.Execute(SirdAssistancesForStudentCommitResult input)
    {
        var result = Project(input);
        context.RecordSuccess("ProjectResult", input.WritePlan.Rows.Count, result.PreparedRowCount);
        return result with { StageTraces = context.SnapshotStageTraces() };
    }
}
