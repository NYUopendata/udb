using Infrastructure.Contract.Pipeline;
using Infrastructure.Seed.DataPipeline;
using Infrastructure.Seed.Errors.ServiceErrors;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.Governance;

namespace IPWeb.ReportImport.Cli.Accounting;

[Stage("ReadSource", StageBoundary.Effect)]
public sealed class BalanceSheetReadSourceStage(OpenXmlWorksheetReader reader, AccountingSeedPipelineContext? context = null)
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
public sealed class BalanceSheetValidateStage(AccountingSeedPipelineContext? context = null)
    : IValidateStage<SourceWorkbook, BalanceSheetValidatedSourceWorkbook>
{
    public BalanceSheetValidatedSourceWorkbook Execute(SourceWorkbook input)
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

        return new BalanceSheetValidatedSourceWorkbook(input, BalanceSheetHeaderMapBuilder.Build(input.Headers));
    }

    ErrorCollection<BalanceSheetValidatedSourceWorkbook> IStage<SourceWorkbook, ErrorCollection<BalanceSheetValidatedSourceWorkbook>>.Execute(SourceWorkbook input)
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
public sealed class BalanceSheetApplyBusinessRulesStage(
    IUniversityKeyResolver universityKeyResolver,
    AccountingSeedPipelineContext? context = null)
    : IApplyBusinessRulesStage<BalanceSheetValidatedSourceWorkbook, BalanceSheetBusinessRulesResult>
{
    public BalanceSheetBusinessRulesResult Execute(BalanceSheetValidatedSourceWorkbook input)
    {
        var rows = new List<BalanceSheetRow>();
        var issues = new List<ValidationIssue>();
        var dataSource = BalanceSheetValueParser.InferDataSource(input.Source.FilePath);
        var percentMultiplyBy100 = BalanceSheetHeaderMapBuilder.ShouldMultiplyPercentBy100(input.Source.Headers, input.HeaderMap);

        foreach (var row in input.Source.Rows)
        {
            try
            {
                var raw = ReadRawRow(row, input.HeaderMap, percentMultiplyBy100);
                var universityId = BalanceSheetValueParser.NormalizeUniversityId(raw.UniversityId, raw.SourceRowNumber);
                var yearType = BalanceSheetValueParser.InferYearType(raw.EstablishmentType, input.Source.FilePath, input.Source.Headers);

                rows.Add(new BalanceSheetRow(
                    raw.SourceRowNumber,
                    BalanceSheetValueParser.ParseYear(raw.Year, raw.SourceRowNumber),
                    yearType,
                    dataSource,
                    universityId,
                    universityKeyResolver.ResolveRequired(universityId, raw.SourceRowNumber),
                    raw.UniversityName,
                    BalanceSheetValueParser.ParseAmount(raw.Liabilities, raw.SourceRowNumber, BalanceSheetField.Liabilities),
                    BalanceSheetValueParser.ParseAmount(raw.Assets, raw.SourceRowNumber, BalanceSheetField.Assets),
                    BalanceSheetValueParser.ParsePercent(raw.BalancePercent, raw.BalancePercentMultiplyBy100, raw.SourceRowNumber)));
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

        return new BalanceSheetBusinessRulesResult(rows, universityKeyResolver.Mode);
    }

    private static BalanceSheetRawRow ReadRawRow(
        WorksheetRow row,
        IReadOnlyDictionary<BalanceSheetField, int> map,
        bool percentMultiplyBy100)
        => new(
            row.RowNumber,
            GetRequired(row, map, BalanceSheetField.Year),
            GetOptional(row, map, BalanceSheetField.EstablishmentType),
            GetOptional(row, map, BalanceSheetField.SchoolCategory),
            GetRequired(row, map, BalanceSheetField.UniversityId),
            GetOptional(row, map, BalanceSheetField.UniversityName),
            GetRequired(row, map, BalanceSheetField.Liabilities),
            GetRequired(row, map, BalanceSheetField.Assets),
            GetRequired(row, map, BalanceSheetField.BalancePercent),
            percentMultiplyBy100);

    private static string GetRequired(WorksheetRow row, IReadOnlyDictionary<BalanceSheetField, int> map, BalanceSheetField field)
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

    private static string? GetOptional(WorksheetRow row, IReadOnlyDictionary<BalanceSheetField, int> map, BalanceSheetField field)
        => map.TryGetValue(field, out var index) && index < row.Cells.Count ? row.Cells[index].Trim() : null;

    ErrorCollection<BalanceSheetBusinessRulesResult> IStage<BalanceSheetValidatedSourceWorkbook, ErrorCollection<BalanceSheetBusinessRulesResult>>.Execute(BalanceSheetValidatedSourceWorkbook input)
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
public sealed class BalanceSheetShapeTargetStage(AccountingSeedPipelineContext? context = null)
    : IShapeTargetStage<BalanceSheetBusinessRulesResult, ShapedBalanceSheetBatch>
{
    public ShapedBalanceSheetBatch Execute(BalanceSheetBusinessRulesResult input)
        => new(new BalanceSheetBatch(input.Rows), input.UniversityResolutionMode);

    ErrorCollection<ShapedBalanceSheetBatch> IStage<BalanceSheetBusinessRulesResult, ErrorCollection<ShapedBalanceSheetBatch>>.Execute(BalanceSheetBusinessRulesResult input)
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
public sealed class BalanceSheetPrepareWriteStage(AccountingSeedPipelineContext? context = null)
    : IPrepareWriteStage<ShapedBalanceSheetBatch, BalanceSheetWritePlan>
{
    public BalanceSheetWritePlan Execute(BalanceSheetPrepareWriteInput input)
    {
        var rows = input.ShapedBatch.Batch.Rows.Select((row, index) => new BalanceSheetWritePlanRow(
            RptSeq: index,
            TemporaryBalanceSheetKey: $"DRYRUN-BALANCE-SHEET-{index + 1:000000}",
            BalanceSheetSerialKey: 1,
            Year: row.Year,
            YearType: row.YearType,
            DataSource: row.DataSource,
            UniversityKey: row.UniversityKey,
            Liabilities: row.Liabilities,
            Assets: row.Assets,
            BalancePercent: row.BalancePercent,
            HaveData: "Y",
            Active: "N",
            TransactionUserKey: "Robot",
            TransactionUserSerialKey: 1)).ToArray();

        return new BalanceSheetWritePlan(
            "ACCOUNTING_BALANCE_SHEET",
            input.DryRun,
            input.ShapedBatch.UniversityResolutionMode,
            rows);
    }

    ErrorCollection<BalanceSheetWritePlan> IStage<ShapedBalanceSheetBatch, ErrorCollection<BalanceSheetWritePlan>>.Execute(ShapedBalanceSheetBatch input)
    {
        var pipelineContext = RequiredContext();
        return AccountingSeedStageExecution.Execute(
            "PrepareWrite",
            Execute,
            new BalanceSheetPrepareWriteInput(input, pipelineContext.Request.Target == ReportPersistenceTarget.Json),
            pipelineContext,
            static source => source.ShapedBatch.Batch.Rows.Count,
            static output => output.Rows.Count);
    }

    private AccountingSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("Commit", StageBoundary.Effect)]
public sealed class BalanceSheetCommitStage(IBalanceSheetPersistence persistence, AccountingSeedPipelineContext? context = null)
    : ICommitStage<BalanceSheetWritePlan, BalanceSheetCommitResult>
{
    public BalanceSheetCommitResult Execute(BalanceSheetCommitInput input)
        => new(persistence.Commit(input.WritePlan, input.Request), input.WritePlan);

    ErrorCollection<BalanceSheetCommitResult> IStage<BalanceSheetWritePlan, ErrorCollection<BalanceSheetCommitResult>>.Execute(BalanceSheetWritePlan input)
    {
        var pipelineContext = RequiredContext();
        return AccountingSeedStageExecution.Execute(
            "Commit",
            Execute,
            new BalanceSheetCommitInput(input, pipelineContext.Request),
            pipelineContext,
            static source => source.WritePlan.Rows.Count,
            static output => output.WritePlan.Rows.Count);
    }

    private AccountingSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("ProjectResult")]
public sealed class BalanceSheetProjectResultStage(AccountingSeedPipelineContext? context = null)
    : IProjectResultStage<BalanceSheetCommitResult, BalanceSheetImportOutcome>
{
    public BalanceSheetImportOutcome Execute(BalanceSheetProjectResultInput input)
        => Project(input);

    private static BalanceSheetImportOutcome Project(BalanceSheetProjectResultInput input)
        => new(
            Success: true,
            TableName: input.CommitResult.WritePlan.TableName,
            SourceRowCount: input.SourceRowCount,
            PreparedRowCount: input.CommitResult.Persistence.PreparedRowCount,
            StageTraces: input.StageTraces,
            Issues: [],
            Persistence: input.CommitResult.Persistence);

    BalanceSheetImportOutcome IStage<BalanceSheetCommitResult, BalanceSheetImportOutcome>.Execute(BalanceSheetCommitResult input)
    {
        var pipelineContext = RequiredContext();
        var outcome = Project(new BalanceSheetProjectResultInput(
            pipelineContext.SourceRowCount,
            pipelineContext.SnapshotStageTraces(),
            input));
        pipelineContext.RecordSuccess("ProjectResult", input.WritePlan.Rows.Count, outcome.PreparedRowCount);
        return outcome with { StageTraces = pipelineContext.SnapshotStageTraces() };
    }

    private AccountingSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

public sealed record BalanceSheetBusinessRulesResult(IReadOnlyList<BalanceSheetRow> Rows, string UniversityResolutionMode);

public sealed record ShapedBalanceSheetBatch(BalanceSheetBatch Batch, string UniversityResolutionMode);

public sealed record BalanceSheetPrepareWriteInput(ShapedBalanceSheetBatch ShapedBatch, bool DryRun);

public sealed record BalanceSheetProjectResultInput(int SourceRowCount, IReadOnlyList<StageTrace> StageTraces, BalanceSheetCommitResult CommitResult);
