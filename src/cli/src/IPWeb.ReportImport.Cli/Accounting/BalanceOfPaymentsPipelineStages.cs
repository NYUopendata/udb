using Infrastructure.Contract.Pipeline;
using Infrastructure.Seed.DataPipeline;
using Infrastructure.Seed.Errors.ServiceErrors;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.Governance;

namespace IPWeb.ReportImport.Cli.Accounting;

[Stage("ReadSource", StageBoundary.Effect)]
public sealed class BalanceOfPaymentsReadSourceStage(OpenXmlWorksheetReader reader, AccountingSeedPipelineContext? context = null)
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
public sealed class BalanceOfPaymentsValidateStage(AccountingSeedPipelineContext? context = null)
    : IValidateStage<SourceWorkbook, BalanceOfPaymentsValidatedSourceWorkbook>
{
    public BalanceOfPaymentsValidatedSourceWorkbook Execute(SourceWorkbook input)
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

        return new BalanceOfPaymentsValidatedSourceWorkbook(input, BalanceOfPaymentsHeaderMapBuilder.Build(input.Headers));
    }

    ErrorCollection<BalanceOfPaymentsValidatedSourceWorkbook> IStage<SourceWorkbook, ErrorCollection<BalanceOfPaymentsValidatedSourceWorkbook>>.Execute(SourceWorkbook input)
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
public sealed class BalanceOfPaymentsApplyBusinessRulesStage(
    IUniversityKeyResolver universityKeyResolver,
    AccountingSeedPipelineContext? context = null)
    : IApplyBusinessRulesStage<BalanceOfPaymentsValidatedSourceWorkbook, BalanceOfPaymentsBusinessRulesResult>
{
    public BalanceOfPaymentsBusinessRulesResult Execute(BalanceOfPaymentsValidatedSourceWorkbook input)
    {
        var rows = new List<BalanceOfPaymentsRow>();
        var issues = new List<ValidationIssue>();
        var dataSource = BalanceOfPaymentsValueParser.InferDataSource(input.Source.FilePath);

        foreach (var row in input.Source.Rows)
        {
            try
            {
                var raw = ReadRawRow(row, input.HeaderMap);
                var universityId = BalanceOfPaymentsValueParser.NormalizeUniversityId(raw.UniversityId, raw.SourceRowNumber);
                var universityKey = universityKeyResolver.ResolveRequired(universityId, raw.SourceRowNumber);
                var year = BalanceOfPaymentsValueParser.ParseYear(raw.Year, raw.SourceRowNumber);

                rows.Add(new BalanceOfPaymentsRow(
                    raw.SourceRowNumber,
                    year,
                    dataSource,
                    universityId,
                    universityKey,
                    BalanceOfPaymentsValueParser.ParseAmount(raw.Income, raw.SourceRowNumber, BalanceOfPaymentsField.Income),
                    BalanceOfPaymentsValueParser.ParseAmount(raw.Expenditure, raw.SourceRowNumber, BalanceOfPaymentsField.Expenditure),
                    BalanceOfPaymentsValueParser.ParseAmount(raw.SurplusOrDeficit, raw.SourceRowNumber, BalanceOfPaymentsField.SurplusOrDeficit),
                    BalanceOfPaymentsValueParser.ParseAmount(raw.AccumulatedProfitAndLoss, raw.SourceRowNumber, BalanceOfPaymentsField.AccumulatedProfitAndLoss)));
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

        return new BalanceOfPaymentsBusinessRulesResult(rows, universityKeyResolver.Mode);
    }

    private static BalanceOfPaymentsRawRow ReadRawRow(
        WorksheetRow row,
        IReadOnlyDictionary<BalanceOfPaymentsField, int> map)
        => new(
            row.RowNumber,
            GetRequired(row, map, BalanceOfPaymentsField.Year),
            GetOptional(row, map, BalanceOfPaymentsField.EstablishmentType),
            GetOptional(row, map, BalanceOfPaymentsField.SchoolCategory),
            GetRequired(row, map, BalanceOfPaymentsField.UniversityId),
            GetOptional(row, map, BalanceOfPaymentsField.UniversityName),
            GetRequired(row, map, BalanceOfPaymentsField.Income),
            GetRequired(row, map, BalanceOfPaymentsField.Expenditure),
            GetRequired(row, map, BalanceOfPaymentsField.SurplusOrDeficit),
            GetRequired(row, map, BalanceOfPaymentsField.AccumulatedProfitAndLoss));

    private static string GetRequired(WorksheetRow row, IReadOnlyDictionary<BalanceOfPaymentsField, int> map, BalanceOfPaymentsField field)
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

    private static string? GetOptional(WorksheetRow row, IReadOnlyDictionary<BalanceOfPaymentsField, int> map, BalanceOfPaymentsField field)
        => map.TryGetValue(field, out var index) && index < row.Cells.Count ? row.Cells[index].Trim() : null;

    ErrorCollection<BalanceOfPaymentsBusinessRulesResult> IStage<BalanceOfPaymentsValidatedSourceWorkbook, ErrorCollection<BalanceOfPaymentsBusinessRulesResult>>.Execute(BalanceOfPaymentsValidatedSourceWorkbook input)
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
public sealed class BalanceOfPaymentsShapeTargetStage(AccountingSeedPipelineContext? context = null)
    : IShapeTargetStage<BalanceOfPaymentsBusinessRulesResult, ShapedBalanceOfPaymentsBatch>
{
    public ShapedBalanceOfPaymentsBatch Execute(BalanceOfPaymentsBusinessRulesResult input)
        => new(new BalanceOfPaymentsBatch(input.Rows), input.UniversityResolutionMode);

    ErrorCollection<ShapedBalanceOfPaymentsBatch> IStage<BalanceOfPaymentsBusinessRulesResult, ErrorCollection<ShapedBalanceOfPaymentsBatch>>.Execute(BalanceOfPaymentsBusinessRulesResult input)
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
public sealed class BalanceOfPaymentsPrepareWriteStage(AccountingSeedPipelineContext? context = null)
    : IPrepareWriteStage<ShapedBalanceOfPaymentsBatch, BalanceOfPaymentsWritePlan>
{
    public BalanceOfPaymentsWritePlan Execute(BalanceOfPaymentsPrepareWriteInput input)
    {
        var rows = input.ShapedBatch.Batch.Rows.Select((row, index) => new BalanceOfPaymentsWritePlanRow(
            RptSeq: index,
            TemporaryBalancePaymentsKey: $"DRYRUN-BALANCE-OF-PAYMENTS-{index + 1:000000}",
            BalancePaymentsSerialKey: 1,
            Year: row.Year,
            DataSource: row.DataSource,
            UniversityKey: row.UniversityKey,
            Income: row.Income,
            Expenditure: row.Expenditure,
            SurplusOrDeficit: row.SurplusOrDeficit,
            HaveData: "Y",
            Active: "N",
            TransactionUserKey: "Robot",
            TransactionUserSerialKey: 1,
            AccumulatedProfitAndLoss: row.AccumulatedProfitAndLoss)).ToArray();

        return new BalanceOfPaymentsWritePlan(
            "ACCOUNTING_BALANCE_OF_PAYMENTS",
            input.DryRun,
            input.ShapedBatch.UniversityResolutionMode,
            rows);
    }

    ErrorCollection<BalanceOfPaymentsWritePlan> IStage<ShapedBalanceOfPaymentsBatch, ErrorCollection<BalanceOfPaymentsWritePlan>>.Execute(ShapedBalanceOfPaymentsBatch input)
    {
        var pipelineContext = RequiredContext();
        return AccountingSeedStageExecution.Execute(
            "PrepareWrite",
            Execute,
            new BalanceOfPaymentsPrepareWriteInput(input, pipelineContext.Request.Target == ReportPersistenceTarget.Json),
            pipelineContext,
            static source => source.ShapedBatch.Batch.Rows.Count,
            static output => output.Rows.Count);
    }

    private AccountingSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("Commit", StageBoundary.Effect)]
public sealed class BalanceOfPaymentsCommitStage(IBalanceOfPaymentsPersistence persistence, AccountingSeedPipelineContext? context = null)
    : ICommitStage<BalanceOfPaymentsWritePlan, BalanceOfPaymentsCommitResult>
{
    public BalanceOfPaymentsCommitResult Execute(BalanceOfPaymentsCommitInput input)
        => new(persistence.Commit(input.WritePlan, input.Request), input.WritePlan);

    ErrorCollection<BalanceOfPaymentsCommitResult> IStage<BalanceOfPaymentsWritePlan, ErrorCollection<BalanceOfPaymentsCommitResult>>.Execute(BalanceOfPaymentsWritePlan input)
    {
        var pipelineContext = RequiredContext();
        return AccountingSeedStageExecution.Execute(
            "Commit",
            Execute,
            new BalanceOfPaymentsCommitInput(input, pipelineContext.Request),
            pipelineContext,
            static source => source.WritePlan.Rows.Count,
            static output => output.WritePlan.Rows.Count);
    }

    private AccountingSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("ProjectResult")]
public sealed class BalanceOfPaymentsProjectResultStage(AccountingSeedPipelineContext? context = null)
    : IProjectResultStage<BalanceOfPaymentsCommitResult, BalanceOfPaymentsImportOutcome>
{
    public BalanceOfPaymentsImportOutcome Execute(BalanceOfPaymentsProjectResultInput input)
        => Project(input);

    private static BalanceOfPaymentsImportOutcome Project(BalanceOfPaymentsProjectResultInput input)
        => new(
            Success: true,
            TableName: input.CommitResult.WritePlan.TableName,
            SourceRowCount: input.SourceRowCount,
            PreparedRowCount: input.CommitResult.Persistence.PreparedRowCount,
            StageTraces: input.StageTraces,
            Issues: [],
            Persistence: input.CommitResult.Persistence);

    BalanceOfPaymentsImportOutcome IStage<BalanceOfPaymentsCommitResult, BalanceOfPaymentsImportOutcome>.Execute(BalanceOfPaymentsCommitResult input)
    {
        var pipelineContext = RequiredContext();
        var outcome = Project(new BalanceOfPaymentsProjectResultInput(
            pipelineContext.SourceRowCount,
            pipelineContext.SnapshotStageTraces(),
            input));
        pipelineContext.RecordSuccess("ProjectResult", input.WritePlan.Rows.Count, outcome.PreparedRowCount);
        return outcome with { StageTraces = pipelineContext.SnapshotStageTraces() };
    }

    private AccountingSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

public sealed record BalanceOfPaymentsBusinessRulesResult(IReadOnlyList<BalanceOfPaymentsRow> Rows, string UniversityResolutionMode);

public sealed record ShapedBalanceOfPaymentsBatch(BalanceOfPaymentsBatch Batch, string UniversityResolutionMode);

public sealed record BalanceOfPaymentsPrepareWriteInput(ShapedBalanceOfPaymentsBatch ShapedBatch, bool DryRun);

public sealed record BalanceOfPaymentsProjectResultInput(int SourceRowCount, IReadOnlyList<StageTrace> StageTraces, BalanceOfPaymentsCommitResult CommitResult);
