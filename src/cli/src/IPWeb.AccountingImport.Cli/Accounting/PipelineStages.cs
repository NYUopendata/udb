using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.Governance;
using IPWeb.AccountingImport.Contracts.Pipeline;

namespace IPWeb.AccountingImport.Cli.Accounting;

[Stage("ReadSource", StageBoundary.Effect)]
public sealed class ReadSourceStage(OpenXmlWorksheetReader reader) : IStage<ImportRequest, SourceWorkbook>
{
    public SourceWorkbook Execute(ImportRequest input) => reader.Read(input);
}

[Stage("Validate")]
public sealed class ValidateStage : IStage<SourceWorkbook, ValidatedSourceWorkbook>
{
    public ValidatedSourceWorkbook Execute(SourceWorkbook input)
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

        return new ValidatedSourceWorkbook(input, HeaderMapBuilder.Build(input.Headers));
    }
}

[Stage("ApplyBusinessRules")]
public sealed class ApplyBusinessRulesStage(IUniversityKeyResolver universityKeyResolver)
    : IStage<ValidatedSourceWorkbook, BusinessRulesResult>
{
    public BusinessRulesResult Execute(ValidatedSourceWorkbook input)
    {
        var rows = new List<CashFlowsRow>();
        var issues = new List<ValidationIssue>();
        var dataSource = CashFlowsValueParser.InferDataSource(input.Source.FilePath);

        foreach (var row in input.Source.Rows)
        {
            try
            {
                var raw = ReadRawRow(row, input.HeaderMap);
                var universityId = CashFlowsValueParser.NormalizeUniversityId(raw.UniversityId, raw.SourceRowNumber);
                var yearType = CashFlowsValueParser.InferYearType(
                    raw.EstablishmentType,
                    input.Source.FilePath,
                    input.Source.Headers);

                rows.Add(new CashFlowsRow(
                    raw.SourceRowNumber,
                    CashFlowsValueParser.ParseYear(raw.Year, raw.SourceRowNumber),
                    yearType,
                    dataSource,
                    universityId,
                    universityKeyResolver.Resolve(universityId, raw.SourceRowNumber),
                    raw.UniversityName,
                    CashFlowsValueParser.ParseAmount(raw.AvailableFunds, raw.SourceRowNumber, CashFlowsField.AvailableFunds),
                    CashFlowsValueParser.ParseAmount(raw.Business, raw.SourceRowNumber, CashFlowsField.Business),
                    CashFlowsValueParser.ParseAmount(raw.Investment, raw.SourceRowNumber, CashFlowsField.Investment),
                    CashFlowsValueParser.ParseAmount(raw.Financing, raw.SourceRowNumber, CashFlowsField.Financing),
                    CashFlowsValueParser.ParseAmount(raw.RemittanceSpread, raw.SourceRowNumber, CashFlowsField.RemittanceSpread),
                    CashFlowsValueParser.ParseAmount(raw.Total, raw.SourceRowNumber, CashFlowsField.Total)));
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

        return new BusinessRulesResult(rows, universityKeyResolver.Mode);
    }

    private static CashFlowsRawRow ReadRawRow(WorksheetRow row, IReadOnlyDictionary<CashFlowsField, int> map)
        => new(
            row.RowNumber,
            GetRequired(row, map, CashFlowsField.Year),
            GetOptional(row, map, CashFlowsField.EstablishmentType),
            GetOptional(row, map, CashFlowsField.SchoolCategory),
            GetRequired(row, map, CashFlowsField.UniversityId),
            GetOptional(row, map, CashFlowsField.UniversityName),
            GetRequired(row, map, CashFlowsField.AvailableFunds),
            GetRequired(row, map, CashFlowsField.Business),
            GetRequired(row, map, CashFlowsField.Investment),
            GetRequired(row, map, CashFlowsField.Financing),
            GetRequired(row, map, CashFlowsField.RemittanceSpread),
            GetRequired(row, map, CashFlowsField.Total));

    private static string GetRequired(WorksheetRow row, IReadOnlyDictionary<CashFlowsField, int> map, CashFlowsField field)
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

    private static string? GetOptional(WorksheetRow row, IReadOnlyDictionary<CashFlowsField, int> map, CashFlowsField field)
        => map.TryGetValue(field, out var index) && index < row.Cells.Count ? row.Cells[index].Trim() : null;
}

[Stage("ShapeTarget")]
public sealed class ShapeTargetStage : IStage<BusinessRulesResult, ShapedCashFlowsBatch>
{
    public ShapedCashFlowsBatch Execute(BusinessRulesResult input)
        => new(new CashFlowsBatch(input.Rows), input.UniversityResolutionMode);
}

[Stage("PrepareWrite")]
public sealed class PrepareWriteStage : IStage<PrepareWriteInput, CashFlowsWritePlan>
{
    public CashFlowsWritePlan Execute(PrepareWriteInput input)
    {
        var rows = input.ShapedBatch.Batch.Rows.Select((row, index) => new CashFlowsWritePlanRow(
            TemporaryCashFlowsKey: $"DRYRUN-CASH-FLOWS-{index + 1:000000}",
            CashFlowsSerialKey: 1,
            Year: row.Year,
            YearType: row.YearType,
            DataSource: row.DataSource,
            UniversityKey: row.UniversityKey,
            AvailableFunds: row.AvailableFunds,
            Business: row.Business,
            Investment: row.Investment,
            Financing: row.Financing,
            RemittanceSpread: row.RemittanceSpread,
            Total: row.Total,
            HaveData: "Y",
            Active: "N",
            TransactionUserKey: "Robot",
            TransactionUserSerialKey: 1)).ToArray();

        return new CashFlowsWritePlan(
            "ACCOUNTING_CASH_FLOWS_STATEMENT",
            input.DryRun,
            input.ShapedBatch.UniversityResolutionMode,
            rows);
    }
}

[Stage("Commit", StageBoundary.Effect)]
public sealed class CommitStage(ICashFlowsPersistence persistence) : IStage<CashFlowsCommitInput, CommitResult>
{
    public CommitResult Execute(CashFlowsCommitInput input)
        => new(persistence.Commit(input.WritePlan, input.Request), input.WritePlan);
}

[Stage("ProjectResult")]
public sealed class ProjectResultStage : IStage<ProjectResultInput, ImportOutcome>
{
    public ImportOutcome Execute(ProjectResultInput input)
        => new(
            Success: true,
            TableName: input.CommitResult.WritePlan.TableName,
            SourceRowCount: input.SourceRowCount,
            PreparedRowCount: input.CommitResult.Persistence.PreparedRowCount,
            StageTraces: input.StageTraces,
            Issues: [],
            Persistence: input.CommitResult.Persistence);
}

public sealed record BusinessRulesResult(IReadOnlyList<CashFlowsRow> Rows, string UniversityResolutionMode);

public sealed record ShapedCashFlowsBatch(CashFlowsBatch Batch, string UniversityResolutionMode);

public sealed record PrepareWriteInput(ShapedCashFlowsBatch ShapedBatch, bool DryRun);

public sealed record ProjectResultInput(int SourceRowCount, IReadOnlyList<StageTrace> StageTraces, CommitResult CommitResult);
