using Infrastructure.Contract.Pipeline;
using Infrastructure.Seed.DataPipeline;
using Infrastructure.Seed.Errors.ServiceErrors;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Governance;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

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
        var rows = new List<SirdGraudatedMasterAndDoctorateThesisRow>();
        var issues = new List<SirdGraudatedMasterAndDoctorateThesisValidationIssue>();
        var dataSource = SirdGraudatedMasterAndDoctorateThesisValueParser.InferDataSource(input.Source.FilePath);

        foreach (var row in input.Source.Rows)
        {
            try
            {
                var raw = ReadRawRow(row, input.HeaderMap);
                var year = SirdGraudatedMasterAndDoctorateThesisValueParser.ParseYear(raw.Year, raw.SourceRowNumber);
                var universityId = SirdGraudatedMasterAndDoctorateThesisValueParser.NormalizeUniversityId(raw.UniversityId, raw.SourceRowNumber);
                var universityKey = universityKeyResolver.Resolve(universityId, raw.SourceRowNumber);
                if (string.IsNullOrWhiteSpace(universityKey))
                {
                    throw new SirdGraudatedMasterAndDoctorateThesisImportException(
                    [
                        new("UniversityLookupNotFound", $"Cannot resolve university key for '{universityId}'.", raw.SourceRowNumber, SirdGraudatedMasterAndDoctorateThesisField.UniversityId.ToString()),
                    ]);
                }

                var resolvedSystem = eduSystemResolver.Resolve(raw.EducationSystemCode, raw.EducationSystemName, raw.SourceRowNumber);
                rows.Add(new SirdGraudatedMasterAndDoctorateThesisRow(
                    raw.SourceRowNumber,
                    year,
                    dataSource,
                    universityId,
                    universityKey,
                    SirdGraudatedMasterAndDoctorateThesisValueParser.NormalizeRequiredText(raw.CollegeName, raw.SourceRowNumber, SirdGraudatedMasterAndDoctorateThesisField.CollegeName),
                    SirdGraudatedMasterAndDoctorateThesisValueParser.NormalizeRequiredText(raw.DepartmentId, raw.SourceRowNumber, SirdGraudatedMasterAndDoctorateThesisField.DepartmentId),
                    SirdGraudatedMasterAndDoctorateThesisValueParser.NormalizeRequiredText(raw.DepartmentName, raw.SourceRowNumber, SirdGraudatedMasterAndDoctorateThesisField.DepartmentName),
                    resolvedSystem.Key,
                    SirdGraudatedMasterAndDoctorateThesisValueParser.NormalizeGroupingOrDash(raw.Grouping),
                    SirdGraudatedMasterAndDoctorateThesisValueParser.BuildDetails(raw, raw.SourceRowNumber)));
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

        return new SirdGraudatedMasterAndDoctorateThesisBusinessRulesResult(
            rows,
            universityKeyResolver.Mode,
            eduSystemResolver.Mode);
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
        => new(input.Rows, input.UniversityResolutionMode, input.EducationSystemResolutionMode);

    ErrorCollection<SirdGraudatedMasterAndDoctorateThesisBatch> IStage<SirdGraudatedMasterAndDoctorateThesisBusinessRulesResult, ErrorCollection<SirdGraudatedMasterAndDoctorateThesisBatch>>.Execute(
        SirdGraudatedMasterAndDoctorateThesisBusinessRulesResult input)
        => SirdGraudatedMasterAndDoctorateThesisSeedStageExecution.Execute(
            "ShapeTarget",
            Execute,
            input,
            RequiredContext(),
            static source => source.Rows.Count,
            static output => output.Rows.Count);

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

        var detailRows = input.Batch.Rows
            .Select((row, rowIndex) => new { row.Details, MasterKey = masterRows[rowIndex].TemporaryMasterKey })
            .SelectMany(item => item.Details.Select(detail => (item.MasterKey, detail)))
            .Select((item, index) => new SirdGraudatedMasterAndDoctorateThesisWritePlanDetailRow(
                RptSeq: index,
                TemporaryDetailKey: $"DRYRUN-SIRD-THESIS-D-{index + 1:000000}",
                GraudatedThesisDetailSerialKey: 1,
                TemporaryMasterKey: item.MasterKey,
                DataType: item.detail.DataType,
                DataItem: item.detail.DataItem,
                Value: item.detail.Value))
            .ToArray();

        return new SirdGraudatedMasterAndDoctorateThesisWritePlan(
            PrimaryTableName,
            DetailTableName,
            input.DryRun,
            input.Batch.UniversityResolutionMode,
            input.Batch.EducationSystemResolutionMode,
            masterRows,
            detailRows);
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
            static source => source.Batch.Rows.Count,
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
            Persistence: input.CommitResult.Persistence);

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
    IReadOnlyList<SirdGraudatedMasterAndDoctorateThesisRow> Rows,
    string UniversityResolutionMode,
    string EducationSystemResolutionMode);

public sealed record SirdGraudatedMasterAndDoctorateThesisPrepareWriteInput(
    SirdGraudatedMasterAndDoctorateThesisBatch Batch,
    bool DryRun);

public sealed record SirdGraudatedMasterAndDoctorateThesisProjectResultInput(
    int SourceRowCount,
    IReadOnlyList<SirdGraudatedMasterAndDoctorateThesisStageTrace> StageTraces,
    SirdGraudatedMasterAndDoctorateThesisCommitResult CommitResult);
