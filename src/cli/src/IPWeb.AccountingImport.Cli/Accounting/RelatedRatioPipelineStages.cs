using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.Governance;
using IPWeb.AccountingImport.Contracts.Pipeline;

namespace IPWeb.AccountingImport.Cli.Accounting;

[Stage("ReadSource", StageBoundary.Effect)]
public sealed class RelatedRatioReadSourceStage(OpenXmlWorksheetReader reader) : IStage<ImportRequest, SourceWorkbook>
{
    public SourceWorkbook Execute(ImportRequest input) => reader.Read(input);
}

[Stage("Validate")]
public sealed class RelatedRatioValidateStage : IStage<SourceWorkbook, RelatedRatioValidatedSourceWorkbook>
{
    public RelatedRatioValidatedSourceWorkbook Execute(SourceWorkbook input)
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

        return new RelatedRatioValidatedSourceWorkbook(input, RelatedRatioHeaderMapBuilder.Build(input.Headers));
    }
}

[Stage("ApplyBusinessRules")]
public sealed class RelatedRatioApplyBusinessRulesStage(IUniversityKeyResolver universityKeyResolver)
    : IStage<RelatedRatioValidatedSourceWorkbook, RelatedRatioBusinessRulesResult>
{
    public RelatedRatioBusinessRulesResult Execute(RelatedRatioValidatedSourceWorkbook input)
    {
        var rows = new List<RelatedRatioRow>();
        var issues = new List<ValidationIssue>();
        var dataSource = RelatedRatioValueParser.InferDataSource(input.Source.FilePath);

        foreach (var row in input.Source.Rows)
        {
            try
            {
                var raw = ReadRawRow(row, input.Source.Headers, input.HeaderMap);
                var universityId = RelatedRatioValueParser.NormalizeUniversityId(raw.UniversityId, raw.SourceRowNumber);
                var universityKey = universityKeyResolver.Resolve(universityId, raw.SourceRowNumber);
                var year = RelatedRatioValueParser.ParseYear(raw.Year, raw.SourceRowNumber);

                rows.AddRange(
                [
                    new RelatedRatioRow(raw.SourceRowNumber, year, dataSource, universityId, universityKey, "TotalIncome", RelatedRatioValueParser.ParsePercent(raw.TotalIncomePercent, raw.TotalIncomeMultiplyBy100, raw.SourceRowNumber)),
                    new RelatedRatioRow(raw.SourceRowNumber, year, dataSource, universityId, universityKey, "Debts", RelatedRatioValueParser.ParsePercent(raw.DebtsPercent, raw.DebtsMultiplyBy100, raw.SourceRowNumber)),
                    new RelatedRatioRow(raw.SourceRowNumber, year, dataSource, universityId, universityKey, "Quick", RelatedRatioValueParser.ParsePercent(raw.QuickPercent, raw.QuickMultiplyBy100, raw.SourceRowNumber)),
                    new RelatedRatioRow(raw.SourceRowNumber, year, dataSource, universityId, universityKey, "CashFlow", RelatedRatioValueParser.ParsePercent(raw.CashFlowPercent, raw.CashFlowMultiplyBy100, raw.SourceRowNumber)),
                ]);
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

        return new RelatedRatioBusinessRulesResult(rows, universityKeyResolver.Mode);
    }

    private static RelatedRatioRawRow ReadRawRow(
        WorksheetRow row,
        IReadOnlyList<string> headers,
        IReadOnlyDictionary<RelatedRatioField, int> map)
        => new(
            row.RowNumber,
            GetRequired(row, map, RelatedRatioField.Year),
            GetOptional(row, map, RelatedRatioField.EstablishmentType),
            GetOptional(row, map, RelatedRatioField.SchoolCategory),
            GetRequired(row, map, RelatedRatioField.UniversityId),
            GetOptional(row, map, RelatedRatioField.FundName),
            GetRequired(row, map, RelatedRatioField.TotalIncomePercent),
            GetRequired(row, map, RelatedRatioField.DebtsPercent),
            GetRequired(row, map, RelatedRatioField.QuickPercent),
            GetRequired(row, map, RelatedRatioField.CashFlowPercent),
            RelatedRatioHeaderMapBuilder.ShouldMultiplyPercentBy100(headers, map, RelatedRatioField.TotalIncomePercent),
            RelatedRatioHeaderMapBuilder.ShouldMultiplyPercentBy100(headers, map, RelatedRatioField.DebtsPercent),
            RelatedRatioHeaderMapBuilder.ShouldMultiplyPercentBy100(headers, map, RelatedRatioField.QuickPercent),
            RelatedRatioHeaderMapBuilder.ShouldMultiplyPercentBy100(headers, map, RelatedRatioField.CashFlowPercent));

    private static string GetRequired(WorksheetRow row, IReadOnlyDictionary<RelatedRatioField, int> map, RelatedRatioField field)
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

    private static string? GetOptional(WorksheetRow row, IReadOnlyDictionary<RelatedRatioField, int> map, RelatedRatioField field)
        => map.TryGetValue(field, out var index) && index < row.Cells.Count ? row.Cells[index].Trim() : null;
}

[Stage("ShapeTarget")]
public sealed class RelatedRatioShapeTargetStage : IStage<RelatedRatioBusinessRulesResult, ShapedRelatedRatioBatch>
{
    public ShapedRelatedRatioBatch Execute(RelatedRatioBusinessRulesResult input)
        => new(new RelatedRatioBatch(input.Rows), input.UniversityResolutionMode);
}

[Stage("PrepareWrite")]
public sealed class RelatedRatioPrepareWriteStage : IStage<RelatedRatioPrepareWriteInput, RelatedRatioWritePlan>
{
    public RelatedRatioWritePlan Execute(RelatedRatioPrepareWriteInput input)
    {
        var rows = input.ShapedBatch.Batch.Rows.Select((row, index) => new RelatedRatioWritePlanRow(
            RptSeq: index,
            TemporaryRelatedRatioKey: $"DRYRUN-RELATED-RATIO-{index + 1:000000}",
            RelatedRatioSerialKey: 1,
            Year: row.Year,
            DataSource: row.DataSource,
            UniversityKey: row.UniversityKey,
            RatioType: row.RatioType,
            AccountingPercent: row.AccountingPercent,
            HaveData: "Y",
            Active: "N",
            TransactionUserKey: "Robot",
            TransactionUserSerialKey: 1)).ToArray();

        return new RelatedRatioWritePlan(
            "ACCOUNTING_RELATED_RATIO",
            input.DryRun,
            input.ShapedBatch.UniversityResolutionMode,
            rows);
    }
}

[Stage("Commit", StageBoundary.Effect)]
public sealed class RelatedRatioCommitStage(IRelatedRatioPersistence persistence)
    : IStage<RelatedRatioCommitInput, RelatedRatioCommitResult>
{
    public RelatedRatioCommitResult Execute(RelatedRatioCommitInput input)
        => new(persistence.Commit(input.WritePlan, input.Request), input.WritePlan);
}

[Stage("ProjectResult")]
public sealed class RelatedRatioProjectResultStage : IStage<RelatedRatioProjectResultInput, RelatedRatioImportOutcome>
{
    public RelatedRatioImportOutcome Execute(RelatedRatioProjectResultInput input)
        => new(
            Success: true,
            TableName: input.CommitResult.WritePlan.TableName,
            SourceRowCount: input.SourceRowCount,
            PreparedRowCount: input.CommitResult.Persistence.PreparedRowCount,
            StageTraces: input.StageTraces,
            Issues: [],
            Persistence: input.CommitResult.Persistence);
}

public sealed record RelatedRatioBusinessRulesResult(IReadOnlyList<RelatedRatioRow> Rows, string UniversityResolutionMode);

public sealed record ShapedRelatedRatioBatch(RelatedRatioBatch Batch, string UniversityResolutionMode);

public sealed record RelatedRatioPrepareWriteInput(ShapedRelatedRatioBatch ShapedBatch, bool DryRun);

public sealed record RelatedRatioProjectResultInput(int SourceRowCount, IReadOnlyList<StageTrace> StageTraces, RelatedRatioCommitResult CommitResult);
