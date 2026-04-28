using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.Governance;
using IPWeb.AccountingImport.Contracts.Pipeline;

namespace IPWeb.AccountingImport.Cli.Accounting;

[Stage("ReadSource", StageBoundary.Effect)]
public sealed class BalanceOfPaymentsReadSourceStage(OpenXmlWorksheetReader reader) : IStage<ImportRequest, SourceWorkbook>
{
    public SourceWorkbook Execute(ImportRequest input) => reader.Read(input);
}

[Stage("Validate")]
public sealed class BalanceOfPaymentsValidateStage : IStage<SourceWorkbook, BalanceOfPaymentsValidatedSourceWorkbook>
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
}

[Stage("ApplyBusinessRules")]
public sealed class BalanceOfPaymentsApplyBusinessRulesStage(IUniversityKeyResolver universityKeyResolver)
    : IStage<BalanceOfPaymentsValidatedSourceWorkbook, BalanceOfPaymentsBusinessRulesResult>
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
                var universityKey = universityKeyResolver.Resolve(universityId, raw.SourceRowNumber);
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
}

[Stage("ShapeTarget")]
public sealed class BalanceOfPaymentsShapeTargetStage : IStage<BalanceOfPaymentsBusinessRulesResult, ShapedBalanceOfPaymentsBatch>
{
    public ShapedBalanceOfPaymentsBatch Execute(BalanceOfPaymentsBusinessRulesResult input)
        => new(new BalanceOfPaymentsBatch(input.Rows), input.UniversityResolutionMode);
}

[Stage("PrepareWrite")]
public sealed class BalanceOfPaymentsPrepareWriteStage : IStage<BalanceOfPaymentsPrepareWriteInput, BalanceOfPaymentsWritePlan>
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
}

[Stage("Commit", StageBoundary.Effect)]
public sealed class BalanceOfPaymentsCommitStage(IBalanceOfPaymentsPersistence persistence)
    : IStage<BalanceOfPaymentsCommitInput, BalanceOfPaymentsCommitResult>
{
    public BalanceOfPaymentsCommitResult Execute(BalanceOfPaymentsCommitInput input)
        => new(persistence.Commit(input.WritePlan, input.Request), input.WritePlan);
}

[Stage("ProjectResult")]
public sealed class BalanceOfPaymentsProjectResultStage : IStage<BalanceOfPaymentsProjectResultInput, BalanceOfPaymentsImportOutcome>
{
    public BalanceOfPaymentsImportOutcome Execute(BalanceOfPaymentsProjectResultInput input)
        => new(
            Success: true,
            TableName: input.CommitResult.WritePlan.TableName,
            SourceRowCount: input.SourceRowCount,
            PreparedRowCount: input.CommitResult.Persistence.PreparedRowCount,
            StageTraces: input.StageTraces,
            Issues: [],
            Persistence: input.CommitResult.Persistence);
}

public sealed record BalanceOfPaymentsBusinessRulesResult(IReadOnlyList<BalanceOfPaymentsRow> Rows, string UniversityResolutionMode);

public sealed record ShapedBalanceOfPaymentsBatch(BalanceOfPaymentsBatch Batch, string UniversityResolutionMode);

public sealed record BalanceOfPaymentsPrepareWriteInput(ShapedBalanceOfPaymentsBatch ShapedBatch, bool DryRun);

public sealed record BalanceOfPaymentsProjectResultInput(int SourceRowCount, IReadOnlyList<StageTrace> StageTraces, BalanceOfPaymentsCommitResult CommitResult);
