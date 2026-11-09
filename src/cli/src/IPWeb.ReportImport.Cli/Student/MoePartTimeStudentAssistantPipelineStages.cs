using System.Globalization;
using IP.Report.Domain.Shared;
using IPWeb.AccountingImport.Contracts.Student;

using Infrastructure.Contract.Pipeline;
using Infrastructure.Seed.DataPipeline;
using Infrastructure.Seed.Errors.ServiceErrors;
using IPWeb.ReportImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Governance;

namespace IPWeb.ReportImport.Cli.Student;

[Stage("ReadSource", StageBoundary.Effect)]
public sealed class MoePartTimeStudentAssistantReadSourceStage(
    MoePartTimeStudentAssistantWorksheetReader reader,
    MoePartTimeStudentAssistantSeedPipelineContext? context = null)
    : IReadSourceStage<MoePartTimeStudentAssistantImportRequest, MoePartTimeStudentAssistantSourceWorkbook>
{
    public MoePartTimeStudentAssistantSourceWorkbook Execute(MoePartTimeStudentAssistantImportRequest input) => reader.Read(input);

    ErrorCollection<MoePartTimeStudentAssistantSourceWorkbook> IStage<MoePartTimeStudentAssistantImportRequest, ErrorCollection<MoePartTimeStudentAssistantSourceWorkbook>>.Execute(MoePartTimeStudentAssistantImportRequest input)
        => MoePartTimeStudentAssistantSeedStageExecution.Execute(
            "ReadSource",
            Execute,
            input,
            RequiredContext(),
            static _ => 1,
            static output => output.Rows.Count,
            output => RequiredContext().SetSource(output));

    private MoePartTimeStudentAssistantSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("Validate")]
public sealed class MoePartTimeStudentAssistantValidateStage(MoePartTimeStudentAssistantSeedPipelineContext? context = null)
    : IValidateStage<MoePartTimeStudentAssistantSourceWorkbook, MoePartTimeStudentAssistantValidatedSourceWorkbook>
{
    public MoePartTimeStudentAssistantValidatedSourceWorkbook Execute(MoePartTimeStudentAssistantSourceWorkbook input)
    {
        var issues = new List<MoePartTimeStudentAssistantValidationIssue>();
        if (input.Headers.Count == 0)
        {
            issues.Add(new("MissingHeaderRow", "Header row is required.", null, null));
        }

        if (input.Rows.Count == 0)
        {
            issues.Add(new("MissingDataRows", "At least one data row is required.", null, null));
        }

        if (issues.Count > 0)
        {
            throw new MoePartTimeStudentAssistantImportException(issues);
        }

        return new MoePartTimeStudentAssistantValidatedSourceWorkbook(
            input,
            input.SourceProfile is null
                ? MoePartTimeStudentAssistantHeaderMapBuilder.Build(input.Headers)
                : new Dictionary<MoePartTimeStudentAssistantField, int>());
    }

    ErrorCollection<MoePartTimeStudentAssistantValidatedSourceWorkbook> IStage<MoePartTimeStudentAssistantSourceWorkbook, ErrorCollection<MoePartTimeStudentAssistantValidatedSourceWorkbook>>.Execute(MoePartTimeStudentAssistantSourceWorkbook input)
        => MoePartTimeStudentAssistantSeedStageExecution.Execute(
            "Validate",
            Execute,
            input,
            RequiredContext(),
            static source => source.Rows.Count,
            static output => output.Source.Rows.Count);

    private MoePartTimeStudentAssistantSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("ApplyBusinessRules", StageBoundary.Effect)]
public sealed class MoePartTimeStudentAssistantApplyBusinessRulesStage(
    IUniversityKeyResolver universityKeyResolver,
    MoePartTimeStudentAssistantSeedPipelineContext? context = null)
    : IApplyBusinessRulesStage<MoePartTimeStudentAssistantValidatedSourceWorkbook, MoePartTimeStudentAssistantBusinessRulesResult>
{
    public MoePartTimeStudentAssistantBusinessRulesResult Execute(MoePartTimeStudentAssistantValidatedSourceWorkbook input)
    {
        if (input.Source.SourceProfile is not null)
        {
            return MoePartTimeStudentAssistantComponents.Apply(input.Source, universityKeyResolver, RequiredContext());
        }

        var rows = new List<MoePartTimeStudentAssistantRuledRow>();
        var issues = new List<MoePartTimeStudentAssistantValidationIssue>();
        var dataSource = InferDataSource(input.Source.FilePath);

        foreach (var row in input.Source.Rows)
        {
            try
            {
                var cells = row.Cells.ToArray();
                if (dataSource == "HEDB")
                {
                    foreach (var (field, index) in input.HeaderMap)
                    {
                        if (!(field is MoePartTimeStudentAssistantField.AwardCount or MoePartTimeStudentAssistantField.LaborCount)) continue;
                        var original = index < cells.Length ? cells[index] : "";
                        if (int.TryParse(original.Replace(",", "", StringComparison.Ordinal).Trim(), NumberStyles.Integer | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out _)) continue;
                        var warning = new NumericZeroWarning("InvalidCountZeroed", input.Source.FilePath, input.Source.SheetName,
                            row.RowNumber, field.ToString(), original, 0, input.Source.Headers.ToArray(), row.Cells.ToArray());
                        context?.Warnings.Add(warning);
                        if (index >= cells.Length) Array.Resize(ref cells, index + 1);
                        cells[index] = "0";
                    }
                }
                var raw = ReadRawRow(row with { Cells = cells }, input.HeaderMap);
                var year = ParseYear(raw.Year, raw.SourceRowNumber);
                var universityId = NormalizeUniversityId(raw.UniversityId, raw.SourceRowNumber);
                var universityKey = universityKeyResolver.Resolve(universityId, raw.SourceRowNumber);
                if (string.IsNullOrWhiteSpace(universityKey))
                {
                    throw new MoePartTimeStudentAssistantImportException(
                    [
                        new("UniversityLookupNotFound", $"Cannot resolve university key for '{universityId}'.", raw.SourceRowNumber, MoePartTimeStudentAssistantField.UniversityId.ToString()),
                    ]);
                }

                var awardCount = ParseCount(raw.AwardCount, raw.SourceRowNumber, MoePartTimeStudentAssistantField.AwardCount);
                var laborCount = ParseCount(raw.LaborCount, raw.SourceRowNumber, MoePartTimeStudentAssistantField.LaborCount);

                rows.Add(new MoePartTimeStudentAssistantRuledRow(raw.SourceRowNumber, year, dataSource, universityId, universityKey, awardCount, laborCount));
            }
            catch (MoePartTimeStudentAssistantImportException ex)
            {
                issues.AddRange(ex.Issues);
            }
            catch (AccountingImportException ex)
            {
                issues.AddRange(ex.Issues.Select(static issue => new MoePartTimeStudentAssistantValidationIssue(
                    issue.Code,
                    issue.Message,
                    issue.SourceRowNumber,
                    issue.Field)));
            }
        }

        if (issues.Count > 0)
        {
            throw new MoePartTimeStudentAssistantImportException(issues);
        }

        return new MoePartTimeStudentAssistantBusinessRulesResult(rows, universityKeyResolver.Mode);
    }

    private static int ParseYear(string rawValue, int rowNumber)
    {
        var normalized = rawValue.Replace("學年度", string.Empty, StringComparison.Ordinal).Trim();
        if (int.TryParse(normalized, NumberStyles.Integer, CultureInfo.InvariantCulture, out var value) && value >= 0)
        {
            return value;
        }

        throw new MoePartTimeStudentAssistantImportException(
        [
            new("InvalidYear", $"Invalid year '{rawValue}'.", rowNumber, MoePartTimeStudentAssistantField.Year.ToString()),
        ]);
    }

    private static string NormalizeUniversityId(string rawValue, int rowNumber)
    {
        var normalized = rawValue.Trim();
        if (string.IsNullOrWhiteSpace(normalized))
        {
            throw new MoePartTimeStudentAssistantImportException(
            [
                new("MissingUniversityId", "University id is required.", rowNumber, MoePartTimeStudentAssistantField.UniversityId.ToString()),
            ]);
        }

        return UniversityCode.FromText(normalized);
    }

    private static int ParseCount(string rawValue, int rowNumber, MoePartTimeStudentAssistantField field)
    {
        var normalized = rawValue.Replace(",", string.Empty, StringComparison.Ordinal).Trim();
        if (int.TryParse(
                normalized,
                NumberStyles.AllowThousands | NumberStyles.AllowLeadingSign | NumberStyles.Integer,
                CultureInfo.InvariantCulture,
                out var value) &&
            value >= 0)
        {
            return value;
        }

        throw new MoePartTimeStudentAssistantImportException(
        [
            new("InvalidCount", $"Invalid count '{rawValue}'.", rowNumber, field.ToString()),
        ]);
    }

    private static string InferDataSource(string filePath)
    {
        var normalized = Path.GetFullPath(filePath).Trim();
        if (normalized.Contains("高教", StringComparison.OrdinalIgnoreCase))
        {
            return "HEDB";
        }

        if (normalized.Contains("技職", StringComparison.OrdinalIgnoreCase) ||
            normalized.Contains("技專", StringComparison.OrdinalIgnoreCase))
        {
            return "TVEDB";
        }

        throw new MoePartTimeStudentAssistantImportException(
        [
            new("UnsupportedDataSource", $"Cannot infer data source from '{filePath}'.", null, null),
        ]);
    }

    private static MoePartTimeStudentAssistantRawRow ReadRawRow(
        MoePartTimeStudentAssistantWorksheetRow row,
        IReadOnlyDictionary<MoePartTimeStudentAssistantField, int> map)
        => new(
            row.RowNumber,
            GetRequired(row, map, MoePartTimeStudentAssistantField.Year),
            GetRequired(row, map, MoePartTimeStudentAssistantField.UniversityId),
            GetRequired(row, map, MoePartTimeStudentAssistantField.AwardCount),
            GetRequired(row, map, MoePartTimeStudentAssistantField.LaborCount));

    private static string GetRequired(
        MoePartTimeStudentAssistantWorksheetRow row,
        IReadOnlyDictionary<MoePartTimeStudentAssistantField, int> map,
        MoePartTimeStudentAssistantField field)
    {
        var value = map.TryGetValue(field, out var index) && index < row.Cells.Count ? row.Cells[index].Trim() : null;
        if (!string.IsNullOrWhiteSpace(value))
        {
            return value;
        }

        throw new MoePartTimeStudentAssistantImportException(
        [
            new("MissingCellValue", $"Missing required value for {field}.", row.RowNumber, field.ToString()),
        ]);
    }

    ErrorCollection<MoePartTimeStudentAssistantBusinessRulesResult> IStage<MoePartTimeStudentAssistantValidatedSourceWorkbook, ErrorCollection<MoePartTimeStudentAssistantBusinessRulesResult>>.Execute(MoePartTimeStudentAssistantValidatedSourceWorkbook input)
        => MoePartTimeStudentAssistantSeedStageExecution.Execute(
            "ApplyBusinessRules",
            Execute,
            input,
            RequiredContext(),
            static source => source.Source.Rows.Count,
            static output => output.Rows.Count);

    private MoePartTimeStudentAssistantSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("ShapeTarget")]
public sealed class MoePartTimeStudentAssistantShapeTargetStage(MoePartTimeStudentAssistantSeedPipelineContext? context = null)
    : IShapeTargetStage<MoePartTimeStudentAssistantBusinessRulesResult, MoePartTimeStudentAssistantBatch>
{
    private const string AwardAssistantType = "AWARD";
    private const string LaborAssistantType = "LABOR";

    public MoePartTimeStudentAssistantBatch Execute(MoePartTimeStudentAssistantBusinessRulesResult input)
    {
        var rows = new List<MoePartTimeStudentAssistantRow>();
        foreach (var row in input.Rows)
        {
            rows.Add(new MoePartTimeStudentAssistantRow(row.SourceRowNumber, row.Year, row.DataSource, row.UniversityId, row.UniversityKey, AwardAssistantType, row.AwardCount));
            rows.Add(new MoePartTimeStudentAssistantRow(row.SourceRowNumber, row.Year, row.DataSource, row.UniversityId, row.UniversityKey, LaborAssistantType, row.LaborCount));
        }

        return new(rows, input.UniversityResolutionMode);
    }


    ErrorCollection<MoePartTimeStudentAssistantBatch> IStage<MoePartTimeStudentAssistantBusinessRulesResult, ErrorCollection<MoePartTimeStudentAssistantBatch>>.Execute(MoePartTimeStudentAssistantBusinessRulesResult input)
        => MoePartTimeStudentAssistantSeedStageExecution.Execute(
            "ShapeTarget",
            Execute,
            input,
            RequiredContext(),
            static source => source.Rows.Count,
            static output => output.Rows.Count);

    private MoePartTimeStudentAssistantSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("PrepareWrite")]
public sealed class MoePartTimeStudentAssistantPrepareWriteStage(MoePartTimeStudentAssistantSeedPipelineContext? context = null)
    : IPrepareWriteStage<MoePartTimeStudentAssistantBatch, MoePartTimeStudentAssistantWritePlan>
{
    private const string TableName = "MOE_PART_TIME_STUDENT_ASSISTANT";

    public MoePartTimeStudentAssistantWritePlan Execute(MoePartTimeStudentAssistantPrepareWriteInput input)
    {
        var rows = input.Batch.Rows.Select((row, index) => new MoePartTimeStudentAssistantWritePlanRow(
            RptSeq: index,
            TemporaryStudentAssistantKey: $"DRYRUN-MOE-PART-TIME-STUDENT-ASSISTANT-{index + 1:000000}",
            StudentAssistantSerialKey: 1,
            Year: row.Year,
            DataSource: row.DataSource,
            UniversityKey: row.UniversityKey,
            AssistantType: row.AssistantType,
            Count: row.Count,
            HaveData: "Y",
            Active: "N",
            TransactionUserKey: "Robot",
            TransactionUserSerialKey: 1)).ToArray();

        return new MoePartTimeStudentAssistantWritePlan(
            TableName,
            input.DryRun,
            input.Batch.UniversityResolutionMode,
            rows) { Warnings = context?.Warnings.ToArray() ?? [], GroupSources = context?.GroupSources.ToArray() ?? [] };
    }

    ErrorCollection<MoePartTimeStudentAssistantWritePlan> IStage<MoePartTimeStudentAssistantBatch, ErrorCollection<MoePartTimeStudentAssistantWritePlan>>.Execute(MoePartTimeStudentAssistantBatch input)
    {
        var pipelineContext = RequiredContext();
        return MoePartTimeStudentAssistantSeedStageExecution.Execute(
            "PrepareWrite",
            Execute,
            new MoePartTimeStudentAssistantPrepareWriteInput(input, pipelineContext.Request.Target == MoePartTimeStudentAssistantPersistenceTarget.Json),
            pipelineContext,
            static source => source.Batch.Rows.Count,
            static output => output.Rows.Count);
    }

    private MoePartTimeStudentAssistantSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("Commit", StageBoundary.Effect)]
public sealed class MoePartTimeStudentAssistantCommitStage(
    IMoePartTimeStudentAssistantPersistence persistence,
    MoePartTimeStudentAssistantSeedPipelineContext? context = null)
    : ICommitStage<MoePartTimeStudentAssistantWritePlan, MoePartTimeStudentAssistantCommitResult>
{
    public MoePartTimeStudentAssistantCommitResult Execute(MoePartTimeStudentAssistantCommitInput input)
        => new(persistence.Commit(input.WritePlan, input.Request), input.WritePlan);

    ErrorCollection<MoePartTimeStudentAssistantCommitResult> IStage<MoePartTimeStudentAssistantWritePlan, ErrorCollection<MoePartTimeStudentAssistantCommitResult>>.Execute(MoePartTimeStudentAssistantWritePlan input)
    {
        var pipelineContext = RequiredContext();
        return MoePartTimeStudentAssistantSeedStageExecution.Execute(
            "Commit",
            Execute,
            new MoePartTimeStudentAssistantCommitInput(input, pipelineContext.Request),
            pipelineContext,
            static source => source.WritePlan.Rows.Count,
            static output => output.WritePlan.Rows.Count);
    }

    private MoePartTimeStudentAssistantSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("ProjectResult")]
public sealed class MoePartTimeStudentAssistantProjectResultStage(MoePartTimeStudentAssistantSeedPipelineContext? context = null)
    : IProjectResultStage<MoePartTimeStudentAssistantCommitResult, MoePartTimeStudentAssistantImportOutcome>
{
    public MoePartTimeStudentAssistantImportOutcome Execute(MoePartTimeStudentAssistantProjectResultInput input)
        => Project(input);

    private static MoePartTimeStudentAssistantImportOutcome Project(MoePartTimeStudentAssistantProjectResultInput input)
        => new(
            Success: true,
            TableName: input.CommitResult.WritePlan.TableName,
            SourceRowCount: input.SourceRowCount,
            PreparedRowCount: input.CommitResult.Persistence.PreparedRowCount,
            StageTraces: input.StageTraces,
            Issues: [],
            Persistence: input.CommitResult.Persistence);

    MoePartTimeStudentAssistantImportOutcome IStage<MoePartTimeStudentAssistantCommitResult, MoePartTimeStudentAssistantImportOutcome>.Execute(MoePartTimeStudentAssistantCommitResult input)
    {
        var pipelineContext = RequiredContext();
        var outcome = Project(new MoePartTimeStudentAssistantProjectResultInput(
            pipelineContext.SourceRowCount,
            pipelineContext.SnapshotStageTraces(),
            input));
        pipelineContext.RecordSuccess("ProjectResult", input.WritePlan.Rows.Count, outcome.PreparedRowCount);
        return outcome with { StageTraces = pipelineContext.SnapshotStageTraces() };
    }

    private MoePartTimeStudentAssistantSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

public sealed record MoePartTimeStudentAssistantBusinessRulesResult(
    IReadOnlyList<MoePartTimeStudentAssistantRuledRow> Rows,
    string UniversityResolutionMode);

public sealed record MoePartTimeStudentAssistantPrepareWriteInput(
    MoePartTimeStudentAssistantBatch Batch,
    bool DryRun);

public sealed record MoePartTimeStudentAssistantProjectResultInput(
    int SourceRowCount,
    IReadOnlyList<MoePartTimeStudentAssistantStageTrace> StageTraces,
    MoePartTimeStudentAssistantCommitResult CommitResult);
