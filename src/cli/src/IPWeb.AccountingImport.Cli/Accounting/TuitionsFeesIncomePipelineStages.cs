using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.Governance;
using IPWeb.AccountingImport.Contracts.Pipeline;

namespace IPWeb.AccountingImport.Cli.Accounting;

[Stage("ReadSource", StageBoundary.Effect)]
public sealed class TuitionsFeesIncomeReadSourceStage(OpenXmlWorksheetReader reader) : IStage<ImportRequest, SourceWorkbook>
{
    public SourceWorkbook Execute(ImportRequest input) => reader.Read(input);
}

[Stage("Validate")]
public sealed class TuitionsFeesIncomeValidateStage : IStage<SourceWorkbook, TuitionsFeesIncomeValidatedSourceWorkbook>
{
    public TuitionsFeesIncomeValidatedSourceWorkbook Execute(SourceWorkbook input)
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

        return new TuitionsFeesIncomeValidatedSourceWorkbook(input, TuitionsFeesIncomeHeaderMapBuilder.Build(input.Headers));
    }
}

[Stage("ApplyBusinessRules")]
public sealed class TuitionsFeesIncomeApplyBusinessRulesStage(IUniversityKeyResolver universityKeyResolver)
    : IStage<TuitionsFeesIncomeValidatedSourceWorkbook, TuitionsFeesIncomeBusinessRulesResult>
{
    public TuitionsFeesIncomeBusinessRulesResult Execute(TuitionsFeesIncomeValidatedSourceWorkbook input)
    {
        var rows = new List<TuitionsFeesIncomeRow>();
        var issues = new List<ValidationIssue>();
        var dataSource = TuitionsFeesIncomeValueParser.InferDataSource(input.Source.FilePath);
        var percentMultiplyBy100 = TuitionsFeesIncomeHeaderMapBuilder.ShouldMultiplyPercentBy100(input.Source.Headers, input.HeaderMap);

        foreach (var row in input.Source.Rows)
        {
            try
            {
                var raw = ReadRawRow(row, input.HeaderMap, percentMultiplyBy100);
                var universityId = TuitionsFeesIncomeValueParser.NormalizeUniversityId(raw.UniversityId, raw.SourceRowNumber);
                var yearType = TuitionsFeesIncomeValueParser.InferYearType(
                    raw.EstablishmentType,
                    input.Source.FilePath,
                    input.Source.Headers);

                rows.Add(new TuitionsFeesIncomeRow(
                    raw.SourceRowNumber,
                    TuitionsFeesIncomeValueParser.ParseYear(raw.Year, raw.SourceRowNumber),
                    yearType,
                    dataSource,
                    universityId,
                    universityKeyResolver.Resolve(universityId, raw.SourceRowNumber),
                    raw.UniversityName,
                    TuitionsFeesIncomeValueParser.ParseAmount(raw.TuitionIncome, raw.SourceRowNumber, TuitionsFeesIncomeField.TuitionIncome),
                    TuitionsFeesIncomeValueParser.ParseAmount(raw.TotalIncome, raw.SourceRowNumber, TuitionsFeesIncomeField.TotalIncome),
                    TuitionsFeesIncomeValueParser.ParsePercent(raw.IncomePercent, raw.IncomePercentMultiplyBy100, raw.SourceRowNumber)));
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

        return new TuitionsFeesIncomeBusinessRulesResult(rows, universityKeyResolver.Mode);
    }

    private static TuitionsFeesIncomeRawRow ReadRawRow(
        WorksheetRow row,
        IReadOnlyDictionary<TuitionsFeesIncomeField, int> map,
        bool percentMultiplyBy100)
        => new(
            row.RowNumber,
            GetRequired(row, map, TuitionsFeesIncomeField.Year),
            GetOptional(row, map, TuitionsFeesIncomeField.EstablishmentType),
            GetOptional(row, map, TuitionsFeesIncomeField.SchoolCategory),
            GetRequired(row, map, TuitionsFeesIncomeField.UniversityId),
            GetOptional(row, map, TuitionsFeesIncomeField.UniversityName),
            GetRequired(row, map, TuitionsFeesIncomeField.TuitionIncome),
            GetRequired(row, map, TuitionsFeesIncomeField.TotalIncome),
            GetRequired(row, map, TuitionsFeesIncomeField.IncomePercent),
            percentMultiplyBy100);

    private static string GetRequired(WorksheetRow row, IReadOnlyDictionary<TuitionsFeesIncomeField, int> map, TuitionsFeesIncomeField field)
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

    private static string? GetOptional(WorksheetRow row, IReadOnlyDictionary<TuitionsFeesIncomeField, int> map, TuitionsFeesIncomeField field)
        => map.TryGetValue(field, out var index) && index < row.Cells.Count ? row.Cells[index].Trim() : null;
}

[Stage("ShapeTarget")]
public sealed class TuitionsFeesIncomeShapeTargetStage : IStage<TuitionsFeesIncomeBusinessRulesResult, ShapedTuitionsFeesIncomeBatch>
{
    public ShapedTuitionsFeesIncomeBatch Execute(TuitionsFeesIncomeBusinessRulesResult input)
        => new(new TuitionsFeesIncomeBatch(input.Rows), input.UniversityResolutionMode);
}

[Stage("PrepareWrite")]
public sealed class TuitionsFeesIncomePrepareWriteStage : IStage<TuitionsFeesIncomePrepareWriteInput, TuitionsFeesIncomeWritePlan>
{
    public TuitionsFeesIncomeWritePlan Execute(TuitionsFeesIncomePrepareWriteInput input)
    {
        var rows = input.ShapedBatch.Batch.Rows.Select((row, index) => new TuitionsFeesIncomeWritePlanRow(
            TemporaryIncomeKey: $"DRYRUN-INCOME-{index + 1:000000}",
            IncomeSerialKey: 1,
            Year: row.Year,
            YearType: row.YearType,
            DataSource: row.DataSource,
            UniversityKey: row.UniversityKey,
            TuitionIncome: row.TuitionIncome,
            TotalIncome: row.TotalIncome,
            IncomePercent: row.IncomePercent,
            HaveData: "Y",
            Active: "N",
            TransactionUserKey: "Robot",
            TransactionUserSerialKey: 1)).ToArray();

        return new TuitionsFeesIncomeWritePlan(
            "ACCOUNTING_TUITIONS_FEES_INCOME",
            input.DryRun,
            input.ShapedBatch.UniversityResolutionMode,
            rows);
    }
}

[Stage("Commit", StageBoundary.Effect)]
public sealed class TuitionsFeesIncomeCommitStage(ITuitionsFeesIncomePersistence persistence)
    : IStage<TuitionsFeesIncomeCommitInput, TuitionsFeesIncomeCommitResult>
{
    public TuitionsFeesIncomeCommitResult Execute(TuitionsFeesIncomeCommitInput input)
        => new(persistence.Commit(input.WritePlan, input.Request), input.WritePlan);
}

[Stage("ProjectResult")]
public sealed class TuitionsFeesIncomeProjectResultStage : IStage<TuitionsFeesIncomeProjectResultInput, TuitionsFeesIncomeImportOutcome>
{
    public TuitionsFeesIncomeImportOutcome Execute(TuitionsFeesIncomeProjectResultInput input)
        => new(
            Success: true,
            TableName: input.CommitResult.WritePlan.TableName,
            SourceRowCount: input.SourceRowCount,
            PreparedRowCount: input.CommitResult.Persistence.PreparedRowCount,
            StageTraces: input.StageTraces,
            Issues: [],
            Persistence: input.CommitResult.Persistence);
}

public sealed record TuitionsFeesIncomeBusinessRulesResult(IReadOnlyList<TuitionsFeesIncomeRow> Rows, string UniversityResolutionMode);

public sealed record ShapedTuitionsFeesIncomeBatch(TuitionsFeesIncomeBatch Batch, string UniversityResolutionMode);

public sealed record TuitionsFeesIncomePrepareWriteInput(ShapedTuitionsFeesIncomeBatch ShapedBatch, bool DryRun);

public sealed record TuitionsFeesIncomeProjectResultInput(int SourceRowCount, IReadOnlyList<StageTrace> StageTraces, TuitionsFeesIncomeCommitResult CommitResult);
