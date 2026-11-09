using Infrastructure.Contract.Pipeline;
using Infrastructure.Seed.DataPipeline;
using Infrastructure.Seed.Errors.ServiceErrors;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.Governance;

namespace IPWeb.ReportImport.Cli.Accounting;

[Stage("ReadSource", StageBoundary.Effect)]
public sealed class PrivateCapitalExpenditureReadSourceStage(OpenXmlWorksheetReader reader, AccountingSeedPipelineContext? context = null)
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
public sealed class PrivateCapitalExpenditureValidateStage(AccountingSeedPipelineContext? context = null)
    : IValidateStage<SourceWorkbook, PrivateCapitalExpenditureValidatedSourceWorkbook>
{
    public PrivateCapitalExpenditureValidatedSourceWorkbook Execute(SourceWorkbook input)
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

        return new PrivateCapitalExpenditureValidatedSourceWorkbook(input, PrivateCapitalExpenditureHeaderMapBuilder.Build(input.Headers));
    }

    ErrorCollection<PrivateCapitalExpenditureValidatedSourceWorkbook> IStage<SourceWorkbook, ErrorCollection<PrivateCapitalExpenditureValidatedSourceWorkbook>>.Execute(SourceWorkbook input)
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
public sealed class PrivateCapitalExpenditureApplyBusinessRulesStage(
    IUniversityKeyResolver universityKeyResolver,
    AccountingSeedPipelineContext? context = null)
    : IApplyBusinessRulesStage<PrivateCapitalExpenditureValidatedSourceWorkbook, PrivateCapitalExpenditureBusinessRulesResult>
{
    public PrivateCapitalExpenditureBusinessRulesResult Execute(PrivateCapitalExpenditureValidatedSourceWorkbook input)
    {
        var rows = new List<PrivateCapitalExpenditureBusinessRow>();
        var issues = new List<ValidationIssue>();
        var dataSource = PrivateCapitalExpenditureValueParser.InferDataSource(input.Source.FilePath);
        var yearType = PrivateCapitalExpenditureValueParser.InferYearType(null, input.Source.FilePath, input.Source.Headers);

        foreach (var row in input.Source.Rows)
        {
            try
            {
                var raw = ReadRawRow(row, input.HeaderMap);
                var universityId = PrivateCapitalExpenditureValueParser.NormalizeUniversityId(raw.UniversityId, raw.SourceRowNumber);
                var universityKey = universityKeyResolver.ResolveRequired(universityId, raw.SourceRowNumber);
                var year = PrivateCapitalExpenditureValueParser.ParseYear(raw.Year, raw.SourceRowNumber);

                rows.Add(new PrivateCapitalExpenditureBusinessRow(
                    raw.SourceRowNumber,
                    year,
                    yearType,
                    dataSource,
                    universityId,
                    universityKey,
                    PrivateCapitalExpenditureValueParser.ParseAmount(raw.EquipmentAmount, raw.SourceRowNumber, PrivateCapitalExpenditureField.EquipmentAmount),
                    PrivateCapitalExpenditureValueParser.ParseAmount(raw.LibearyAmount, raw.SourceRowNumber, PrivateCapitalExpenditureField.LibearyAmount),
                    PrivateCapitalExpenditureValueParser.ParseAmount(raw.IntangibleAmount, raw.SourceRowNumber, PrivateCapitalExpenditureField.IntangibleAmount),
                    PrivateCapitalExpenditureValueParser.ParseAmount(raw.LandAmount, raw.SourceRowNumber, PrivateCapitalExpenditureField.LandAmount),
                    PrivateCapitalExpenditureValueParser.ParseAmount(raw.BuildingAmount, raw.SourceRowNumber, PrivateCapitalExpenditureField.BuildingAmount),
                    PrivateCapitalExpenditureValueParser.ParseAmount(raw.OtherAmount, raw.SourceRowNumber, PrivateCapitalExpenditureField.OtherAmount),
                    PrivateCapitalExpenditureValueParser.ParseAmount(raw.TotalAmount, raw.SourceRowNumber, PrivateCapitalExpenditureField.TotalAmount)));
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

        return new PrivateCapitalExpenditureBusinessRulesResult(rows, universityKeyResolver.Mode);
    }

    private static PrivateCapitalExpenditureRawRow ReadRawRow(
        WorksheetRow row,
        IReadOnlyDictionary<PrivateCapitalExpenditureField, int> map)
        => new(
            row.RowNumber,
            GetRequired(row, map, PrivateCapitalExpenditureField.Year),
            GetOptional(row, map, PrivateCapitalExpenditureField.EstablishmentType),
            GetOptional(row, map, PrivateCapitalExpenditureField.SchoolCategory),
            GetRequired(row, map, PrivateCapitalExpenditureField.UniversityId),
            GetOptional(row, map, PrivateCapitalExpenditureField.UniversityName),
            GetRequired(row, map, PrivateCapitalExpenditureField.EquipmentAmount),
            GetRequired(row, map, PrivateCapitalExpenditureField.LibearyAmount),
            GetRequired(row, map, PrivateCapitalExpenditureField.IntangibleAmount),
            GetRequired(row, map, PrivateCapitalExpenditureField.LandAmount),
            GetRequired(row, map, PrivateCapitalExpenditureField.BuildingAmount),
            GetRequired(row, map, PrivateCapitalExpenditureField.OtherAmount),
            GetRequired(row, map, PrivateCapitalExpenditureField.TotalAmount));

    private static string GetRequired(WorksheetRow row, IReadOnlyDictionary<PrivateCapitalExpenditureField, int> map, PrivateCapitalExpenditureField field)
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

    private static string? GetOptional(WorksheetRow row, IReadOnlyDictionary<PrivateCapitalExpenditureField, int> map, PrivateCapitalExpenditureField field)
        => map.TryGetValue(field, out var index) && index < row.Cells.Count ? row.Cells[index].Trim() : null;

    ErrorCollection<PrivateCapitalExpenditureBusinessRulesResult> IStage<PrivateCapitalExpenditureValidatedSourceWorkbook, ErrorCollection<PrivateCapitalExpenditureBusinessRulesResult>>.Execute(PrivateCapitalExpenditureValidatedSourceWorkbook input)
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
public sealed class PrivateCapitalExpenditureShapeTargetStage(AccountingSeedPipelineContext? context = null)
    : IShapeTargetStage<PrivateCapitalExpenditureBusinessRulesResult, ShapedPrivateCapitalExpenditureBatch>
{
    public ShapedPrivateCapitalExpenditureBatch Execute(PrivateCapitalExpenditureBusinessRulesResult input)
    {
        var rows = input.Rows.SelectMany(row => new PrivateCapitalExpenditureRow[]
        {
            new(row.SourceRowNumber, row.Year, row.YearType, row.DataSource, row.UniversityId, row.UniversityKey, "EQUIPMENT", row.EquipmentAmount),
            new(row.SourceRowNumber, row.Year, row.YearType, row.DataSource, row.UniversityId, row.UniversityKey, "LIBEARY", row.LibearyAmount),
            new(row.SourceRowNumber, row.Year, row.YearType, row.DataSource, row.UniversityId, row.UniversityKey, "INTANGIBLE", row.IntangibleAmount),
            new(row.SourceRowNumber, row.Year, row.YearType, row.DataSource, row.UniversityId, row.UniversityKey, "LAND", row.LandAmount),
            new(row.SourceRowNumber, row.Year, row.YearType, row.DataSource, row.UniversityId, row.UniversityKey, "BUILDING", row.BuildingAmount),
            new(row.SourceRowNumber, row.Year, row.YearType, row.DataSource, row.UniversityId, row.UniversityKey, "OTHER", row.OtherAmount),
            new(row.SourceRowNumber, row.Year, row.YearType, row.DataSource, row.UniversityId, row.UniversityKey, "TOTAL", row.TotalAmount),
        }).ToArray();
        return new(new PrivateCapitalExpenditureBatch(rows), input.UniversityResolutionMode);
    }

    ErrorCollection<ShapedPrivateCapitalExpenditureBatch> IStage<PrivateCapitalExpenditureBusinessRulesResult, ErrorCollection<ShapedPrivateCapitalExpenditureBatch>>.Execute(PrivateCapitalExpenditureBusinessRulesResult input)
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
public sealed class PrivateCapitalExpenditurePrepareWriteStage(AccountingSeedPipelineContext? context = null)
    : IPrepareWriteStage<ShapedPrivateCapitalExpenditureBatch, PrivateCapitalExpenditureWritePlan>
{
    public PrivateCapitalExpenditureWritePlan Execute(PrivateCapitalExpenditurePrepareWriteInput input)
    {
        var rows = input.ShapedBatch.Batch.Rows.Select((row, index) => new PrivateCapitalExpenditureWritePlanRow(
            RptSeq: index,
            TemporaryCapitalExpenditureKey: $"DRYRUN-PRIVATE-CAPITAL-EXPENDITURE-{index + 1:000000}",
            CapitalExpenditureSerialKey: 1,
            Year: row.Year,
            YearType: row.YearType,
            DataSource: row.DataSource,
            UniversityKey: row.UniversityKey,
            CapitalExpenditureType: row.CapitalExpenditureType,
            Nt: row.Nt,
            HaveData: "Y",
            Active: "N",
            TransactionUserKey: "Robot",
            TransactionUserSerialKey: 1)).ToArray();

        return new PrivateCapitalExpenditureWritePlan(
            "ACCOUNTING_PRIVATE_CAPITAL_EXPENDITURE",
            input.DryRun,
            input.ShapedBatch.UniversityResolutionMode,
            rows);
    }

    ErrorCollection<PrivateCapitalExpenditureWritePlan> IStage<ShapedPrivateCapitalExpenditureBatch, ErrorCollection<PrivateCapitalExpenditureWritePlan>>.Execute(ShapedPrivateCapitalExpenditureBatch input)
    {
        var pipelineContext = RequiredContext();
        return AccountingSeedStageExecution.Execute(
            "PrepareWrite",
            Execute,
            new PrivateCapitalExpenditurePrepareWriteInput(input, pipelineContext.Request.Target == ReportPersistenceTarget.Json),
            pipelineContext,
            static source => source.ShapedBatch.Batch.Rows.Count,
            static output => output.Rows.Count);
    }

    private AccountingSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("Commit", StageBoundary.Effect)]
public sealed class PrivateCapitalExpenditureCommitStage(IPrivateCapitalExpenditurePersistence persistence, AccountingSeedPipelineContext? context = null)
    : ICommitStage<PrivateCapitalExpenditureWritePlan, PrivateCapitalExpenditureCommitResult>
{
    public PrivateCapitalExpenditureCommitResult Execute(PrivateCapitalExpenditureCommitInput input)
        => new(persistence.Commit(input.WritePlan, input.Request), input.WritePlan);

    ErrorCollection<PrivateCapitalExpenditureCommitResult> IStage<PrivateCapitalExpenditureWritePlan, ErrorCollection<PrivateCapitalExpenditureCommitResult>>.Execute(PrivateCapitalExpenditureWritePlan input)
    {
        var pipelineContext = RequiredContext();
        return AccountingSeedStageExecution.Execute(
            "Commit",
            Execute,
            new PrivateCapitalExpenditureCommitInput(input, pipelineContext.Request),
            pipelineContext,
            static source => source.WritePlan.Rows.Count,
            static output => output.WritePlan.Rows.Count);
    }

    private AccountingSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("ProjectResult")]
public sealed class PrivateCapitalExpenditureProjectResultStage(AccountingSeedPipelineContext? context = null)
    : IProjectResultStage<PrivateCapitalExpenditureCommitResult, PrivateCapitalExpenditureImportOutcome>
{
    public PrivateCapitalExpenditureImportOutcome Execute(PrivateCapitalExpenditureProjectResultInput input)
        => Project(input);

    private static PrivateCapitalExpenditureImportOutcome Project(PrivateCapitalExpenditureProjectResultInput input)
        => new(
            Success: true,
            TableName: input.CommitResult.WritePlan.TableName,
            SourceRowCount: input.SourceRowCount,
            PreparedRowCount: input.CommitResult.Persistence.PreparedRowCount,
            StageTraces: input.StageTraces,
            Issues: [],
            Persistence: input.CommitResult.Persistence);

    PrivateCapitalExpenditureImportOutcome IStage<PrivateCapitalExpenditureCommitResult, PrivateCapitalExpenditureImportOutcome>.Execute(PrivateCapitalExpenditureCommitResult input)
    {
        var pipelineContext = RequiredContext();
        var outcome = Project(new PrivateCapitalExpenditureProjectResultInput(
            pipelineContext.SourceRowCount,
            pipelineContext.SnapshotStageTraces(),
            input));
        pipelineContext.RecordSuccess("ProjectResult", input.WritePlan.Rows.Count, outcome.PreparedRowCount);
        return outcome with { StageTraces = pipelineContext.SnapshotStageTraces() };
    }

    private AccountingSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

public sealed record PrivateCapitalExpenditureBusinessRulesResult(IReadOnlyList<PrivateCapitalExpenditureBusinessRow> Rows, string UniversityResolutionMode);

public sealed record ShapedPrivateCapitalExpenditureBatch(PrivateCapitalExpenditureBatch Batch, string UniversityResolutionMode);

public sealed record PrivateCapitalExpenditurePrepareWriteInput(ShapedPrivateCapitalExpenditureBatch ShapedBatch, bool DryRun);

public sealed record PrivateCapitalExpenditureProjectResultInput(int SourceRowCount, IReadOnlyList<StageTrace> StageTraces, PrivateCapitalExpenditureCommitResult CommitResult);
