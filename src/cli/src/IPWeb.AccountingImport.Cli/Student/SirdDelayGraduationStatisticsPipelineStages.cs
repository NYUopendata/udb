using Infrastructure.Contract.Pipeline;
using Infrastructure.Seed.DataPipeline;
using Infrastructure.Seed.Errors.ServiceErrors;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Governance;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

[Stage("ReadSource", StageBoundary.Effect)]
public sealed class SirdDelayGraduationStatisticsReadSourceStage(
    SirdDelayGraduationStatisticsWorksheetReader reader,
    SirdDelayGraduationStatisticsSeedPipelineContext? context = null)
    : IReadSourceStage<SirdDelayGraduationStatisticsImportRequest, SirdDelayGraduationStatisticsSourceWorkbook>
{
    public SirdDelayGraduationStatisticsSourceWorkbook Execute(
        SirdDelayGraduationStatisticsImportRequest input)
        => reader.Read(input);

    ErrorCollection<SirdDelayGraduationStatisticsSourceWorkbook> IStage<SirdDelayGraduationStatisticsImportRequest, ErrorCollection<SirdDelayGraduationStatisticsSourceWorkbook>>.Execute(
        SirdDelayGraduationStatisticsImportRequest input)
        => SirdDelayGraduationStatisticsSeedStageExecution.Execute(
            "ReadSource",
            Execute,
            input,
            RequiredContext(),
            static _ => 1,
            static output => output.Rows.Count,
            output => RequiredContext().SetSourceRowCount(output.Rows.Count));

    private SirdDelayGraduationStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("Validate")]
public sealed class SirdDelayGraduationStatisticsValidateStage(
    SirdDelayGraduationStatisticsSeedPipelineContext? context = null)
    : IValidateStage<SirdDelayGraduationStatisticsSourceWorkbook, SirdDelayGraduationStatisticsValidatedSourceWorkbook>
{
    public SirdDelayGraduationStatisticsValidatedSourceWorkbook Execute(
        SirdDelayGraduationStatisticsSourceWorkbook input)
    {
        var issues = new List<SirdDelayGraduationStatisticsValidationIssue>();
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
            throw new SirdDelayGraduationStatisticsImportException(issues);
        }

        return new SirdDelayGraduationStatisticsValidatedSourceWorkbook(
            input,
            SirdDelayGraduationStatisticsHeaderMapBuilder.Build(input.Headers));
    }

    ErrorCollection<SirdDelayGraduationStatisticsValidatedSourceWorkbook> IStage<SirdDelayGraduationStatisticsSourceWorkbook, ErrorCollection<SirdDelayGraduationStatisticsValidatedSourceWorkbook>>.Execute(
        SirdDelayGraduationStatisticsSourceWorkbook input)
        => SirdDelayGraduationStatisticsSeedStageExecution.Execute(
            "Validate",
            Execute,
            input,
            RequiredContext(),
            static source => source.Rows.Count,
            static output => output.Source.Rows.Count);

    private SirdDelayGraduationStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("ApplyBusinessRules", StageBoundary.Effect)]
public sealed class SirdDelayGraduationStatisticsApplyBusinessRulesStage(
    IUniversityKeyResolver universityKeyResolver,
    ISirdDelayGraduationStatisticsEduSystemResolver eduSystemResolver,
    ISirdDelayGraduationStatisticsRptMstKeyResolver rptMstKeyResolver,
    SirdDelayGraduationStatisticsSeedPipelineContext? context = null)
    : IApplyBusinessRulesStage<SirdDelayGraduationStatisticsValidatedSourceWorkbook, SirdDelayGraduationStatisticsBusinessRulesResult>
{
    public SirdDelayGraduationStatisticsBusinessRulesResult Execute(
        SirdDelayGraduationStatisticsValidatedSourceWorkbook input)
    {
        var rows = new List<SirdDelayGraduationStatisticsRow>();
        var issues = new List<SirdDelayGraduationStatisticsValidationIssue>();
        var dataSource = SirdDelayGraduationStatisticsValueParser.InferDataSource(input.Source.FilePath);

        foreach (var row in input.Source.Rows)
        {
            try
            {
                var raw = ReadRawRow(row, input.HeaderMap);
                var year = SirdDelayGraduationStatisticsValueParser.ParseYear(raw.Year, raw.SourceRowNumber);
                var semester = SirdDelayGraduationStatisticsValueParser.ParseSemester(raw.Semester, raw.SourceRowNumber);
                var universityId = SirdDelayGraduationStatisticsValueParser.NormalizeUniversityId(raw.UniversityId, raw.SourceRowNumber);
                var universityKey = universityKeyResolver.Resolve(universityId, raw.SourceRowNumber);
                if (string.IsNullOrWhiteSpace(universityKey))
                {
                    throw new SirdDelayGraduationStatisticsImportException(
                    [
                        new("UniversityLookupNotFound", $"Cannot resolve university key for '{universityId}'.", raw.SourceRowNumber, SirdDelayGraduationStatisticsField.UniversityId.ToString()),
                    ]);
                }

                var departmentName = SirdDelayGraduationStatisticsValueParser.NormalizeRequiredText(
                    raw.DepartmentName,
                    raw.SourceRowNumber,
                    SirdDelayGraduationStatisticsField.DepartmentName);
                var educationSystemName = SirdDelayGraduationStatisticsValueParser.NormalizeRequiredText(
                    raw.EducationSystemName,
                    raw.SourceRowNumber,
                    SirdDelayGraduationStatisticsField.EducationSystemName);
                var resolvedSystem = eduSystemResolver.Resolve(raw.EducationSystemCode, educationSystemName, raw.SourceRowNumber);
                var reportMasterKey = rptMstKeyResolver.Resolve(year, semester, raw.SourceRowNumber);

                rows.Add(new SirdDelayGraduationStatisticsRow(
                    raw.SourceRowNumber,
                    year,
                    semester,
                    reportMasterKey,
                    dataSource,
                    universityId,
                    universityKey,
                    SirdDelayGraduationStatisticsValueParser.NormalizeCollegeName(raw.CollegeName),
                    SirdDelayGraduationStatisticsValueParser.NormalizeDepartmentId(raw.DepartmentId, departmentName, raw.SourceRowNumber),
                    departmentName,
                    resolvedSystem.Key,
                    SirdDelayGraduationStatisticsValueParser.ParseGender(raw.Gender, raw.SourceRowNumber),
                    SirdDelayGraduationStatisticsValueParser.ParseStatus(raw.Status, raw.SourceRowNumber),
                    SirdDelayGraduationStatisticsValueParser.ParseDelayTime(raw.DelayTime, raw.SourceRowNumber),
                    SirdDelayGraduationStatisticsValueParser.ParseFactorCount(raw.NotEnough, raw.SourceRowNumber, SirdDelayGraduationStatisticsField.NotEnough),
                    SirdDelayGraduationStatisticsValueParser.ParseFactorCount(raw.DoNotPass, raw.SourceRowNumber, SirdDelayGraduationStatisticsField.DoNotPass),
                    SirdDelayGraduationStatisticsValueParser.ParseFactorCount(raw.DoubleMajor, raw.SourceRowNumber, SirdDelayGraduationStatisticsField.DoubleMajor),
                    SirdDelayGraduationStatisticsValueParser.ParseFactorCount(raw.Minor, raw.SourceRowNumber, SirdDelayGraduationStatisticsField.Minor),
                    SirdDelayGraduationStatisticsValueParser.ParseFactorCount(raw.CrossSchool, raw.SourceRowNumber, SirdDelayGraduationStatisticsField.CrossSchool),
                    SirdDelayGraduationStatisticsValueParser.ParseFactorCount(raw.StudyAbroad, raw.SourceRowNumber, SirdDelayGraduationStatisticsField.StudyAbroad),
                    SirdDelayGraduationStatisticsValueParser.ParseFactorCount(raw.TeacherEducationProgram, raw.SourceRowNumber, SirdDelayGraduationStatisticsField.TeacherEducationProgram),
                    SirdDelayGraduationStatisticsValueParser.ParseFactorCount(raw.Sick, raw.SourceRowNumber, SirdDelayGraduationStatisticsField.Sick),
                    SirdDelayGraduationStatisticsValueParser.ParseFactorCount(raw.Personal, raw.SourceRowNumber, SirdDelayGraduationStatisticsField.Personal),
                    SirdDelayGraduationStatisticsValueParser.ParseFactorCount(raw.Other, raw.SourceRowNumber, SirdDelayGraduationStatisticsField.Other)));
            }
            catch (SirdDelayGraduationStatisticsImportException ex)
            {
                issues.AddRange(ex.Issues);
            }
            catch (AccountingImportException ex)
            {
                issues.AddRange(ex.Issues.Select(static issue => new SirdDelayGraduationStatisticsValidationIssue(
                    issue.Code,
                    issue.Message,
                    issue.SourceRowNumber,
                    issue.Field)));
            }
        }

        if (issues.Count > 0)
        {
            throw new SirdDelayGraduationStatisticsImportException(issues);
        }

        return new SirdDelayGraduationStatisticsBusinessRulesResult(
            rows,
            universityKeyResolver.Mode,
            eduSystemResolver.Mode,
            rptMstKeyResolver.Mode);
    }

    private static SirdDelayGraduationStatisticsRawRow ReadRawRow(
        SirdDelayGraduationStatisticsWorksheetRow row,
        IReadOnlyDictionary<SirdDelayGraduationStatisticsField, int> map)
        => new(
            row.RowNumber,
            GetValue(row, map, SirdDelayGraduationStatisticsField.Year),
            GetValue(row, map, SirdDelayGraduationStatisticsField.Semester),
            GetValue(row, map, SirdDelayGraduationStatisticsField.UniversityId),
            GetValue(row, map, SirdDelayGraduationStatisticsField.UniversityName),
            GetValue(row, map, SirdDelayGraduationStatisticsField.CollegeName),
            GetValue(row, map, SirdDelayGraduationStatisticsField.DepartmentId),
            GetValue(row, map, SirdDelayGraduationStatisticsField.DepartmentName),
            GetValue(row, map, SirdDelayGraduationStatisticsField.EducationSystemCode),
            GetValue(row, map, SirdDelayGraduationStatisticsField.EducationSystemName),
            GetValue(row, map, SirdDelayGraduationStatisticsField.Gender),
            GetValue(row, map, SirdDelayGraduationStatisticsField.Status),
            GetValue(row, map, SirdDelayGraduationStatisticsField.DelayTime),
            GetValue(row, map, SirdDelayGraduationStatisticsField.SubTotal),
            GetValue(row, map, SirdDelayGraduationStatisticsField.NotEnough),
            GetValue(row, map, SirdDelayGraduationStatisticsField.DoNotPass),
            GetValue(row, map, SirdDelayGraduationStatisticsField.DoubleMajor),
            GetValue(row, map, SirdDelayGraduationStatisticsField.Minor),
            GetValue(row, map, SirdDelayGraduationStatisticsField.CrossSchool),
            GetValue(row, map, SirdDelayGraduationStatisticsField.StudyAbroad),
            GetValue(row, map, SirdDelayGraduationStatisticsField.TeacherEducationProgram),
            GetValue(row, map, SirdDelayGraduationStatisticsField.Sick),
            GetValue(row, map, SirdDelayGraduationStatisticsField.Personal),
            GetValue(row, map, SirdDelayGraduationStatisticsField.Other),
            GetValue(row, map, SirdDelayGraduationStatisticsField.UnitCategory));

    private static string GetValue(
        SirdDelayGraduationStatisticsWorksheetRow row,
        IReadOnlyDictionary<SirdDelayGraduationStatisticsField, int> map,
        SirdDelayGraduationStatisticsField field)
        => map.TryGetValue(field, out var index) && index < row.Cells.Count
            ? row.Cells[index].Trim()
            : string.Empty;

    ErrorCollection<SirdDelayGraduationStatisticsBusinessRulesResult> IStage<SirdDelayGraduationStatisticsValidatedSourceWorkbook, ErrorCollection<SirdDelayGraduationStatisticsBusinessRulesResult>>.Execute(
        SirdDelayGraduationStatisticsValidatedSourceWorkbook input)
        => SirdDelayGraduationStatisticsSeedStageExecution.Execute(
            "ApplyBusinessRules",
            Execute,
            input,
            RequiredContext(),
            static source => source.Source.Rows.Count,
            static output => output.Rows.Count);

    private SirdDelayGraduationStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("ShapeTarget")]
public sealed class SirdDelayGraduationStatisticsShapeTargetStage(
    SirdDelayGraduationStatisticsSeedPipelineContext? context = null)
    : IShapeTargetStage<SirdDelayGraduationStatisticsBusinessRulesResult, SirdDelayGraduationStatisticsBatch>
{
    public SirdDelayGraduationStatisticsBatch Execute(
        SirdDelayGraduationStatisticsBusinessRulesResult input)
    {
        var rows = new List<SirdDelayGraduationStatisticsBatchRow>(input.Rows.Count * 10);
        foreach (var row in input.Rows)
        {
            rows.Add(CreateBatchRow(row, "1", row.NotEnough));
            rows.Add(CreateBatchRow(row, "2", row.DoNotPass));
            rows.Add(CreateBatchRow(row, "3", row.DoubleMajor));
            rows.Add(CreateBatchRow(row, "4", row.Minor));
            rows.Add(CreateBatchRow(row, "5", row.CrossSchool));
            rows.Add(CreateBatchRow(row, "6", row.StudyAbroad));
            rows.Add(CreateBatchRow(row, "7", row.Other));
            rows.Add(CreateBatchRow(row, "8", row.TeacherEducationProgram));
            rows.Add(CreateBatchRow(row, "9", row.Sick));
            rows.Add(CreateBatchRow(row, "10", row.Personal));
        }

        return new SirdDelayGraduationStatisticsBatch(
            rows,
            input.UniversityResolutionMode,
            input.EducationSystemResolutionMode,
            input.ReportMasterResolutionMode);
    }

    private static SirdDelayGraduationStatisticsBatchRow CreateBatchRow(
        SirdDelayGraduationStatisticsRow row,
        string factor,
        int count)
        => new(
            row.ReportMasterKey,
            row.DataSource,
            row.UniversityKey,
            row.CollegeName,
            row.DepartmentId,
            row.DepartmentId,
            row.DepartmentName,
            row.EducationSystemId,
            row.Gender,
            row.Status,
            row.DelayTime,
            factor,
            count);

    ErrorCollection<SirdDelayGraduationStatisticsBatch> IStage<SirdDelayGraduationStatisticsBusinessRulesResult, ErrorCollection<SirdDelayGraduationStatisticsBatch>>.Execute(
        SirdDelayGraduationStatisticsBusinessRulesResult input)
        => SirdDelayGraduationStatisticsSeedStageExecution.Execute(
            "ShapeTarget",
            Execute,
            input,
            RequiredContext(),
            static source => source.Rows.Count,
            static output => output.Rows.Count);

    private SirdDelayGraduationStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("PrepareWrite")]
public sealed class SirdDelayGraduationStatisticsPrepareWriteStage(
    SirdDelayGraduationStatisticsSeedPipelineContext? context = null)
    : IPrepareWriteStage<SirdDelayGraduationStatisticsBatch, SirdDelayGraduationStatisticsWritePlan>
{
    private const string TableName = "SIRD_DELAY_GRADUATION_STATISTICS";

    public SirdDelayGraduationStatisticsWritePlan Execute(
        SirdDelayGraduationStatisticsPrepareWriteInput input)
    {
        var rows = input.Batch.Rows.Select((row, index) => new SirdDelayGraduationStatisticsWritePlanRow(
            RptSeq: index,
            TemporaryDelayGraduationKey: $"DRYRUN-SIRD-DELAYGRADUATION-{index + 1:000000}",
            DelayGraduationSerialKey: 1,
            ReportMasterKey: row.ReportMasterKey,
            DataSource: row.DataSource,
            UniversityKey: row.UniversityKey,
            CollegeName: row.CollegeName,
            IscedId: row.IscedId,
            DepartmentId: row.DepartmentId,
            DepartmentName: row.DepartmentName,
            SystemId: row.SystemId,
            Gender: row.Gender,
            Status: row.Status,
            DelayTime: row.DelayTime,
            Factor: row.Factor,
            Count: row.Count,
            HaveData: "Y",
            Active: "N",
            TransactionUserKey: "Robot",
            TransactionUserSerialKey: 1)).ToArray();

        return new SirdDelayGraduationStatisticsWritePlan(
            TableName,
            input.DryRun,
            input.Batch.UniversityResolutionMode,
            input.Batch.EducationSystemResolutionMode,
            input.Batch.ReportMasterResolutionMode,
            rows);
    }

    ErrorCollection<SirdDelayGraduationStatisticsWritePlan> IStage<SirdDelayGraduationStatisticsBatch, ErrorCollection<SirdDelayGraduationStatisticsWritePlan>>.Execute(
        SirdDelayGraduationStatisticsBatch input)
    {
        var pipelineContext = RequiredContext();
        return SirdDelayGraduationStatisticsSeedStageExecution.Execute(
            "PrepareWrite",
            Execute,
            new SirdDelayGraduationStatisticsPrepareWriteInput(
                input,
                pipelineContext.Request.Target == SirdDelayGraduationStatisticsPersistenceTarget.Json),
            pipelineContext,
            static source => source.Batch.Rows.Count,
            static output => output.Rows.Count);
    }

    private SirdDelayGraduationStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("Commit", StageBoundary.Effect)]
public sealed class SirdDelayGraduationStatisticsCommitStage(
    ISirdDelayGraduationStatisticsPersistence persistence,
    SirdDelayGraduationStatisticsSeedPipelineContext? context = null)
    : ICommitStage<SirdDelayGraduationStatisticsWritePlan, SirdDelayGraduationStatisticsCommitResult>
{
    public SirdDelayGraduationStatisticsCommitResult Execute(
        SirdDelayGraduationStatisticsCommitInput input)
        => new(persistence.Commit(input.WritePlan, input.Request), input.WritePlan);

    ErrorCollection<SirdDelayGraduationStatisticsCommitResult> IStage<SirdDelayGraduationStatisticsWritePlan, ErrorCollection<SirdDelayGraduationStatisticsCommitResult>>.Execute(
        SirdDelayGraduationStatisticsWritePlan input)
    {
        var pipelineContext = RequiredContext();
        return SirdDelayGraduationStatisticsSeedStageExecution.Execute(
            "Commit",
            Execute,
            new SirdDelayGraduationStatisticsCommitInput(input, pipelineContext.Request),
            pipelineContext,
            static source => source.WritePlan.Rows.Count,
            static output => output.WritePlan.Rows.Count);
    }

    private SirdDelayGraduationStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("ProjectResult")]
public sealed class SirdDelayGraduationStatisticsProjectResultStage(
    SirdDelayGraduationStatisticsSeedPipelineContext? context = null)
    : IProjectResultStage<SirdDelayGraduationStatisticsCommitResult, SirdDelayGraduationStatisticsImportOutcome>
{
    public SirdDelayGraduationStatisticsImportOutcome Execute(
        SirdDelayGraduationStatisticsProjectResultInput input)
        => Project(input);

    private static SirdDelayGraduationStatisticsImportOutcome Project(
        SirdDelayGraduationStatisticsProjectResultInput input)
        => new(
            Success: true,
            TableName: input.CommitResult.WritePlan.TableName,
            SourceRowCount: input.SourceRowCount,
            PreparedRowCount: input.CommitResult.Persistence.PreparedRowCount,
            StageTraces: input.StageTraces,
            Issues: [],
            Persistence: input.CommitResult.Persistence);

    SirdDelayGraduationStatisticsImportOutcome IStage<SirdDelayGraduationStatisticsCommitResult, SirdDelayGraduationStatisticsImportOutcome>.Execute(
        SirdDelayGraduationStatisticsCommitResult input)
    {
        var pipelineContext = RequiredContext();
        var outcome = Project(new SirdDelayGraduationStatisticsProjectResultInput(
            pipelineContext.SourceRowCount,
            pipelineContext.SnapshotStageTraces(),
            input));
        pipelineContext.RecordSuccess("ProjectResult", input.WritePlan.Rows.Count, outcome.PreparedRowCount);
        return outcome with { StageTraces = pipelineContext.SnapshotStageTraces() };
    }

    private SirdDelayGraduationStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

public sealed record SirdDelayGraduationStatisticsBusinessRulesResult(
    IReadOnlyList<SirdDelayGraduationStatisticsRow> Rows,
    string UniversityResolutionMode,
    string EducationSystemResolutionMode,
    string ReportMasterResolutionMode);

public sealed record SirdDelayGraduationStatisticsPrepareWriteInput(
    SirdDelayGraduationStatisticsBatch Batch,
    bool DryRun);

public sealed record SirdDelayGraduationStatisticsProjectResultInput(
    int SourceRowCount,
    IReadOnlyList<SirdDelayGraduationStatisticsStageTrace> StageTraces,
    SirdDelayGraduationStatisticsCommitResult CommitResult);
