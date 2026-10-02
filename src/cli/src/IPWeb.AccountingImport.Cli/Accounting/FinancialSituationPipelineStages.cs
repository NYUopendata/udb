using Infrastructure.Contract.Pipeline;
using Infrastructure.Seed.DataPipeline;
using Infrastructure.Seed.Errors.ServiceErrors;
using System.Text.RegularExpressions;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.Governance;

namespace IPWeb.AccountingImport.Cli.Accounting;

[Stage("ReadSource", StageBoundary.Effect)]
public sealed class FinancialSituationReadSourceStage(OpenXmlWorksheetReader reader, AccountingSeedPipelineContext? context = null)
    : IReadSourceStage<ImportRequest, SourceWorkbook>
{
    public SourceWorkbook Execute(ImportRequest input) => reader.Read(input);

    ErrorCollection<SourceWorkbook> IStage<ImportRequest, ErrorCollection<SourceWorkbook>>.Execute(ImportRequest input)
    {
        var pipelineContext = RequiredContext();
        return AccountingSeedStageExecution.Execute(
            "ReadSource",
            Execute,
            input,
            pipelineContext,
            static _ => 1,
            static output => output.Rows.Count,
            output => pipelineContext.SetSourceRowCount(output.Rows.Count));
    }

    private AccountingSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("Validate")]
public sealed class FinancialSituationValidateStage(AccountingSeedPipelineContext? context = null)
    : IValidateStage<SourceWorkbook, FinancialSituationValidatedSourceWorkbook>
{
    public FinancialSituationValidatedSourceWorkbook Execute(SourceWorkbook input)
    {
        var issues = new List<ValidationIssue>();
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
            throw new AccountingImportException(issues);
        }

        var (headerMap, sourceProfile) = FinancialSituationHeaderMapBuilder.Build(input.Headers);
        return new FinancialSituationValidatedSourceWorkbook(input, headerMap, sourceProfile);
    }

    ErrorCollection<FinancialSituationValidatedSourceWorkbook> IStage<SourceWorkbook, ErrorCollection<FinancialSituationValidatedSourceWorkbook>>.Execute(SourceWorkbook input)
        => AccountingSeedStageExecution.Execute(
            "Validate",
            Execute,
            input,
            RequiredContext(),
            static source => source.Rows.Count,
            static output => output.Source.Rows.Count);

    private AccountingSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("ApplyBusinessRules", StageBoundary.Effect)]
public sealed class FinancialSituationApplyBusinessRulesStage(
    IUniversityKeyResolver universityKeyResolver,
    AccountingSeedPipelineContext? context = null)
    : IApplyBusinessRulesStage<FinancialSituationValidatedSourceWorkbook, FinancialSituationBusinessRulesResult>
{
    private static readonly SituationExpansionSpec[] ExpansionOrder =
    [
        new(FinancialSituationField.NoneCount, "NONE", false),
        new(FinancialSituationField.ImproveCount, "IMPROVE", false),
        new(FinancialSituationField.ReviseCount, "REVISE", false),
        new(FinancialSituationField.RecoverCount, "RECOVER", false),
        new(FinancialSituationField.InquiryCount, "INQUIRY", false),
        new(FinancialSituationField.OtherCount, "OTHER", false),
        new(FinancialSituationField.TraceFactor, "TRACE", true),
    ];

    private static readonly PrivateCpaTrackingSpec[] PrivateCpaTrackingSpecs =
    [
        new("IMPROVE", new(@"建議改進事項[：:︰]?\s*(\d+)件", RegexOptions.Compiled)),
        new("REVISE", new(@"更正事項[：:︰]?\s*(\d+)件", RegexOptions.Compiled)),
        new("RECOVER", new(@"收回事項[：:︰]?\s*(\d+)件", RegexOptions.Compiled)),
        new("INQUIRY", new(@"查明事項[：:︰]?\s*(\d+)件", RegexOptions.Compiled)),
        new("OTHER", new(@"其他事項[：:︰]?\s*(\d+)件", RegexOptions.Compiled)),
    ];

    public FinancialSituationBusinessRulesResult Execute(FinancialSituationValidatedSourceWorkbook input)
        => input.SourceProfile switch
        {
            FinancialSituationSourceProfile.PrivateCpaAudit => ApplyPrivateCpaAuditRules(input),
            _ => ApplyPublicFinancialSituationRules(input),
        };

    private FinancialSituationBusinessRulesResult ApplyPublicFinancialSituationRules(FinancialSituationValidatedSourceWorkbook input)
    {
        var rows = new List<FinancialSituationRow>();
        var issues = new List<ValidationIssue>();
        var dataSource = FinancialSituationValueParser.InferDataSource(input.Source.FilePath);

        foreach (var row in input.Source.Rows)
        {
            try
            {
                var raw = ReadRawRow(row, input.HeaderMap);
                var universityId = FinancialSituationValueParser.NormalizeUniversityId(raw.UniversityId, raw.SourceRowNumber);
                var universityKey = universityKeyResolver.Resolve(universityId, raw.SourceRowNumber);
                var year = FinancialSituationValueParser.ParseYear(raw.Year, raw.SourceRowNumber);
                // "本部持續追蹤改善結果說明" IS the RESULT (school-level); "結果" column takes priority if present
                var traceResult = FinancialSituationValueParser.NormalizeOptionalText(raw.TraceFactor);
                var result = FinancialSituationValueParser.NormalizeOptionalText(raw.Result) ?? traceResult;
                var comment = FinancialSituationValueParser.NormalizeOptionalText(raw.Comment);

                foreach (var spec in ExpansionOrder)
                {
                    if (spec.IsTrace)
                    {
                        if (traceResult is null)
                        {
                            continue;
                        }

                        rows.Add(new FinancialSituationRow(
                            raw.SourceRowNumber,
                            year,
                            dataSource,
                            universityId,
                            universityKey,
                            raw.AuditRange,
                            spec.Situation,
                            null,   // FACTOR = audit item (not in new Excel format)
                            0,
                            result, // RESULT = 本部持續追蹤改善結果說明 (school-level)
                            comment));
                        continue;
                    }

                    var rawCount = GetOptional(raw, spec.Field);
                    if (string.IsNullOrWhiteSpace(rawCount))
                    {
                        continue;
                    }

                    rows.Add(new FinancialSituationRow(
                        raw.SourceRowNumber,
                        year,
                        dataSource,
                        universityId,
                        universityKey,
                        raw.AuditRange,
                        spec.Situation,
                        null,
                        FinancialSituationValueParser.ParseCount(rawCount, raw.SourceRowNumber, spec.Field),
                        result,
                        comment));
                }
            }
            catch (AccountingImportException ex)
            {
                issues.AddRange(ex.Issues);
            }
        }

        if (issues.Count > 0)
        {
            throw new AccountingImportException(issues);
        }

        return new FinancialSituationBusinessRulesResult(rows, universityKeyResolver.Mode);
    }

    private FinancialSituationBusinessRulesResult ApplyPrivateCpaAuditRules(FinancialSituationValidatedSourceWorkbook input)
    {
        var rows = new List<FinancialSituationRow>();
        var issues = new List<ValidationIssue>();
        var dataSource = FinancialSituationValueParser.InferDataSource(input.Source.FilePath);

        foreach (var row in input.Source.Rows)
        {
            try
            {
                var sourceRowNumber = row.RowNumber;
                var universityId = FinancialSituationValueParser.NormalizeUniversityId(
                    GetRequired(row, input.HeaderMap, FinancialSituationField.UniversityId),
                    sourceRowNumber);
                var universityKey = universityKeyResolver.Resolve(universityId, sourceRowNumber);
                var year = FinancialSituationValueParser.ParseYear(
                    GetRequired(row, input.HeaderMap, FinancialSituationField.Year),
                    sourceRowNumber);
                var auditRange = GetRequired(row, input.HeaderMap, FinancialSituationField.AuditRange);
                var noneMarker = FinancialSituationValueParser.NormalizeOptionalText(
                    GetOptional(row, input.HeaderMap, FinancialSituationField.NoneCount));
                var trackingDetail = FinancialSituationValueParser.NormalizeOptionalText(
                    GetOptional(row, input.HeaderMap, FinancialSituationField.TrackingDetail));
                var totalCount = ParseOptionalCount(
                    GetOptional(row, input.HeaderMap, FinancialSituationField.TrackingTotalCount),
                    sourceRowNumber,
                    FinancialSituationField.TrackingTotalCount);
                var result = FinancialSituationValueParser.NormalizeOptionalText(
                    GetOptional(row, input.HeaderMap, FinancialSituationField.Result));
                var comment = FinancialSituationValueParser.NormalizeOptionalText(
                    GetOptional(row, input.HeaderMap, FinancialSituationField.Comment));

                rows.Add(new FinancialSituationRow(
                    sourceRowNumber,
                    year,
                    dataSource,
                    universityId,
                    universityKey,
                    auditRange,
                    "NONE",
                    null,
                    string.Equals(noneMarker, "V", StringComparison.OrdinalIgnoreCase) ? 1 : 0,
                    result,
                    comment));

                if (totalCount > 0)
                {
                    var parsedCounts = ParsePrivateCpaTrackingCounts(trackingDetail);
                    var parsedTotal = parsedCounts.Values.Sum();
                    if (parsedTotal == totalCount)
                    {
                        rows.AddRange(parsedCounts
                            .Where(pair => pair.Value > 0)
                            .Select(pair => new FinancialSituationRow(
                                sourceRowNumber,
                                year,
                                dataSource,
                                universityId,
                                universityKey,
                                auditRange,
                                pair.Key,
                                null,
                                pair.Value,
                                result,
                                comment)));
                    }
                    else if (parsedTotal == 0)
                    {
                        rows.Add(new FinancialSituationRow(
                            sourceRowNumber,
                            year,
                            dataSource,
                            universityId,
                            universityKey,
                            auditRange,
                            "IMPROVE",
                            null,
                            totalCount,
                            result,
                            comment));
                    }
                    else
                    {
                        issues.Add(new(
                            "PrivateCpaAuditCountMismatch",
                            $"Private CPA tracking detail count total {parsedTotal} does not match source total {totalCount}.",
                            sourceRowNumber,
                            FinancialSituationField.TrackingTotalCount.ToString()));
                    }
                }

                if (trackingDetail is not null)
                {
                    rows.Add(new FinancialSituationRow(
                        sourceRowNumber,
                        year,
                        dataSource,
                        universityId,
                        universityKey,
                        auditRange,
                        "TRACE",
                        trackingDetail,
                        0,
                        result,
                        comment));
                }
            }
            catch (AccountingImportException ex)
            {
                issues.AddRange(ex.Issues);
            }
        }

        if (issues.Count > 0)
        {
            throw new AccountingImportException(issues);
        }

        return new FinancialSituationBusinessRulesResult(rows, universityKeyResolver.Mode);
    }

    private static FinancialSituationRawRow ReadRawRow(
        WorksheetRow row,
        IReadOnlyDictionary<FinancialSituationField, int> map)
        => new(
            row.RowNumber,
            GetRequired(row, map, FinancialSituationField.Year),
            GetOptional(row, map, FinancialSituationField.EstablishmentType),
            GetOptional(row, map, FinancialSituationField.SchoolCategory),
            GetRequired(row, map, FinancialSituationField.UniversityId),
            GetOptional(row, map, FinancialSituationField.UniversityName),
            GetRequired(row, map, FinancialSituationField.AuditRange),
            GetOptional(row, map, FinancialSituationField.NoneCount),
            GetOptional(row, map, FinancialSituationField.ImproveCount),
            GetOptional(row, map, FinancialSituationField.ReviseCount),
            GetOptional(row, map, FinancialSituationField.RecoverCount),
            GetOptional(row, map, FinancialSituationField.InquiryCount),
            GetOptional(row, map, FinancialSituationField.OtherCount),
            GetOptional(row, map, FinancialSituationField.TraceFactor),
            GetOptional(row, map, FinancialSituationField.Result),
            GetOptional(row, map, FinancialSituationField.Comment));

    private static string GetRequired(WorksheetRow row, IReadOnlyDictionary<FinancialSituationField, int> map, FinancialSituationField field)
    {
        var value = GetOptional(row, map, field);
        if (!string.IsNullOrWhiteSpace(value))
        {
            return value;
        }

        throw new AccountingImportException(
        [
            new("MissingCellValue", $"Missing required value for {field}.", row.RowNumber, field.ToString()),
        ]);
    }

    private static string? GetOptional(WorksheetRow row, IReadOnlyDictionary<FinancialSituationField, int> map, FinancialSituationField field)
        => map.TryGetValue(field, out var index) && index < row.Cells.Count ? row.Cells[index].Trim() : null;

    private static string? GetOptional(FinancialSituationRawRow row, FinancialSituationField field)
        => field switch
        {
            FinancialSituationField.NoneCount => row.NoneCount,
            FinancialSituationField.ImproveCount => row.ImproveCount,
            FinancialSituationField.ReviseCount => row.ReviseCount,
            FinancialSituationField.RecoverCount => row.RecoverCount,
            FinancialSituationField.InquiryCount => row.InquiryCount,
            FinancialSituationField.OtherCount => row.OtherCount,
            FinancialSituationField.TraceFactor => row.TraceFactor,
            _ => null,
        };

    private static int ParseOptionalCount(string? rawValue, int rowNumber, FinancialSituationField field)
        => string.IsNullOrWhiteSpace(rawValue) ? 0 : FinancialSituationValueParser.ParseCount(rawValue, rowNumber, field);

    private static Dictionary<string, int> ParsePrivateCpaTrackingCounts(string? trackingDetail)
    {
        var result = PrivateCpaTrackingSpecs.ToDictionary(static spec => spec.Situation, static _ => 0, StringComparer.Ordinal);
        if (string.IsNullOrWhiteSpace(trackingDetail))
        {
            return result;
        }

        foreach (var spec in PrivateCpaTrackingSpecs)
        {
            result[spec.Situation] = spec.Pattern.Matches(trackingDetail).Sum(static match => int.Parse(match.Groups[1].Value));
        }

        return result;
    }

    private sealed record SituationExpansionSpec(FinancialSituationField Field, string Situation, bool IsTrace);

    private sealed record PrivateCpaTrackingSpec(string Situation, Regex Pattern);

    ErrorCollection<FinancialSituationBusinessRulesResult> IStage<FinancialSituationValidatedSourceWorkbook, ErrorCollection<FinancialSituationBusinessRulesResult>>.Execute(FinancialSituationValidatedSourceWorkbook input)
        => AccountingSeedStageExecution.Execute(
            "ApplyBusinessRules",
            Execute,
            input,
            RequiredContext(),
            static source => source.Source.Rows.Count,
            static output => output.Rows.Count);

    private AccountingSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("ShapeTarget")]
public sealed class FinancialSituationShapeTargetStage(AccountingSeedPipelineContext? context = null)
    : IShapeTargetStage<FinancialSituationBusinessRulesResult, ShapedFinancialSituationBatch>
{
    public ShapedFinancialSituationBatch Execute(FinancialSituationBusinessRulesResult input)
        => new(new FinancialSituationBatch(input.Rows), input.UniversityResolutionMode);

    ErrorCollection<ShapedFinancialSituationBatch> IStage<FinancialSituationBusinessRulesResult, ErrorCollection<ShapedFinancialSituationBatch>>.Execute(FinancialSituationBusinessRulesResult input)
        => AccountingSeedStageExecution.Execute(
            "ShapeTarget",
            Execute,
            input,
            RequiredContext(),
            static source => source.Rows.Count,
            static output => output.Batch.Rows.Count);

    private AccountingSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("PrepareWrite")]
public sealed class FinancialSituationPrepareWriteStage(AccountingSeedPipelineContext? context = null)
    : IPrepareWriteStage<ShapedFinancialSituationBatch, FinancialSituationWritePlan>
{
    public FinancialSituationWritePlan Execute(FinancialSituationPrepareWriteInput input)
    {
        var rows = input.ShapedBatch.Batch.Rows.Select((row, index) => new FinancialSituationWritePlanRow(
            RptSeq: index,
            TemporaryFinancialSituationKey: $"DRYRUN-FINANCIAL-SITUATION-{index + 1:000000}",
            FinancialSituationSerialKey: 1,
            Year: row.Year,
            DataSource: row.DataSource,
            UniversityKey: row.UniversityKey,
            AuditRange: row.AuditRange,
            Situation: row.Situation,
            Factor: row.Factor,
            Count: row.Count,
            Result: row.Result,
            Comment: row.Comment,
            HaveData: "Y",
            Active: "N",
            TransactionUserKey: "Robot",
            TransactionUserSerialKey: 1)).ToArray();

        return new FinancialSituationWritePlan(
            "ACCOUNTING_FINANCIAL_SITUATION",
            input.DryRun,
            input.ShapedBatch.UniversityResolutionMode,
            rows);
    }

    ErrorCollection<FinancialSituationWritePlan> IStage<ShapedFinancialSituationBatch, ErrorCollection<FinancialSituationWritePlan>>.Execute(ShapedFinancialSituationBatch input)
    {
        var pipelineContext = RequiredContext();
        return AccountingSeedStageExecution.Execute(
            "PrepareWrite",
            Execute,
            new FinancialSituationPrepareWriteInput(input, pipelineContext.Request.Target == ReportPersistenceTarget.Json),
            pipelineContext,
            static source => source.ShapedBatch.Batch.Rows.Count,
            static output => output.Rows.Count);
    }

    private AccountingSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("Commit", StageBoundary.Effect)]
public sealed class FinancialSituationCommitStage(IFinancialSituationPersistence persistence, AccountingSeedPipelineContext? context = null)
    : ICommitStage<FinancialSituationWritePlan, FinancialSituationCommitResult>
{
    public FinancialSituationCommitResult Execute(FinancialSituationCommitInput input)
        => new(persistence.Commit(input.WritePlan, input.Request), input.WritePlan);

    ErrorCollection<FinancialSituationCommitResult> IStage<FinancialSituationWritePlan, ErrorCollection<FinancialSituationCommitResult>>.Execute(FinancialSituationWritePlan input)
    {
        var pipelineContext = RequiredContext();
        return AccountingSeedStageExecution.Execute(
            "Commit",
            Execute,
            new FinancialSituationCommitInput(input, pipelineContext.Request),
            pipelineContext,
            static source => source.WritePlan.Rows.Count,
            static output => output.WritePlan.Rows.Count);
    }

    private AccountingSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("ProjectResult")]
public sealed class FinancialSituationProjectResultStage(AccountingSeedPipelineContext? context = null)
    : IProjectResultStage<FinancialSituationCommitResult, FinancialSituationImportOutcome>
{
    public FinancialSituationImportOutcome Execute(FinancialSituationProjectResultInput input)
        => Project(input);

    private static FinancialSituationImportOutcome Project(FinancialSituationProjectResultInput input)
        => new(
            Success: true,
            TableName: input.CommitResult.WritePlan.TableName,
            SourceRowCount: input.SourceRowCount,
            PreparedRowCount: input.CommitResult.Persistence.PreparedRowCount,
            StageTraces: input.StageTraces,
            Issues: [],
            Persistence: input.CommitResult.Persistence);

    FinancialSituationImportOutcome IStage<FinancialSituationCommitResult, FinancialSituationImportOutcome>.Execute(FinancialSituationCommitResult input)
    {
        var pipelineContext = RequiredContext();
        var outcome = Project(new FinancialSituationProjectResultInput(
            pipelineContext.SourceRowCount,
            pipelineContext.SnapshotStageTraces(),
            input));
        pipelineContext.RecordSuccess("ProjectResult", input.WritePlan.Rows.Count, outcome.PreparedRowCount);
        return outcome with { StageTraces = pipelineContext.SnapshotStageTraces() };
    }

    private AccountingSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

public sealed record FinancialSituationBusinessRulesResult(IReadOnlyList<FinancialSituationRow> Rows, string UniversityResolutionMode);

public sealed record ShapedFinancialSituationBatch(FinancialSituationBatch Batch, string UniversityResolutionMode);

public sealed record FinancialSituationPrepareWriteInput(ShapedFinancialSituationBatch ShapedBatch, bool DryRun);

public sealed record FinancialSituationProjectResultInput(int SourceRowCount, IReadOnlyList<StageTrace> StageTraces, FinancialSituationCommitResult CommitResult);
