using Infrastructure.Contract.Pipeline;
using Infrastructure.Seed.DataPipeline;
using Infrastructure.Seed.Errors.ServiceErrors;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.Governance;

namespace IPWeb.AccountingImport.Cli.Accounting;

[Stage("ReadSource", StageBoundary.Effect)]
public sealed class PrivateCurrentExpenditureReadSourceStage(OpenXmlWorksheetReader reader, AccountingSeedPipelineContext? context = null)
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
public sealed class PrivateCurrentExpenditureValidateStage(AccountingSeedPipelineContext? context = null)
    : IValidateStage<SourceWorkbook, PrivateCurrentExpenditureValidatedSourceWorkbook>
{
    public PrivateCurrentExpenditureValidatedSourceWorkbook Execute(SourceWorkbook input)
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

        return new PrivateCurrentExpenditureValidatedSourceWorkbook(input, PrivateCurrentExpenditureHeaderMapBuilder.Build(input.Headers));
    }

    ErrorCollection<PrivateCurrentExpenditureValidatedSourceWorkbook> IStage<SourceWorkbook, ErrorCollection<PrivateCurrentExpenditureValidatedSourceWorkbook>>.Execute(SourceWorkbook input)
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
public sealed class PrivateCurrentExpenditureApplyBusinessRulesStage(
    IUniversityKeyResolver universityKeyResolver,
    AccountingSeedPipelineContext? context = null)
    : IApplyBusinessRulesStage<PrivateCurrentExpenditureValidatedSourceWorkbook, PrivateCurrentExpenditureBusinessRulesResult>
{
    private static readonly ExpenditureExpansionSpec[] ExpansionOrder =
    [
        new(PrivateCurrentExpenditureField.PersonnelAmount, PrivateCurrentExpenditureField.PersonnelPercent, "PERSONNEL"),
        new(PrivateCurrentExpenditureField.AgencyAmount, PrivateCurrentExpenditureField.AgencyPercent, "AGENCY"),
        new(PrivateCurrentExpenditureField.DepreciationAmount, PrivateCurrentExpenditureField.DepreciationPercent, "DEPRECIATION"),
        new(PrivateCurrentExpenditureField.ScholarshipAmount, PrivateCurrentExpenditureField.ScholarshipPercent, "SCHOLARSHIP"),
        new(PrivateCurrentExpenditureField.SubsidizeAmount, PrivateCurrentExpenditureField.SubsidizePercent, "SUBSIDIZE"),
        new(PrivateCurrentExpenditureField.MaintenanceAmount, PrivateCurrentExpenditureField.MaintenancePercent, "MAINTENANCE"),
        new(PrivateCurrentExpenditureField.InterestExpenseAmount, PrivateCurrentExpenditureField.InterestExpensePercent, "INTEREST_EXPENSE"),
        new(PrivateCurrentExpenditureField.InvestmentLossAmount, PrivateCurrentExpenditureField.InvestmentLossPercent, "INVESTMENT_LOSS"),
        new(PrivateCurrentExpenditureField.OtherAmount, PrivateCurrentExpenditureField.OtherPercent, "OTHER"),
        new(PrivateCurrentExpenditureField.TotalAmount, PrivateCurrentExpenditureField.TotalPercent, "TOTAL"),
    ];

    public PrivateCurrentExpenditureBusinessRulesResult Execute(PrivateCurrentExpenditureValidatedSourceWorkbook input)
    {
        var rows = new List<PrivateCurrentExpenditureRow>();
        var issues = new List<ValidationIssue>();
        var dataSource = PrivateCurrentExpenditureValueParser.InferDataSource(input.Source.FilePath);
        var yearType = PrivateCurrentExpenditureValueParser.InferYearType(null, input.Source.FilePath, input.Source.Headers);

        foreach (var row in input.Source.Rows)
        {
            try
            {
                var raw = ReadRawRow(row, input.HeaderMap);
                var universityId = PrivateCurrentExpenditureValueParser.NormalizeUniversityId(raw.UniversityId, raw.SourceRowNumber);
                var universityKey = universityKeyResolver.Resolve(universityId, raw.SourceRowNumber);
                var year = PrivateCurrentExpenditureValueParser.ParseYear(raw.Year, raw.SourceRowNumber);

                foreach (var spec in ExpansionOrder)
                {
                    rows.Add(new PrivateCurrentExpenditureRow(
                        raw.SourceRowNumber,
                        year,
                        yearType,
                        dataSource,
                        universityId,
                        universityKey,
                        spec.CurrentExpenditureType,
                        PrivateCurrentExpenditureValueParser.ParseAmount(GetRequired(raw, spec.AmountField), raw.SourceRowNumber, spec.AmountField),
                        PrivateCurrentExpenditureValueParser.ParsePercent(GetRequired(raw, spec.PercentField), raw.SourceRowNumber, spec.PercentField)));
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

        return new PrivateCurrentExpenditureBusinessRulesResult(rows, universityKeyResolver.Mode);
    }

    private static PrivateCurrentExpenditureRawRow ReadRawRow(
        WorksheetRow row,
        IReadOnlyDictionary<PrivateCurrentExpenditureField, int> map)
        => new(
            row.RowNumber,
            GetRequired(row, map, PrivateCurrentExpenditureField.Year),
            GetOptional(row, map, PrivateCurrentExpenditureField.EstablishmentType),
            GetOptional(row, map, PrivateCurrentExpenditureField.SchoolCategory),
            GetRequired(row, map, PrivateCurrentExpenditureField.UniversityId),
            GetOptional(row, map, PrivateCurrentExpenditureField.UniversityName),
            GetRequired(row, map, PrivateCurrentExpenditureField.PersonnelAmount),
            GetRequired(row, map, PrivateCurrentExpenditureField.PersonnelPercent),
            GetRequired(row, map, PrivateCurrentExpenditureField.AgencyAmount),
            GetRequired(row, map, PrivateCurrentExpenditureField.AgencyPercent),
            GetRequired(row, map, PrivateCurrentExpenditureField.DepreciationAmount),
            GetRequired(row, map, PrivateCurrentExpenditureField.DepreciationPercent),
            GetRequired(row, map, PrivateCurrentExpenditureField.ScholarshipAmount),
            GetRequired(row, map, PrivateCurrentExpenditureField.ScholarshipPercent),
            GetRequired(row, map, PrivateCurrentExpenditureField.SubsidizeAmount),
            GetRequired(row, map, PrivateCurrentExpenditureField.SubsidizePercent),
            GetRequired(row, map, PrivateCurrentExpenditureField.MaintenanceAmount),
            GetRequired(row, map, PrivateCurrentExpenditureField.MaintenancePercent),
            GetRequired(row, map, PrivateCurrentExpenditureField.InterestExpenseAmount),
            GetRequired(row, map, PrivateCurrentExpenditureField.InterestExpensePercent),
            GetRequired(row, map, PrivateCurrentExpenditureField.InvestmentLossAmount),
            GetRequired(row, map, PrivateCurrentExpenditureField.InvestmentLossPercent),
            GetRequired(row, map, PrivateCurrentExpenditureField.OtherAmount),
            GetRequired(row, map, PrivateCurrentExpenditureField.OtherPercent),
            GetRequired(row, map, PrivateCurrentExpenditureField.TotalAmount),
            GetRequired(row, map, PrivateCurrentExpenditureField.TotalPercent));

    private static string GetRequired(WorksheetRow row, IReadOnlyDictionary<PrivateCurrentExpenditureField, int> map, PrivateCurrentExpenditureField field)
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

    private static string? GetOptional(WorksheetRow row, IReadOnlyDictionary<PrivateCurrentExpenditureField, int> map, PrivateCurrentExpenditureField field)
        => map.TryGetValue(field, out var index) && index < row.Cells.Count ? row.Cells[index].Trim() : null;

    private static string GetRequired(PrivateCurrentExpenditureRawRow row, PrivateCurrentExpenditureField field)
        => GetOptional(row, field)
           ?? throw new AccountingImportException(
           [
               new("MissingCellValue", $"Missing required value for {field}.", row.SourceRowNumber, field.ToString()),
           ]);

    private static string? GetOptional(PrivateCurrentExpenditureRawRow row, PrivateCurrentExpenditureField field)
        => field switch
        {
            PrivateCurrentExpenditureField.PersonnelAmount => row.PersonnelAmount,
            PrivateCurrentExpenditureField.PersonnelPercent => row.PersonnelPercent,
            PrivateCurrentExpenditureField.AgencyAmount => row.AgencyAmount,
            PrivateCurrentExpenditureField.AgencyPercent => row.AgencyPercent,
            PrivateCurrentExpenditureField.DepreciationAmount => row.DepreciationAmount,
            PrivateCurrentExpenditureField.DepreciationPercent => row.DepreciationPercent,
            PrivateCurrentExpenditureField.ScholarshipAmount => row.ScholarshipAmount,
            PrivateCurrentExpenditureField.ScholarshipPercent => row.ScholarshipPercent,
            PrivateCurrentExpenditureField.SubsidizeAmount => row.SubsidizeAmount,
            PrivateCurrentExpenditureField.SubsidizePercent => row.SubsidizePercent,
            PrivateCurrentExpenditureField.MaintenanceAmount => row.MaintenanceAmount,
            PrivateCurrentExpenditureField.MaintenancePercent => row.MaintenancePercent,
            PrivateCurrentExpenditureField.InterestExpenseAmount => row.InterestExpenseAmount,
            PrivateCurrentExpenditureField.InterestExpensePercent => row.InterestExpensePercent,
            PrivateCurrentExpenditureField.InvestmentLossAmount => row.InvestmentLossAmount,
            PrivateCurrentExpenditureField.InvestmentLossPercent => row.InvestmentLossPercent,
            PrivateCurrentExpenditureField.OtherAmount => row.OtherAmount,
            PrivateCurrentExpenditureField.OtherPercent => row.OtherPercent,
            PrivateCurrentExpenditureField.TotalAmount => row.TotalAmount,
            PrivateCurrentExpenditureField.TotalPercent => row.TotalPercent,
            _ => null,
        };

    private sealed record ExpenditureExpansionSpec(PrivateCurrentExpenditureField AmountField, PrivateCurrentExpenditureField PercentField, string CurrentExpenditureType);

    ErrorCollection<PrivateCurrentExpenditureBusinessRulesResult> IStage<PrivateCurrentExpenditureValidatedSourceWorkbook, ErrorCollection<PrivateCurrentExpenditureBusinessRulesResult>>.Execute(PrivateCurrentExpenditureValidatedSourceWorkbook input)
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
public sealed class PrivateCurrentExpenditureShapeTargetStage(AccountingSeedPipelineContext? context = null)
    : IShapeTargetStage<PrivateCurrentExpenditureBusinessRulesResult, ShapedPrivateCurrentExpenditureBatch>
{
    public ShapedPrivateCurrentExpenditureBatch Execute(PrivateCurrentExpenditureBusinessRulesResult input)
        => new(new PrivateCurrentExpenditureBatch(input.Rows), input.UniversityResolutionMode);

    ErrorCollection<ShapedPrivateCurrentExpenditureBatch> IStage<PrivateCurrentExpenditureBusinessRulesResult, ErrorCollection<ShapedPrivateCurrentExpenditureBatch>>.Execute(PrivateCurrentExpenditureBusinessRulesResult input)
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
public sealed class PrivateCurrentExpenditurePrepareWriteStage(AccountingSeedPipelineContext? context = null)
    : IPrepareWriteStage<ShapedPrivateCurrentExpenditureBatch, PrivateCurrentExpenditureWritePlan>
{
    public PrivateCurrentExpenditureWritePlan Execute(PrivateCurrentExpenditurePrepareWriteInput input)
    {
        var rows = input.ShapedBatch.Batch.Rows.Select((row, index) => new PrivateCurrentExpenditureWritePlanRow(
            RptSeq: index,
            TemporaryCurrentExpenditureKey: $"DRYRUN-PRIVATE-CURRENT-EXPENDITURE-{index + 1:000000}",
            CurrentExpenditureSerialKey: 1,
            Year: row.Year,
            YearType: row.YearType,
            DataSource: row.DataSource,
            UniversityKey: row.UniversityKey,
            CurrentExpenditureType: row.CurrentExpenditureType,
            Nt: row.Nt,
            ExpenditurePercent: row.ExpenditurePercent,
            HaveData: "Y",
            Active: "N",
            TransactionUserKey: "Robot",
            TransactionUserSerialKey: 1)).ToArray();

        return new PrivateCurrentExpenditureWritePlan(
            "ACCOUNTING_PRIVATE_CURRENT_EXPENDITURE",
            input.DryRun,
            input.ShapedBatch.UniversityResolutionMode,
            rows);
    }

    ErrorCollection<PrivateCurrentExpenditureWritePlan> IStage<ShapedPrivateCurrentExpenditureBatch, ErrorCollection<PrivateCurrentExpenditureWritePlan>>.Execute(ShapedPrivateCurrentExpenditureBatch input)
    {
        var pipelineContext = RequiredContext();
        return AccountingSeedStageExecution.Execute(
            "PrepareWrite",
            Execute,
            new PrivateCurrentExpenditurePrepareWriteInput(input, pipelineContext.Request.Target == ReportPersistenceTarget.Json),
            pipelineContext,
            static source => source.ShapedBatch.Batch.Rows.Count,
            static output => output.Rows.Count);
    }

    private AccountingSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("Commit", StageBoundary.Effect)]
public sealed class PrivateCurrentExpenditureCommitStage(IPrivateCurrentExpenditurePersistence persistence, AccountingSeedPipelineContext? context = null)
    : ICommitStage<PrivateCurrentExpenditureWritePlan, PrivateCurrentExpenditureCommitResult>
{
    public PrivateCurrentExpenditureCommitResult Execute(PrivateCurrentExpenditureCommitInput input)
        => new(persistence.Commit(input.WritePlan, input.Request), input.WritePlan);

    ErrorCollection<PrivateCurrentExpenditureCommitResult> IStage<PrivateCurrentExpenditureWritePlan, ErrorCollection<PrivateCurrentExpenditureCommitResult>>.Execute(PrivateCurrentExpenditureWritePlan input)
    {
        var pipelineContext = RequiredContext();
        return AccountingSeedStageExecution.Execute(
            "Commit",
            Execute,
            new PrivateCurrentExpenditureCommitInput(input, pipelineContext.Request),
            pipelineContext,
            static source => source.WritePlan.Rows.Count,
            static output => output.WritePlan.Rows.Count);
    }

    private AccountingSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("ProjectResult")]
public sealed class PrivateCurrentExpenditureProjectResultStage(AccountingSeedPipelineContext? context = null)
    : IProjectResultStage<PrivateCurrentExpenditureCommitResult, PrivateCurrentExpenditureImportOutcome>
{
    public PrivateCurrentExpenditureImportOutcome Execute(PrivateCurrentExpenditureProjectResultInput input)
        => Project(input);

    private static PrivateCurrentExpenditureImportOutcome Project(PrivateCurrentExpenditureProjectResultInput input)
        => new(
            Success: true,
            TableName: input.CommitResult.WritePlan.TableName,
            SourceRowCount: input.SourceRowCount,
            PreparedRowCount: input.CommitResult.Persistence.PreparedRowCount,
            StageTraces: input.StageTraces,
            Issues: [],
            Persistence: input.CommitResult.Persistence);

    PrivateCurrentExpenditureImportOutcome IStage<PrivateCurrentExpenditureCommitResult, PrivateCurrentExpenditureImportOutcome>.Execute(PrivateCurrentExpenditureCommitResult input)
    {
        var pipelineContext = RequiredContext();
        var outcome = Project(new PrivateCurrentExpenditureProjectResultInput(
            pipelineContext.SourceRowCount,
            pipelineContext.SnapshotStageTraces(),
            input));
        pipelineContext.RecordSuccess("ProjectResult", input.WritePlan.Rows.Count, outcome.PreparedRowCount);
        return outcome with { StageTraces = pipelineContext.SnapshotStageTraces() };
    }

    private AccountingSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

public sealed record PrivateCurrentExpenditureBusinessRulesResult(IReadOnlyList<PrivateCurrentExpenditureRow> Rows, string UniversityResolutionMode);

public sealed record ShapedPrivateCurrentExpenditureBatch(PrivateCurrentExpenditureBatch Batch, string UniversityResolutionMode);

public sealed record PrivateCurrentExpenditurePrepareWriteInput(ShapedPrivateCurrentExpenditureBatch ShapedBatch, bool DryRun);

public sealed record PrivateCurrentExpenditureProjectResultInput(int SourceRowCount, IReadOnlyList<StageTrace> StageTraces, PrivateCurrentExpenditureCommitResult CommitResult);
