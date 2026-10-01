using Infrastructure.Contract.Pipeline;
using Infrastructure.Seed.DataPipeline;
using Infrastructure.Seed.Errors.ServiceErrors;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Governance;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

[Stage("ReadSource", StageBoundary.Effect)]
public sealed class SirdParticipationStatisticsReadSourceStage(
    SirdParticipationStatisticsWorksheetReader reader,
    SirdParticipationStatisticsSeedPipelineContext? context = null)
    : IReadSourceStage<SirdParticipationStatisticsImportRequest, SirdParticipationStatisticsSourceWorkbook>
{
    public SirdParticipationStatisticsSourceWorkbook Execute(SirdParticipationStatisticsImportRequest input) => reader.Read(input);

    ErrorCollection<SirdParticipationStatisticsSourceWorkbook> IStage<SirdParticipationStatisticsImportRequest, ErrorCollection<SirdParticipationStatisticsSourceWorkbook>>.Execute(SirdParticipationStatisticsImportRequest input)
        => SirdParticipationStatisticsSeedStageExecution.Execute(
            "ReadSource",
            Execute,
            input,
            RequiredContext(),
            static _ => 1,
            static output => output.Rows.Count,
            output => RequiredContext().SetSourceRowCount(output.Rows.Count));

    private SirdParticipationStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("Validate")]
public sealed class SirdParticipationStatisticsValidateStage(SirdParticipationStatisticsSeedPipelineContext? context = null)
    : IValidateStage<SirdParticipationStatisticsSourceWorkbook, SirdParticipationStatisticsValidatedSourceWorkbook>
{
    public SirdParticipationStatisticsValidatedSourceWorkbook Execute(SirdParticipationStatisticsSourceWorkbook input)
    {
        var issues = new List<SirdParticipationStatisticsValidationIssue>();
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
            throw new SirdParticipationStatisticsImportException(issues);
        }

        return new SirdParticipationStatisticsValidatedSourceWorkbook(
            input,
            SirdParticipationStatisticsHeaderMapBuilder.Build(input.Headers));
    }

    ErrorCollection<SirdParticipationStatisticsValidatedSourceWorkbook> IStage<SirdParticipationStatisticsSourceWorkbook, ErrorCollection<SirdParticipationStatisticsValidatedSourceWorkbook>>.Execute(SirdParticipationStatisticsSourceWorkbook input)
        => SirdParticipationStatisticsSeedStageExecution.Execute(
            "Validate",
            Execute,
            input,
            RequiredContext(),
            static source => source.Rows.Count,
            static output => output.Source.Rows.Count);

    private SirdParticipationStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("ApplyBusinessRules", StageBoundary.Effect)]
public sealed class SirdParticipationStatisticsApplyBusinessRulesStage(
    IUniversityKeyResolver universityKeyResolver,
    ISirdParticipationEduSystemResolver eduSystemResolver,
    ISirdParticipationRptMstKeyResolver rptMstKeyResolver,
    SirdParticipationStatisticsSeedPipelineContext? context = null)
    : IApplyBusinessRulesStage<SirdParticipationStatisticsValidatedSourceWorkbook, SirdParticipationStatisticsBusinessRulesResult>
{
    public SirdParticipationStatisticsBusinessRulesResult Execute(SirdParticipationStatisticsValidatedSourceWorkbook input)
    {
        var rows = new List<SirdParticipationStatisticsRow>();
        var issues = new List<SirdParticipationStatisticsValidationIssue>();
        var dataSource = SirdParticipationStatisticsValueParser.InferDataSource(input.Source.FilePath);

        foreach (var row in input.Source.Rows)
        {
            try
            {
                var raw = ReadRawRow(row, input.HeaderMap);
                var year = SirdParticipationStatisticsValueParser.ParseYear(raw.Year, raw.SourceRowNumber);
                var universityId = SirdParticipationStatisticsValueParser.NormalizeUniversityId(raw.UniversityId, raw.SourceRowNumber);
                var universityKey = universityKeyResolver.Resolve(universityId, raw.SourceRowNumber);
                if (string.IsNullOrWhiteSpace(universityKey))
                {
                    throw new SirdParticipationStatisticsImportException(
                    [
                        new("UniversityLookupNotFound", $"Cannot resolve university key for '{universityId}'.", raw.SourceRowNumber, SirdParticipationStatisticsField.UniversityId.ToString()),
                    ]);
                }

                var rptMstKey = rptMstKeyResolver.Resolve(year, 2, raw.SourceRowNumber);
                var educationSystemName = SirdParticipationStatisticsValueParser.NormalizeEducationSystemName(raw.EducationSystemName, raw.SourceRowNumber);
                var resolvedEduSystem = eduSystemResolver.Resolve(raw.EducationSystemCode, educationSystemName, raw.SourceRowNumber);
                var departmentId = SirdParticipationStatisticsValueParser.NormalizeDepartmentId(raw.DepartmentId);
                var departmentName = SirdParticipationStatisticsValueParser.NormalizeDepartmentName(raw.DepartmentName);
                var inSchool = SirdParticipationStatisticsValueParser.NormalizeInSchoolStatus(raw.InSchool, raw.SourceRowNumber);

                rows.AddRange(
                [
                    CreateRow(raw, year, rptMstKey, dataSource, universityId, universityKey, departmentId, departmentName, resolvedEduSystem.Key, inSchool, SirdParticipationStatisticsValueParser.CompetitionItem, SirdParticipationStatisticsValueParser.DefaultArea, SirdParticipationStatisticsValueParser.DefaultArticles, raw.CompetitionCount, SirdParticipationStatisticsField.CompetitionCount),
                    CreateRow(raw, year, rptMstKey, dataSource, universityId, universityKey, departmentId, departmentName, resolvedEduSystem.Key, inSchool, SirdParticipationStatisticsValueParser.ThesisItem, SirdParticipationStatisticsValueParser.DefaultArea, SirdParticipationStatisticsValueParser.ThesisArticles, raw.ThesisArticlesCount, SirdParticipationStatisticsField.ThesisArticlesCount),
                    CreateRow(raw, year, rptMstKey, dataSource, universityId, universityKey, departmentId, departmentName, resolvedEduSystem.Key, inSchool, SirdParticipationStatisticsValueParser.ThesisItem, SirdParticipationStatisticsValueParser.DefaultArea, SirdParticipationStatisticsValueParser.ThesisPublishing, raw.ThesisPublishingCount, SirdParticipationStatisticsField.ThesisPublishingCount),
                    CreateRow(raw, year, rptMstKey, dataSource, universityId, universityKey, departmentId, departmentName, resolvedEduSystem.Key, inSchool, SirdParticipationStatisticsValueParser.InternationalConferenceItem, SirdParticipationStatisticsValueParser.DefaultArea, SirdParticipationStatisticsValueParser.DefaultArticles, raw.InternationalConferenceCount, SirdParticipationStatisticsField.InternationalConferenceCount),
                ]);
            }
            catch (SirdParticipationStatisticsImportException ex)
            {
                issues.AddRange(ex.Issues);
            }
            catch (AccountingImportException ex)
            {
                issues.AddRange(ex.Issues.Select(static issue => new SirdParticipationStatisticsValidationIssue(
                    issue.Code,
                    issue.Message,
                    issue.SourceRowNumber,
                    issue.Field)));
            }
        }

        if (issues.Count > 0)
        {
            throw new SirdParticipationStatisticsImportException(issues);
        }

        return new SirdParticipationStatisticsBusinessRulesResult(
            rows,
            universityKeyResolver.Mode,
            eduSystemResolver.Mode,
            rptMstKeyResolver.Mode);
    }

    private static SirdParticipationStatisticsRow CreateRow(
        SirdParticipationStatisticsRawRow raw,
        int year,
        string rptMstKey,
        string dataSource,
        string universityId,
        string universityKey,
        string departmentId,
        string departmentName,
        string systemId,
        string inSchool,
        string item,
        string area,
        string articles,
        string rawCount,
        SirdParticipationStatisticsField countField)
        => new(
            raw.SourceRowNumber,
            year,
            rptMstKey,
            dataSource,
            universityId,
            universityKey,
            departmentId,
            departmentName,
            systemId,
            inSchool,
            item,
            area,
            articles,
            SirdParticipationStatisticsValueParser.ParseCount(rawCount, raw.SourceRowNumber, countField));

    private static SirdParticipationStatisticsRawRow ReadRawRow(
        SirdParticipationStatisticsWorksheetRow row,
        IReadOnlyDictionary<SirdParticipationStatisticsField, int> map)
        => new(
            row.RowNumber,
            GetRequired(row, map, SirdParticipationStatisticsField.Year),
            GetRequired(row, map, SirdParticipationStatisticsField.UniversityId),
            GetValue(row, map, SirdParticipationStatisticsField.DepartmentId),
            GetValue(row, map, SirdParticipationStatisticsField.DepartmentName),
            GetValue(row, map, SirdParticipationStatisticsField.EducationSystemCode),
            GetRequired(row, map, SirdParticipationStatisticsField.EducationSystemName),
            GetRequired(row, map, SirdParticipationStatisticsField.InSchool),
            GetRequired(row, map, SirdParticipationStatisticsField.CompetitionCount),
            GetRequired(row, map, SirdParticipationStatisticsField.ThesisArticlesCount),
            GetRequired(row, map, SirdParticipationStatisticsField.ThesisPublishingCount),
            GetRequired(row, map, SirdParticipationStatisticsField.InternationalConferenceCount));

    private static string GetRequired(
        SirdParticipationStatisticsWorksheetRow row,
        IReadOnlyDictionary<SirdParticipationStatisticsField, int> map,
        SirdParticipationStatisticsField field)
    {
        var value = GetValue(row, map, field);
        if (!string.IsNullOrWhiteSpace(value))
        {
            return value;
        }

        throw new SirdParticipationStatisticsImportException(
        [
            new("MissingCellValue", $"Missing required value for {field}.", row.RowNumber, field.ToString()),
        ]);
    }

    private static string GetValue(
        SirdParticipationStatisticsWorksheetRow row,
        IReadOnlyDictionary<SirdParticipationStatisticsField, int> map,
        SirdParticipationStatisticsField field)
        => map.TryGetValue(field, out var index) && index < row.Cells.Count
            ? row.Cells[index].Trim()
            : string.Empty;

    ErrorCollection<SirdParticipationStatisticsBusinessRulesResult> IStage<SirdParticipationStatisticsValidatedSourceWorkbook, ErrorCollection<SirdParticipationStatisticsBusinessRulesResult>>.Execute(SirdParticipationStatisticsValidatedSourceWorkbook input)
        => SirdParticipationStatisticsSeedStageExecution.Execute(
            "ApplyBusinessRules",
            Execute,
            input,
            RequiredContext(),
            static source => source.Source.Rows.Count,
            static output => output.Rows.Count);

    private SirdParticipationStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("ShapeTarget")]
public sealed class SirdParticipationStatisticsShapeTargetStage(SirdParticipationStatisticsSeedPipelineContext? context = null)
    : IShapeTargetStage<SirdParticipationStatisticsBusinessRulesResult, SirdParticipationStatisticsBatch>
{
    public SirdParticipationStatisticsBatch Execute(SirdParticipationStatisticsBusinessRulesResult input)
        => new(
            input.Rows,
            input.UniversityResolutionMode,
            input.EducationSystemResolutionMode,
            input.ReportMasterResolutionMode);

    ErrorCollection<SirdParticipationStatisticsBatch> IStage<SirdParticipationStatisticsBusinessRulesResult, ErrorCollection<SirdParticipationStatisticsBatch>>.Execute(SirdParticipationStatisticsBusinessRulesResult input)
        => SirdParticipationStatisticsSeedStageExecution.Execute(
            "ShapeTarget",
            Execute,
            input,
            RequiredContext(),
            static source => source.Rows.Count,
            static output => output.Rows.Count);

    private SirdParticipationStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("PrepareWrite")]
public sealed class SirdParticipationStatisticsPrepareWriteStage(SirdParticipationStatisticsSeedPipelineContext? context = null)
    : IPrepareWriteStage<SirdParticipationStatisticsBatch, SirdParticipationStatisticsWritePlan>
{
    private const string TableName = "SIRD_PARTICIPATION_STATISTICS";

    public SirdParticipationStatisticsWritePlan Execute(SirdParticipationStatisticsPrepareWriteInput input)
    {
        var rows = input.Batch.Rows.Select((row, index) => new SirdParticipationStatisticsWritePlanRow(
            RptSeq: index,
            TemporaryStudentParticipateKey: $"DRYRUN-SIRD-PARTICIPATION-{index + 1:000000}",
            StudentParticipateSerialKey: 1,
            ReportMasterKey: row.ReportMasterKey,
            DataSource: row.DataSource,
            UniversityKey: row.UniversityKey,
            DepartmentId: row.DepartmentId,
            DepartmentName: row.DepartmentName,
            SystemId: row.SystemId,
            InSchool: row.InSchool,
            Item: row.Item,
            Area: row.Area,
            Articles: row.Articles,
            Count: row.Count,
            HaveData: "Y",
            Active: "N",
            TransactionUserKey: "Robot",
            TransactionUserSerialKey: 1)).ToArray();

        return new SirdParticipationStatisticsWritePlan(
            TableName,
            input.DryRun,
            input.Batch.UniversityResolutionMode,
            input.Batch.EducationSystemResolutionMode,
            input.Batch.ReportMasterResolutionMode,
            rows);
    }

    ErrorCollection<SirdParticipationStatisticsWritePlan> IStage<SirdParticipationStatisticsBatch, ErrorCollection<SirdParticipationStatisticsWritePlan>>.Execute(SirdParticipationStatisticsBatch input)
    {
        var pipelineContext = RequiredContext();
        return SirdParticipationStatisticsSeedStageExecution.Execute(
            "PrepareWrite",
            Execute,
            new SirdParticipationStatisticsPrepareWriteInput(input, pipelineContext.Request.Target == SirdParticipationStatisticsPersistenceTarget.Json),
            pipelineContext,
            static source => source.Batch.Rows.Count,
            static output => output.Rows.Count);
    }

    private SirdParticipationStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("Commit", StageBoundary.Effect)]
public sealed class SirdParticipationStatisticsCommitStage(
    ISirdParticipationStatisticsPersistence persistence,
    SirdParticipationStatisticsSeedPipelineContext? context = null)
    : ICommitStage<SirdParticipationStatisticsWritePlan, SirdParticipationStatisticsCommitResult>
{
    public SirdParticipationStatisticsCommitResult Execute(SirdParticipationStatisticsCommitInput input)
        => new(persistence.Commit(input.WritePlan, input.Request), input.WritePlan);

    ErrorCollection<SirdParticipationStatisticsCommitResult> IStage<SirdParticipationStatisticsWritePlan, ErrorCollection<SirdParticipationStatisticsCommitResult>>.Execute(SirdParticipationStatisticsWritePlan input)
    {
        var pipelineContext = RequiredContext();
        return SirdParticipationStatisticsSeedStageExecution.Execute(
            "Commit",
            Execute,
            new SirdParticipationStatisticsCommitInput(input, pipelineContext.Request),
            pipelineContext,
            static source => source.WritePlan.Rows.Count,
            static output => output.WritePlan.Rows.Count);
    }

    private SirdParticipationStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("ProjectResult")]
public sealed class SirdParticipationStatisticsProjectResultStage(SirdParticipationStatisticsSeedPipelineContext? context = null)
    : IProjectResultStage<SirdParticipationStatisticsCommitResult, SirdParticipationStatisticsImportOutcome>
{
    public SirdParticipationStatisticsImportOutcome Execute(SirdParticipationStatisticsProjectResultInput input)
        => Project(input);

    private static SirdParticipationStatisticsImportOutcome Project(SirdParticipationStatisticsProjectResultInput input)
        => new(
            Success: true,
            TableName: input.CommitResult.WritePlan.TableName,
            SourceRowCount: input.SourceRowCount,
            PreparedRowCount: input.CommitResult.Persistence.PreparedRowCount,
            StageTraces: input.StageTraces,
            Issues: [],
            Persistence: input.CommitResult.Persistence);

    SirdParticipationStatisticsImportOutcome IStage<SirdParticipationStatisticsCommitResult, SirdParticipationStatisticsImportOutcome>.Execute(SirdParticipationStatisticsCommitResult input)
    {
        var pipelineContext = RequiredContext();
        var outcome = Project(new SirdParticipationStatisticsProjectResultInput(
            pipelineContext.SourceRowCount,
            pipelineContext.SnapshotStageTraces(),
            input));
        pipelineContext.RecordSuccess("ProjectResult", input.WritePlan.Rows.Count, outcome.PreparedRowCount);
        return outcome with { StageTraces = pipelineContext.SnapshotStageTraces() };
    }

    private SirdParticipationStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

public sealed record SirdParticipationStatisticsBusinessRulesResult(
    IReadOnlyList<SirdParticipationStatisticsRow> Rows,
    string UniversityResolutionMode,
    string EducationSystemResolutionMode,
    string ReportMasterResolutionMode);

public sealed record SirdParticipationStatisticsPrepareWriteInput(
    SirdParticipationStatisticsBatch Batch,
    bool DryRun);

public sealed record SirdParticipationStatisticsProjectResultInput(
    int SourceRowCount,
    IReadOnlyList<SirdParticipationStatisticsStageTrace> StageTraces,
    SirdParticipationStatisticsCommitResult CommitResult);
