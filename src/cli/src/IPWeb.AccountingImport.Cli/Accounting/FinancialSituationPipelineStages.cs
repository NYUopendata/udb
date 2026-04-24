using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.Governance;
using IPWeb.AccountingImport.Contracts.Pipeline;

namespace IPWeb.AccountingImport.Cli.Accounting;

[Stage("ReadSource", StageBoundary.Effect)]
public sealed class FinancialSituationReadSourceStage(OpenXmlWorksheetReader reader) : IStage<ImportRequest, SourceWorkbook>
{
    public SourceWorkbook Execute(ImportRequest input) => reader.Read(input);
}

[Stage("Validate")]
public sealed class FinancialSituationValidateStage : IStage<SourceWorkbook, FinancialSituationValidatedSourceWorkbook>
{
    public FinancialSituationValidatedSourceWorkbook Execute(SourceWorkbook input)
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
            throw new CashFlowsImportException(issues);
        }

        return new FinancialSituationValidatedSourceWorkbook(input, FinancialSituationHeaderMapBuilder.Build(input.Headers));
    }
}

[Stage("ApplyBusinessRules")]
public sealed class FinancialSituationApplyBusinessRulesStage(IUniversityKeyResolver universityKeyResolver)
    : IStage<FinancialSituationValidatedSourceWorkbook, FinancialSituationBusinessRulesResult>
{
    private static readonly SituationExpansionSpec[] ExpansionOrder =
    [
        new(FinancialSituationField.NoneCount, "NONE", false),
        new(FinancialSituationField.ImproveCount, "IMPROVE", false),
        new(FinancialSituationField.ReviseCount, "REVISE", false),
        new(FinancialSituationField.RecoverCount, "RECOVER", false),
        new(FinancialSituationField.InquiryCount, "INQUIRY", false),
        new(FinancialSituationField.OtherCount, "OTHER", false),
        new(FinancialSituationField.TraceFactor, "TRACE", true),
    ];

    public FinancialSituationBusinessRulesResult Execute(FinancialSituationValidatedSourceWorkbook input)
    {
        var rows = new List<FinancialSituationRow>();
        var issues = new List<ValidationIssue>();
        var dataSource = FinancialSituationValueParser.InferDataSource(input.Source.FilePath);

        foreach (var row in input.Source.Rows)
        {
            try
            {
                var raw = ReadRawRow(row, input.HeaderMap);
                var universityId = FinancialSituationValueParser.NormalizeUniversityId(raw.UniversityId, raw.SourceRowNumber);
                var universityKey = universityKeyResolver.Resolve(universityId, raw.SourceRowNumber);
                var year = FinancialSituationValueParser.ParseYear(raw.Year, raw.SourceRowNumber);
                // "本部持續追蹤改善結果說明" IS the RESULT (school-level); "結果" column takes priority if present
                var traceResult = FinancialSituationValueParser.NormalizeOptionalText(raw.TraceFactor);
                var result = FinancialSituationValueParser.NormalizeOptionalText(raw.Result) ?? traceResult;
                var comment = FinancialSituationValueParser.NormalizeOptionalText(raw.Comment);

                foreach (var spec in ExpansionOrder)
                {
                    if (spec.IsTrace)
                    {
                        if (traceResult is null)
                        {
                            continue;
                        }

                        rows.Add(new FinancialSituationRow(
                            raw.SourceRowNumber,
                            year,
                            dataSource,
                            universityId,
                            universityKey,
                            raw.AuditRange,
                            spec.Situation,
                            null,   // FACTOR = audit item (not in new Excel format)
                            0,
                            result, // RESULT = 本部持續追蹤改善結果說明 (school-level)
                            comment));
                        continue;
                    }

                    var rawCount = GetOptional(raw, spec.Field);
                    if (string.IsNullOrWhiteSpace(rawCount))
                    {
                        continue;
                    }

                    rows.Add(new FinancialSituationRow(
                        raw.SourceRowNumber,
                        year,
                        dataSource,
                        universityId,
                        universityKey,
                        raw.AuditRange,
                        spec.Situation,
                        null,
                        FinancialSituationValueParser.ParseCount(rawCount, raw.SourceRowNumber, spec.Field),
                        result,
                        comment));
                }
            }
            catch (CashFlowsImportException ex)
            {
                issues.AddRange(ex.Issues);
            }
        }

        if (issues.Count > 0)
        {
            throw new CashFlowsImportException(issues);
        }

        return new FinancialSituationBusinessRulesResult(rows, universityKeyResolver.Mode);
    }

    private static FinancialSituationRawRow ReadRawRow(
        WorksheetRow row,
        IReadOnlyDictionary<FinancialSituationField, int> map)
        => new(
            row.RowNumber,
            GetRequired(row, map, FinancialSituationField.Year),
            GetOptional(row, map, FinancialSituationField.EstablishmentType),
            GetOptional(row, map, FinancialSituationField.SchoolCategory),
            GetRequired(row, map, FinancialSituationField.UniversityId),
            GetOptional(row, map, FinancialSituationField.UniversityName),
            GetRequired(row, map, FinancialSituationField.AuditRange),
            GetOptional(row, map, FinancialSituationField.NoneCount),
            GetOptional(row, map, FinancialSituationField.ImproveCount),
            GetOptional(row, map, FinancialSituationField.ReviseCount),
            GetOptional(row, map, FinancialSituationField.RecoverCount),
            GetOptional(row, map, FinancialSituationField.InquiryCount),
            GetOptional(row, map, FinancialSituationField.OtherCount),
            GetOptional(row, map, FinancialSituationField.TraceFactor),
            GetOptional(row, map, FinancialSituationField.Result),
            GetOptional(row, map, FinancialSituationField.Comment));

    private static string GetRequired(WorksheetRow row, IReadOnlyDictionary<FinancialSituationField, int> map, FinancialSituationField field)
    {
        var value = GetOptional(row, map, field);
        if (!string.IsNullOrWhiteSpace(value))
        {
            return value;
        }

        throw new CashFlowsImportException(
        [
            new("MissingCellValue", $"Missing required value for {field}.", row.RowNumber, field.ToString()),
        ]);
    }

    private static string? GetOptional(WorksheetRow row, IReadOnlyDictionary<FinancialSituationField, int> map, FinancialSituationField field)
        => map.TryGetValue(field, out var index) && index < row.Cells.Count ? row.Cells[index].Trim() : null;

    private static string? GetOptional(FinancialSituationRawRow row, FinancialSituationField field)
        => field switch
        {
            FinancialSituationField.NoneCount => row.NoneCount,
            FinancialSituationField.ImproveCount => row.ImproveCount,
            FinancialSituationField.ReviseCount => row.ReviseCount,
            FinancialSituationField.RecoverCount => row.RecoverCount,
            FinancialSituationField.InquiryCount => row.InquiryCount,
            FinancialSituationField.OtherCount => row.OtherCount,
            FinancialSituationField.TraceFactor => row.TraceFactor,
            _ => null,
        };

    private sealed record SituationExpansionSpec(FinancialSituationField Field, string Situation, bool IsTrace);
}

[Stage("ShapeTarget")]
public sealed class FinancialSituationShapeTargetStage : IStage<FinancialSituationBusinessRulesResult, ShapedFinancialSituationBatch>
{
    public ShapedFinancialSituationBatch Execute(FinancialSituationBusinessRulesResult input)
        => new(new FinancialSituationBatch(input.Rows), input.UniversityResolutionMode);
}

[Stage("PrepareWrite")]
public sealed class FinancialSituationPrepareWriteStage : IStage<FinancialSituationPrepareWriteInput, FinancialSituationWritePlan>
{
    public FinancialSituationWritePlan Execute(FinancialSituationPrepareWriteInput input)
    {
        var rows = input.ShapedBatch.Batch.Rows.Select((row, index) => new FinancialSituationWritePlanRow(
            RptSeq: index,
            TemporaryFinancialSituationKey: $"DRYRUN-FINANCIAL-SITUATION-{index + 1:000000}",
            FinancialSituationSerialKey: 1,
            Year: row.Year,
            DataSource: row.DataSource,
            UniversityKey: row.UniversityKey,
            AuditRange: row.AuditRange,
            Situation: row.Situation,
            Factor: row.Factor,
            Count: row.Count,
            Result: row.Result,
            Comment: row.Comment,
            HaveData: "Y",
            Active: "N",
            TransactionUserKey: "Robot",
            TransactionUserSerialKey: 1)).ToArray();

        return new FinancialSituationWritePlan(
            "ACCOUNTING_FINANCIAL_SITUATION",
            input.DryRun,
            input.ShapedBatch.UniversityResolutionMode,
            rows);
    }
}

[Stage("Commit", StageBoundary.Effect)]
public sealed class FinancialSituationCommitStage(IFinancialSituationPersistence persistence)
    : IStage<FinancialSituationCommitInput, FinancialSituationCommitResult>
{
    public FinancialSituationCommitResult Execute(FinancialSituationCommitInput input)
        => new(persistence.Commit(input.WritePlan, input.Request), input.WritePlan);
}

[Stage("ProjectResult")]
public sealed class FinancialSituationProjectResultStage : IStage<FinancialSituationProjectResultInput, FinancialSituationImportOutcome>
{
    public FinancialSituationImportOutcome Execute(FinancialSituationProjectResultInput input)
        => new(
            Success: true,
            TableName: input.CommitResult.WritePlan.TableName,
            SourceRowCount: input.SourceRowCount,
            PreparedRowCount: input.CommitResult.Persistence.PreparedRowCount,
            StageTraces: input.StageTraces,
            Issues: [],
            Persistence: input.CommitResult.Persistence);
}

public sealed record FinancialSituationBusinessRulesResult(IReadOnlyList<FinancialSituationRow> Rows, string UniversityResolutionMode);

public sealed record ShapedFinancialSituationBatch(FinancialSituationBatch Batch, string UniversityResolutionMode);

public sealed record FinancialSituationPrepareWriteInput(ShapedFinancialSituationBatch ShapedBatch, bool DryRun);

public sealed record FinancialSituationProjectResultInput(int SourceRowCount, IReadOnlyList<StageTrace> StageTraces, FinancialSituationCommitResult CommitResult);
