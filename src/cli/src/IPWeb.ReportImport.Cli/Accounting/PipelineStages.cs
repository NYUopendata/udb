using Infrastructure.Contract.Pipeline;
using Infrastructure.Seed.DataPipeline;
using Infrastructure.Seed.Errors.ServiceErrors;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.Governance;

namespace IPWeb.ReportImport.Cli.Accounting;

[Stage("ReadSource", StageBoundary.Effect)]
public sealed class ReadSourceStage(OpenXmlWorksheetReader reader, AccountingSeedPipelineContext? context = null)
    : IReadSourceStage<ImportRequest, SourceWorkbook>
{
    public SourceWorkbook Execute(ImportRequest input) => reader.Read(input);

    ErrorCollection<SourceWorkbook> IStage<ImportRequest, ErrorCollection<SourceWorkbook>>.Execute(ImportRequest input)
        => AccountingSeedStageExecution.Execute(
            "ReadSource",
            Execute,
            input,
            RequiredContext(),
            static _ => 1,
            static output => output.Rows.Count,
            output => RequiredContext().SetSourceRowCount(output.Rows.Count));

    private AccountingSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("Validate")]
public sealed class ValidateStage(AccountingSeedPipelineContext? context = null)
    : IValidateStage<SourceWorkbook, ValidatedSourceWorkbook>
{
    public ValidatedSourceWorkbook Execute(SourceWorkbook input)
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

        return new ValidatedSourceWorkbook(input, HeaderMapBuilder.Build(input.Headers));
    }

    ErrorCollection<ValidatedSourceWorkbook> IStage<SourceWorkbook, ErrorCollection<ValidatedSourceWorkbook>>.Execute(SourceWorkbook input)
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
public sealed class ApplyBusinessRulesStage(
    IUniversityKeyResolver universityKeyResolver,
    AccountingSeedPipelineContext? context = null)
    : IApplyBusinessRulesStage<ValidatedSourceWorkbook, BusinessRulesResult>
{
    public BusinessRulesResult Execute(ValidatedSourceWorkbook input)
    {
        var rows = new List<CashFlowsRow>();
        var issues = new List<ValidationIssue>();
        var dataSource = CashFlowsValueParser.InferDataSource(input.Source.FilePath);

        foreach (var row in input.Source.Rows)
        {
            try
            {
                var raw = ReadRawRow(row, input.HeaderMap);
                var universityId = CashFlowsValueParser.NormalizeUniversityId(raw.UniversityId, raw.SourceRowNumber);
                var yearType = CashFlowsValueParser.InferYearType(
                    raw.EstablishmentType,
                    input.Source.FilePath,
                    input.Source.Headers);

                rows.Add(new CashFlowsRow(
                    raw.SourceRowNumber,
                    CashFlowsValueParser.ParseYear(raw.Year, raw.SourceRowNumber),
                    yearType,
                    dataSource,
                    universityId,
                    universityKeyResolver.ResolveRequired(universityId, raw.SourceRowNumber),
                    raw.UniversityName,
                    CashFlowsValueParser.ParseAmount(raw.AvailableFunds, raw.SourceRowNumber, CashFlowsField.AvailableFunds),
                    CashFlowsValueParser.ParseAmount(raw.Business, raw.SourceRowNumber, CashFlowsField.Business),
                    CashFlowsValueParser.ParseAmount(raw.Investment, raw.SourceRowNumber, CashFlowsField.Investment),
                    CashFlowsValueParser.ParseAmount(raw.Financing, raw.SourceRowNumber, CashFlowsField.Financing),
                    CashFlowsValueParser.ParseAmount(raw.RemittanceSpread, raw.SourceRowNumber, CashFlowsField.RemittanceSpread),
                    CashFlowsValueParser.ParseAmount(raw.Total, raw.SourceRowNumber, CashFlowsField.Total)));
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

        return new BusinessRulesResult(rows, universityKeyResolver.Mode);
    }

    private static CashFlowsRawRow ReadRawRow(WorksheetRow row, IReadOnlyDictionary<CashFlowsField, int> map)
        => new(
            row.RowNumber,
            GetRequired(row, map, CashFlowsField.Year),
            GetOptional(row, map, CashFlowsField.EstablishmentType),
            GetOptional(row, map, CashFlowsField.SchoolCategory),
            GetRequired(row, map, CashFlowsField.UniversityId),
            GetOptional(row, map, CashFlowsField.UniversityName),
            GetRequired(row, map, CashFlowsField.AvailableFunds),
            GetRequired(row, map, CashFlowsField.Business),
            GetRequired(row, map, CashFlowsField.Investment),
            GetRequired(row, map, CashFlowsField.Financing),
            GetRequired(row, map, CashFlowsField.RemittanceSpread),
            GetRequired(row, map, CashFlowsField.Total));

    private static string GetRequired(WorksheetRow row, IReadOnlyDictionary<CashFlowsField, int> map, CashFlowsField field)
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

    private static string? GetOptional(WorksheetRow row, IReadOnlyDictionary<CashFlowsField, int> map, CashFlowsField field)
        => map.TryGetValue(field, out var index) && index < row.Cells.Count ? row.Cells[index].Trim() : null;

    ErrorCollection<BusinessRulesResult> IStage<ValidatedSourceWorkbook, ErrorCollection<BusinessRulesResult>>.Execute(ValidatedSourceWorkbook input)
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
public sealed class ShapeTargetStage(AccountingSeedPipelineContext? context = null)
    : IShapeTargetStage<BusinessRulesResult, ShapedCashFlowsBatch>
{
    public ShapedCashFlowsBatch Execute(BusinessRulesResult input)
        => new(new CashFlowsBatch(input.Rows), input.UniversityResolutionMode);

    ErrorCollection<ShapedCashFlowsBatch> IStage<BusinessRulesResult, ErrorCollection<ShapedCashFlowsBatch>>.Execute(BusinessRulesResult input)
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
public sealed class PrepareWriteStage(AccountingSeedPipelineContext? context = null)
    : IPrepareWriteStage<ShapedCashFlowsBatch, CashFlowsWritePlan>
{
    public CashFlowsWritePlan Execute(PrepareWriteInput input)
    {
        var rows = input.ShapedBatch.Batch.Rows.Select((row, index) => new CashFlowsWritePlanRow(
            RptSeq: index,
            TemporaryCashFlowsKey: $"DRYRUN-CASH-FLOWS-{index + 1:000000}",
            CashFlowsSerialKey: 1,
            Year: row.Year,
            YearType: row.YearType,
            DataSource: row.DataSource,
            UniversityKey: row.UniversityKey,
            AvailableFunds: row.AvailableFunds,
            Business: row.Business,
            Investment: row.Investment,
            Financing: row.Financing,
            RemittanceSpread: row.RemittanceSpread,
            Total: row.Total,
            HaveData: "Y",
            Active: "N",
            TransactionUserKey: "Robot",
            TransactionUserSerialKey: 1)).ToArray();

        return new CashFlowsWritePlan(
            "ACCOUNTING_CASH_FLOWS_STATEMENT",
            input.DryRun,
            input.ShapedBatch.UniversityResolutionMode,
            rows);
    }

    ErrorCollection<CashFlowsWritePlan> IStage<ShapedCashFlowsBatch, ErrorCollection<CashFlowsWritePlan>>.Execute(ShapedCashFlowsBatch input)
    {
        var pipelineContext = RequiredContext();
        return AccountingSeedStageExecution.Execute(
            "PrepareWrite",
            Execute,
            new PrepareWriteInput(input, pipelineContext.Request.Target == ReportPersistenceTarget.Json),
            pipelineContext,
            static source => source.ShapedBatch.Batch.Rows.Count,
            static output => output.Rows.Count);
    }

    private AccountingSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("Commit", StageBoundary.Effect)]
public sealed class CommitStage(ICashFlowsPersistence persistence, AccountingSeedPipelineContext? context = null)
    : ICommitStage<CashFlowsWritePlan, CommitResult>
{
    public CommitResult Execute(CashFlowsCommitInput input)
        => new(persistence.Commit(input.WritePlan, input.Request), input.WritePlan);

    ErrorCollection<CommitResult> IStage<CashFlowsWritePlan, ErrorCollection<CommitResult>>.Execute(CashFlowsWritePlan input)
    {
        var pipelineContext = RequiredContext();
        return AccountingSeedStageExecution.Execute(
            "Commit",
            Execute,
            new CashFlowsCommitInput(input, pipelineContext.Request),
            pipelineContext,
            static source => source.WritePlan.Rows.Count,
            static output => output.WritePlan.Rows.Count);
    }

    private AccountingSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("ProjectResult")]
public sealed class ProjectResultStage(AccountingSeedPipelineContext? context = null)
    : IProjectResultStage<CommitResult, ImportOutcome>
{
    public ImportOutcome Execute(ProjectResultInput input)
        => Project(input);

    private static ImportOutcome Project(ProjectResultInput input)
        => new(
            Success: true,
            TableName: input.CommitResult.WritePlan.TableName,
            SourceRowCount: input.SourceRowCount,
            PreparedRowCount: input.CommitResult.Persistence.PreparedRowCount,
            StageTraces: input.StageTraces,
            Issues: [],
            Persistence: input.CommitResult.Persistence);

    ImportOutcome IStage<CommitResult, ImportOutcome>.Execute(CommitResult input)
    {
        var pipelineContext = RequiredContext();
        var outcome = Project(new ProjectResultInput(
            pipelineContext.SourceRowCount,
            pipelineContext.SnapshotStageTraces(),
            input));
        pipelineContext.RecordSuccess("ProjectResult", input.WritePlan.Rows.Count, outcome.PreparedRowCount);
        return outcome with { StageTraces = pipelineContext.SnapshotStageTraces() };
    }

    private AccountingSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

public sealed record BusinessRulesResult(IReadOnlyList<CashFlowsRow> Rows, string UniversityResolutionMode);

public sealed record ShapedCashFlowsBatch(CashFlowsBatch Batch, string UniversityResolutionMode);

public sealed record PrepareWriteInput(ShapedCashFlowsBatch ShapedBatch, bool DryRun);

public sealed record ProjectResultInput(int SourceRowCount, IReadOnlyList<StageTrace> StageTraces, CommitResult CommitResult);
