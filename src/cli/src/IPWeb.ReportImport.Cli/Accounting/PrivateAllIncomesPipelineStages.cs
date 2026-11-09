using Infrastructure.Contract.Pipeline;
using Infrastructure.Seed.DataPipeline;
using Infrastructure.Seed.Errors.ServiceErrors;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.Governance;

namespace IPWeb.ReportImport.Cli.Accounting;

[Stage("ReadSource", StageBoundary.Effect)]
public sealed class PrivateAllIncomesReadSourceStage(OpenXmlWorksheetReader reader, AccountingSeedPipelineContext? context = null)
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
public sealed class PrivateAllIncomesValidateStage(AccountingSeedPipelineContext? context = null)
    : IValidateStage<SourceWorkbook, PrivateAllIncomesValidatedSourceWorkbook>
{
    public PrivateAllIncomesValidatedSourceWorkbook Execute(SourceWorkbook input)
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

        return new PrivateAllIncomesValidatedSourceWorkbook(input, PrivateAllIncomesHeaderMapBuilder.Build(input.Headers));
    }

    ErrorCollection<PrivateAllIncomesValidatedSourceWorkbook> IStage<SourceWorkbook, ErrorCollection<PrivateAllIncomesValidatedSourceWorkbook>>.Execute(SourceWorkbook input)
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
public sealed class PrivateAllIncomesApplyBusinessRulesStage(
    IUniversityKeyResolver universityKeyResolver,
    AccountingSeedPipelineContext? context = null)
    : IApplyBusinessRulesStage<PrivateAllIncomesValidatedSourceWorkbook, PrivateAllIncomesBusinessRulesResult>
{
    public PrivateAllIncomesBusinessRulesResult Execute(PrivateAllIncomesValidatedSourceWorkbook input)
    {
        var rows = new List<PrivateAllIncomesBusinessRow>();
        var issues = new List<ValidationIssue>();
        var dataSource = PrivateAllIncomesValueParser.InferDataSource(input.Source.FilePath);
        var yearType = PrivateAllIncomesValueParser.InferYearType(null, input.Source.FilePath, input.Source.Headers);

        foreach (var row in input.Source.Rows)
        {
            try
            {
                var raw = ReadRawRow(row, input.HeaderMap);
                var universityId = PrivateAllIncomesValueParser.NormalizeUniversityId(raw.UniversityId, raw.SourceRowNumber);
                var universityKey = universityKeyResolver.ResolveRequired(universityId, raw.SourceRowNumber);
                var year = PrivateAllIncomesValueParser.ParseYear(raw.Year, raw.SourceRowNumber);

                rows.Add(new PrivateAllIncomesBusinessRow(raw.SourceRowNumber, year, yearType, dataSource, universityId, universityKey,
                    PrivateAllIncomesValueParser.ParseAmount(raw.TuitionAmount, raw.SourceRowNumber, PrivateAllIncomesField.TuitionAmount),
                    PrivateAllIncomesValueParser.ParsePercent(raw.TuitionPercent, raw.SourceRowNumber, PrivateAllIncomesField.TuitionPercent),
                    PrivateAllIncomesValueParser.ParseAmount(raw.IndustryAmount, raw.SourceRowNumber, PrivateAllIncomesField.IndustryAmount),
                    PrivateAllIncomesValueParser.ParsePercent(raw.IndustryPercent, raw.SourceRowNumber, PrivateAllIncomesField.IndustryPercent),
                    PrivateAllIncomesValueParser.ParseAmount(raw.GrantsAmount, raw.SourceRowNumber, PrivateAllIncomesField.GrantsAmount),
                    PrivateAllIncomesValueParser.ParsePercent(raw.GrantsPercent, raw.SourceRowNumber, PrivateAllIncomesField.GrantsPercent),
                    PrivateAllIncomesValueParser.ParseAmount(raw.ReceivedAmount, raw.SourceRowNumber, PrivateAllIncomesField.ReceivedAmount),
                    PrivateAllIncomesValueParser.ParsePercent(raw.ReceivedPercent, raw.SourceRowNumber, PrivateAllIncomesField.ReceivedPercent),
                    PrivateAllIncomesValueParser.ParseAmount(raw.InterestAmount, raw.SourceRowNumber, PrivateAllIncomesField.InterestAmount),
                    PrivateAllIncomesValueParser.ParsePercent(raw.InterestPercent, raw.SourceRowNumber, PrivateAllIncomesField.InterestPercent),
                    PrivateAllIncomesValueParser.ParseAmount(raw.InvestAmount, raw.SourceRowNumber, PrivateAllIncomesField.InvestAmount),
                    PrivateAllIncomesValueParser.ParsePercent(raw.InvestPercent, raw.SourceRowNumber, PrivateAllIncomesField.InvestPercent),
                    PrivateAllIncomesValueParser.ParseAmount(raw.OtherAmount, raw.SourceRowNumber, PrivateAllIncomesField.OtherAmount),
                    PrivateAllIncomesValueParser.ParsePercent(raw.OtherPercent, raw.SourceRowNumber, PrivateAllIncomesField.OtherPercent),
                    PrivateAllIncomesValueParser.ParseAmount(raw.TotalAmount, raw.SourceRowNumber, PrivateAllIncomesField.TotalAmount),
                    PrivateAllIncomesValueParser.ParsePercent(raw.TotalPercent, raw.SourceRowNumber, PrivateAllIncomesField.TotalPercent)));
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

        return new PrivateAllIncomesBusinessRulesResult(rows, universityKeyResolver.Mode);
    }

    private static PrivateAllIncomesRawRow ReadRawRow(
        WorksheetRow row,
        IReadOnlyDictionary<PrivateAllIncomesField, int> map)
        => new(
            row.RowNumber,
            GetRequired(row, map, PrivateAllIncomesField.Year),
            GetOptional(row, map, PrivateAllIncomesField.EstablishmentType),
            GetOptional(row, map, PrivateAllIncomesField.SchoolCategory),
            GetRequired(row, map, PrivateAllIncomesField.UniversityId),
            GetOptional(row, map, PrivateAllIncomesField.UniversityName),
            GetRequired(row, map, PrivateAllIncomesField.TuitionAmount),
            GetRequired(row, map, PrivateAllIncomesField.TuitionPercent),
            GetRequired(row, map, PrivateAllIncomesField.IndustryAmount),
            GetRequired(row, map, PrivateAllIncomesField.IndustryPercent),
            GetRequired(row, map, PrivateAllIncomesField.GrantsAmount),
            GetRequired(row, map, PrivateAllIncomesField.GrantsPercent),
            GetRequired(row, map, PrivateAllIncomesField.ReceivedAmount),
            GetRequired(row, map, PrivateAllIncomesField.ReceivedPercent),
            GetRequired(row, map, PrivateAllIncomesField.InterestAmount),
            GetRequired(row, map, PrivateAllIncomesField.InterestPercent),
            GetRequired(row, map, PrivateAllIncomesField.InvestAmount),
            GetRequired(row, map, PrivateAllIncomesField.InvestPercent),
            GetRequired(row, map, PrivateAllIncomesField.OtherAmount),
            GetRequired(row, map, PrivateAllIncomesField.OtherPercent),
            GetRequired(row, map, PrivateAllIncomesField.TotalAmount),
            GetRequired(row, map, PrivateAllIncomesField.TotalPercent));

    private static string GetRequired(WorksheetRow row, IReadOnlyDictionary<PrivateAllIncomesField, int> map, PrivateAllIncomesField field)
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

    private static string? GetOptional(WorksheetRow row, IReadOnlyDictionary<PrivateAllIncomesField, int> map, PrivateAllIncomesField field)
        => map.TryGetValue(field, out var index) && index < row.Cells.Count ? row.Cells[index].Trim() : null;

    ErrorCollection<PrivateAllIncomesBusinessRulesResult> IStage<PrivateAllIncomesValidatedSourceWorkbook, ErrorCollection<PrivateAllIncomesBusinessRulesResult>>.Execute(PrivateAllIncomesValidatedSourceWorkbook input)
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
public sealed class PrivateAllIncomesShapeTargetStage(AccountingSeedPipelineContext? context = null)
    : IShapeTargetStage<PrivateAllIncomesBusinessRulesResult, ShapedPrivateAllIncomesBatch>
{
    public ShapedPrivateAllIncomesBatch Execute(PrivateAllIncomesBusinessRulesResult input)
        => new(new PrivateAllIncomesBatch(input.Rows.SelectMany(static row => new[]
        {
            new PrivateAllIncomesRow(row.SourceRowNumber, row.Year, row.YearType, row.DataSource, row.UniversityId, row.UniversityKey, "TUITION", row.TuitionAmount, row.TuitionPercent),
            new PrivateAllIncomesRow(row.SourceRowNumber, row.Year, row.YearType, row.DataSource, row.UniversityId, row.UniversityKey, "INDUSTRY", row.IndustryAmount, row.IndustryPercent),
            new PrivateAllIncomesRow(row.SourceRowNumber, row.Year, row.YearType, row.DataSource, row.UniversityId, row.UniversityKey, "GRANTS", row.GrantsAmount, row.GrantsPercent),
            new PrivateAllIncomesRow(row.SourceRowNumber, row.Year, row.YearType, row.DataSource, row.UniversityId, row.UniversityKey, "RECEIVED", row.ReceivedAmount, row.ReceivedPercent),
            new PrivateAllIncomesRow(row.SourceRowNumber, row.Year, row.YearType, row.DataSource, row.UniversityId, row.UniversityKey, "INTEREST", row.InterestAmount, row.InterestPercent),
            new PrivateAllIncomesRow(row.SourceRowNumber, row.Year, row.YearType, row.DataSource, row.UniversityId, row.UniversityKey, "INVEST", row.InvestAmount, row.InvestPercent),
            new PrivateAllIncomesRow(row.SourceRowNumber, row.Year, row.YearType, row.DataSource, row.UniversityId, row.UniversityKey, "OTHER", row.OtherAmount, row.OtherPercent),
            new PrivateAllIncomesRow(row.SourceRowNumber, row.Year, row.YearType, row.DataSource, row.UniversityId, row.UniversityKey, "TOTAL", row.TotalAmount, row.TotalPercent),
        }).ToArray()), input.UniversityResolutionMode);

    ErrorCollection<ShapedPrivateAllIncomesBatch> IStage<PrivateAllIncomesBusinessRulesResult, ErrorCollection<ShapedPrivateAllIncomesBatch>>.Execute(PrivateAllIncomesBusinessRulesResult input)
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
public sealed class PrivateAllIncomesPrepareWriteStage(AccountingSeedPipelineContext? context = null)
    : IPrepareWriteStage<ShapedPrivateAllIncomesBatch, PrivateAllIncomesWritePlan>
{
    public PrivateAllIncomesWritePlan Execute(PrivateAllIncomesPrepareWriteInput input)
    {
        var rows = input.ShapedBatch.Batch.Rows.Select((row, index) => new PrivateAllIncomesWritePlanRow(
            RptSeq: index,
            TemporaryPrivateAllIncomesKey: $"DRYRUN-PRIVATE-ALL-INCOMES-{index + 1:000000}",
            PrivateAllIncomesSerialKey: 1,
            Year: row.Year,
            YearType: row.YearType,
            DataSource: row.DataSource,
            UniversityKey: row.UniversityKey,
            IncomesType: row.IncomesType,
            Nt: row.Nt,
            IncomesPercent: row.IncomesPercent,
            HaveData: "Y",
            Active: "N",
            TransactionUserKey: "Robot",
            TransactionUserSerialKey: 1)).ToArray();

        return new PrivateAllIncomesWritePlan(
            "ACCOUNTING_PRIVATE_ALL_INCOMES",
            input.DryRun,
            input.ShapedBatch.UniversityResolutionMode,
            rows);
    }

    ErrorCollection<PrivateAllIncomesWritePlan> IStage<ShapedPrivateAllIncomesBatch, ErrorCollection<PrivateAllIncomesWritePlan>>.Execute(ShapedPrivateAllIncomesBatch input)
    {
        var pipelineContext = RequiredContext();
        return AccountingSeedStageExecution.Execute(
            "PrepareWrite",
            Execute,
            new PrivateAllIncomesPrepareWriteInput(input, pipelineContext.Request.Target == ReportPersistenceTarget.Json),
            pipelineContext,
            static source => source.ShapedBatch.Batch.Rows.Count,
            static output => output.Rows.Count);
    }

    private AccountingSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("Commit", StageBoundary.Effect)]
public sealed class PrivateAllIncomesCommitStage(IPrivateAllIncomesPersistence persistence, AccountingSeedPipelineContext? context = null)
    : ICommitStage<PrivateAllIncomesWritePlan, PrivateAllIncomesCommitResult>
{
    public PrivateAllIncomesCommitResult Execute(PrivateAllIncomesCommitInput input)
        => new(persistence.Commit(input.WritePlan, input.Request), input.WritePlan);

    ErrorCollection<PrivateAllIncomesCommitResult> IStage<PrivateAllIncomesWritePlan, ErrorCollection<PrivateAllIncomesCommitResult>>.Execute(PrivateAllIncomesWritePlan input)
    {
        var pipelineContext = RequiredContext();
        return AccountingSeedStageExecution.Execute(
            "Commit",
            Execute,
            new PrivateAllIncomesCommitInput(input, pipelineContext.Request),
            pipelineContext,
            static source => source.WritePlan.Rows.Count,
            static output => output.WritePlan.Rows.Count);
    }

    private AccountingSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("ProjectResult")]
public sealed class PrivateAllIncomesProjectResultStage(AccountingSeedPipelineContext? context = null)
    : IProjectResultStage<PrivateAllIncomesCommitResult, PrivateAllIncomesImportOutcome>
{
    public PrivateAllIncomesImportOutcome Execute(PrivateAllIncomesProjectResultInput input)
        => Project(input);

    private static PrivateAllIncomesImportOutcome Project(PrivateAllIncomesProjectResultInput input)
        => new(
            Success: true,
            TableName: input.CommitResult.WritePlan.TableName,
            SourceRowCount: input.SourceRowCount,
            PreparedRowCount: input.CommitResult.Persistence.PreparedRowCount,
            StageTraces: input.StageTraces,
            Issues: [],
            Persistence: input.CommitResult.Persistence);

    PrivateAllIncomesImportOutcome IStage<PrivateAllIncomesCommitResult, PrivateAllIncomesImportOutcome>.Execute(PrivateAllIncomesCommitResult input)
    {
        var pipelineContext = RequiredContext();
        var outcome = Project(new PrivateAllIncomesProjectResultInput(
            pipelineContext.SourceRowCount,
            pipelineContext.SnapshotStageTraces(),
            input));
        pipelineContext.RecordSuccess("ProjectResult", input.WritePlan.Rows.Count, outcome.PreparedRowCount);
        return outcome with { StageTraces = pipelineContext.SnapshotStageTraces() };
    }

    private AccountingSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

public sealed record PrivateAllIncomesBusinessRulesResult(IReadOnlyList<PrivateAllIncomesBusinessRow> Rows, string UniversityResolutionMode);

public sealed record ShapedPrivateAllIncomesBatch(PrivateAllIncomesBatch Batch, string UniversityResolutionMode);

public sealed record PrivateAllIncomesPrepareWriteInput(ShapedPrivateAllIncomesBatch ShapedBatch, bool DryRun);

public sealed record PrivateAllIncomesProjectResultInput(int SourceRowCount, IReadOnlyList<StageTrace> StageTraces, PrivateAllIncomesCommitResult CommitResult);
