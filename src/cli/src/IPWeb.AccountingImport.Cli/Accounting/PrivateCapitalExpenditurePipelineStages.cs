using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.Governance;
using IPWeb.AccountingImport.Contracts.Pipeline;

namespace IPWeb.AccountingImport.Cli.Accounting;

[Stage("ReadSource", StageBoundary.Effect)]
public sealed class PrivateCapitalExpenditureReadSourceStage(OpenXmlWorksheetReader reader) : IStage<ImportRequest, SourceWorkbook>
{
    public SourceWorkbook Execute(ImportRequest input) => reader.Read(input);
}

[Stage("Validate")]
public sealed class PrivateCapitalExpenditureValidateStage : IStage<SourceWorkbook, PrivateCapitalExpenditureValidatedSourceWorkbook>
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
}

[Stage("ApplyBusinessRules")]
public sealed class PrivateCapitalExpenditureApplyBusinessRulesStage(IUniversityKeyResolver universityKeyResolver)
    : IStage<PrivateCapitalExpenditureValidatedSourceWorkbook, PrivateCapitalExpenditureBusinessRulesResult>
{
    private static readonly CapitalExpenditureExpansionSpec[] ExpansionOrder =
    [
        new(PrivateCapitalExpenditureField.EquipmentAmount, "EQUIPMENT"),
        new(PrivateCapitalExpenditureField.LibearyAmount, "LIBEARY"),
        new(PrivateCapitalExpenditureField.IntangibleAmount, "INTANGIBLE"),
        new(PrivateCapitalExpenditureField.LandAmount, "LAND"),
        new(PrivateCapitalExpenditureField.BuildingAmount, "BUILDING"),
        new(PrivateCapitalExpenditureField.OtherAmount, "OTHER"),
        new(PrivateCapitalExpenditureField.TotalAmount, "TOTAL"),
    ];

    public PrivateCapitalExpenditureBusinessRulesResult Execute(PrivateCapitalExpenditureValidatedSourceWorkbook input)
    {
        var rows = new List<PrivateCapitalExpenditureRow>();
        var issues = new List<ValidationIssue>();
        var dataSource = PrivateCapitalExpenditureValueParser.InferDataSource(input.Source.FilePath);
        var yearType = PrivateCapitalExpenditureValueParser.InferYearType(null, input.Source.FilePath, input.Source.Headers);

        foreach (var row in input.Source.Rows)
        {
            try
            {
                var raw = ReadRawRow(row, input.HeaderMap);
                var universityId = PrivateCapitalExpenditureValueParser.NormalizeUniversityId(raw.UniversityId, raw.SourceRowNumber);
                var universityKey = universityKeyResolver.Resolve(universityId, raw.SourceRowNumber);
                var year = PrivateCapitalExpenditureValueParser.ParseYear(raw.Year, raw.SourceRowNumber);

                foreach (var spec in ExpansionOrder)
                {
                    rows.Add(new PrivateCapitalExpenditureRow(
                        raw.SourceRowNumber,
                        year,
                        yearType,
                        dataSource,
                        universityId,
                        universityKey,
                        spec.CapitalExpenditureType,
                        PrivateCapitalExpenditureValueParser.ParseAmount(GetRequired(raw, spec.AmountField), raw.SourceRowNumber, spec.AmountField)));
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

    private static string GetRequired(PrivateCapitalExpenditureRawRow row, PrivateCapitalExpenditureField field)
        => GetOptional(row, field)
           ?? throw new AccountingImportException(
           [
               new("MissingCellValue", $"Missing required value for {field}.", row.SourceRowNumber, field.ToString()),
           ]);

    private static string? GetOptional(PrivateCapitalExpenditureRawRow row, PrivateCapitalExpenditureField field)
        => field switch
        {
            PrivateCapitalExpenditureField.EquipmentAmount => row.EquipmentAmount,
            PrivateCapitalExpenditureField.LibearyAmount => row.LibearyAmount,
            PrivateCapitalExpenditureField.IntangibleAmount => row.IntangibleAmount,
            PrivateCapitalExpenditureField.LandAmount => row.LandAmount,
            PrivateCapitalExpenditureField.BuildingAmount => row.BuildingAmount,
            PrivateCapitalExpenditureField.OtherAmount => row.OtherAmount,
            PrivateCapitalExpenditureField.TotalAmount => row.TotalAmount,
            _ => null,
        };

    private sealed record CapitalExpenditureExpansionSpec(PrivateCapitalExpenditureField AmountField, string CapitalExpenditureType);
}

[Stage("ShapeTarget")]
public sealed class PrivateCapitalExpenditureShapeTargetStage : IStage<PrivateCapitalExpenditureBusinessRulesResult, ShapedPrivateCapitalExpenditureBatch>
{
    public ShapedPrivateCapitalExpenditureBatch Execute(PrivateCapitalExpenditureBusinessRulesResult input)
        => new(new PrivateCapitalExpenditureBatch(input.Rows), input.UniversityResolutionMode);
}

[Stage("PrepareWrite")]
public sealed class PrivateCapitalExpenditurePrepareWriteStage : IStage<PrivateCapitalExpenditurePrepareWriteInput, PrivateCapitalExpenditureWritePlan>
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
}

[Stage("Commit", StageBoundary.Effect)]
public sealed class PrivateCapitalExpenditureCommitStage(IPrivateCapitalExpenditurePersistence persistence)
    : IStage<PrivateCapitalExpenditureCommitInput, PrivateCapitalExpenditureCommitResult>
{
    public PrivateCapitalExpenditureCommitResult Execute(PrivateCapitalExpenditureCommitInput input)
        => new(persistence.Commit(input.WritePlan, input.Request), input.WritePlan);
}

[Stage("ProjectResult")]
public sealed class PrivateCapitalExpenditureProjectResultStage : IStage<PrivateCapitalExpenditureProjectResultInput, PrivateCapitalExpenditureImportOutcome>
{
    public PrivateCapitalExpenditureImportOutcome Execute(PrivateCapitalExpenditureProjectResultInput input)
        => new(
            Success: true,
            TableName: input.CommitResult.WritePlan.TableName,
            SourceRowCount: input.SourceRowCount,
            PreparedRowCount: input.CommitResult.Persistence.PreparedRowCount,
            StageTraces: input.StageTraces,
            Issues: [],
            Persistence: input.CommitResult.Persistence);
}

public sealed record PrivateCapitalExpenditureBusinessRulesResult(IReadOnlyList<PrivateCapitalExpenditureRow> Rows, string UniversityResolutionMode);

public sealed record ShapedPrivateCapitalExpenditureBatch(PrivateCapitalExpenditureBatch Batch, string UniversityResolutionMode);

public sealed record PrivateCapitalExpenditurePrepareWriteInput(ShapedPrivateCapitalExpenditureBatch ShapedBatch, bool DryRun);

public sealed record PrivateCapitalExpenditureProjectResultInput(int SourceRowCount, IReadOnlyList<StageTrace> StageTraces, PrivateCapitalExpenditureCommitResult CommitResult);
