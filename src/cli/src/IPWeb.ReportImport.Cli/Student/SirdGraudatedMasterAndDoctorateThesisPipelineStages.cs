using Infrastructure.Contract.Pipeline;
using Infrastructure.Seed.DataPipeline;
using Infrastructure.Seed.Errors.ServiceErrors;
using IPWeb.ReportImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Governance;
using IPWeb.AccountingImport.Contracts.Student;
using System.Globalization;
using IP.Report.Domain.Shared;

namespace IPWeb.ReportImport.Cli.Student;

[Stage("ReadSource", StageBoundary.Effect)]
public sealed class SirdGraudatedMasterAndDoctorateThesisReadSourceStage(
    SirdGraudatedMasterAndDoctorateThesisWorksheetReader reader,
    SirdGraudatedMasterAndDoctorateThesisSeedPipelineContext? context = null)
    : IReadSourceStage<SirdGraudatedMasterAndDoctorateThesisImportRequest, SirdGraudatedMasterAndDoctorateThesisSourceWorkbook>
{
    public SirdGraudatedMasterAndDoctorateThesisSourceWorkbook Execute(SirdGraudatedMasterAndDoctorateThesisImportRequest input)
        => reader.Read(input);

    ErrorCollection<SirdGraudatedMasterAndDoctorateThesisSourceWorkbook> IStage<SirdGraudatedMasterAndDoctorateThesisImportRequest, ErrorCollection<SirdGraudatedMasterAndDoctorateThesisSourceWorkbook>>.Execute(
        SirdGraudatedMasterAndDoctorateThesisImportRequest input)
        => SirdGraudatedMasterAndDoctorateThesisSeedStageExecution.Execute(
            "ReadSource",
            Execute,
            input,
            RequiredContext(),
            static _ => 1,
            static output => output.Rows.Count,
            output => RequiredContext().SetSourceRowCount(output.Rows.Count));

    private SirdGraudatedMasterAndDoctorateThesisSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("Validate")]
public sealed class SirdGraudatedMasterAndDoctorateThesisValidateStage(
    SirdGraudatedMasterAndDoctorateThesisSeedPipelineContext? context = null)
    : IValidateStage<SirdGraudatedMasterAndDoctorateThesisSourceWorkbook, SirdGraudatedMasterAndDoctorateThesisValidatedSourceWorkbook>
{
    public SirdGraudatedMasterAndDoctorateThesisValidatedSourceWorkbook Execute(
        SirdGraudatedMasterAndDoctorateThesisSourceWorkbook input)
    {
        var issues = new List<SirdGraudatedMasterAndDoctorateThesisValidationIssue>();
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
            throw new SirdGraudatedMasterAndDoctorateThesisImportException(issues);
        }

        return new SirdGraudatedMasterAndDoctorateThesisValidatedSourceWorkbook(
            input,
            SirdGraudatedMasterAndDoctorateThesisHeaderMapBuilder.Build(input.Headers));
    }

    ErrorCollection<SirdGraudatedMasterAndDoctorateThesisValidatedSourceWorkbook> IStage<SirdGraudatedMasterAndDoctorateThesisSourceWorkbook, ErrorCollection<SirdGraudatedMasterAndDoctorateThesisValidatedSourceWorkbook>>.Execute(
        SirdGraudatedMasterAndDoctorateThesisSourceWorkbook input)
        => SirdGraudatedMasterAndDoctorateThesisSeedStageExecution.Execute(
            "Validate",
            Execute,
            input,
            RequiredContext(),
            static source => source.Rows.Count,
            static output => output.Source.Rows.Count);

    private SirdGraudatedMasterAndDoctorateThesisSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("ApplyBusinessRules", StageBoundary.Effect)]
public sealed class SirdGraudatedMasterAndDoctorateThesisApplyBusinessRulesStage(
    IUniversityKeyResolver universityKeyResolver,
    ISirdGraudatedMasterAndDoctorateThesisEduSystemResolver eduSystemResolver,
    SirdGraudatedMasterAndDoctorateThesisSeedPipelineContext? context = null)
    : IApplyBusinessRulesStage<SirdGraudatedMasterAndDoctorateThesisValidatedSourceWorkbook, SirdGraudatedMasterAndDoctorateThesisBusinessRulesResult>
{
    public SirdGraudatedMasterAndDoctorateThesisBusinessRulesResult Execute(
        SirdGraudatedMasterAndDoctorateThesisValidatedSourceWorkbook input)
    {
        var rows = new List<SirdGraudatedMasterAndDoctorateThesisRuledRow>();
        var issues = new List<SirdGraudatedMasterAndDoctorateThesisValidationIssue>();
        var dataSource = InferDataSource(input.Source.FilePath);

        foreach (var row in input.Source.Rows)
        {
            try
            {
                var raw = ReadRawRow(row, input.HeaderMap);
                var year = ParseYear(raw.Year, raw.SourceRowNumber);
                var universityId = NormalizeUniversityId(raw.UniversityId, raw.SourceRowNumber);
                var universityKey = universityKeyResolver.Resolve(universityId, raw.SourceRowNumber);
                if (string.IsNullOrWhiteSpace(universityKey))
                {
                    throw new SirdGraudatedMasterAndDoctorateThesisImportException(
                    [
                        new("UniversityLookupNotFound", $"Cannot resolve university key for '{universityId}'.", raw.SourceRowNumber, SirdGraudatedMasterAndDoctorateThesisField.UniversityId.ToString()),
                    ]);
                }

                var resolvedSystem = eduSystemResolver.Resolve(raw.EducationSystemCode, raw.EducationSystemName, raw.SourceRowNumber);
                rows.Add(new SirdGraudatedMasterAndDoctorateThesisRuledRow(
                    raw.SourceRowNumber,
                    year,
                    dataSource,
                    universityId,
                    universityKey,
                    NormalizeRequiredText(raw.CollegeName, raw.SourceRowNumber, SirdGraudatedMasterAndDoctorateThesisField.CollegeName),
                    NormalizeRequiredText(raw.DepartmentId, raw.SourceRowNumber, SirdGraudatedMasterAndDoctorateThesisField.DepartmentId),
                    NormalizeRequiredText(raw.DepartmentName, raw.SourceRowNumber, SirdGraudatedMasterAndDoctorateThesisField.DepartmentName),
                    resolvedSystem.Key,
                    NormalizeGroupingOrDash(raw.Grouping),
                    ParseMetricOrZero(raw.GraudatedCount, raw.SourceRowNumber, SirdGraudatedMasterAndDoctorateThesisField.GraudatedCount, percentage: false),
                    ParseMetricOrZero(raw.AcademicResearchEthicsEducationA1, raw.SourceRowNumber, SirdGraudatedMasterAndDoctorateThesisField.AcademicResearchEthicsEducationA1, percentage: false),
                    ParseMetricOrZero(raw.AcademicResearchEthicsEducationA2, raw.SourceRowNumber, SirdGraudatedMasterAndDoctorateThesisField.AcademicResearchEthicsEducationA2, percentage: false),
                    ParseMetricOrZero(raw.AcademicResearchEthicsEducationA3, raw.SourceRowNumber, SirdGraudatedMasterAndDoctorateThesisField.AcademicResearchEthicsEducationA3, percentage: false),
                    ParseMetricOrZero(raw.AcademicResearchEthicsEducationB, raw.SourceRowNumber, SirdGraudatedMasterAndDoctorateThesisField.AcademicResearchEthicsEducationB, percentage: true),
                    ParseMetricOrZero(raw.ThesisC1, raw.SourceRowNumber, SirdGraudatedMasterAndDoctorateThesisField.ThesisC1, percentage: false),
                    ParseMetricOrZero(raw.ThesisC2, raw.SourceRowNumber, SirdGraudatedMasterAndDoctorateThesisField.ThesisC2, percentage: false),
                    ParseMetricOrZero(raw.ThesisC3, raw.SourceRowNumber, SirdGraudatedMasterAndDoctorateThesisField.ThesisC3, percentage: false),
                    ParseMetricOrZero(raw.ThesisD, raw.SourceRowNumber, SirdGraudatedMasterAndDoctorateThesisField.ThesisD, percentage: true),
                    ParseMetricOrZero(raw.ExaminationCommitteeE, raw.SourceRowNumber, SirdGraudatedMasterAndDoctorateThesisField.ExaminationCommitteeE, percentage: false),
                    ParseMetricOrZero(raw.ExaminationCommitteeF, raw.SourceRowNumber, SirdGraudatedMasterAndDoctorateThesisField.ExaminationCommitteeF, percentage: false),
                    ParseMetricOrZero(raw.ExaminationCommitteeG, raw.SourceRowNumber, SirdGraudatedMasterAndDoctorateThesisField.ExaminationCommitteeG, percentage: false),
                    ParseMetricOrZero(raw.ExaminationCommitteeH, raw.SourceRowNumber, SirdGraudatedMasterAndDoctorateThesisField.ExaminationCommitteeH, percentage: true)));
            }
            catch (SirdGraudatedMasterAndDoctorateThesisImportException ex)
            {
                issues.AddRange(ex.Issues);
            }
            catch (AccountingImportException ex)
            {
                issues.AddRange(ex.Issues.Select(static issue => new SirdGraudatedMasterAndDoctorateThesisValidationIssue(
                    issue.Code,
                    issue.Message,
                    issue.SourceRowNumber,
                    issue.Field)));
            }
        }

        if (issues.Count > 0)
        {
            throw new SirdGraudatedMasterAndDoctorateThesisImportException(issues);
        }

        // Legacy parity (FrmSirdGraudatedMasterAndDoctorateThesis): A1+A2+A3 and C1+C2+C3 must equal A; warn only.
        var diagnostics = new List<SirdGraudatedMasterAndDoctorateThesisDiagnostic>();
        foreach (var r in rows)
        {
            if (r.AcademicResearchEthicsEducationA1 + r.AcademicResearchEthicsEducationA2 + r.AcademicResearchEthicsEducationA3 != r.GraudatedCount)
                diagnostics.Add(new("ASeriesSumMismatch", r.SourceRowNumber, "A1+A2+A3", "A 系列（A1+A2+A3）加總與畢業總人數（A）不符；請確認。"));
            if (r.ThesisC1 + r.ThesisC2 + r.ThesisC3 != r.GraudatedCount)
                diagnostics.Add(new("CSeriesSumMismatch", r.SourceRowNumber, "C1+C2+C3", "C 系列（C1+C2+C3）加總與畢業總人數（A）不符；請確認。"));
        }

        return new SirdGraudatedMasterAndDoctorateThesisBusinessRulesResult(
            rows,
            universityKeyResolver.Mode,
            eduSystemResolver.Mode,
            diagnostics);
    }

    private static SirdGraudatedMasterAndDoctorateThesisRawRow ReadRawRow(
        SirdGraudatedMasterAndDoctorateThesisWorksheetRow row,
        IReadOnlyDictionary<SirdGraudatedMasterAndDoctorateThesisField, int> map)
        => new(
            row.RowNumber,
            GetRequired(row, map, SirdGraudatedMasterAndDoctorateThesisField.Year),
            GetRequired(row, map, SirdGraudatedMasterAndDoctorateThesisField.UniversityId),
            GetRequired(row, map, SirdGraudatedMasterAndDoctorateThesisField.CollegeName),
            GetRequired(row, map, SirdGraudatedMasterAndDoctorateThesisField.DepartmentId),
            GetRequired(row, map, SirdGraudatedMasterAndDoctorateThesisField.DepartmentName),
            GetValue(row, map, SirdGraudatedMasterAndDoctorateThesisField.EducationSystemCode),
            GetRequired(row, map, SirdGraudatedMasterAndDoctorateThesisField.EducationSystemName),
            GetValue(row, map, SirdGraudatedMasterAndDoctorateThesisField.Grouping),
            GetValue(row, map, SirdGraudatedMasterAndDoctorateThesisField.GraudatedCount),
            GetValue(row, map, SirdGraudatedMasterAndDoctorateThesisField.AcademicResearchEthicsEducationA1),
            GetValue(row, map, SirdGraudatedMasterAndDoctorateThesisField.AcademicResearchEthicsEducationA2),
            GetValue(row, map, SirdGraudatedMasterAndDoctorateThesisField.AcademicResearchEthicsEducationA3),
            GetValue(row, map, SirdGraudatedMasterAndDoctorateThesisField.AcademicResearchEthicsEducationB),
            GetValue(row, map, SirdGraudatedMasterAndDoctorateThesisField.ThesisC1),
            GetValue(row, map, SirdGraudatedMasterAndDoctorateThesisField.ThesisC2),
            GetValue(row, map, SirdGraudatedMasterAndDoctorateThesisField.ThesisC3),
            GetValue(row, map, SirdGraudatedMasterAndDoctorateThesisField.ThesisD),
            GetValue(row, map, SirdGraudatedMasterAndDoctorateThesisField.ExaminationCommitteeE),
            GetValue(row, map, SirdGraudatedMasterAndDoctorateThesisField.ExaminationCommitteeF),
            GetValue(row, map, SirdGraudatedMasterAndDoctorateThesisField.ExaminationCommitteeG),
            GetValue(row, map, SirdGraudatedMasterAndDoctorateThesisField.ExaminationCommitteeH));

    private static string GetRequired(
        SirdGraudatedMasterAndDoctorateThesisWorksheetRow row,
        IReadOnlyDictionary<SirdGraudatedMasterAndDoctorateThesisField, int> map,
        SirdGraudatedMasterAndDoctorateThesisField field)
    {
        var value = GetValue(row, map, field);
        if (!string.IsNullOrWhiteSpace(value))
        {
            return value;
        }

        throw new SirdGraudatedMasterAndDoctorateThesisImportException(
        [
            new("MissingCellValue", $"Missing required value for {field}.", row.RowNumber, field.ToString()),
        ]);
    }

    private static string GetValue(
        SirdGraudatedMasterAndDoctorateThesisWorksheetRow row,
        IReadOnlyDictionary<SirdGraudatedMasterAndDoctorateThesisField, int> map,
        SirdGraudatedMasterAndDoctorateThesisField field)
        => map.TryGetValue(field, out var index) && index < row.Cells.Count
            ? row.Cells[index].Trim()
            : string.Empty;

    private static string ParseYear(string rawValue, int rowNumber)
    {
        var normalized = rawValue.Replace("學年度", string.Empty, StringComparison.Ordinal).Trim();
        if (int.TryParse(normalized, NumberStyles.Integer, CultureInfo.InvariantCulture, out _))
        {
            return normalized;
        }

        throw new SirdGraudatedMasterAndDoctorateThesisImportException(
        [
            new("InvalidYear", $"Invalid year '{rawValue}'.", rowNumber, SirdGraudatedMasterAndDoctorateThesisField.Year.ToString()),
        ]);
    }

    private static string NormalizeUniversityId(string rawValue, int rowNumber)
    {
        var normalized = rawValue.Trim();
        if (string.IsNullOrWhiteSpace(normalized))
        {
            throw new SirdGraudatedMasterAndDoctorateThesisImportException(
            [
                new("MissingUniversityId", "University id is required.", rowNumber, SirdGraudatedMasterAndDoctorateThesisField.UniversityId.ToString()),
            ]);
        }

        return UniversityCode.FromText(normalized);
    }

    private static string NormalizeRequiredText(
        string rawValue,
        int rowNumber,
        SirdGraudatedMasterAndDoctorateThesisField field)
    {
        var normalized = rawValue.Trim();
        if (!string.IsNullOrWhiteSpace(normalized))
        {
            return normalized;
        }

        throw new SirdGraudatedMasterAndDoctorateThesisImportException(
        [
            new("MissingCellValue", $"Missing required value for {field}.", rowNumber, field.ToString()),
        ]);
    }

    private static string NormalizeGroupingOrDash(string rawValue)
        => string.IsNullOrWhiteSpace(rawValue)
            ? "-"
            : rawValue.Trim();

    private static decimal ParseMetricOrZero(
        string rawValue,
        int rowNumber,
        SirdGraudatedMasterAndDoctorateThesisField field,
        bool percentage)
    {
        if (string.IsNullOrWhiteSpace(rawValue))
        {
            return 0m;
        }

        var normalized = rawValue.Replace(",", string.Empty, StringComparison.Ordinal).Trim();
        var containsPercent = normalized.Contains('%', StringComparison.Ordinal);
        if (containsPercent)
        {
            normalized = normalized.Replace("%", string.Empty, StringComparison.Ordinal);
        }

        if (decimal.TryParse(normalized, NumberStyles.Float, CultureInfo.InvariantCulture, out var value) &&
            value >= 0m && (!percentage || containsPercent || value <= decimal.MaxValue / 100m))
        {
            if (percentage && !containsPercent)
            {
                value *= 100m;
            }

            var rounded = Math.Round(value, 3, MidpointRounding.AwayFromZero);
            if (rounded <= 9999999.999m)
            {
                return rounded;
            }
        }

        throw new SirdGraudatedMasterAndDoctorateThesisImportException(
        [
            new("InvalidMetricValue", $"Invalid metric value '{rawValue}'.", rowNumber, field.ToString()),
        ]);
    }

    private static string InferDataSource(string filePath)
    {
        var normalized = Path.GetFullPath(filePath).Trim();
        if (normalized.Contains("高教", StringComparison.OrdinalIgnoreCase) ||
            normalized.Contains("校庫", StringComparison.OrdinalIgnoreCase))
        {
            return "HEDB";
        }

        if (normalized.Contains("技職", StringComparison.OrdinalIgnoreCase) ||
            normalized.Contains("技專", StringComparison.OrdinalIgnoreCase))
        {
            return "TVEDB";
        }

        throw new SirdGraudatedMasterAndDoctorateThesisImportException(
        [
            new("UnsupportedDataSource", $"Cannot infer data source from '{filePath}'.", null, null),
        ]);
    }

    ErrorCollection<SirdGraudatedMasterAndDoctorateThesisBusinessRulesResult> IStage<SirdGraudatedMasterAndDoctorateThesisValidatedSourceWorkbook, ErrorCollection<SirdGraudatedMasterAndDoctorateThesisBusinessRulesResult>>.Execute(
        SirdGraudatedMasterAndDoctorateThesisValidatedSourceWorkbook input)
        => SirdGraudatedMasterAndDoctorateThesisSeedStageExecution.Execute(
            "ApplyBusinessRules",
            Execute,
            input,
            RequiredContext(),
            static source => source.Source.Rows.Count,
            static output => output.Rows.Count);

    private SirdGraudatedMasterAndDoctorateThesisSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("ShapeTarget")]
public sealed class SirdGraudatedMasterAndDoctorateThesisShapeTargetStage(
    SirdGraudatedMasterAndDoctorateThesisSeedPipelineContext? context = null)
    : IShapeTargetStage<SirdGraudatedMasterAndDoctorateThesisBusinessRulesResult, SirdGraudatedMasterAndDoctorateThesisBatch>
{
    public SirdGraudatedMasterAndDoctorateThesisBatch Execute(SirdGraudatedMasterAndDoctorateThesisBusinessRulesResult input)
    {
        var masters = input.Rows.Select(row => new SirdGraudatedMasterAndDoctorateThesisRow(
            row.SourceRowNumber,
            row.Year,
            row.DataSource,
            row.UniversityId,
            row.UniversityKey,
            row.CollegeName,
            row.DepartmentId,
            row.DepartmentName,
            row.EducationSystemId,
            row.Grouping)).ToArray();
        var details = new List<SirdGraudatedMasterAndDoctorateThesisDetailValue>(input.Rows.Count * 13);
        for (var parentIndex = 0; parentIndex < input.Rows.Count; parentIndex++)
        {
            var row = input.Rows[parentIndex];
            details.Add(new(parentIndex, "GraudatedCount", "A", row.GraudatedCount));
            details.Add(new(parentIndex, "AcademicResearchEthicsEducation", "A1", row.AcademicResearchEthicsEducationA1));
            details.Add(new(parentIndex, "AcademicResearchEthicsEducation", "A2", row.AcademicResearchEthicsEducationA2));
            details.Add(new(parentIndex, "AcademicResearchEthicsEducation", "A3", row.AcademicResearchEthicsEducationA3));
            details.Add(new(parentIndex, "AcademicResearchEthicsEducation", "B", row.AcademicResearchEthicsEducationB));
            details.Add(new(parentIndex, "Thesis", "C1", row.ThesisC1));
            details.Add(new(parentIndex, "Thesis", "C2", row.ThesisC2));
            details.Add(new(parentIndex, "Thesis", "C3", row.ThesisC3));
            details.Add(new(parentIndex, "Thesis", "D", row.ThesisD));
            details.Add(new(parentIndex, "ExaminationCommittee", "E", row.ExaminationCommitteeE));
            details.Add(new(parentIndex, "ExaminationCommittee", "F", row.ExaminationCommitteeF));
            details.Add(new(parentIndex, "ExaminationCommittee", "G", row.ExaminationCommitteeG));
            details.Add(new(parentIndex, "ExaminationCommittee", "H", row.ExaminationCommitteeH));
        }
        return new(masters, details, input.UniversityResolutionMode, input.EducationSystemResolutionMode, input.Diagnostics);
    }

    ErrorCollection<SirdGraudatedMasterAndDoctorateThesisBatch> IStage<SirdGraudatedMasterAndDoctorateThesisBusinessRulesResult, ErrorCollection<SirdGraudatedMasterAndDoctorateThesisBatch>>.Execute(
        SirdGraudatedMasterAndDoctorateThesisBusinessRulesResult input)
        => SirdGraudatedMasterAndDoctorateThesisSeedStageExecution.Execute(
            "ShapeTarget",
            Execute,
            input,
            RequiredContext(),
            static source => source.Rows.Count,
            static output => output.Rows.Count + output.DetailRows.Count);

    private SirdGraudatedMasterAndDoctorateThesisSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("PrepareWrite")]
public sealed class SirdGraudatedMasterAndDoctorateThesisPrepareWriteStage(
    SirdGraudatedMasterAndDoctorateThesisSeedPipelineContext? context = null)
    : IPrepareWriteStage<SirdGraudatedMasterAndDoctorateThesisBatch, SirdGraudatedMasterAndDoctorateThesisWritePlan>
{
    private const string PrimaryTableName = "GRAUDATEDMASTERANDDOCTORATETHESISMASTER";
    private const string DetailTableName = "GRAUDATEDMASTERANDDOCTORATETHESISDETAIL";

    public SirdGraudatedMasterAndDoctorateThesisWritePlan Execute(SirdGraudatedMasterAndDoctorateThesisPrepareWriteInput input)
    {
        var masterRows = input.Batch.Rows.Select((row, index) => new SirdGraudatedMasterAndDoctorateThesisWritePlanMasterRow(
            RptSeq: index,
            TemporaryMasterKey: $"DRYRUN-SIRD-THESIS-M-{index + 1:000000}",
            GraudatedThesisMasterSerialKey: 1,
            Year: row.Year,
            DataSource: row.DataSource,
            UniversityKey: row.UniversityKey,
            CollegeName: row.CollegeName,
            DepartmentId: row.DepartmentId,
            DepartmentName: row.DepartmentName,
            EducationSystemId: row.EducationSystemId,
            Grouping: row.Grouping,
            HaveData: "Y",
            Active: "N",
            TransactionUserKey: "Robot",
            TransactionUserSerialKey: 1)).ToArray();

        var detailRows = input.Batch.DetailRows
            .Select((detail, index) => new SirdGraudatedMasterAndDoctorateThesisWritePlanDetailRow(
                RptSeq: index,
                TemporaryDetailKey: $"DRYRUN-SIRD-THESIS-D-{index + 1:000000}",
                GraudatedThesisDetailSerialKey: 1,
                TemporaryMasterKey: masterRows[detail.ParentIndex].TemporaryMasterKey,
                DataType: detail.DataType,
                DataItem: detail.DataItem,
                Value: detail.Value))
            .ToArray();

        return new SirdGraudatedMasterAndDoctorateThesisWritePlan(
            PrimaryTableName,
            DetailTableName,
            input.DryRun,
            input.Batch.UniversityResolutionMode,
            input.Batch.EducationSystemResolutionMode,
            masterRows,
            detailRows,
            input.Batch.Diagnostics);
    }

    ErrorCollection<SirdGraudatedMasterAndDoctorateThesisWritePlan> IStage<SirdGraudatedMasterAndDoctorateThesisBatch, ErrorCollection<SirdGraudatedMasterAndDoctorateThesisWritePlan>>.Execute(
        SirdGraudatedMasterAndDoctorateThesisBatch input)
    {
        var pipelineContext = RequiredContext();
        return SirdGraudatedMasterAndDoctorateThesisSeedStageExecution.Execute(
            "PrepareWrite",
            Execute,
            new SirdGraudatedMasterAndDoctorateThesisPrepareWriteInput(
                input,
                pipelineContext.Request.Target == SirdGraudatedMasterAndDoctorateThesisPersistenceTarget.Json),
            pipelineContext,
            static source => source.Batch.Rows.Count + source.Batch.DetailRows.Count,
            static output => output.MasterRows.Count + output.DetailRows.Count);
    }

    private SirdGraudatedMasterAndDoctorateThesisSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("Commit", StageBoundary.Effect)]
public sealed class SirdGraudatedMasterAndDoctorateThesisCommitStage(
    ISirdGraudatedMasterAndDoctorateThesisPersistence persistence,
    SirdGraudatedMasterAndDoctorateThesisSeedPipelineContext? context = null)
    : ICommitStage<SirdGraudatedMasterAndDoctorateThesisWritePlan, SirdGraudatedMasterAndDoctorateThesisCommitResult>
{
    public SirdGraudatedMasterAndDoctorateThesisCommitResult Execute(SirdGraudatedMasterAndDoctorateThesisCommitInput input)
        => new(persistence.Commit(input.WritePlan, input.Request), input.WritePlan);

    ErrorCollection<SirdGraudatedMasterAndDoctorateThesisCommitResult> IStage<SirdGraudatedMasterAndDoctorateThesisWritePlan, ErrorCollection<SirdGraudatedMasterAndDoctorateThesisCommitResult>>.Execute(
        SirdGraudatedMasterAndDoctorateThesisWritePlan input)
    {
        var pipelineContext = RequiredContext();
        return SirdGraudatedMasterAndDoctorateThesisSeedStageExecution.Execute(
            "Commit",
            Execute,
            new SirdGraudatedMasterAndDoctorateThesisCommitInput(input, pipelineContext.Request),
            pipelineContext,
            static source => source.WritePlan.MasterRows.Count + source.WritePlan.DetailRows.Count,
            static output => output.Persistence.PreparedRowCount);
    }

    private SirdGraudatedMasterAndDoctorateThesisSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("ProjectResult")]
public sealed class SirdGraudatedMasterAndDoctorateThesisProjectResultStage(
    SirdGraudatedMasterAndDoctorateThesisSeedPipelineContext? context = null)
    : IProjectResultStage<SirdGraudatedMasterAndDoctorateThesisCommitResult, SirdGraudatedMasterAndDoctorateThesisImportOutcome>
{
    public SirdGraudatedMasterAndDoctorateThesisImportOutcome Execute(SirdGraudatedMasterAndDoctorateThesisProjectResultInput input)
        => Project(input);

    private static SirdGraudatedMasterAndDoctorateThesisImportOutcome Project(SirdGraudatedMasterAndDoctorateThesisProjectResultInput input)
        => new(
            Success: true,
            TableName: input.CommitResult.WritePlan.PrimaryTableName,
            SourceRowCount: input.SourceRowCount,
            PreparedRowCount: input.CommitResult.Persistence.PreparedRowCount,
            StageTraces: input.StageTraces,
            Issues: [],
            Persistence: input.CommitResult.Persistence,
            Diagnostics: input.CommitResult.WritePlan.Diagnostics ?? []);

    SirdGraudatedMasterAndDoctorateThesisImportOutcome IStage<SirdGraudatedMasterAndDoctorateThesisCommitResult, SirdGraudatedMasterAndDoctorateThesisImportOutcome>.Execute(
        SirdGraudatedMasterAndDoctorateThesisCommitResult input)
    {
        var pipelineContext = RequiredContext();
        var outcome = Project(new SirdGraudatedMasterAndDoctorateThesisProjectResultInput(
            pipelineContext.SourceRowCount,
            pipelineContext.SnapshotStageTraces(),
            input));
        pipelineContext.RecordSuccess("ProjectResult", input.WritePlan.MasterRows.Count + input.WritePlan.DetailRows.Count, outcome.PreparedRowCount);
        return outcome with { StageTraces = pipelineContext.SnapshotStageTraces() };
    }

    private SirdGraudatedMasterAndDoctorateThesisSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

public sealed record SirdGraudatedMasterAndDoctorateThesisBusinessRulesResult(
    IReadOnlyList<SirdGraudatedMasterAndDoctorateThesisRuledRow> Rows,
    string UniversityResolutionMode,
    string EducationSystemResolutionMode,
    IReadOnlyList<SirdGraudatedMasterAndDoctorateThesisDiagnostic>? Diagnostics = null);

public sealed record SirdGraudatedMasterAndDoctorateThesisPrepareWriteInput(
    SirdGraudatedMasterAndDoctorateThesisBatch Batch,
    bool DryRun);

public sealed record SirdGraudatedMasterAndDoctorateThesisProjectResultInput(
    int SourceRowCount,
    IReadOnlyList<SirdGraudatedMasterAndDoctorateThesisStageTrace> StageTraces,
    SirdGraudatedMasterAndDoctorateThesisCommitResult CommitResult);
