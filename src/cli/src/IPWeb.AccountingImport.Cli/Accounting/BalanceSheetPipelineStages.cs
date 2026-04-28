using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.Governance;
using IPWeb.AccountingImport.Contracts.Pipeline;

namespace IPWeb.AccountingImport.Cli.Accounting;

[Stage("ReadSource", StageBoundary.Effect)]
public sealed class BalanceSheetReadSourceStage(OpenXmlWorksheetReader reader) : IStage<ImportRequest, SourceWorkbook>
{
    public SourceWorkbook Execute(ImportRequest input) => reader.Read(input);
}

[Stage("Validate")]
public sealed class BalanceSheetValidateStage : IStage<SourceWorkbook, BalanceSheetValidatedSourceWorkbook>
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
}

[Stage("ApplyBusinessRules")]
public sealed class BalanceSheetApplyBusinessRulesStage(IUniversityKeyResolver universityKeyResolver)
    : IStage<BalanceSheetValidatedSourceWorkbook, BalanceSheetBusinessRulesResult>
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
                    universityKeyResolver.Resolve(universityId, raw.SourceRowNumber),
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
}

[Stage("ShapeTarget")]
public sealed class BalanceSheetShapeTargetStage : IStage<BalanceSheetBusinessRulesResult, ShapedBalanceSheetBatch>
{
    public ShapedBalanceSheetBatch Execute(BalanceSheetBusinessRulesResult input)
        => new(new BalanceSheetBatch(input.Rows), input.UniversityResolutionMode);
}

[Stage("PrepareWrite")]
public sealed class BalanceSheetPrepareWriteStage : IStage<BalanceSheetPrepareWriteInput, BalanceSheetWritePlan>
{
    public BalanceSheetWritePlan Execute(BalanceSheetPrepareWriteInput input)
    {
        var rows = input.ShapedBatch.Batch.Rows.Select((row, index) => new BalanceSheetWritePlanRow(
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
}

[Stage("Commit", StageBoundary.Effect)]
public sealed class BalanceSheetCommitStage(IBalanceSheetPersistence persistence) : IStage<BalanceSheetCommitInput, BalanceSheetCommitResult>
{
    public BalanceSheetCommitResult Execute(BalanceSheetCommitInput input)
        => new(persistence.Commit(input.WritePlan, input.Request), input.WritePlan);
}

[Stage("ProjectResult")]
public sealed class BalanceSheetProjectResultStage : IStage<BalanceSheetProjectResultInput, BalanceSheetImportOutcome>
{
    public BalanceSheetImportOutcome Execute(BalanceSheetProjectResultInput input)
        => new(
            Success: true,
            TableName: input.CommitResult.WritePlan.TableName,
            SourceRowCount: input.SourceRowCount,
            PreparedRowCount: input.CommitResult.Persistence.PreparedRowCount,
            StageTraces: input.StageTraces,
            Issues: [],
            Persistence: input.CommitResult.Persistence);
}

public sealed record BalanceSheetBusinessRulesResult(IReadOnlyList<BalanceSheetRow> Rows, string UniversityResolutionMode);

public sealed record ShapedBalanceSheetBatch(BalanceSheetBatch Batch, string UniversityResolutionMode);

public sealed record BalanceSheetPrepareWriteInput(ShapedBalanceSheetBatch ShapedBatch, bool DryRun);

public sealed record BalanceSheetProjectResultInput(int SourceRowCount, IReadOnlyList<StageTrace> StageTraces, BalanceSheetCommitResult CommitResult);
