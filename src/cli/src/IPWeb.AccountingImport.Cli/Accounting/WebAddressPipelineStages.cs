using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.Governance;
using IPWeb.AccountingImport.Contracts.Pipeline;

namespace IPWeb.AccountingImport.Cli.Accounting;

[Stage("ReadSource", StageBoundary.Effect)]
public sealed class WebAddressReadSourceStage(OpenXmlWorksheetReader reader) : IStage<ImportRequest, SourceWorkbook>
{
    public SourceWorkbook Execute(ImportRequest input) => reader.Read(input);
}

[Stage("Validate")]
public sealed class WebAddressValidateStage : IStage<SourceWorkbook, WebAddressValidatedSourceWorkbook>
{
    public WebAddressValidatedSourceWorkbook Execute(SourceWorkbook input)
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

        return new WebAddressValidatedSourceWorkbook(input, WebAddressHeaderMapBuilder.Build(input.Headers));
    }
}

[Stage("ApplyBusinessRules")]
public sealed class WebAddressApplyBusinessRulesStage(IUniversityKeyResolver universityKeyResolver)
    : IStage<WebAddressValidatedSourceWorkbook, WebAddressBusinessRulesResult>
{
    public WebAddressBusinessRulesResult Execute(WebAddressValidatedSourceWorkbook input)
    {
        var rows = new List<WebAddressRow>();
        var issues = new List<ValidationIssue>();
        var dataSource = WebAddressValueParser.InferDataSource(input.Source.FilePath);

        foreach (var row in input.Source.Rows)
        {
            try
            {
                var raw = ReadRawRow(row, input.HeaderMap);
                var universityId = WebAddressValueParser.NormalizeUniversityId(raw.UniversityId, raw.SourceRowNumber);

                rows.Add(new WebAddressRow(
                    raw.SourceRowNumber,
                    WebAddressValueParser.ParseOptionalYear(raw.Year, raw.SourceRowNumber),
                    dataSource,
                    universityId,
                    universityKeyResolver.Resolve(universityId, raw.SourceRowNumber),
                    raw.UniversityName,
                    WebAddressValueParser.NormalizeWebAddress(raw.WebAddress, raw.SourceRowNumber)));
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

        return new WebAddressBusinessRulesResult(rows, universityKeyResolver.Mode);
    }

    private static WebAddressRawRow ReadRawRow(
        WorksheetRow row,
        IReadOnlyDictionary<WebAddressField, int> map)
        => new(
            row.RowNumber,
            GetOptional(row, map, WebAddressField.Year),
            GetOptional(row, map, WebAddressField.EstablishmentType),
            GetOptional(row, map, WebAddressField.SchoolCategory),
            GetRequired(row, map, WebAddressField.UniversityId),
            GetOptional(row, map, WebAddressField.UniversityName),
            GetRequired(row, map, WebAddressField.WebAddress));

    private static string GetRequired(WorksheetRow row, IReadOnlyDictionary<WebAddressField, int> map, WebAddressField field)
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

    private static string? GetOptional(WorksheetRow row, IReadOnlyDictionary<WebAddressField, int> map, WebAddressField field)
        => map.TryGetValue(field, out var index) && index < row.Cells.Count ? row.Cells[index].Trim() : null;
}

[Stage("ShapeTarget")]
public sealed class WebAddressShapeTargetStage : IStage<WebAddressBusinessRulesResult, ShapedWebAddressBatch>
{
    public ShapedWebAddressBatch Execute(WebAddressBusinessRulesResult input)
        => new(new WebAddressBatch(input.Rows), input.UniversityResolutionMode);
}

[Stage("PrepareWrite")]
public sealed class WebAddressPrepareWriteStage : IStage<WebAddressPrepareWriteInput, WebAddressWritePlan>
{
    public WebAddressWritePlan Execute(WebAddressPrepareWriteInput input)
    {
        var rows = input.ShapedBatch.Batch.Rows.Select((row, index) => new WebAddressWritePlanRow(
            RptSeq: index,
            TemporaryWebAddressKey: $"DRYRUN-WEB-ADDRESS-{index + 1:000000}",
            WebAddressSerialKey: 1,
            Year: row.Year,
            DataSource: row.DataSource,
            UniversityKey: row.UniversityKey,
            WebAddress: row.WebAddress,
            HaveData: "Y",
            Active: "N",
            TransactionUserKey: "Robot",
            TransactionUserSerialKey: 1)).ToArray();

        return new WebAddressWritePlan(
            "ACCOUNTING_WEB_ADDRESS",
            input.DryRun,
            input.ShapedBatch.UniversityResolutionMode,
            rows);
    }
}

[Stage("Commit", StageBoundary.Effect)]
public sealed class WebAddressCommitStage(IWebAddressPersistence persistence) : IStage<WebAddressCommitInput, WebAddressCommitResult>
{
    public WebAddressCommitResult Execute(WebAddressCommitInput input)
        => new(persistence.Commit(input.WritePlan, input.Request), input.WritePlan);
}

[Stage("ProjectResult")]
public sealed class WebAddressProjectResultStage : IStage<WebAddressProjectResultInput, WebAddressImportOutcome>
{
    public WebAddressImportOutcome Execute(WebAddressProjectResultInput input)
        => new(
            Success: true,
            TableName: input.CommitResult.WritePlan.TableName,
            SourceRowCount: input.SourceRowCount,
            PreparedRowCount: input.CommitResult.Persistence.PreparedRowCount,
            StageTraces: input.StageTraces,
            Issues: [],
            Persistence: input.CommitResult.Persistence);
}

public sealed record WebAddressBusinessRulesResult(IReadOnlyList<WebAddressRow> Rows, string UniversityResolutionMode);

public sealed record ShapedWebAddressBatch(WebAddressBatch Batch, string UniversityResolutionMode);

public sealed record WebAddressPrepareWriteInput(ShapedWebAddressBatch ShapedBatch, bool DryRun);

public sealed record WebAddressProjectResultInput(int SourceRowCount, IReadOnlyList<StageTrace> StageTraces, WebAddressCommitResult CommitResult);
