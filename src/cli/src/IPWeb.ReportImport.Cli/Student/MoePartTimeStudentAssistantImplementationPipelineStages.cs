using System.Globalization;
using IP.Report.Domain.Shared;
using IPWeb.AccountingImport.Contracts.Student;

using Infrastructure.Contract.Pipeline;
using Infrastructure.Seed.DataPipeline;
using Infrastructure.Seed.Errors.ServiceErrors;
using IPWeb.ReportImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Governance;

namespace IPWeb.ReportImport.Cli.Student;

[Stage("ReadSource", StageBoundary.Effect)]
public sealed class MoePartTimeStudentAssistantImplementationReadSourceStage(
    MoePartTimeStudentAssistantImplementationWorksheetReader reader,
    MoePartTimeStudentAssistantImplementationSeedPipelineContext? context = null)
    : IReadSourceStage<MoePartTimeStudentAssistantImplementationImportRequest, MoePartTimeStudentAssistantImplementationSourceWorkbook>
{
    public MoePartTimeStudentAssistantImplementationSourceWorkbook Execute(MoePartTimeStudentAssistantImplementationImportRequest input) => reader.Read(input);

    ErrorCollection<MoePartTimeStudentAssistantImplementationSourceWorkbook> IStage<MoePartTimeStudentAssistantImplementationImportRequest, ErrorCollection<MoePartTimeStudentAssistantImplementationSourceWorkbook>>.Execute(MoePartTimeStudentAssistantImplementationImportRequest input)
        => MoePartTimeStudentAssistantImplementationSeedStageExecution.Execute(
            "ReadSource",
            Execute,
            input,
            RequiredContext(),
            static _ => 1,
            static output => output.Rows.Count,
            output => RequiredContext().SetSourceRowCount(output.Rows.Count));

    private MoePartTimeStudentAssistantImplementationSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("Validate")]
public sealed class MoePartTimeStudentAssistantImplementationValidateStage(MoePartTimeStudentAssistantImplementationSeedPipelineContext? context = null)
    : IValidateStage<MoePartTimeStudentAssistantImplementationSourceWorkbook, MoePartTimeStudentAssistantImplementationValidatedSourceWorkbook>
{
    public MoePartTimeStudentAssistantImplementationValidatedSourceWorkbook Execute(MoePartTimeStudentAssistantImplementationSourceWorkbook input)
    {
        var issues = new List<MoePartTimeStudentAssistantImplementationValidationIssue>();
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
            throw new MoePartTimeStudentAssistantImplementationImportException(issues);
        }

        var isLong = string.Equals(
            input.SourceShape,
            MoePartTimeStudentAssistantImplementationSourceProfile.LongFormatSourceShape,
            StringComparison.Ordinal);
        if (isLong != (input.SourceProfile == MoePartTimeStudentAssistantImplementationSourceProfile.LongFormatProfileId) ||
            (isLong && input.DataSource is not ("HEDB" or "TVEDB")))
        {
            throw new MoePartTimeStudentAssistantImplementationImportException(
            [
                new("SourceProfileMismatch", "Canonical long source shape requires its explicit profile and data source.", null, "SourceProfile"),
            ]);
        }

        return new MoePartTimeStudentAssistantImplementationValidatedSourceWorkbook(
            input,
            isLong
                ? MoePartTimeStudentAssistantImplementationHeaderMapBuilder.BuildLongFormat(input.Headers)
                : MoePartTimeStudentAssistantImplementationHeaderMapBuilder.Build(input.Headers));
    }

    ErrorCollection<MoePartTimeStudentAssistantImplementationValidatedSourceWorkbook> IStage<MoePartTimeStudentAssistantImplementationSourceWorkbook, ErrorCollection<MoePartTimeStudentAssistantImplementationValidatedSourceWorkbook>>.Execute(MoePartTimeStudentAssistantImplementationSourceWorkbook input)
        => MoePartTimeStudentAssistantImplementationSeedStageExecution.Execute(
            "Validate",
            Execute,
            input,
            RequiredContext(),
            static source => source.Rows.Count,
            static output => output.Source.Rows.Count);

    private MoePartTimeStudentAssistantImplementationSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("ApplyBusinessRules", StageBoundary.Effect)]
public sealed class MoePartTimeStudentAssistantImplementationApplyBusinessRulesStage(
    IUniversityKeyResolver universityKeyResolver,
    MoePartTimeStudentAssistantImplementationSeedPipelineContext? context = null)
    : IApplyBusinessRulesStage<MoePartTimeStudentAssistantImplementationValidatedSourceWorkbook, MoePartTimeStudentAssistantImplementationBusinessRulesResult>
{
    private const string WorkStudyCategory = "工讀助學金";
    private const string LivingCategory = "生活助學金";
    private const string PureAssistanceType = "純助學型";
    private const string LaborEmploymentType = "勞僱型";
    private const string ServiceObligationType = "附服務負擔型";

    public MoePartTimeStudentAssistantImplementationBusinessRulesResult Execute(MoePartTimeStudentAssistantImplementationValidatedSourceWorkbook input)
    {
        var rows = new List<MoePartTimeStudentAssistantImplementationRuledRow>();
        var issues = new List<MoePartTimeStudentAssistantImplementationValidationIssue>();
        var isLong = string.Equals(
            input.Source.SourceShape,
            MoePartTimeStudentAssistantImplementationSourceProfile.LongFormatSourceShape,
            StringComparison.Ordinal);
        var dataSource = isLong
            ? input.Source.DataSource!
            : InferDataSource(input.Source.FilePath);

        foreach (var row in input.Source.Rows)
        {
            try
            {
                if (isLong)
                {
                    var longRaw = ReadLongRawRow(row, input.HeaderMap);
                    var longYear = ParseYear(longRaw.Year, longRaw.SourceRowNumber);
                    var longUniversityId = NormalizeUniversityId(longRaw.UniversityId, longRaw.SourceRowNumber);
                    var longUniversityKey = ResolveUniversityKey(universityKeyResolver, longUniversityId, longRaw.SourceRowNumber);
                    var category = longRaw.Category.Trim();
                    var type = longRaw.Type.Trim();
                    if (!MoePartTimeStudentAssistantImplementationSourceProfile.AllowedCategoryTypes.Contains((category, type)))
                    {
                        throw new MoePartTimeStudentAssistantImplementationImportException(
                        [
                            new("InvalidCategoryType", "The long-format category and type pair is not allowed by the contract.", longRaw.SourceRowNumber, "Category/Type"),
                        ]);
                    }

                    rows.Add(new MoePartTimeStudentAssistantImplementationRuledRow(
                        longRaw.SourceRowNumber,
                        longYear,
                        dataSource,
                        longUniversityId,
                        longUniversityKey,
                        [new MoePartTimeStudentAssistantImplementationDetail(
                            category,
                            type,
                            new MoePartTimeStudentAssistantImplementationMetrics(
                                ParseLongCount(longRaw.Count, longRaw.SourceRowNumber),
                                ParseLongAmount(longRaw.Amount, longRaw.SourceRowNumber),
                                ParseLongHour(longRaw.Hour, longRaw.SourceRowNumber))) ]));
                    continue;
                }

                var raw = ReadRawRow(row, input.HeaderMap);
                var year = ParseYear(raw.Year, raw.SourceRowNumber);
                var universityId = NormalizeUniversityId(raw.UniversityId, raw.SourceRowNumber);
                var universityKey = ResolveUniversityKey(universityKeyResolver, universityId, raw.SourceRowNumber);

                rows.Add(new MoePartTimeStudentAssistantImplementationRuledRow(raw.SourceRowNumber, year, dataSource, universityId, universityKey,
                    [
                        new(WorkStudyCategory, PureAssistanceType, new(ParseCountOrZero(raw.WorkStudyPureAssistanceCount, raw.SourceRowNumber, MoePartTimeStudentAssistantImplementationField.WorkStudyPureAssistanceCount), ParseAmountOrZero(raw.WorkStudyPureAssistanceAmount, raw.SourceRowNumber, MoePartTimeStudentAssistantImplementationField.WorkStudyPureAssistanceAmount), ParseHourOrZero(raw.WorkStudyPureAssistanceHour, raw.SourceRowNumber, MoePartTimeStudentAssistantImplementationField.WorkStudyPureAssistanceHour))),
                        new(WorkStudyCategory, LaborEmploymentType, new(ParseCountOrZero(raw.WorkStudyLaborEmploymentCount, raw.SourceRowNumber, MoePartTimeStudentAssistantImplementationField.WorkStudyLaborEmploymentCount), ParseAmountOrZero(raw.WorkStudyLaborEmploymentAmount, raw.SourceRowNumber, MoePartTimeStudentAssistantImplementationField.WorkStudyLaborEmploymentAmount), ParseHourOrZero(raw.WorkStudyLaborEmploymentHour, raw.SourceRowNumber, MoePartTimeStudentAssistantImplementationField.WorkStudyLaborEmploymentHour))),
                        new(WorkStudyCategory, ServiceObligationType, new(ParseCountOrZero(raw.WorkStudyServiceObligationCount, raw.SourceRowNumber, MoePartTimeStudentAssistantImplementationField.WorkStudyServiceObligationCount), ParseAmountOrZero(raw.WorkStudyServiceObligationAmount, raw.SourceRowNumber, MoePartTimeStudentAssistantImplementationField.WorkStudyServiceObligationAmount), ParseHourOrZero(raw.WorkStudyServiceObligationHour, raw.SourceRowNumber, MoePartTimeStudentAssistantImplementationField.WorkStudyServiceObligationHour))),
                        new(LivingCategory, PureAssistanceType, new(ParseCountOrZero(raw.LivingPureAssistanceCount, raw.SourceRowNumber, MoePartTimeStudentAssistantImplementationField.LivingPureAssistanceCount), ParseAmountOrZero(raw.LivingPureAssistanceAmount, raw.SourceRowNumber, MoePartTimeStudentAssistantImplementationField.LivingPureAssistanceAmount), ParseHourOrZero(raw.LivingPureAssistanceHour, raw.SourceRowNumber, MoePartTimeStudentAssistantImplementationField.LivingPureAssistanceHour))),
                        new(LivingCategory, ServiceObligationType, new(ParseCountOrZero(raw.LivingServiceObligationCount, raw.SourceRowNumber, MoePartTimeStudentAssistantImplementationField.LivingServiceObligationCount), ParseAmountOrZero(raw.LivingServiceObligationAmount, raw.SourceRowNumber, MoePartTimeStudentAssistantImplementationField.LivingServiceObligationAmount), ParseHourOrZero(raw.LivingServiceObligationHour, raw.SourceRowNumber, MoePartTimeStudentAssistantImplementationField.LivingServiceObligationHour))),
                    ]));
            }
            catch (MoePartTimeStudentAssistantImplementationImportException ex)
            {
                issues.AddRange(ex.Issues);
            }
            catch (AccountingImportException ex)
            {
                issues.AddRange(ex.Issues.Select(static issue => new MoePartTimeStudentAssistantImplementationValidationIssue(
                    issue.Code,
                    issue.Message,
                    issue.SourceRowNumber,
                    issue.Field)));
            }
        }

        if (issues.Count > 0)
        {
            throw new MoePartTimeStudentAssistantImplementationImportException(issues);
        }

        return new MoePartTimeStudentAssistantImplementationBusinessRulesResult(rows, universityKeyResolver.Mode);
    }

    private static int ParseYear(string rawValue, int rowNumber)
    {
        var normalized = rawValue.Replace("學年度", string.Empty, StringComparison.Ordinal).Trim();
        if (int.TryParse(normalized, NumberStyles.Integer, CultureInfo.InvariantCulture, out var value) && value >= 0)
        {
            return value;
        }

        throw new MoePartTimeStudentAssistantImplementationImportException(
        [
            new("InvalidYear", $"Invalid year '{rawValue}'.", rowNumber, MoePartTimeStudentAssistantImplementationField.Year.ToString()),
        ]);
    }

    private static string NormalizeUniversityId(string rawValue, int rowNumber)
    {
        var normalized = rawValue.Trim();
        if (string.IsNullOrWhiteSpace(normalized))
        {
            throw new MoePartTimeStudentAssistantImplementationImportException(
            [
                new("MissingUniversityId", "University id is required.", rowNumber, MoePartTimeStudentAssistantImplementationField.UniversityId.ToString()),
            ]);
        }

        return UniversityCode.FromText(normalized);
    }

    private static string ResolveUniversityKey(IUniversityKeyResolver resolver, string universityId, int rowNumber)
    {
        var universityKey = resolver.Resolve(universityId, rowNumber);
        if (!string.IsNullOrWhiteSpace(universityKey))
        {
            return universityKey;
        }

        throw new MoePartTimeStudentAssistantImplementationImportException(
        [
            new("UniversityLookupNotFound", $"Cannot resolve university key for '{universityId}'.", rowNumber, MoePartTimeStudentAssistantImplementationField.UniversityId.ToString()),
        ]);
    }

    private static int ParseCountOrZero(string rawValue, int rowNumber, MoePartTimeStudentAssistantImplementationField field)
    {
        if (ShouldTreatAsZero(rawValue))
        {
            return 0;
        }

        var normalized = rawValue.Replace(",", string.Empty, StringComparison.Ordinal).Trim();
        if (int.TryParse(
                normalized,
                NumberStyles.AllowThousands | NumberStyles.AllowLeadingSign | NumberStyles.Integer,
                CultureInfo.InvariantCulture,
                out var value) &&
            value >= 0)
        {
            return value;
        }

        throw new MoePartTimeStudentAssistantImplementationImportException(
        [
            new("InvalidCount", $"Invalid count '{rawValue}'.", rowNumber, field.ToString()),
        ]);
    }

    private static int ParseLongCount(string rawValue, int rowNumber)
    {
        if (ShouldTreatAsZero(rawValue))
        {
            throw new MoePartTimeStudentAssistantImplementationImportException(
            [
                new("InvalidCount", "Long-format count must contain an explicit source value.", rowNumber, MoePartTimeStudentAssistantImplementationField.Count.ToString()),
            ]);
        }

        return ParseCountOrZero(rawValue, rowNumber, MoePartTimeStudentAssistantImplementationField.Count);
    }

    private static decimal ParseAmountOrZero(string rawValue, int rowNumber, MoePartTimeStudentAssistantImplementationField field)
    {
        if (ShouldTreatAsZero(rawValue))
        {
            return 0m;
        }

        var normalized = rawValue.Replace(",", string.Empty, StringComparison.Ordinal).Trim();
        if (decimal.TryParse(normalized, NumberStyles.Number, CultureInfo.InvariantCulture, out var value) && value >= 0m)
        {
            var rounded = Math.Round(value, 0, MidpointRounding.AwayFromZero);
            if (rounded <= 9999999999m)
            {
                return rounded;
            }

            throw new MoePartTimeStudentAssistantImplementationImportException(
            [
                new("AmountOutOfRange", $"Rounded amount '{rawValue}' exceeds target storage range.", rowNumber, field.ToString()),
            ]);
        }

        throw new MoePartTimeStudentAssistantImplementationImportException(
        [
            new("InvalidAmount", $"Invalid amount '{rawValue}'.", rowNumber, field.ToString()),
        ]);
    }

    private static decimal ParseLongAmount(string rawValue, int rowNumber)
    {
        if (ShouldTreatAsZero(rawValue))
        {
            throw new MoePartTimeStudentAssistantImplementationImportException(
            [
                new("InvalidAmount", "Long-format amount must contain an explicit source value.", rowNumber, MoePartTimeStudentAssistantImplementationField.Amount.ToString()),
            ]);
        }

        return ParseAmountOrZero(rawValue, rowNumber, MoePartTimeStudentAssistantImplementationField.Amount);
    }

    private static decimal ParseHourOrZero(string rawValue, int rowNumber, MoePartTimeStudentAssistantImplementationField field)
    {
        if (ShouldTreatAsZero(rawValue))
        {
            return 0m;
        }

        var normalized = rawValue.Replace(",", string.Empty, StringComparison.Ordinal).Trim();
        if (decimal.TryParse(normalized, NumberStyles.Number, CultureInfo.InvariantCulture, out var value) && value >= 0m)
        {
            var rounded = Math.Round(value, 2, MidpointRounding.AwayFromZero);
            if (rounded <= 99999999.99m)
            {
                return rounded;
            }

            throw new MoePartTimeStudentAssistantImplementationImportException(
            [
                new("HourOutOfRange", $"Rounded hour '{rawValue}' exceeds target storage range.", rowNumber, field.ToString()),
            ]);
        }

        throw new MoePartTimeStudentAssistantImplementationImportException(
        [
            new("InvalidHour", $"Invalid hour '{rawValue}'.", rowNumber, field.ToString()),
        ]);
    }

    private static decimal ParseLongHour(string rawValue, int rowNumber)
    {
        if (ShouldTreatAsZero(rawValue))
        {
            throw new MoePartTimeStudentAssistantImplementationImportException(
            [
                new("InvalidHour", "Long-format hours must contain an explicit source value.", rowNumber, MoePartTimeStudentAssistantImplementationField.Hour.ToString()),
            ]);
        }

        return ParseHourOrZero(rawValue, rowNumber, MoePartTimeStudentAssistantImplementationField.Hour);
    }

    private static string InferDataSource(string filePath)
    {
        var normalized = Path.GetFullPath(filePath).Trim();
        if (normalized.Contains("高教", StringComparison.OrdinalIgnoreCase))
        {
            return "HEDB";
        }

        if (normalized.Contains("技職", StringComparison.OrdinalIgnoreCase) ||
            normalized.Contains("技專", StringComparison.OrdinalIgnoreCase))
        {
            return "TVEDB";
        }

        throw new MoePartTimeStudentAssistantImplementationImportException(
        [
            new("UnsupportedDataSource", $"Cannot infer data source from '{filePath}'.", null, null),
        ]);
    }

    private static bool ShouldTreatAsZero(string rawValue)
        => string.IsNullOrWhiteSpace(rawValue) ||
           string.Equals(rawValue.Trim(), "NULL", StringComparison.OrdinalIgnoreCase);

    private static MoePartTimeStudentAssistantImplementationRawRow ReadRawRow(
        MoePartTimeStudentAssistantImplementationWorksheetRow row,
        IReadOnlyDictionary<MoePartTimeStudentAssistantImplementationField, int> map)
        => new(
            row.RowNumber,
            GetRequired(row, map, MoePartTimeStudentAssistantImplementationField.Year),
            GetRequired(row, map, MoePartTimeStudentAssistantImplementationField.UniversityId),
            GetValue(row, map, MoePartTimeStudentAssistantImplementationField.WorkStudyPureAssistanceCount),
            GetValue(row, map, MoePartTimeStudentAssistantImplementationField.WorkStudyPureAssistanceAmount),
            GetValue(row, map, MoePartTimeStudentAssistantImplementationField.WorkStudyPureAssistanceHour),
            GetValue(row, map, MoePartTimeStudentAssistantImplementationField.WorkStudyLaborEmploymentCount),
            GetValue(row, map, MoePartTimeStudentAssistantImplementationField.WorkStudyLaborEmploymentAmount),
            GetValue(row, map, MoePartTimeStudentAssistantImplementationField.WorkStudyLaborEmploymentHour),
            GetValue(row, map, MoePartTimeStudentAssistantImplementationField.WorkStudyServiceObligationCount),
            GetValue(row, map, MoePartTimeStudentAssistantImplementationField.WorkStudyServiceObligationAmount),
            GetValue(row, map, MoePartTimeStudentAssistantImplementationField.WorkStudyServiceObligationHour),
            GetValue(row, map, MoePartTimeStudentAssistantImplementationField.LivingPureAssistanceCount),
            GetValue(row, map, MoePartTimeStudentAssistantImplementationField.LivingPureAssistanceAmount),
            GetValue(row, map, MoePartTimeStudentAssistantImplementationField.LivingPureAssistanceHour),
            GetValue(row, map, MoePartTimeStudentAssistantImplementationField.LivingServiceObligationCount),
            GetValue(row, map, MoePartTimeStudentAssistantImplementationField.LivingServiceObligationAmount),
            GetValue(row, map, MoePartTimeStudentAssistantImplementationField.LivingServiceObligationHour));

    private static MoePartTimeStudentAssistantImplementationLongRawRow ReadLongRawRow(
        MoePartTimeStudentAssistantImplementationWorksheetRow row,
        IReadOnlyDictionary<MoePartTimeStudentAssistantImplementationField, int> map)
        => new(
            row.RowNumber,
            GetRequired(row, map, MoePartTimeStudentAssistantImplementationField.Year),
            GetRequired(row, map, MoePartTimeStudentAssistantImplementationField.UniversityId),
            GetRequired(row, map, MoePartTimeStudentAssistantImplementationField.Category),
            GetRequired(row, map, MoePartTimeStudentAssistantImplementationField.Type),
            GetRequired(row, map, MoePartTimeStudentAssistantImplementationField.Count),
            GetRequired(row, map, MoePartTimeStudentAssistantImplementationField.Amount),
            GetRequired(row, map, MoePartTimeStudentAssistantImplementationField.Hour));

    private static string GetRequired(
        MoePartTimeStudentAssistantImplementationWorksheetRow row,
        IReadOnlyDictionary<MoePartTimeStudentAssistantImplementationField, int> map,
        MoePartTimeStudentAssistantImplementationField field)
    {
        var value = GetValue(row, map, field);
        if (!string.IsNullOrWhiteSpace(value))
        {
            return value;
        }

        throw new MoePartTimeStudentAssistantImplementationImportException(
        [
            new("MissingCellValue", $"Missing required value for {field}.", row.RowNumber, field.ToString()),
        ]);
    }

    private static string GetValue(
        MoePartTimeStudentAssistantImplementationWorksheetRow row,
        IReadOnlyDictionary<MoePartTimeStudentAssistantImplementationField, int> map,
        MoePartTimeStudentAssistantImplementationField field)
        => map.TryGetValue(field, out var index) && index < row.Cells.Count
            ? row.Cells[index].Trim()
            : string.Empty;

    ErrorCollection<MoePartTimeStudentAssistantImplementationBusinessRulesResult> IStage<MoePartTimeStudentAssistantImplementationValidatedSourceWorkbook, ErrorCollection<MoePartTimeStudentAssistantImplementationBusinessRulesResult>>.Execute(MoePartTimeStudentAssistantImplementationValidatedSourceWorkbook input)
        => MoePartTimeStudentAssistantImplementationSeedStageExecution.Execute(
            "ApplyBusinessRules",
            Execute,
            input,
            RequiredContext(),
            static source => source.Source.Rows.Count,
            static output => output.Rows.Count);

    private MoePartTimeStudentAssistantImplementationSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("ShapeTarget")]
public sealed class MoePartTimeStudentAssistantImplementationShapeTargetStage(MoePartTimeStudentAssistantImplementationSeedPipelineContext? context = null)
    : IShapeTargetStage<MoePartTimeStudentAssistantImplementationBusinessRulesResult, MoePartTimeStudentAssistantImplementationBatch>
{
    public MoePartTimeStudentAssistantImplementationBatch Execute(MoePartTimeStudentAssistantImplementationBusinessRulesResult input)
    {
        var rows = new List<MoePartTimeStudentAssistantImplementationRow>();
        foreach (var row in input.Rows)
        {
            foreach (var detail in row.Details)
            {
                rows.Add(CreateTargetRow(row, detail));
            }
        }

        return new(rows, input.UniversityResolutionMode);
    }

    private static MoePartTimeStudentAssistantImplementationRow CreateTargetRow(
        MoePartTimeStudentAssistantImplementationRuledRow row,
        MoePartTimeStudentAssistantImplementationDetail detail)
        => new(row.SourceRowNumber, row.Year, row.DataSource, row.UniversityId, row.UniversityKey,
            detail.Category, detail.Type, detail.Metrics.Count, detail.Metrics.NT, detail.Metrics.Hour);



    ErrorCollection<MoePartTimeStudentAssistantImplementationBatch> IStage<MoePartTimeStudentAssistantImplementationBusinessRulesResult, ErrorCollection<MoePartTimeStudentAssistantImplementationBatch>>.Execute(MoePartTimeStudentAssistantImplementationBusinessRulesResult input)
        => MoePartTimeStudentAssistantImplementationSeedStageExecution.Execute(
            "ShapeTarget",
            Execute,
            input,
            RequiredContext(),
            static source => source.Rows.Count,
            static output => output.Rows.Count);

    private MoePartTimeStudentAssistantImplementationSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("PrepareWrite")]
public sealed class MoePartTimeStudentAssistantImplementationPrepareWriteStage(MoePartTimeStudentAssistantImplementationSeedPipelineContext? context = null)
    : IPrepareWriteStage<MoePartTimeStudentAssistantImplementationBatch, MoePartTimeStudentAssistantImplementationWritePlan>
{
    private const string TableName = "MOE_PART_TIME_STUDENT_ASSISTANT_IMPLEMENTATION";

    public MoePartTimeStudentAssistantImplementationWritePlan Execute(MoePartTimeStudentAssistantImplementationPrepareWriteInput input)
    {
        var rows = input.Batch.Rows.Select((row, index) => new MoePartTimeStudentAssistantImplementationWritePlanRow(
            RptSeq: index,
            TemporaryAssistantImplementationKey: $"DRYRUN-MOE-PART-TIME-STUDENT-ASSISTANT-IMPLEMENTATION-{index + 1:000000}",
            AssistantImplementationSerialKey: 1,
            Year: row.Year,
            DataSource: row.DataSource,
            UniversityKey: row.UniversityKey,
            Category: row.Category,
            Type: row.Type,
            Count: row.Count,
            NT: row.NT,
            Hour: row.Hour,
            HaveData: "Y",
            Active: "N",
            TransactionUserKey: "Robot",
            TransactionUserSerialKey: 1)).ToArray();

        return new MoePartTimeStudentAssistantImplementationWritePlan(
            TableName,
            input.DryRun,
            input.Batch.UniversityResolutionMode,
            rows);
    }

    ErrorCollection<MoePartTimeStudentAssistantImplementationWritePlan> IStage<MoePartTimeStudentAssistantImplementationBatch, ErrorCollection<MoePartTimeStudentAssistantImplementationWritePlan>>.Execute(MoePartTimeStudentAssistantImplementationBatch input)
    {
        var pipelineContext = RequiredContext();
        return MoePartTimeStudentAssistantImplementationSeedStageExecution.Execute(
            "PrepareWrite",
            Execute,
            new MoePartTimeStudentAssistantImplementationPrepareWriteInput(input, pipelineContext.Request.Target == MoePartTimeStudentAssistantImplementationPersistenceTarget.Json),
            pipelineContext,
            static source => source.Batch.Rows.Count,
            static output => output.Rows.Count);
    }

    private MoePartTimeStudentAssistantImplementationSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("Commit", StageBoundary.Effect)]
public sealed class MoePartTimeStudentAssistantImplementationCommitStage(
    IMoePartTimeStudentAssistantImplementationPersistence persistence,
    MoePartTimeStudentAssistantImplementationSeedPipelineContext? context = null)
    : ICommitStage<MoePartTimeStudentAssistantImplementationWritePlan, MoePartTimeStudentAssistantImplementationCommitResult>
{
    public MoePartTimeStudentAssistantImplementationCommitResult Execute(MoePartTimeStudentAssistantImplementationCommitInput input)
        => new(persistence.Commit(input.WritePlan, input.Request), input.WritePlan);

    ErrorCollection<MoePartTimeStudentAssistantImplementationCommitResult> IStage<MoePartTimeStudentAssistantImplementationWritePlan, ErrorCollection<MoePartTimeStudentAssistantImplementationCommitResult>>.Execute(MoePartTimeStudentAssistantImplementationWritePlan input)
    {
        var pipelineContext = RequiredContext();
        return MoePartTimeStudentAssistantImplementationSeedStageExecution.Execute(
            "Commit",
            Execute,
            new MoePartTimeStudentAssistantImplementationCommitInput(input, pipelineContext.Request),
            pipelineContext,
            static source => source.WritePlan.Rows.Count,
            static output => output.WritePlan.Rows.Count);
    }

    private MoePartTimeStudentAssistantImplementationSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("ProjectResult")]
public sealed class MoePartTimeStudentAssistantImplementationProjectResultStage(MoePartTimeStudentAssistantImplementationSeedPipelineContext? context = null)
    : IProjectResultStage<MoePartTimeStudentAssistantImplementationCommitResult, MoePartTimeStudentAssistantImplementationImportOutcome>
{
    public MoePartTimeStudentAssistantImplementationImportOutcome Execute(MoePartTimeStudentAssistantImplementationProjectResultInput input)
        => Project(input);

    private static MoePartTimeStudentAssistantImplementationImportOutcome Project(MoePartTimeStudentAssistantImplementationProjectResultInput input)
        => new(
            Success: true,
            TableName: input.CommitResult.WritePlan.TableName,
            SourceRowCount: input.SourceRowCount,
            PreparedRowCount: input.CommitResult.Persistence.PreparedRowCount,
            StageTraces: input.StageTraces,
            Issues: [],
            Persistence: input.CommitResult.Persistence);

    MoePartTimeStudentAssistantImplementationImportOutcome IStage<MoePartTimeStudentAssistantImplementationCommitResult, MoePartTimeStudentAssistantImplementationImportOutcome>.Execute(MoePartTimeStudentAssistantImplementationCommitResult input)
    {
        var pipelineContext = RequiredContext();
        var outcome = Project(new MoePartTimeStudentAssistantImplementationProjectResultInput(
            pipelineContext.SourceRowCount,
            pipelineContext.SnapshotStageTraces(),
            input));
        pipelineContext.RecordSuccess("ProjectResult", input.WritePlan.Rows.Count, outcome.PreparedRowCount);
        return outcome with { StageTraces = pipelineContext.SnapshotStageTraces() };
    }

    private MoePartTimeStudentAssistantImplementationSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

public sealed record MoePartTimeStudentAssistantImplementationBusinessRulesResult(
    IReadOnlyList<MoePartTimeStudentAssistantImplementationRuledRow> Rows,
    string UniversityResolutionMode);

public sealed record MoePartTimeStudentAssistantImplementationPrepareWriteInput(
    MoePartTimeStudentAssistantImplementationBatch Batch,
    bool DryRun);

public sealed record MoePartTimeStudentAssistantImplementationProjectResultInput(
    int SourceRowCount,
    IReadOnlyList<MoePartTimeStudentAssistantImplementationStageTrace> StageTraces,
    MoePartTimeStudentAssistantImplementationCommitResult CommitResult);
