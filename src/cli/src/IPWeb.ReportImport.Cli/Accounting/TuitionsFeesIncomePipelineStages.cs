using Infrastructure.Contract.Pipeline;
using Infrastructure.Seed.DataPipeline;
using Infrastructure.Seed.Errors.ServiceErrors;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.Governance;

namespace IPWeb.ReportImport.Cli.Accounting;

[Stage("ReadSource", StageBoundary.Effect)]
public sealed class TuitionsFeesIncomeReadSourceStage(OpenXmlWorksheetReader reader, AccountingSeedPipelineContext? context = null)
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
public sealed class TuitionsFeesIncomeValidateStage(AccountingSeedPipelineContext? context = null)
    : IValidateStage<SourceWorkbook, TuitionsFeesIncomeValidatedSourceWorkbook>
{
    public TuitionsFeesIncomeValidatedSourceWorkbook Execute(SourceWorkbook input)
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

        return new TuitionsFeesIncomeValidatedSourceWorkbook(input, TuitionsFeesIncomeHeaderMapBuilder.Build(input.Headers));
    }

    ErrorCollection<TuitionsFeesIncomeValidatedSourceWorkbook> IStage<SourceWorkbook, ErrorCollection<TuitionsFeesIncomeValidatedSourceWorkbook>>.Execute(SourceWorkbook input)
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
public sealed class TuitionsFeesIncomeApplyBusinessRulesStage(
    IUniversityKeyResolver universityKeyResolver,
    AccountingSeedPipelineContext? context = null)
    : IApplyBusinessRulesStage<TuitionsFeesIncomeValidatedSourceWorkbook, TuitionsFeesIncomeBusinessRulesResult>
{
    public TuitionsFeesIncomeBusinessRulesResult Execute(TuitionsFeesIncomeValidatedSourceWorkbook input)
    {
        var rows = new List<TuitionsFeesIncomeRow>();
        var issues = new List<ValidationIssue>();
        var dataSource = TuitionsFeesIncomeValueParser.InferDataSource(input.Source.FilePath);
        var percentMultiplyBy100 = TuitionsFeesIncomeHeaderMapBuilder.ShouldMultiplyPercentBy100(input.Source.Headers, input.HeaderMap);

        foreach (var row in input.Source.Rows)
        {
            try
            {
                var raw = ReadRawRow(row, input.HeaderMap, percentMultiplyBy100);
                var universityId = TuitionsFeesIncomeValueParser.NormalizeUniversityId(raw.UniversityId, raw.SourceRowNumber);
                var yearType = TuitionsFeesIncomeValueParser.InferYearType(
                    raw.EstablishmentType,
                    input.Source.FilePath,
                    input.Source.Headers);

                rows.Add(new TuitionsFeesIncomeRow(
                    raw.SourceRowNumber,
                    TuitionsFeesIncomeValueParser.ParseYear(raw.Year, raw.SourceRowNumber),
                    yearType,
                    dataSource,
                    universityId,
                    universityKeyResolver.ResolveRequired(universityId, raw.SourceRowNumber),
                    raw.UniversityName,
                    TuitionsFeesIncomeValueParser.ParseAmount(raw.TuitionIncome, raw.SourceRowNumber, TuitionsFeesIncomeField.TuitionIncome),
                    TuitionsFeesIncomeValueParser.ParseAmount(raw.TotalIncome, raw.SourceRowNumber, TuitionsFeesIncomeField.TotalIncome),
                    TuitionsFeesIncomeValueParser.ParsePercent(raw.IncomePercent, raw.IncomePercentMultiplyBy100, raw.SourceRowNumber)));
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

        return new TuitionsFeesIncomeBusinessRulesResult(rows, universityKeyResolver.Mode);
    }

    private static TuitionsFeesIncomeRawRow ReadRawRow(
        WorksheetRow row,
        IReadOnlyDictionary<TuitionsFeesIncomeField, int> map,
        bool percentMultiplyBy100)
        => new(
            row.RowNumber,
            GetRequired(row, map, TuitionsFeesIncomeField.Year),
            GetOptional(row, map, TuitionsFeesIncomeField.EstablishmentType),
            GetOptional(row, map, TuitionsFeesIncomeField.SchoolCategory),
            GetRequired(row, map, TuitionsFeesIncomeField.UniversityId),
            GetOptional(row, map, TuitionsFeesIncomeField.UniversityName),
            GetRequired(row, map, TuitionsFeesIncomeField.TuitionIncome),
            GetRequired(row, map, TuitionsFeesIncomeField.TotalIncome),
            GetRequired(row, map, TuitionsFeesIncomeField.IncomePercent),
            percentMultiplyBy100);

    private static string GetRequired(WorksheetRow row, IReadOnlyDictionary<TuitionsFeesIncomeField, int> map, TuitionsFeesIncomeField field)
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

    private static string? GetOptional(WorksheetRow row, IReadOnlyDictionary<TuitionsFeesIncomeField, int> map, TuitionsFeesIncomeField field)
        => map.TryGetValue(field, out var index) && index < row.Cells.Count ? row.Cells[index].Trim() : null;

    ErrorCollection<TuitionsFeesIncomeBusinessRulesResult> IStage<TuitionsFeesIncomeValidatedSourceWorkbook, ErrorCollection<TuitionsFeesIncomeBusinessRulesResult>>.Execute(TuitionsFeesIncomeValidatedSourceWorkbook input)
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
public sealed class TuitionsFeesIncomeShapeTargetStage(AccountingSeedPipelineContext? context = null)
    : IShapeTargetStage<TuitionsFeesIncomeBusinessRulesResult, ShapedTuitionsFeesIncomeBatch>
{
    public ShapedTuitionsFeesIncomeBatch Execute(TuitionsFeesIncomeBusinessRulesResult input)
        => new(new TuitionsFeesIncomeBatch(input.Rows), input.UniversityResolutionMode);

    ErrorCollection<ShapedTuitionsFeesIncomeBatch> IStage<TuitionsFeesIncomeBusinessRulesResult, ErrorCollection<ShapedTuitionsFeesIncomeBatch>>.Execute(TuitionsFeesIncomeBusinessRulesResult input)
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
public sealed class TuitionsFeesIncomePrepareWriteStage(AccountingSeedPipelineContext? context = null)
    : IPrepareWriteStage<ShapedTuitionsFeesIncomeBatch, TuitionsFeesIncomeWritePlan>
{
    public TuitionsFeesIncomeWritePlan Execute(TuitionsFeesIncomePrepareWriteInput input)
    {
        var rows = input.ShapedBatch.Batch.Rows.Select((row, index) => new TuitionsFeesIncomeWritePlanRow(
            RptSeq: index,
            TemporaryIncomeKey: $"DRYRUN-INCOME-{index + 1:000000}",
            IncomeSerialKey: 1,
            Year: row.Year,
            YearType: row.YearType,
            DataSource: row.DataSource,
            UniversityKey: row.UniversityKey,
            TuitionIncome: row.TuitionIncome,
            TotalIncome: row.TotalIncome,
            IncomePercent: row.IncomePercent,
            HaveData: "Y",
            Active: "N",
            TransactionUserKey: "Robot",
            TransactionUserSerialKey: 1)).ToArray();

        return new TuitionsFeesIncomeWritePlan(
            "ACCOUNTING_TUITIONS_FEES_INCOME",
            input.DryRun,
            input.ShapedBatch.UniversityResolutionMode,
            rows);
    }

    ErrorCollection<TuitionsFeesIncomeWritePlan> IStage<ShapedTuitionsFeesIncomeBatch, ErrorCollection<TuitionsFeesIncomeWritePlan>>.Execute(ShapedTuitionsFeesIncomeBatch input)
    {
        var pipelineContext = RequiredContext();
        return AccountingSeedStageExecution.Execute(
            "PrepareWrite",
            Execute,
            new TuitionsFeesIncomePrepareWriteInput(input, pipelineContext.Request.Target == ReportPersistenceTarget.Json),
            pipelineContext,
            static source => source.ShapedBatch.Batch.Rows.Count,
            static output => output.Rows.Count);
    }

    private AccountingSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("Commit", StageBoundary.Effect)]
public sealed class TuitionsFeesIncomeCommitStage(ITuitionsFeesIncomePersistence persistence, AccountingSeedPipelineContext? context = null)
    : ICommitStage<TuitionsFeesIncomeWritePlan, TuitionsFeesIncomeCommitResult>
{
    public TuitionsFeesIncomeCommitResult Execute(TuitionsFeesIncomeCommitInput input)
        => new(persistence.Commit(input.WritePlan, input.Request), input.WritePlan);

    ErrorCollection<TuitionsFeesIncomeCommitResult> IStage<TuitionsFeesIncomeWritePlan, ErrorCollection<TuitionsFeesIncomeCommitResult>>.Execute(TuitionsFeesIncomeWritePlan input)
    {
        var pipelineContext = RequiredContext();
        return AccountingSeedStageExecution.Execute(
            "Commit",
            Execute,
            new TuitionsFeesIncomeCommitInput(input, pipelineContext.Request),
            pipelineContext,
            static source => source.WritePlan.Rows.Count,
            static output => output.WritePlan.Rows.Count);
    }

    private AccountingSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("ProjectResult")]
public sealed class TuitionsFeesIncomeProjectResultStage(AccountingSeedPipelineContext? context = null)
    : IProjectResultStage<TuitionsFeesIncomeCommitResult, TuitionsFeesIncomeImportOutcome>
{
    public TuitionsFeesIncomeImportOutcome Execute(TuitionsFeesIncomeProjectResultInput input)
        => Project(input);

    private static TuitionsFeesIncomeImportOutcome Project(TuitionsFeesIncomeProjectResultInput input)
        => new(
            Success: true,
            TableName: input.CommitResult.WritePlan.TableName,
            SourceRowCount: input.SourceRowCount,
            PreparedRowCount: input.CommitResult.Persistence.PreparedRowCount,
            StageTraces: input.StageTraces,
            Issues: [],
            Persistence: input.CommitResult.Persistence);

    TuitionsFeesIncomeImportOutcome IStage<TuitionsFeesIncomeCommitResult, TuitionsFeesIncomeImportOutcome>.Execute(TuitionsFeesIncomeCommitResult input)
    {
        var pipelineContext = RequiredContext();
        var outcome = Project(new TuitionsFeesIncomeProjectResultInput(
            pipelineContext.SourceRowCount,
            pipelineContext.SnapshotStageTraces(),
            input));
        pipelineContext.RecordSuccess("ProjectResult", input.WritePlan.Rows.Count, outcome.PreparedRowCount);
        return outcome with { StageTraces = pipelineContext.SnapshotStageTraces() };
    }

    private AccountingSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

public sealed record TuitionsFeesIncomeBusinessRulesResult(IReadOnlyList<TuitionsFeesIncomeRow> Rows, string UniversityResolutionMode);

public sealed record ShapedTuitionsFeesIncomeBatch(TuitionsFeesIncomeBatch Batch, string UniversityResolutionMode);

public sealed record TuitionsFeesIncomePrepareWriteInput(ShapedTuitionsFeesIncomeBatch ShapedBatch, bool DryRun);

public sealed record TuitionsFeesIncomeProjectResultInput(int SourceRowCount, IReadOnlyList<StageTrace> StageTraces, TuitionsFeesIncomeCommitResult CommitResult);
