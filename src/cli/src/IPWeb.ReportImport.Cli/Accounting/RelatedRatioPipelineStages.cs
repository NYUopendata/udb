using Infrastructure.Contract.Pipeline;
using Infrastructure.Seed.DataPipeline;
using Infrastructure.Seed.Errors.ServiceErrors;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.Governance;

namespace IPWeb.ReportImport.Cli.Accounting;

[Stage("ReadSource", StageBoundary.Effect)]
public sealed class RelatedRatioReadSourceStage(OpenXmlWorksheetReader reader, AccountingSeedPipelineContext? context = null)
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
public sealed class RelatedRatioValidateStage(AccountingSeedPipelineContext? context = null)
    : IValidateStage<SourceWorkbook, RelatedRatioValidatedSourceWorkbook>
{
    public RelatedRatioValidatedSourceWorkbook Execute(SourceWorkbook input)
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

        return new RelatedRatioValidatedSourceWorkbook(input, RelatedRatioHeaderMapBuilder.Build(input.Headers));
    }

    ErrorCollection<RelatedRatioValidatedSourceWorkbook> IStage<SourceWorkbook, ErrorCollection<RelatedRatioValidatedSourceWorkbook>>.Execute(SourceWorkbook input)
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
public sealed class RelatedRatioApplyBusinessRulesStage(
    IUniversityKeyResolver universityKeyResolver,
    AccountingSeedPipelineContext? context = null)
    : IApplyBusinessRulesStage<RelatedRatioValidatedSourceWorkbook, RelatedRatioBusinessRulesResult>
{
    public RelatedRatioBusinessRulesResult Execute(RelatedRatioValidatedSourceWorkbook input)
    {
        var rows = new List<RelatedRatioBusinessRow>();
        var issues = new List<ValidationIssue>();
        var dataSource = RelatedRatioValueParser.InferDataSource(input.Source.FilePath);

        foreach (var row in input.Source.Rows)
        {
            try
            {
                var raw = ReadRawRow(row, input.Source.Headers, input.HeaderMap);
                var universityId = RelatedRatioValueParser.NormalizeUniversityId(raw.UniversityId, raw.SourceRowNumber);
                var universityKey = universityKeyResolver.ResolveRequired(universityId, raw.SourceRowNumber);
                var year = RelatedRatioValueParser.ParseYear(raw.Year, raw.SourceRowNumber);

                rows.Add(new RelatedRatioBusinessRow(raw.SourceRowNumber, year, dataSource, universityId, universityKey,
                    RelatedRatioValueParser.ParsePercent(raw.TotalIncomePercent, raw.TotalIncomeMultiplyBy100, raw.SourceRowNumber),
                    RelatedRatioValueParser.ParsePercent(raw.DebtsPercent, raw.DebtsMultiplyBy100, raw.SourceRowNumber),
                    RelatedRatioValueParser.ParsePercent(raw.QuickPercent, raw.QuickMultiplyBy100, raw.SourceRowNumber),
                    RelatedRatioValueParser.ParsePercent(raw.CashFlowPercent, raw.CashFlowMultiplyBy100, raw.SourceRowNumber)));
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

        return new RelatedRatioBusinessRulesResult(rows, universityKeyResolver.Mode);
    }

    private static RelatedRatioRawRow ReadRawRow(
        WorksheetRow row,
        IReadOnlyList<string> headers,
        IReadOnlyDictionary<RelatedRatioField, int> map)
        => new(
            row.RowNumber,
            GetRequired(row, map, RelatedRatioField.Year),
            GetOptional(row, map, RelatedRatioField.EstablishmentType),
            GetOptional(row, map, RelatedRatioField.SchoolCategory),
            GetRequired(row, map, RelatedRatioField.UniversityId),
            GetOptional(row, map, RelatedRatioField.FundName),
            GetRequired(row, map, RelatedRatioField.TotalIncomePercent),
            GetRequired(row, map, RelatedRatioField.DebtsPercent),
            GetRequired(row, map, RelatedRatioField.QuickPercent),
            GetRequired(row, map, RelatedRatioField.CashFlowPercent),
            RelatedRatioHeaderMapBuilder.ShouldMultiplyPercentBy100(headers, map, RelatedRatioField.TotalIncomePercent),
            RelatedRatioHeaderMapBuilder.ShouldMultiplyPercentBy100(headers, map, RelatedRatioField.DebtsPercent),
            RelatedRatioHeaderMapBuilder.ShouldMultiplyPercentBy100(headers, map, RelatedRatioField.QuickPercent),
            RelatedRatioHeaderMapBuilder.ShouldMultiplyPercentBy100(headers, map, RelatedRatioField.CashFlowPercent));

    private static string GetRequired(WorksheetRow row, IReadOnlyDictionary<RelatedRatioField, int> map, RelatedRatioField field)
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

    private static string? GetOptional(WorksheetRow row, IReadOnlyDictionary<RelatedRatioField, int> map, RelatedRatioField field)
        => map.TryGetValue(field, out var index) && index < row.Cells.Count ? row.Cells[index].Trim() : null;

    ErrorCollection<RelatedRatioBusinessRulesResult> IStage<RelatedRatioValidatedSourceWorkbook, ErrorCollection<RelatedRatioBusinessRulesResult>>.Execute(RelatedRatioValidatedSourceWorkbook input)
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
public sealed class RelatedRatioShapeTargetStage(AccountingSeedPipelineContext? context = null)
    : IShapeTargetStage<RelatedRatioBusinessRulesResult, ShapedRelatedRatioBatch>
{
    public ShapedRelatedRatioBatch Execute(RelatedRatioBusinessRulesResult input)
        => new(new RelatedRatioBatch(input.Rows.SelectMany(static row => new[]
        {
            new RelatedRatioRow(row.SourceRowNumber, row.Year, row.DataSource, row.UniversityId, row.UniversityKey, "TotalIncome", row.TotalIncomePercent),
            new RelatedRatioRow(row.SourceRowNumber, row.Year, row.DataSource, row.UniversityId, row.UniversityKey, "Debts", row.DebtsPercent),
            new RelatedRatioRow(row.SourceRowNumber, row.Year, row.DataSource, row.UniversityId, row.UniversityKey, "Quick", row.QuickPercent),
            new RelatedRatioRow(row.SourceRowNumber, row.Year, row.DataSource, row.UniversityId, row.UniversityKey, "CashFlow", row.CashFlowPercent),
        }).ToArray()), input.UniversityResolutionMode);

    ErrorCollection<ShapedRelatedRatioBatch> IStage<RelatedRatioBusinessRulesResult, ErrorCollection<ShapedRelatedRatioBatch>>.Execute(RelatedRatioBusinessRulesResult input)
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
public sealed class RelatedRatioPrepareWriteStage(AccountingSeedPipelineContext? context = null)
    : IPrepareWriteStage<ShapedRelatedRatioBatch, RelatedRatioWritePlan>
{
    public RelatedRatioWritePlan Execute(RelatedRatioPrepareWriteInput input)
    {
        var rows = input.ShapedBatch.Batch.Rows.Select((row, index) => new RelatedRatioWritePlanRow(
            RptSeq: index,
            TemporaryRelatedRatioKey: $"DRYRUN-RELATED-RATIO-{index + 1:000000}",
            RelatedRatioSerialKey: 1,
            Year: row.Year,
            DataSource: row.DataSource,
            UniversityKey: row.UniversityKey,
            RatioType: row.RatioType,
            AccountingPercent: row.AccountingPercent,
            HaveData: "Y",
            Active: "N",
            TransactionUserKey: "Robot",
            TransactionUserSerialKey: 1)).ToArray();

        return new RelatedRatioWritePlan(
            "ACCOUNTING_RELATED_RATIO",
            input.DryRun,
            input.ShapedBatch.UniversityResolutionMode,
            rows);
    }

    ErrorCollection<RelatedRatioWritePlan> IStage<ShapedRelatedRatioBatch, ErrorCollection<RelatedRatioWritePlan>>.Execute(ShapedRelatedRatioBatch input)
    {
        var pipelineContext = RequiredContext();
        return AccountingSeedStageExecution.Execute(
            "PrepareWrite",
            Execute,
            new RelatedRatioPrepareWriteInput(input, pipelineContext.Request.Target == ReportPersistenceTarget.Json),
            pipelineContext,
            static source => source.ShapedBatch.Batch.Rows.Count,
            static output => output.Rows.Count);
    }

    private AccountingSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("Commit", StageBoundary.Effect)]
public sealed class RelatedRatioCommitStage(IRelatedRatioPersistence persistence, AccountingSeedPipelineContext? context = null)
    : ICommitStage<RelatedRatioWritePlan, RelatedRatioCommitResult>
{
    public RelatedRatioCommitResult Execute(RelatedRatioCommitInput input)
        => new(persistence.Commit(input.WritePlan, input.Request), input.WritePlan);

    ErrorCollection<RelatedRatioCommitResult> IStage<RelatedRatioWritePlan, ErrorCollection<RelatedRatioCommitResult>>.Execute(RelatedRatioWritePlan input)
    {
        var pipelineContext = RequiredContext();
        return AccountingSeedStageExecution.Execute(
            "Commit",
            Execute,
            new RelatedRatioCommitInput(input, pipelineContext.Request),
            pipelineContext,
            static source => source.WritePlan.Rows.Count,
            static output => output.WritePlan.Rows.Count);
    }

    private AccountingSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("ProjectResult")]
public sealed class RelatedRatioProjectResultStage(AccountingSeedPipelineContext? context = null)
    : IProjectResultStage<RelatedRatioCommitResult, RelatedRatioImportOutcome>
{
    public RelatedRatioImportOutcome Execute(RelatedRatioProjectResultInput input)
        => Project(input);

    private static RelatedRatioImportOutcome Project(RelatedRatioProjectResultInput input)
        => new(
            Success: true,
            TableName: input.CommitResult.WritePlan.TableName,
            SourceRowCount: input.SourceRowCount,
            PreparedRowCount: input.CommitResult.Persistence.PreparedRowCount,
            StageTraces: input.StageTraces,
            Issues: [],
            Persistence: input.CommitResult.Persistence);

    RelatedRatioImportOutcome IStage<RelatedRatioCommitResult, RelatedRatioImportOutcome>.Execute(RelatedRatioCommitResult input)
    {
        var pipelineContext = RequiredContext();
        var outcome = Project(new RelatedRatioProjectResultInput(
            pipelineContext.SourceRowCount,
            pipelineContext.SnapshotStageTraces(),
            input));
        pipelineContext.RecordSuccess("ProjectResult", input.WritePlan.Rows.Count, outcome.PreparedRowCount);
        return outcome with { StageTraces = pipelineContext.SnapshotStageTraces() };
    }

    private AccountingSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

public sealed record RelatedRatioBusinessRulesResult(IReadOnlyList<RelatedRatioBusinessRow> Rows, string UniversityResolutionMode);

public sealed record ShapedRelatedRatioBatch(RelatedRatioBatch Batch, string UniversityResolutionMode);

public sealed record RelatedRatioPrepareWriteInput(ShapedRelatedRatioBatch ShapedBatch, bool DryRun);

public sealed record RelatedRatioProjectResultInput(int SourceRowCount, IReadOnlyList<StageTrace> StageTraces, RelatedRatioCommitResult CommitResult);
