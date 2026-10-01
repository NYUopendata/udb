using System.Globalization;
using IP.Report.Domain.Shared;
using IPWeb.AccountingImport.Contracts.Student;

using Infrastructure.Contract.Pipeline;
using Infrastructure.Seed.DataPipeline;
using Infrastructure.Seed.Errors.ServiceErrors;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Governance;

namespace IPWeb.AccountingImport.Cli.Student;

[Stage("ReadSource", StageBoundary.Effect)]
public sealed class SirdInternationalUniversityCooperationReadSourceStage(
    SirdInternationalUniversityCooperationWorksheetReader reader,
    SirdInternationalUniversityCooperationSeedPipelineContext? context = null)
    : IReadSourceStage<SirdInternationalUniversityCooperationImportRequest, SirdInternationalUniversityCooperationSourceWorkbook>
{
    public SirdInternationalUniversityCooperationSourceWorkbook Execute(SirdInternationalUniversityCooperationImportRequest input) => reader.Read(input);

    ErrorCollection<SirdInternationalUniversityCooperationSourceWorkbook> IStage<SirdInternationalUniversityCooperationImportRequest, ErrorCollection<SirdInternationalUniversityCooperationSourceWorkbook>>.Execute(SirdInternationalUniversityCooperationImportRequest input)
        => SirdInternationalUniversityCooperationSeedStageExecution.Execute(
            "ReadSource",
            Execute,
            input,
            RequiredContext(),
            static _ => 1,
            static output => output.Rows.Count,
            output => RequiredContext().SetSourceRowCount(output.Rows.Count));

    private SirdInternationalUniversityCooperationSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("Validate")]
public sealed class SirdInternationalUniversityCooperationValidateStage(SirdInternationalUniversityCooperationSeedPipelineContext? context = null)
    : IValidateStage<SirdInternationalUniversityCooperationSourceWorkbook, SirdInternationalUniversityCooperationValidatedSourceWorkbook>
{
    public SirdInternationalUniversityCooperationValidatedSourceWorkbook Execute(SirdInternationalUniversityCooperationSourceWorkbook input)
    {
        var issues = new List<SirdInternationalUniversityCooperationValidationIssue>();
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
            throw new SirdInternationalUniversityCooperationImportException(issues);
        }

        return new SirdInternationalUniversityCooperationValidatedSourceWorkbook(
            input,
            SirdInternationalUniversityCooperationHeaderMapBuilder.Build(input.Headers));
    }

    ErrorCollection<SirdInternationalUniversityCooperationValidatedSourceWorkbook> IStage<SirdInternationalUniversityCooperationSourceWorkbook, ErrorCollection<SirdInternationalUniversityCooperationValidatedSourceWorkbook>>.Execute(SirdInternationalUniversityCooperationSourceWorkbook input)
        => SirdInternationalUniversityCooperationSeedStageExecution.Execute(
            "Validate",
            Execute,
            input,
            RequiredContext(),
            static source => source.Rows.Count,
            static output => output.Source.Rows.Count);

    private SirdInternationalUniversityCooperationSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("ApplyBusinessRules", StageBoundary.Effect)]
public sealed class SirdInternationalUniversityCooperationApplyBusinessRulesStage(
    IUniversityKeyResolver universityKeyResolver,
    SirdInternationalUniversityCooperationSeedPipelineContext? context = null)
    : IApplyBusinessRulesStage<SirdInternationalUniversityCooperationValidatedSourceWorkbook, SirdInternationalUniversityCooperationBusinessRulesResult>
{
    public SirdInternationalUniversityCooperationBusinessRulesResult Execute(SirdInternationalUniversityCooperationValidatedSourceWorkbook input)
    {
        var rows = new List<SirdInternationalUniversityCooperationRuledRow>();
        var issues = new List<SirdInternationalUniversityCooperationValidationIssue>();
        var dataSource = InferDataSource(input.Source.FilePath);

        foreach (var row in input.Source.Rows)
        {
            try
            {
                var raw = ReadRawRow(row, input.HeaderMap);
                var year = ParseYear(raw.Year, raw.SourceRowNumber);
                var universityId = NormalizeUniversityId(raw.UniversityId, raw.SourceRowNumber);
                var universityKey = universityKeyResolver.Resolve(universityId, raw.SourceRowNumber);
                if (string.IsNullOrWhiteSpace(universityKey))
                {
                    throw new SirdInternationalUniversityCooperationImportException(
                    [
                        new("UniversityLookupNotFound", $"Cannot resolve university key for '{universityId}'.", raw.SourceRowNumber, SirdInternationalUniversityCooperationField.UniversityId.ToString()),
                    ]);
                }

                var nationId = NormalizeRequiredText(
                    raw.NationId,
                    raw.SourceRowNumber,
                    SirdInternationalUniversityCooperationField.NationId);

                rows.Add(new SirdInternationalUniversityCooperationRuledRow(
                    raw.SourceRowNumber, year, dataSource, universityId, universityKey, nationId,
                    ParseCount(raw.PartnerCount, raw.SourceRowNumber, SirdInternationalUniversityCooperationField.PartnerCount),
                    ParseCount(raw.DualDegreeCount, raw.SourceRowNumber, SirdInternationalUniversityCooperationField.DualDegreeCount),
                    ParseCount(raw.ExchangeProgrammeCount, raw.SourceRowNumber, SirdInternationalUniversityCooperationField.ExchangeProgrammeCount),
                    ParseCount(raw.ExchangeProgrammeAmount, raw.SourceRowNumber, SirdInternationalUniversityCooperationField.ExchangeProgrammeAmount)));
            }
            catch (SirdInternationalUniversityCooperationImportException ex)
            {
                issues.AddRange(ex.Issues);
            }
            catch (AccountingImportException ex)
            {
                issues.AddRange(ex.Issues.Select(static issue => new SirdInternationalUniversityCooperationValidationIssue(
                    issue.Code,
                    issue.Message,
                    issue.SourceRowNumber,
                    issue.Field)));
            }
        }

        if (issues.Count > 0)
        {
            throw new SirdInternationalUniversityCooperationImportException(issues);
        }

        return new SirdInternationalUniversityCooperationBusinessRulesResult(rows, universityKeyResolver.Mode);
    }



    private static int ParseYear(string rawValue, int rowNumber)
    {
        var normalized = rawValue.Replace("學年度", string.Empty, StringComparison.Ordinal).Trim();
        if (int.TryParse(normalized, NumberStyles.Integer, CultureInfo.InvariantCulture, out var value) && value >= 0)
        {
            return value;
        }

        throw new SirdInternationalUniversityCooperationImportException(
        [
            new("InvalidYear", $"Invalid year '{rawValue}'.", rowNumber, SirdInternationalUniversityCooperationField.Year.ToString()),
        ]);
    }

    private static string NormalizeUniversityId(string rawValue, int rowNumber)
    {
        var normalized = rawValue.Trim();
        if (string.IsNullOrWhiteSpace(normalized))
        {
            throw new SirdInternationalUniversityCooperationImportException(
            [
                new("MissingUniversityId", "University id is required.", rowNumber, SirdInternationalUniversityCooperationField.UniversityId.ToString()),
            ]);
        }

        return UniversityCode.FromText(normalized);
    }

    private static string NormalizeRequiredText(
        string rawValue,
        int rowNumber,
        SirdInternationalUniversityCooperationField field)
    {
        var normalized = rawValue.Trim();
        if (!string.IsNullOrWhiteSpace(normalized))
        {
            return normalized;
        }

        throw new SirdInternationalUniversityCooperationImportException(
        [
            new("MissingCellValue", $"Missing required value for {field}.", rowNumber, field.ToString()),
        ]);
    }

    private static int ParseCount(
        string rawValue,
        int rowNumber,
        SirdInternationalUniversityCooperationField field)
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

        if (decimal.TryParse(
                normalized,
                NumberStyles.AllowThousands | NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint,
                CultureInfo.InvariantCulture,
                out var decimalValue) &&
            decimalValue >= 0 &&
            decimal.Truncate(decimalValue) <= int.MaxValue)
        {
            return decimal.ToInt32(decimal.Truncate(decimalValue));
        }

        throw new SirdInternationalUniversityCooperationImportException(
        [
            new("InvalidCount", $"Invalid count '{rawValue}'.", rowNumber, field.ToString()),
        ]);
    }

    private static string InferDataSource(string filePath)
    {
        var normalized = Path.GetFullPath(filePath).Trim();
        if (normalized.Contains("高教", StringComparison.OrdinalIgnoreCase) ||
            normalized.Contains("校庫", StringComparison.OrdinalIgnoreCase))
        {
            return "HEDB";
        }

        if (normalized.Contains("技職", StringComparison.OrdinalIgnoreCase) ||
            normalized.Contains("技專", StringComparison.OrdinalIgnoreCase))
        {
            return "TVEDB";
        }

        throw new SirdInternationalUniversityCooperationImportException(
        [
            new("UnsupportedDataSource", $"Cannot infer data source from '{filePath}'.", null, null),
        ]);
    }

    private static SirdInternationalUniversityCooperationRawRow ReadRawRow(
        SirdInternationalUniversityCooperationWorksheetRow row,
        IReadOnlyDictionary<SirdInternationalUniversityCooperationField, int> map)
        => new(
            row.RowNumber,
            GetRequired(row, map, SirdInternationalUniversityCooperationField.Year),
            GetRequired(row, map, SirdInternationalUniversityCooperationField.UniversityId),
            GetValue(row, map, SirdInternationalUniversityCooperationField.UniversityName),
            GetRequired(row, map, SirdInternationalUniversityCooperationField.NationId),
            GetValue(row, map, SirdInternationalUniversityCooperationField.NationName),
            GetRequired(row, map, SirdInternationalUniversityCooperationField.PartnerCount),
            GetRequired(row, map, SirdInternationalUniversityCooperationField.DualDegreeCount),
            GetRequired(row, map, SirdInternationalUniversityCooperationField.ExchangeProgrammeCount),
            GetRequired(row, map, SirdInternationalUniversityCooperationField.ExchangeProgrammeAmount));

    private static string GetRequired(
        SirdInternationalUniversityCooperationWorksheetRow row,
        IReadOnlyDictionary<SirdInternationalUniversityCooperationField, int> map,
        SirdInternationalUniversityCooperationField field)
    {
        var value = GetValue(row, map, field);
        if (!string.IsNullOrWhiteSpace(value))
        {
            return value;
        }

        throw new SirdInternationalUniversityCooperationImportException(
        [
            new("MissingCellValue", $"Missing required value for {field}.", row.RowNumber, field.ToString()),
        ]);
    }

    private static string GetValue(
        SirdInternationalUniversityCooperationWorksheetRow row,
        IReadOnlyDictionary<SirdInternationalUniversityCooperationField, int> map,
        SirdInternationalUniversityCooperationField field)
        => map.TryGetValue(field, out var index) && index < row.Cells.Count
            ? row.Cells[index].Trim()
            : string.Empty;

    ErrorCollection<SirdInternationalUniversityCooperationBusinessRulesResult> IStage<SirdInternationalUniversityCooperationValidatedSourceWorkbook, ErrorCollection<SirdInternationalUniversityCooperationBusinessRulesResult>>.Execute(SirdInternationalUniversityCooperationValidatedSourceWorkbook input)
        => SirdInternationalUniversityCooperationSeedStageExecution.Execute(
            "ApplyBusinessRules",
            Execute,
            input,
            RequiredContext(),
            static source => source.Source.Rows.Count,
            static output => output.Rows.Count);

    private SirdInternationalUniversityCooperationSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("ShapeTarget")]
public sealed class SirdInternationalUniversityCooperationShapeTargetStage(SirdInternationalUniversityCooperationSeedPipelineContext? context = null)
    : IShapeTargetStage<SirdInternationalUniversityCooperationBusinessRulesResult, SirdInternationalUniversityCooperationBatch>
{
    public SirdInternationalUniversityCooperationBatch Execute(SirdInternationalUniversityCooperationBusinessRulesResult input)
    {
        var rows = input.Rows.SelectMany(static row => new[]
        {
            CreateTargetRow(row, "Partner", row.PartnerCount),
            CreateTargetRow(row, "DualDegree", row.DualDegreeCount),
            CreateTargetRow(row, "ExchangeProgrammeCount", row.ExchangeProgrammeCount),
            CreateTargetRow(row, "ExchangeProgrammeAmount", row.ExchangeProgrammeAmount),
        }).ToArray();
        return new(rows, input.UniversityResolutionMode);
    }

    private static SirdInternationalUniversityCooperationRow CreateTargetRow(SirdInternationalUniversityCooperationRuledRow row, string itemType, int count)
        => new(row.SourceRowNumber, row.Year, row.DataSource, row.UniversityId, row.UniversityKey, row.NationId, itemType, count);

    ErrorCollection<SirdInternationalUniversityCooperationBatch> IStage<SirdInternationalUniversityCooperationBusinessRulesResult, ErrorCollection<SirdInternationalUniversityCooperationBatch>>.Execute(SirdInternationalUniversityCooperationBusinessRulesResult input)
        => SirdInternationalUniversityCooperationSeedStageExecution.Execute(
            "ShapeTarget",
            Execute,
            input,
            RequiredContext(),
            static source => source.Rows.Count,
            static output => output.Rows.Count);

    private SirdInternationalUniversityCooperationSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("PrepareWrite")]
public sealed class SirdInternationalUniversityCooperationPrepareWriteStage(SirdInternationalUniversityCooperationSeedPipelineContext? context = null)
    : IPrepareWriteStage<SirdInternationalUniversityCooperationBatch, SirdInternationalUniversityCooperationWritePlan>
{
    private const string TableName = "SIRD_INTERNATIONAL_UNIVERSITY_COOPERATION";

    public SirdInternationalUniversityCooperationWritePlan Execute(SirdInternationalUniversityCooperationPrepareWriteInput input)
    {
        var rows = input.Batch.Rows.Select((row, index) => new SirdInternationalUniversityCooperationWritePlanRow(
            RptSeq: index,
            TemporaryCooperationKey: $"DRYRUN-SIRD-INTL-COOP-{index + 1:000000}",
            CooperationSerialKey: 1,
            Year: row.Year,
            DataSource: row.DataSource,
            UniversityKey: row.UniversityKey,
            NationId: row.NationId,
            Count: row.Count,
            HaveData: "Y",
            Active: "N",
            TransactionUserKey: "Robot",
            TransactionUserSerialKey: 1,
            ItemType: row.ItemType)).ToArray();

        return new SirdInternationalUniversityCooperationWritePlan(
            TableName,
            input.DryRun,
            input.Batch.UniversityResolutionMode,
            rows);
    }

    ErrorCollection<SirdInternationalUniversityCooperationWritePlan> IStage<SirdInternationalUniversityCooperationBatch, ErrorCollection<SirdInternationalUniversityCooperationWritePlan>>.Execute(SirdInternationalUniversityCooperationBatch input)
    {
        var pipelineContext = RequiredContext();
        return SirdInternationalUniversityCooperationSeedStageExecution.Execute(
            "PrepareWrite",
            Execute,
            new SirdInternationalUniversityCooperationPrepareWriteInput(input, pipelineContext.Request.Target == SirdInternationalUniversityCooperationPersistenceTarget.Json),
            pipelineContext,
            static source => source.Batch.Rows.Count,
            static output => output.Rows.Count);
    }

    private SirdInternationalUniversityCooperationSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("Commit", StageBoundary.Effect)]
public sealed class SirdInternationalUniversityCooperationCommitStage(
    ISirdInternationalUniversityCooperationPersistence persistence,
    SirdInternationalUniversityCooperationSeedPipelineContext? context = null)
    : ICommitStage<SirdInternationalUniversityCooperationWritePlan, SirdInternationalUniversityCooperationCommitResult>
{
    public SirdInternationalUniversityCooperationCommitResult Execute(SirdInternationalUniversityCooperationCommitInput input)
        => new(persistence.Commit(input.WritePlan, input.Request), input.WritePlan);

    ErrorCollection<SirdInternationalUniversityCooperationCommitResult> IStage<SirdInternationalUniversityCooperationWritePlan, ErrorCollection<SirdInternationalUniversityCooperationCommitResult>>.Execute(SirdInternationalUniversityCooperationWritePlan input)
    {
        var pipelineContext = RequiredContext();
        return SirdInternationalUniversityCooperationSeedStageExecution.Execute(
            "Commit",
            Execute,
            new SirdInternationalUniversityCooperationCommitInput(input, pipelineContext.Request),
            pipelineContext,
            static source => source.WritePlan.Rows.Count,
            static output => output.WritePlan.Rows.Count);
    }

    private SirdInternationalUniversityCooperationSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("ProjectResult")]
public sealed class SirdInternationalUniversityCooperationProjectResultStage(SirdInternationalUniversityCooperationSeedPipelineContext? context = null)
    : IProjectResultStage<SirdInternationalUniversityCooperationCommitResult, SirdInternationalUniversityCooperationImportOutcome>
{
    public SirdInternationalUniversityCooperationImportOutcome Execute(SirdInternationalUniversityCooperationProjectResultInput input)
        => Project(input);

    private static SirdInternationalUniversityCooperationImportOutcome Project(SirdInternationalUniversityCooperationProjectResultInput input)
        => new(
            Success: true,
            TableName: input.CommitResult.WritePlan.TableName,
            SourceRowCount: input.SourceRowCount,
            PreparedRowCount: input.CommitResult.Persistence.PreparedRowCount,
            StageTraces: input.StageTraces,
            Issues: [],
            Persistence: input.CommitResult.Persistence);

    SirdInternationalUniversityCooperationImportOutcome IStage<SirdInternationalUniversityCooperationCommitResult, SirdInternationalUniversityCooperationImportOutcome>.Execute(SirdInternationalUniversityCooperationCommitResult input)
    {
        var pipelineContext = RequiredContext();
        var outcome = Project(new SirdInternationalUniversityCooperationProjectResultInput(
            pipelineContext.SourceRowCount,
            pipelineContext.SnapshotStageTraces(),
            input));
        pipelineContext.RecordSuccess("ProjectResult", input.WritePlan.Rows.Count, outcome.PreparedRowCount);
        return outcome with { StageTraces = pipelineContext.SnapshotStageTraces() };
    }

    private SirdInternationalUniversityCooperationSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

public sealed record SirdInternationalUniversityCooperationBusinessRulesResult(
    IReadOnlyList<SirdInternationalUniversityCooperationRuledRow> Rows,
    string UniversityResolutionMode);

public sealed record SirdInternationalUniversityCooperationPrepareWriteInput(
    SirdInternationalUniversityCooperationBatch Batch,
    bool DryRun);

public sealed record SirdInternationalUniversityCooperationProjectResultInput(
    int SourceRowCount,
    IReadOnlyList<SirdInternationalUniversityCooperationStageTrace> StageTraces,
    SirdInternationalUniversityCooperationCommitResult CommitResult);
