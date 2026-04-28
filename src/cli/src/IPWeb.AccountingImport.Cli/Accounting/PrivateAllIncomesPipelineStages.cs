using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.Governance;
using IPWeb.AccountingImport.Contracts.Pipeline;

namespace IPWeb.AccountingImport.Cli.Accounting;

[Stage("ReadSource", StageBoundary.Effect)]
public sealed class PrivateAllIncomesReadSourceStage(OpenXmlWorksheetReader reader) : IStage<ImportRequest, SourceWorkbook>
{
    public SourceWorkbook Execute(ImportRequest input) => reader.Read(input);
}

[Stage("Validate")]
public sealed class PrivateAllIncomesValidateStage : IStage<SourceWorkbook, PrivateAllIncomesValidatedSourceWorkbook>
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
}

[Stage("ApplyBusinessRules")]
public sealed class PrivateAllIncomesApplyBusinessRulesStage(IUniversityKeyResolver universityKeyResolver)
    : IStage<PrivateAllIncomesValidatedSourceWorkbook, PrivateAllIncomesBusinessRulesResult>
{
    private static readonly IncomeExpansionSpec[] ExpansionOrder =
    [
        new(PrivateAllIncomesField.TuitionAmount, PrivateAllIncomesField.TuitionPercent, "TUITION"),
        new(PrivateAllIncomesField.IndustryAmount, PrivateAllIncomesField.IndustryPercent, "INDUSTRY"),
        new(PrivateAllIncomesField.GrantsAmount, PrivateAllIncomesField.GrantsPercent, "GRANTS"),
        new(PrivateAllIncomesField.ReceivedAmount, PrivateAllIncomesField.ReceivedPercent, "RECEIVED"),
        new(PrivateAllIncomesField.InterestAmount, PrivateAllIncomesField.InterestPercent, "INTEREST"),
        new(PrivateAllIncomesField.InvestAmount, PrivateAllIncomesField.InvestPercent, "INVEST"),
        new(PrivateAllIncomesField.OtherAmount, PrivateAllIncomesField.OtherPercent, "OTHER"),
        new(PrivateAllIncomesField.TotalAmount, PrivateAllIncomesField.TotalPercent, "TOTAL"),
    ];

    public PrivateAllIncomesBusinessRulesResult Execute(PrivateAllIncomesValidatedSourceWorkbook input)
    {
        var rows = new List<PrivateAllIncomesRow>();
        var issues = new List<ValidationIssue>();
        var dataSource = PrivateAllIncomesValueParser.InferDataSource(input.Source.FilePath);
        var yearType = PrivateAllIncomesValueParser.InferYearType(null, input.Source.FilePath, input.Source.Headers);

        foreach (var row in input.Source.Rows)
        {
            try
            {
                var raw = ReadRawRow(row, input.HeaderMap);
                var universityId = PrivateAllIncomesValueParser.NormalizeUniversityId(raw.UniversityId, raw.SourceRowNumber);
                var universityKey = universityKeyResolver.Resolve(universityId, raw.SourceRowNumber);
                var year = PrivateAllIncomesValueParser.ParseYear(raw.Year, raw.SourceRowNumber);

                foreach (var spec in ExpansionOrder)
                {
                    rows.Add(new PrivateAllIncomesRow(
                        raw.SourceRowNumber,
                        year,
                        yearType,
                        dataSource,
                        universityId,
                        universityKey,
                        spec.IncomesType,
                        PrivateAllIncomesValueParser.ParseAmount(GetRequired(raw, spec.AmountField), raw.SourceRowNumber, spec.AmountField),
                        PrivateAllIncomesValueParser.ParsePercent(GetRequired(raw, spec.PercentField), raw.SourceRowNumber, spec.PercentField)));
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

    private static string GetRequired(PrivateAllIncomesRawRow row, PrivateAllIncomesField field)
        => GetOptional(row, field)
           ?? throw new AccountingImportException(
           [
               new("MissingCellValue", $"Missing required value for {field}.", row.SourceRowNumber, field.ToString()),
           ]);

    private static string? GetOptional(PrivateAllIncomesRawRow row, PrivateAllIncomesField field)
        => field switch
        {
            PrivateAllIncomesField.TuitionAmount => row.TuitionAmount,
            PrivateAllIncomesField.TuitionPercent => row.TuitionPercent,
            PrivateAllIncomesField.IndustryAmount => row.IndustryAmount,
            PrivateAllIncomesField.IndustryPercent => row.IndustryPercent,
            PrivateAllIncomesField.GrantsAmount => row.GrantsAmount,
            PrivateAllIncomesField.GrantsPercent => row.GrantsPercent,
            PrivateAllIncomesField.ReceivedAmount => row.ReceivedAmount,
            PrivateAllIncomesField.ReceivedPercent => row.ReceivedPercent,
            PrivateAllIncomesField.InterestAmount => row.InterestAmount,
            PrivateAllIncomesField.InterestPercent => row.InterestPercent,
            PrivateAllIncomesField.InvestAmount => row.InvestAmount,
            PrivateAllIncomesField.InvestPercent => row.InvestPercent,
            PrivateAllIncomesField.OtherAmount => row.OtherAmount,
            PrivateAllIncomesField.OtherPercent => row.OtherPercent,
            PrivateAllIncomesField.TotalAmount => row.TotalAmount,
            PrivateAllIncomesField.TotalPercent => row.TotalPercent,
            _ => null,
        };

    private sealed record IncomeExpansionSpec(PrivateAllIncomesField AmountField, PrivateAllIncomesField PercentField, string IncomesType);
}

[Stage("ShapeTarget")]
public sealed class PrivateAllIncomesShapeTargetStage : IStage<PrivateAllIncomesBusinessRulesResult, ShapedPrivateAllIncomesBatch>
{
    public ShapedPrivateAllIncomesBatch Execute(PrivateAllIncomesBusinessRulesResult input)
        => new(new PrivateAllIncomesBatch(input.Rows), input.UniversityResolutionMode);
}

[Stage("PrepareWrite")]
public sealed class PrivateAllIncomesPrepareWriteStage : IStage<PrivateAllIncomesPrepareWriteInput, PrivateAllIncomesWritePlan>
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
}

[Stage("Commit", StageBoundary.Effect)]
public sealed class PrivateAllIncomesCommitStage(IPrivateAllIncomesPersistence persistence)
    : IStage<PrivateAllIncomesCommitInput, PrivateAllIncomesCommitResult>
{
    public PrivateAllIncomesCommitResult Execute(PrivateAllIncomesCommitInput input)
        => new(persistence.Commit(input.WritePlan, input.Request), input.WritePlan);
}

[Stage("ProjectResult")]
public sealed class PrivateAllIncomesProjectResultStage : IStage<PrivateAllIncomesProjectResultInput, PrivateAllIncomesImportOutcome>
{
    public PrivateAllIncomesImportOutcome Execute(PrivateAllIncomesProjectResultInput input)
        => new(
            Success: true,
            TableName: input.CommitResult.WritePlan.TableName,
            SourceRowCount: input.SourceRowCount,
            PreparedRowCount: input.CommitResult.Persistence.PreparedRowCount,
            StageTraces: input.StageTraces,
            Issues: [],
            Persistence: input.CommitResult.Persistence);
}

public sealed record PrivateAllIncomesBusinessRulesResult(IReadOnlyList<PrivateAllIncomesRow> Rows, string UniversityResolutionMode);

public sealed record ShapedPrivateAllIncomesBatch(PrivateAllIncomesBatch Batch, string UniversityResolutionMode);

public sealed record PrivateAllIncomesPrepareWriteInput(ShapedPrivateAllIncomesBatch ShapedBatch, bool DryRun);

public sealed record PrivateAllIncomesProjectResultInput(int SourceRowCount, IReadOnlyList<StageTrace> StageTraces, PrivateAllIncomesCommitResult CommitResult);
