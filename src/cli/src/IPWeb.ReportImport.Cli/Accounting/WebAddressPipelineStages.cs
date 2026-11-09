using Infrastructure.Contract.Pipeline;
using Infrastructure.Seed.DataPipeline;
using Infrastructure.Seed.Errors.ServiceErrors;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.Governance;

namespace IPWeb.ReportImport.Cli.Accounting;

[Stage("ReadSource", StageBoundary.Effect)]
public sealed class WebAddressReadSourceStage(OpenXmlWorksheetReader reader, AccountingSeedPipelineContext? context = null)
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
public sealed class WebAddressValidateStage(AccountingSeedPipelineContext? context = null)
    : IValidateStage<SourceWorkbook, WebAddressValidatedSourceWorkbook>
{
    public WebAddressValidatedSourceWorkbook Execute(SourceWorkbook input)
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

        return new WebAddressValidatedSourceWorkbook(input, WebAddressHeaderMapBuilder.Build(input.Headers));
    }

    ErrorCollection<WebAddressValidatedSourceWorkbook> IStage<SourceWorkbook, ErrorCollection<WebAddressValidatedSourceWorkbook>>.Execute(SourceWorkbook input)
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
public sealed class WebAddressApplyBusinessRulesStage(
    IUniversityKeyResolver universityKeyResolver,
    AccountingSeedPipelineContext? context = null)
    : IApplyBusinessRulesStage<WebAddressValidatedSourceWorkbook, WebAddressBusinessRulesResult>
{
    public WebAddressBusinessRulesResult Execute(WebAddressValidatedSourceWorkbook input)
    {
        var rows = new List<WebAddressRow>();
        var issues = new List<ValidationIssue>();
        var dataSource = WebAddressValueParser.InferDataSource(input.Source.FilePath);

        foreach (var row in input.Source.Rows)
        {
            try
            {
                var raw = ReadRawRow(row, input.HeaderMap);
                var universityId = WebAddressValueParser.NormalizeUniversityId(raw.UniversityId, raw.SourceRowNumber);

                rows.Add(new WebAddressRow(
                    raw.SourceRowNumber,
                    WebAddressValueParser.ParseYear(raw.Year, raw.SourceRowNumber),
                    dataSource,
                    universityId,
                    universityKeyResolver.ResolveRequired(universityId, raw.SourceRowNumber),
                    raw.UniversityName,
                    WebAddressValueParser.NormalizeWebAddress(raw.WebAddress, raw.SourceRowNumber)));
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

        return new WebAddressBusinessRulesResult(rows, universityKeyResolver.Mode);
    }

    private static WebAddressRawRow ReadRawRow(
        WorksheetRow row,
        IReadOnlyDictionary<WebAddressField, int> map)
        => new(
            row.RowNumber,
            GetRequired(row, map, WebAddressField.Year),
            GetOptional(row, map, WebAddressField.EstablishmentType),
            GetOptional(row, map, WebAddressField.SchoolCategory),
            GetRequired(row, map, WebAddressField.UniversityId),
            GetOptional(row, map, WebAddressField.UniversityName),
            GetRequired(row, map, WebAddressField.WebAddress));

    private static string GetRequired(WorksheetRow row, IReadOnlyDictionary<WebAddressField, int> map, WebAddressField field)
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

    private static string? GetOptional(WorksheetRow row, IReadOnlyDictionary<WebAddressField, int> map, WebAddressField field)
        => map.TryGetValue(field, out var index) && index < row.Cells.Count ? row.Cells[index].Trim() : null;

    ErrorCollection<WebAddressBusinessRulesResult> IStage<WebAddressValidatedSourceWorkbook, ErrorCollection<WebAddressBusinessRulesResult>>.Execute(WebAddressValidatedSourceWorkbook input)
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
public sealed class WebAddressShapeTargetStage(AccountingSeedPipelineContext? context = null)
    : IShapeTargetStage<WebAddressBusinessRulesResult, ShapedWebAddressBatch>
{
    public ShapedWebAddressBatch Execute(WebAddressBusinessRulesResult input)
        => new(new WebAddressBatch(input.Rows), input.UniversityResolutionMode);

    ErrorCollection<ShapedWebAddressBatch> IStage<WebAddressBusinessRulesResult, ErrorCollection<ShapedWebAddressBatch>>.Execute(WebAddressBusinessRulesResult input)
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
public sealed class WebAddressPrepareWriteStage(AccountingSeedPipelineContext? context = null)
    : IPrepareWriteStage<ShapedWebAddressBatch, WebAddressWritePlan>
{
    public WebAddressWritePlan Execute(WebAddressPrepareWriteInput input)
    {
        var rows = input.ShapedBatch.Batch.Rows.Select((row, index) => new WebAddressWritePlanRow(
            RptSeq: index,
            TemporaryWebAddressKey: $"DRYRUN-WEB-ADDRESS-{index + 1:000000}",
            WebAddressSerialKey: 1,
            Year: row.Year,
            DataSource: row.DataSource,
            UniversityKey: row.UniversityKey,
            WebAddress: row.WebAddress,
            HaveData: "Y",
            Active: "N",
            TransactionUserKey: "Robot",
            TransactionUserSerialKey: 1)).ToArray();

        return new WebAddressWritePlan(
            "ACCOUNTING_WEB_ADDRESS",
            input.DryRun,
            input.ShapedBatch.UniversityResolutionMode,
            rows);
    }

    ErrorCollection<WebAddressWritePlan> IStage<ShapedWebAddressBatch, ErrorCollection<WebAddressWritePlan>>.Execute(ShapedWebAddressBatch input)
    {
        var pipelineContext = RequiredContext();
        return AccountingSeedStageExecution.Execute(
            "PrepareWrite",
            Execute,
            new WebAddressPrepareWriteInput(input, pipelineContext.Request.Target == ReportPersistenceTarget.Json),
            pipelineContext,
            static source => source.ShapedBatch.Batch.Rows.Count,
            static output => output.Rows.Count);
    }

    private AccountingSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("Commit", StageBoundary.Effect)]
public sealed class WebAddressCommitStage(IWebAddressPersistence persistence, AccountingSeedPipelineContext? context = null)
    : ICommitStage<WebAddressWritePlan, WebAddressCommitResult>
{
    public WebAddressCommitResult Execute(WebAddressCommitInput input)
        => new(persistence.Commit(input.WritePlan, input.Request), input.WritePlan);

    ErrorCollection<WebAddressCommitResult> IStage<WebAddressWritePlan, ErrorCollection<WebAddressCommitResult>>.Execute(WebAddressWritePlan input)
    {
        var pipelineContext = RequiredContext();
        return AccountingSeedStageExecution.Execute(
            "Commit",
            Execute,
            new WebAddressCommitInput(input, pipelineContext.Request),
            pipelineContext,
            static source => source.WritePlan.Rows.Count,
            static output => output.WritePlan.Rows.Count);
    }

    private AccountingSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("ProjectResult")]
public sealed class WebAddressProjectResultStage(AccountingSeedPipelineContext? context = null)
    : IProjectResultStage<WebAddressCommitResult, WebAddressImportOutcome>
{
    public WebAddressImportOutcome Execute(WebAddressProjectResultInput input)
        => Project(input);

    private static WebAddressImportOutcome Project(WebAddressProjectResultInput input)
        => new(
            Success: true,
            TableName: input.CommitResult.WritePlan.TableName,
            SourceRowCount: input.SourceRowCount,
            PreparedRowCount: input.CommitResult.Persistence.PreparedRowCount,
            StageTraces: input.StageTraces,
            Issues: [],
            Persistence: input.CommitResult.Persistence);

    WebAddressImportOutcome IStage<WebAddressCommitResult, WebAddressImportOutcome>.Execute(WebAddressCommitResult input)
    {
        var pipelineContext = RequiredContext();
        var outcome = Project(new WebAddressProjectResultInput(
            pipelineContext.SourceRowCount,
            pipelineContext.SnapshotStageTraces(),
            input));
        pipelineContext.RecordSuccess("ProjectResult", input.WritePlan.Rows.Count, outcome.PreparedRowCount);
        return outcome with { StageTraces = pipelineContext.SnapshotStageTraces() };
    }

    private AccountingSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

public sealed record WebAddressBusinessRulesResult(IReadOnlyList<WebAddressRow> Rows, string UniversityResolutionMode);

public sealed record ShapedWebAddressBatch(WebAddressBatch Batch, string UniversityResolutionMode);

public sealed record WebAddressPrepareWriteInput(ShapedWebAddressBatch ShapedBatch, bool DryRun);

public sealed record WebAddressProjectResultInput(int SourceRowCount, IReadOnlyList<StageTrace> StageTraces, WebAddressCommitResult CommitResult);
