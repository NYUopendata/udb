using Infrastructure.Contract.Pipeline;
using Infrastructure.Seed.DataPipeline;
using Infrastructure.Seed.Errors.ServiceErrors;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Governance;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

[Stage("ReadSource", StageBoundary.Effect)]
public sealed class SirdStudySituationStatisticsReadSourceStage(
    SirdStudySituationStatisticsWorksheetReader reader,
    SirdStudySituationStatisticsSeedPipelineContext? context = null)
    : IReadSourceStage<SirdStudySituationStatisticsImportRequest, SirdStudySituationStatisticsSourceWorkbook>
{
    public SirdStudySituationStatisticsSourceWorkbook Execute(
        SirdStudySituationStatisticsImportRequest input)
        => reader.Read(input);

    ErrorCollection<SirdStudySituationStatisticsSourceWorkbook> IStage<SirdStudySituationStatisticsImportRequest, ErrorCollection<SirdStudySituationStatisticsSourceWorkbook>>.Execute(
        SirdStudySituationStatisticsImportRequest input)
        => SirdStudySituationStatisticsSeedStageExecution.Execute(
            "ReadSource",
            Execute,
            input,
            RequiredContext(),
            static _ => 1,
            static output => output.Rows.Count,
            output => RequiredContext().SetSourceRowCount(output.Rows.Count));

    private SirdStudySituationStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("Validate")]
public sealed class SirdStudySituationStatisticsValidateStage(
    SirdStudySituationStatisticsSeedPipelineContext? context = null)
    : IValidateStage<SirdStudySituationStatisticsSourceWorkbook, SirdStudySituationStatisticsValidatedSourceWorkbook>
{
    public SirdStudySituationStatisticsValidatedSourceWorkbook Execute(
        SirdStudySituationStatisticsSourceWorkbook input)
    {
        var issues = new List<SirdStudySituationStatisticsValidationIssue>();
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
            throw new SirdStudySituationStatisticsImportException(issues);
        }

        return new SirdStudySituationStatisticsValidatedSourceWorkbook(
            input,
            SirdStudySituationStatisticsHeaderMapBuilder.Build(input.Headers));
    }

    ErrorCollection<SirdStudySituationStatisticsValidatedSourceWorkbook> IStage<SirdStudySituationStatisticsSourceWorkbook, ErrorCollection<SirdStudySituationStatisticsValidatedSourceWorkbook>>.Execute(
        SirdStudySituationStatisticsSourceWorkbook input)
        => SirdStudySituationStatisticsSeedStageExecution.Execute(
            "Validate",
            Execute,
            input,
            RequiredContext(),
            static source => source.Rows.Count,
            static output => output.Source.Rows.Count);

    private SirdStudySituationStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("ApplyBusinessRules", StageBoundary.Effect)]
public sealed class SirdStudySituationStatisticsApplyBusinessRulesStage(
    IUniversityKeyResolver universityKeyResolver,
    ISirdStudySituationStatisticsEduSystemResolver eduSystemResolver,
    ISirdStudySituationStatisticsRptMstKeyResolver rptMstKeyResolver,
    SirdStudySituationStatisticsSeedPipelineContext? context = null)
    : IApplyBusinessRulesStage<SirdStudySituationStatisticsValidatedSourceWorkbook, SirdStudySituationStatisticsBusinessRulesResult>
{
    public SirdStudySituationStatisticsBusinessRulesResult Execute(
        SirdStudySituationStatisticsValidatedSourceWorkbook input)
    {
        var rows = new List<SirdStudySituationStatisticsRow>();
        var issues = new List<SirdStudySituationStatisticsValidationIssue>();
        var dataSource = SirdStudySituationStatisticsValueParser.InferDataSource(input.Source.FilePath);

        foreach (var row in input.Source.Rows)
        {
            try
            {
                var raw = ReadRawRow(row, input.HeaderMap);
                var year = SirdStudySituationStatisticsValueParser.ParseYear(raw.Year, raw.SourceRowNumber);
                var semester = SirdStudySituationStatisticsValueParser.ParseSemester(raw.Semester, raw.SourceRowNumber);
                var universityId = SirdStudySituationStatisticsValueParser.NormalizeUniversityId(raw.UniversityId, raw.SourceRowNumber);
                var universityKey = universityKeyResolver.Resolve(universityId, raw.SourceRowNumber);
                if (string.IsNullOrWhiteSpace(universityKey))
                {
                    throw new SirdStudySituationStatisticsImportException(
                    [
                        new("UniversityLookupNotFound", $"Cannot resolve university key for '{universityId}'.", raw.SourceRowNumber, SirdStudySituationStatisticsField.UniversityId.ToString()),
                    ]);
                }

                var resolvedSystem = eduSystemResolver.Resolve(raw.EducationSystemCode, raw.EducationSystemName, raw.SourceRowNumber);
                var reportMasterKey = rptMstKeyResolver.Resolve(year, semester, raw.SourceRowNumber);

                rows.Add(new SirdStudySituationStatisticsRow(
                    raw.SourceRowNumber,
                    year,
                    semester,
                    reportMasterKey,
                    dataSource,
                    universityId,
                    universityKey,
                    SirdStudySituationStatisticsValueParser.NormalizeDepartmentId(raw.DepartmentId, raw.DepartmentName, raw.SourceRowNumber),
                    SirdStudySituationStatisticsValueParser.NormalizeRequiredText(raw.DepartmentName, raw.SourceRowNumber, SirdStudySituationStatisticsField.DepartmentName),
                    resolvedSystem.Key,
                    SirdStudySituationStatisticsValueParser.ParseGender(raw.Gender, raw.SourceRowNumber),
                    SirdStudySituationStatisticsValueParser.ParseCount(raw.InterscholasticCount, raw.SourceRowNumber, SirdStudySituationStatisticsField.InterscholasticCount),
                    SirdStudySituationStatisticsValueParser.ParseCount(raw.MinorCount, raw.SourceRowNumber, SirdStudySituationStatisticsField.MinorCount),
                    SirdStudySituationStatisticsValueParser.ParseCount(raw.DoubleMajorCount, raw.SourceRowNumber, SirdStudySituationStatisticsField.DoubleMajorCount),
                    SirdStudySituationStatisticsValueParser.ParseCount(raw.CourseCount, raw.SourceRowNumber, SirdStudySituationStatisticsField.CourseCount)));
            }
            catch (SirdStudySituationStatisticsImportException ex)
            {
                issues.AddRange(ex.Issues);
            }
            catch (AccountingImportException ex)
            {
                issues.AddRange(ex.Issues.Select(static issue => new SirdStudySituationStatisticsValidationIssue(
                    issue.Code,
                    issue.Message,
                    issue.SourceRowNumber,
                    issue.Field)));
            }
        }

        if (issues.Count > 0)
        {
            throw new SirdStudySituationStatisticsImportException(issues);
        }

        return new SirdStudySituationStatisticsBusinessRulesResult(
            rows,
            universityKeyResolver.Mode,
            eduSystemResolver.Mode,
            rptMstKeyResolver.Mode);
    }

    private static SirdStudySituationStatisticsRawRow ReadRawRow(
        SirdStudySituationStatisticsWorksheetRow row,
        IReadOnlyDictionary<SirdStudySituationStatisticsField, int> map)
        => new(
            row.RowNumber,
            GetValue(row, map, SirdStudySituationStatisticsField.Year),
            GetValue(row, map, SirdStudySituationStatisticsField.Semester),
            GetValue(row, map, SirdStudySituationStatisticsField.UniversityId),
            GetValue(row, map, SirdStudySituationStatisticsField.DepartmentId),
            GetValue(row, map, SirdStudySituationStatisticsField.DepartmentName),
            GetValue(row, map, SirdStudySituationStatisticsField.EducationSystemCode),
            GetValue(row, map, SirdStudySituationStatisticsField.EducationSystemName),
            GetValue(row, map, SirdStudySituationStatisticsField.Gender),
            GetValue(row, map, SirdStudySituationStatisticsField.InterscholasticCount),
            GetValue(row, map, SirdStudySituationStatisticsField.MinorCount),
            GetValue(row, map, SirdStudySituationStatisticsField.DoubleMajorCount),
            GetValue(row, map, SirdStudySituationStatisticsField.CourseCount),
            GetValue(row, map, SirdStudySituationStatisticsField.UnitCategory));

    private static string GetValue(
        SirdStudySituationStatisticsWorksheetRow row,
        IReadOnlyDictionary<SirdStudySituationStatisticsField, int> map,
        SirdStudySituationStatisticsField field)
        => map.TryGetValue(field, out var index) && index < row.Cells.Count
            ? row.Cells[index].Trim()
            : string.Empty;

    ErrorCollection<SirdStudySituationStatisticsBusinessRulesResult> IStage<SirdStudySituationStatisticsValidatedSourceWorkbook, ErrorCollection<SirdStudySituationStatisticsBusinessRulesResult>>.Execute(
        SirdStudySituationStatisticsValidatedSourceWorkbook input)
        => SirdStudySituationStatisticsSeedStageExecution.Execute(
            "ApplyBusinessRules",
            Execute,
            input,
            RequiredContext(),
            static source => source.Source.Rows.Count,
            static output => output.Rows.Count);

    private SirdStudySituationStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("ShapeTarget")]
public sealed class SirdStudySituationStatisticsShapeTargetStage(
    SirdStudySituationStatisticsSeedPipelineContext? context = null)
    : IShapeTargetStage<SirdStudySituationStatisticsBusinessRulesResult, SirdStudySituationStatisticsBatch>
{
    public SirdStudySituationStatisticsBatch Execute(
        SirdStudySituationStatisticsBusinessRulesResult input)
    {
        var rows = new List<SirdStudySituationStatisticsBatchRow>(input.Rows.Count * 4);
        foreach (var row in input.Rows)
        {
            rows.Add(new SirdStudySituationStatisticsBatchRow(
                row.ReportMasterKey,
                row.DataSource,
                row.UniversityKey,
                row.DepartmentId,
                row.DepartmentId,
                row.DepartmentName,
                row.EducationSystemId,
                SirdStudySituationStatisticsValueParser.InterscholasticStudyKind,
                row.Gender,
                row.InterscholasticCount));
            rows.Add(new SirdStudySituationStatisticsBatchRow(
                row.ReportMasterKey,
                row.DataSource,
                row.UniversityKey,
                row.DepartmentId,
                row.DepartmentId,
                row.DepartmentName,
                row.EducationSystemId,
                SirdStudySituationStatisticsValueParser.MinorStudyKind,
                row.Gender,
                row.MinorCount));
            rows.Add(new SirdStudySituationStatisticsBatchRow(
                row.ReportMasterKey,
                row.DataSource,
                row.UniversityKey,
                row.DepartmentId,
                row.DepartmentId,
                row.DepartmentName,
                row.EducationSystemId,
                SirdStudySituationStatisticsValueParser.DoubleMajorStudyKind,
                row.Gender,
                row.DoubleMajorCount));
            rows.Add(new SirdStudySituationStatisticsBatchRow(
                row.ReportMasterKey,
                row.DataSource,
                row.UniversityKey,
                row.DepartmentId,
                row.DepartmentId,
                row.DepartmentName,
                row.EducationSystemId,
                SirdStudySituationStatisticsValueParser.CouresStudyKind,
                row.Gender,
                row.CourseCount));
        }

        return new SirdStudySituationStatisticsBatch(
            rows,
            input.UniversityResolutionMode,
            input.EducationSystemResolutionMode,
            input.ReportMasterResolutionMode);
    }

    ErrorCollection<SirdStudySituationStatisticsBatch> IStage<SirdStudySituationStatisticsBusinessRulesResult, ErrorCollection<SirdStudySituationStatisticsBatch>>.Execute(
        SirdStudySituationStatisticsBusinessRulesResult input)
        => SirdStudySituationStatisticsSeedStageExecution.Execute(
            "ShapeTarget",
            Execute,
            input,
            RequiredContext(),
            static source => source.Rows.Count,
            static output => output.Rows.Count);

    private SirdStudySituationStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("PrepareWrite")]
public sealed class SirdStudySituationStatisticsPrepareWriteStage(
    SirdStudySituationStatisticsSeedPipelineContext? context = null)
    : IPrepareWriteStage<SirdStudySituationStatisticsBatch, SirdStudySituationStatisticsWritePlan>
{
    private const string TableName = "SIRD_STUDY_SITUATION_STATISTICS";

    public SirdStudySituationStatisticsWritePlan Execute(
        SirdStudySituationStatisticsPrepareWriteInput input)
    {
        var rows = input.Batch.Rows.Select((row, index) => new SirdStudySituationStatisticsWritePlanRow(
            RptSeq: index,
            TemporaryStudySituationKey: $"DRYRUN-SIRD-STUDYSITUATION-{index + 1:000000}",
            StudySituationSerialKey: 1,
            ReportMasterKey: row.ReportMasterKey,
            DataSource: row.DataSource,
            UniversityKey: row.UniversityKey,
            IscedId: row.DepartmentId,
            ExternalDepartmentId: "-",
            DepartmentId: row.DepartmentId,
            DepartmentName: row.DepartmentName,
            SystemId: row.SystemId,
            StudyKind: row.StudyKind,
            Gender: row.Gender,
            Count: row.Count,
            HaveData: "Y",
            Active: "N",
            TransactionUserKey: "Robot",
            TransactionUserSerialKey: 1)).ToArray();

        return new SirdStudySituationStatisticsWritePlan(
            TableName,
            input.DryRun,
            input.Batch.UniversityResolutionMode,
            input.Batch.EducationSystemResolutionMode,
            input.Batch.ReportMasterResolutionMode,
            rows);
    }

    ErrorCollection<SirdStudySituationStatisticsWritePlan> IStage<SirdStudySituationStatisticsBatch, ErrorCollection<SirdStudySituationStatisticsWritePlan>>.Execute(
        SirdStudySituationStatisticsBatch input)
    {
        var pipelineContext = RequiredContext();
        return SirdStudySituationStatisticsSeedStageExecution.Execute(
            "PrepareWrite",
            Execute,
            new SirdStudySituationStatisticsPrepareWriteInput(
                input,
                pipelineContext.Request.Target == SirdStudySituationStatisticsPersistenceTarget.Json),
            pipelineContext,
            static source => source.Batch.Rows.Count,
            static output => output.Rows.Count);
    }

    private SirdStudySituationStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("Commit", StageBoundary.Effect)]
public sealed class SirdStudySituationStatisticsCommitStage(
    ISirdStudySituationStatisticsPersistence persistence,
    SirdStudySituationStatisticsSeedPipelineContext? context = null)
    : ICommitStage<SirdStudySituationStatisticsWritePlan, SirdStudySituationStatisticsCommitResult>
{
    public SirdStudySituationStatisticsCommitResult Execute(
        SirdStudySituationStatisticsCommitInput input)
        => new(persistence.Commit(input.WritePlan, input.Request), input.WritePlan);

    ErrorCollection<SirdStudySituationStatisticsCommitResult> IStage<SirdStudySituationStatisticsWritePlan, ErrorCollection<SirdStudySituationStatisticsCommitResult>>.Execute(
        SirdStudySituationStatisticsWritePlan input)
    {
        var pipelineContext = RequiredContext();
        return SirdStudySituationStatisticsSeedStageExecution.Execute(
            "Commit",
            Execute,
            new SirdStudySituationStatisticsCommitInput(input, pipelineContext.Request),
            pipelineContext,
            static source => source.WritePlan.Rows.Count,
            static output => output.WritePlan.Rows.Count);
    }

    private SirdStudySituationStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("ProjectResult")]
public sealed class SirdStudySituationStatisticsProjectResultStage(
    SirdStudySituationStatisticsSeedPipelineContext? context = null)
    : IProjectResultStage<SirdStudySituationStatisticsCommitResult, SirdStudySituationStatisticsImportOutcome>
{
    public SirdStudySituationStatisticsImportOutcome Execute(
        SirdStudySituationStatisticsProjectResultInput input)
        => Project(input);

    private static SirdStudySituationStatisticsImportOutcome Project(
        SirdStudySituationStatisticsProjectResultInput input)
        => new(
            Success: true,
            TableName: input.CommitResult.WritePlan.TableName,
            SourceRowCount: input.SourceRowCount,
            PreparedRowCount: input.CommitResult.Persistence.PreparedRowCount,
            StageTraces: input.StageTraces,
            Issues: [],
            Persistence: input.CommitResult.Persistence);

    SirdStudySituationStatisticsImportOutcome IStage<SirdStudySituationStatisticsCommitResult, SirdStudySituationStatisticsImportOutcome>.Execute(
        SirdStudySituationStatisticsCommitResult input)
    {
        var pipelineContext = RequiredContext();
        var outcome = Project(new SirdStudySituationStatisticsProjectResultInput(
            pipelineContext.SourceRowCount,
            pipelineContext.SnapshotStageTraces(),
            input));
        pipelineContext.RecordSuccess("ProjectResult", input.WritePlan.Rows.Count, outcome.PreparedRowCount);
        return outcome with { StageTraces = pipelineContext.SnapshotStageTraces() };
    }

    private SirdStudySituationStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

public sealed record SirdStudySituationStatisticsBusinessRulesResult(
    IReadOnlyList<SirdStudySituationStatisticsRow> Rows,
    string UniversityResolutionMode,
    string EducationSystemResolutionMode,
    string ReportMasterResolutionMode);

public sealed record SirdStudySituationStatisticsPrepareWriteInput(
    SirdStudySituationStatisticsBatch Batch,
    bool DryRun);

public sealed record SirdStudySituationStatisticsProjectResultInput(
    int SourceRowCount,
    IReadOnlyList<SirdStudySituationStatisticsStageTrace> StageTraces,
    SirdStudySituationStatisticsCommitResult CommitResult);
