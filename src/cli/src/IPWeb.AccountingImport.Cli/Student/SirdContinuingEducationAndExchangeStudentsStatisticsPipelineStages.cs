using Infrastructure.Contract.Pipeline;
using Infrastructure.Seed.DataPipeline;
using Infrastructure.Seed.Errors.ServiceErrors;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Governance;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

[Stage("ReadSource", StageBoundary.Effect)]
public sealed class SirdContinuingEducationAndExchangeStudentsStatisticsReadSourceStage(
    SirdContinuingEducationAndExchangeStudentsStatisticsWorksheetReader reader,
    SirdContinuingEducationAndExchangeStudentsStatisticsSeedPipelineContext? context = null)
    : IReadSourceStage<SirdContinuingEducationAndExchangeStudentsStatisticsImportRequest, SirdContinuingEducationAndExchangeStudentsStatisticsSourceWorkbook>
{
    public SirdContinuingEducationAndExchangeStudentsStatisticsSourceWorkbook Execute(
        SirdContinuingEducationAndExchangeStudentsStatisticsImportRequest input)
        => reader.Read(input);

    ErrorCollection<SirdContinuingEducationAndExchangeStudentsStatisticsSourceWorkbook> IStage<SirdContinuingEducationAndExchangeStudentsStatisticsImportRequest, ErrorCollection<SirdContinuingEducationAndExchangeStudentsStatisticsSourceWorkbook>>.Execute(
        SirdContinuingEducationAndExchangeStudentsStatisticsImportRequest input)
        => SirdContinuingEducationAndExchangeStudentsStatisticsSeedStageExecution.Execute(
            "ReadSource",
            Execute,
            input,
            RequiredContext(),
            static _ => 1,
            static output => output.Rows.Count,
            output => RequiredContext().SetSourceRowCount(output.Rows.Count));

    private SirdContinuingEducationAndExchangeStudentsStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("Validate")]
public sealed class SirdContinuingEducationAndExchangeStudentsStatisticsValidateStage(
    SirdContinuingEducationAndExchangeStudentsStatisticsSeedPipelineContext? context = null)
    : IValidateStage<SirdContinuingEducationAndExchangeStudentsStatisticsSourceWorkbook, SirdContinuingEducationAndExchangeStudentsStatisticsValidatedSourceWorkbook>
{
    public SirdContinuingEducationAndExchangeStudentsStatisticsValidatedSourceWorkbook Execute(
        SirdContinuingEducationAndExchangeStudentsStatisticsSourceWorkbook input)
    {
        var issues = new List<SirdContinuingEducationAndExchangeStudentsStatisticsValidationIssue>();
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
            throw new SirdContinuingEducationAndExchangeStudentsStatisticsImportException(issues);
        }

        return new SirdContinuingEducationAndExchangeStudentsStatisticsValidatedSourceWorkbook(
            input,
            SirdContinuingEducationAndExchangeStudentsStatisticsHeaderMapBuilder.Build(input.Headers));
    }

    ErrorCollection<SirdContinuingEducationAndExchangeStudentsStatisticsValidatedSourceWorkbook> IStage<SirdContinuingEducationAndExchangeStudentsStatisticsSourceWorkbook, ErrorCollection<SirdContinuingEducationAndExchangeStudentsStatisticsValidatedSourceWorkbook>>.Execute(
        SirdContinuingEducationAndExchangeStudentsStatisticsSourceWorkbook input)
        => SirdContinuingEducationAndExchangeStudentsStatisticsSeedStageExecution.Execute(
            "Validate",
            Execute,
            input,
            RequiredContext(),
            static source => source.Rows.Count,
            static output => output.Source.Rows.Count);

    private SirdContinuingEducationAndExchangeStudentsStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("ApplyBusinessRules", StageBoundary.Effect)]
public sealed class SirdContinuingEducationAndExchangeStudentsStatisticsApplyBusinessRulesStage(
    IUniversityKeyResolver universityKeyResolver,
    ISirdContinuingEducationAndExchangeStudentsStatisticsEduSystemResolver eduSystemResolver,
    ISirdContinuingEducationAndExchangeStudentsStatisticsRptMstKeyResolver rptMstKeyResolver,
    SirdContinuingEducationAndExchangeStudentsStatisticsSeedPipelineContext? context = null)
    : IApplyBusinessRulesStage<SirdContinuingEducationAndExchangeStudentsStatisticsValidatedSourceWorkbook, SirdContinuingEducationAndExchangeStudentsStatisticsBusinessRulesResult>
{
    public SirdContinuingEducationAndExchangeStudentsStatisticsBusinessRulesResult Execute(
        SirdContinuingEducationAndExchangeStudentsStatisticsValidatedSourceWorkbook input)
    {
        var rows = new List<SirdContinuingEducationAndExchangeStudentsStatisticsRow>();
        var issues = new List<SirdContinuingEducationAndExchangeStudentsStatisticsValidationIssue>();
        var dataSource = SirdContinuingEducationAndExchangeStudentsStatisticsValueParser.InferDataSource(input.Source.FilePath);

        foreach (var row in input.Source.Rows)
        {
            try
            {
                var raw = ReadRawRow(row, input.HeaderMap);
                var year = SirdContinuingEducationAndExchangeStudentsStatisticsValueParser.ParseYear(raw.Year, raw.SourceRowNumber);
                var semester = SirdContinuingEducationAndExchangeStudentsStatisticsValueParser.ParseSemester(raw.Semester, raw.SourceRowNumber);
                var universityId = SirdContinuingEducationAndExchangeStudentsStatisticsValueParser.NormalizeUniversityId(raw.UniversityId, raw.SourceRowNumber);
                var universityKey = universityKeyResolver.Resolve(universityId, raw.SourceRowNumber);
                if (string.IsNullOrWhiteSpace(universityKey))
                {
                    throw new SirdContinuingEducationAndExchangeStudentsStatisticsImportException(
                    [
                        new("UniversityLookupNotFound", $"Cannot resolve university key for '{universityId}'.", raw.SourceRowNumber, SirdContinuingEducationAndExchangeStudentsStatisticsField.UniversityId.ToString()),
                    ]);
                }

                var resolvedSystem = eduSystemResolver.Resolve(raw.EducationSystemCode, raw.EducationSystemName, raw.SourceRowNumber);
                var reportMasterKey = rptMstKeyResolver.Resolve(year, semester, raw.SourceRowNumber);

                rows.Add(new SirdContinuingEducationAndExchangeStudentsStatisticsRow(
                    raw.SourceRowNumber,
                    year,
                    semester,
                    reportMasterKey,
                    dataSource,
                    universityId,
                    universityKey,
                    SirdContinuingEducationAndExchangeStudentsStatisticsValueParser.NormalizeRequiredText(raw.CollegeName, raw.SourceRowNumber, SirdContinuingEducationAndExchangeStudentsStatisticsField.CollegeName),
                    SirdContinuingEducationAndExchangeStudentsStatisticsValueParser.NormalizeRequiredText(raw.DepartmentId, raw.SourceRowNumber, SirdContinuingEducationAndExchangeStudentsStatisticsField.DepartmentId),
                    SirdContinuingEducationAndExchangeStudentsStatisticsValueParser.NormalizeRequiredText(raw.DepartmentName, raw.SourceRowNumber, SirdContinuingEducationAndExchangeStudentsStatisticsField.DepartmentName),
                    resolvedSystem.Key,
                    SirdContinuingEducationAndExchangeStudentsStatisticsValueParser.NormalizeRequiredText(raw.NationId, raw.SourceRowNumber, SirdContinuingEducationAndExchangeStudentsStatisticsField.NationId),
                    SirdContinuingEducationAndExchangeStudentsStatisticsValueParser.NormalizeRequiredText(raw.CooperationName, raw.SourceRowNumber, SirdContinuingEducationAndExchangeStudentsStatisticsField.CooperationName),
                    SirdContinuingEducationAndExchangeStudentsStatisticsValueParser.NormalizeRequiredText(raw.CooperationEnglishName, raw.SourceRowNumber, SirdContinuingEducationAndExchangeStudentsStatisticsField.CooperationEnglishName),
                    SirdContinuingEducationAndExchangeStudentsStatisticsValueParser.NormalizeDateType(raw.DateType, raw.SourceRowNumber),
                    SirdContinuingEducationAndExchangeStudentsStatisticsValueParser.NormalizeLearnChineseOrDash(raw.LearnChinese, raw.SourceRowNumber),
                    SirdContinuingEducationAndExchangeStudentsStatisticsValueParser.ParseCount(raw.MaleCount, raw.SourceRowNumber, SirdContinuingEducationAndExchangeStudentsStatisticsField.MaleCount),
                    SirdContinuingEducationAndExchangeStudentsStatisticsValueParser.ParseCount(raw.FemaleCount, raw.SourceRowNumber, SirdContinuingEducationAndExchangeStudentsStatisticsField.FemaleCount)));

                _ = SirdContinuingEducationAndExchangeStudentsStatisticsValueParser.NormalizeRequiredText(
                    raw.NationName,
                    raw.SourceRowNumber,
                    SirdContinuingEducationAndExchangeStudentsStatisticsField.NationName);
            }
            catch (SirdContinuingEducationAndExchangeStudentsStatisticsImportException ex)
            {
                issues.AddRange(ex.Issues);
            }
            catch (AccountingImportException ex)
            {
                issues.AddRange(ex.Issues.Select(static issue => new SirdContinuingEducationAndExchangeStudentsStatisticsValidationIssue(
                    issue.Code,
                    issue.Message,
                    issue.SourceRowNumber,
                    issue.Field)));
            }
        }

        if (issues.Count > 0)
        {
            throw new SirdContinuingEducationAndExchangeStudentsStatisticsImportException(issues);
        }

        return new SirdContinuingEducationAndExchangeStudentsStatisticsBusinessRulesResult(
            rows,
            universityKeyResolver.Mode,
            eduSystemResolver.Mode,
            rptMstKeyResolver.Mode);
    }

    private static SirdContinuingEducationAndExchangeStudentsStatisticsRawRow ReadRawRow(
        SirdContinuingEducationAndExchangeStudentsStatisticsWorksheetRow row,
        IReadOnlyDictionary<SirdContinuingEducationAndExchangeStudentsStatisticsField, int> map)
        => new(
            row.RowNumber,
            GetRequired(row, map, SirdContinuingEducationAndExchangeStudentsStatisticsField.Year),
            GetRequired(row, map, SirdContinuingEducationAndExchangeStudentsStatisticsField.Semester),
            GetRequired(row, map, SirdContinuingEducationAndExchangeStudentsStatisticsField.UniversityId),
            GetRequired(row, map, SirdContinuingEducationAndExchangeStudentsStatisticsField.CollegeName),
            GetRequired(row, map, SirdContinuingEducationAndExchangeStudentsStatisticsField.DepartmentId),
            GetRequired(row, map, SirdContinuingEducationAndExchangeStudentsStatisticsField.DepartmentName),
            GetValue(row, map, SirdContinuingEducationAndExchangeStudentsStatisticsField.EducationSystemCode),
            GetRequired(row, map, SirdContinuingEducationAndExchangeStudentsStatisticsField.EducationSystemName),
            GetRequired(row, map, SirdContinuingEducationAndExchangeStudentsStatisticsField.NationId),
            GetRequired(row, map, SirdContinuingEducationAndExchangeStudentsStatisticsField.NationName),
            GetRequired(row, map, SirdContinuingEducationAndExchangeStudentsStatisticsField.CooperationName),
            GetRequired(row, map, SirdContinuingEducationAndExchangeStudentsStatisticsField.CooperationEnglishName),
            GetRequired(row, map, SirdContinuingEducationAndExchangeStudentsStatisticsField.DateType),
            GetValue(row, map, SirdContinuingEducationAndExchangeStudentsStatisticsField.LearnChinese),
            GetRequired(row, map, SirdContinuingEducationAndExchangeStudentsStatisticsField.MaleCount),
            GetRequired(row, map, SirdContinuingEducationAndExchangeStudentsStatisticsField.FemaleCount),
            GetValue(row, map, SirdContinuingEducationAndExchangeStudentsStatisticsField.UnitCategory));

    private static string GetRequired(
        SirdContinuingEducationAndExchangeStudentsStatisticsWorksheetRow row,
        IReadOnlyDictionary<SirdContinuingEducationAndExchangeStudentsStatisticsField, int> map,
        SirdContinuingEducationAndExchangeStudentsStatisticsField field)
    {
        var value = GetValue(row, map, field);
        if (!string.IsNullOrWhiteSpace(value))
        {
            return value;
        }

        throw new SirdContinuingEducationAndExchangeStudentsStatisticsImportException(
        [
            new("MissingCellValue", $"Missing required value for {field}.", row.RowNumber, field.ToString()),
        ]);
    }

    private static string GetValue(
        SirdContinuingEducationAndExchangeStudentsStatisticsWorksheetRow row,
        IReadOnlyDictionary<SirdContinuingEducationAndExchangeStudentsStatisticsField, int> map,
        SirdContinuingEducationAndExchangeStudentsStatisticsField field)
        => map.TryGetValue(field, out var index) && index < row.Cells.Count
            ? row.Cells[index].Trim()
            : string.Empty;

    ErrorCollection<SirdContinuingEducationAndExchangeStudentsStatisticsBusinessRulesResult> IStage<SirdContinuingEducationAndExchangeStudentsStatisticsValidatedSourceWorkbook, ErrorCollection<SirdContinuingEducationAndExchangeStudentsStatisticsBusinessRulesResult>>.Execute(
        SirdContinuingEducationAndExchangeStudentsStatisticsValidatedSourceWorkbook input)
        => SirdContinuingEducationAndExchangeStudentsStatisticsSeedStageExecution.Execute(
            "ApplyBusinessRules",
            Execute,
            input,
            RequiredContext(),
            static source => source.Source.Rows.Count,
            static output => output.Rows.Count);

    private SirdContinuingEducationAndExchangeStudentsStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("ShapeTarget")]
public sealed class SirdContinuingEducationAndExchangeStudentsStatisticsShapeTargetStage(
    SirdContinuingEducationAndExchangeStudentsStatisticsSeedPipelineContext? context = null)
    : IShapeTargetStage<SirdContinuingEducationAndExchangeStudentsStatisticsBusinessRulesResult, SirdContinuingEducationAndExchangeStudentsStatisticsBatch>
{
    public SirdContinuingEducationAndExchangeStudentsStatisticsBatch Execute(
        SirdContinuingEducationAndExchangeStudentsStatisticsBusinessRulesResult input)
    {
        var rows = new List<SirdContinuingEducationAndExchangeStudentsStatisticsBatchRow>(input.Rows.Count * 2);
        foreach (var row in input.Rows)
        {
            rows.Add(new SirdContinuingEducationAndExchangeStudentsStatisticsBatchRow(
                row.ReportMasterKey,
                row.DataSource,
                row.UniversityKey,
                row.CollegeName,
                row.DepartmentId,
                row.DepartmentName,
                row.EducationSystemId,
                row.NationId,
                row.CooperationName,
                row.CooperationEnglishName,
                row.DateType,
                row.LearnChinese,
                SirdContinuingEducationAndExchangeStudentsStatisticsValueParser.MaleGender,
                row.MaleCount));
            rows.Add(new SirdContinuingEducationAndExchangeStudentsStatisticsBatchRow(
                row.ReportMasterKey,
                row.DataSource,
                row.UniversityKey,
                row.CollegeName,
                row.DepartmentId,
                row.DepartmentName,
                row.EducationSystemId,
                row.NationId,
                row.CooperationName,
                row.CooperationEnglishName,
                row.DateType,
                row.LearnChinese,
                SirdContinuingEducationAndExchangeStudentsStatisticsValueParser.FemaleGender,
                row.FemaleCount));
        }

        return new SirdContinuingEducationAndExchangeStudentsStatisticsBatch(
            rows,
            input.UniversityResolutionMode,
            input.EducationSystemResolutionMode,
            input.ReportMasterResolutionMode);
    }

    ErrorCollection<SirdContinuingEducationAndExchangeStudentsStatisticsBatch> IStage<SirdContinuingEducationAndExchangeStudentsStatisticsBusinessRulesResult, ErrorCollection<SirdContinuingEducationAndExchangeStudentsStatisticsBatch>>.Execute(
        SirdContinuingEducationAndExchangeStudentsStatisticsBusinessRulesResult input)
        => SirdContinuingEducationAndExchangeStudentsStatisticsSeedStageExecution.Execute(
            "ShapeTarget",
            Execute,
            input,
            RequiredContext(),
            static source => source.Rows.Count,
            static output => output.Rows.Count);

    private SirdContinuingEducationAndExchangeStudentsStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("PrepareWrite")]
public sealed class SirdContinuingEducationAndExchangeStudentsStatisticsPrepareWriteStage(
    SirdContinuingEducationAndExchangeStudentsStatisticsSeedPipelineContext? context = null)
    : IPrepareWriteStage<SirdContinuingEducationAndExchangeStudentsStatisticsBatch, SirdContinuingEducationAndExchangeStudentsStatisticsWritePlan>
{
    private const string TableName = "SIRD_CONTINUING_EDUCATION_AND_EXCHANGE_STUDENTS_STATISTICS";

    public SirdContinuingEducationAndExchangeStudentsStatisticsWritePlan Execute(
        SirdContinuingEducationAndExchangeStudentsStatisticsPrepareWriteInput input)
    {
        var rows = input.Batch.Rows.Select((row, index) => new SirdContinuingEducationAndExchangeStudentsStatisticsWritePlanRow(
            RptSeq: index,
            TemporaryExchangeStudentsKey: $"DRYRUN-SIRD-CONTEDU-{index + 1:000000}",
            ExchangeStudentsSerialKey: 1,
            ReportMasterKey: row.ReportMasterKey,
            DataSource: row.DataSource,
            UniversityKey: row.UniversityKey,
            CollegeName: row.CollegeName,
            IscedId: row.DepartmentId,
            ExternalDepartmentId: string.Empty,
            DepartmentId: row.DepartmentId,
            DepartmentName: row.DepartmentName,
            SystemId: row.SystemId,
            Nation: row.Nation,
            CooperationName: row.CooperationName,
            CooperationEnglishName: row.CooperationEnglishName,
            DateType: row.DateType,
            LearnChinese: row.LearnChinese,
            Gender: row.Gender,
            Count: row.Count,
            HaveData: "Y",
            Active: "N",
            TransactionUserKey: "Robot",
            TransactionUserSerialKey: 1)).ToArray();

        return new SirdContinuingEducationAndExchangeStudentsStatisticsWritePlan(
            TableName,
            input.DryRun,
            input.Batch.UniversityResolutionMode,
            input.Batch.EducationSystemResolutionMode,
            input.Batch.ReportMasterResolutionMode,
            rows);
    }

    ErrorCollection<SirdContinuingEducationAndExchangeStudentsStatisticsWritePlan> IStage<SirdContinuingEducationAndExchangeStudentsStatisticsBatch, ErrorCollection<SirdContinuingEducationAndExchangeStudentsStatisticsWritePlan>>.Execute(
        SirdContinuingEducationAndExchangeStudentsStatisticsBatch input)
    {
        var pipelineContext = RequiredContext();
        return SirdContinuingEducationAndExchangeStudentsStatisticsSeedStageExecution.Execute(
            "PrepareWrite",
            Execute,
            new SirdContinuingEducationAndExchangeStudentsStatisticsPrepareWriteInput(
                input,
                pipelineContext.Request.Target == SirdContinuingEducationAndExchangeStudentsStatisticsPersistenceTarget.Json),
            pipelineContext,
            static source => source.Batch.Rows.Count,
            static output => output.Rows.Count);
    }

    private SirdContinuingEducationAndExchangeStudentsStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("Commit", StageBoundary.Effect)]
public sealed class SirdContinuingEducationAndExchangeStudentsStatisticsCommitStage(
    ISirdContinuingEducationAndExchangeStudentsStatisticsPersistence persistence,
    SirdContinuingEducationAndExchangeStudentsStatisticsSeedPipelineContext? context = null)
    : ICommitStage<SirdContinuingEducationAndExchangeStudentsStatisticsWritePlan, SirdContinuingEducationAndExchangeStudentsStatisticsCommitResult>
{
    public SirdContinuingEducationAndExchangeStudentsStatisticsCommitResult Execute(
        SirdContinuingEducationAndExchangeStudentsStatisticsCommitInput input)
        => new(persistence.Commit(input.WritePlan, input.Request), input.WritePlan);

    ErrorCollection<SirdContinuingEducationAndExchangeStudentsStatisticsCommitResult> IStage<SirdContinuingEducationAndExchangeStudentsStatisticsWritePlan, ErrorCollection<SirdContinuingEducationAndExchangeStudentsStatisticsCommitResult>>.Execute(
        SirdContinuingEducationAndExchangeStudentsStatisticsWritePlan input)
    {
        var pipelineContext = RequiredContext();
        return SirdContinuingEducationAndExchangeStudentsStatisticsSeedStageExecution.Execute(
            "Commit",
            Execute,
            new SirdContinuingEducationAndExchangeStudentsStatisticsCommitInput(input, pipelineContext.Request),
            pipelineContext,
            static source => source.WritePlan.Rows.Count,
            static output => output.WritePlan.Rows.Count);
    }

    private SirdContinuingEducationAndExchangeStudentsStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("ProjectResult")]
public sealed class SirdContinuingEducationAndExchangeStudentsStatisticsProjectResultStage(
    SirdContinuingEducationAndExchangeStudentsStatisticsSeedPipelineContext? context = null)
    : IProjectResultStage<SirdContinuingEducationAndExchangeStudentsStatisticsCommitResult, SirdContinuingEducationAndExchangeStudentsStatisticsImportOutcome>
{
    public SirdContinuingEducationAndExchangeStudentsStatisticsImportOutcome Execute(
        SirdContinuingEducationAndExchangeStudentsStatisticsProjectResultInput input)
        => Project(input);

    private static SirdContinuingEducationAndExchangeStudentsStatisticsImportOutcome Project(
        SirdContinuingEducationAndExchangeStudentsStatisticsProjectResultInput input)
        => new(
            Success: true,
            TableName: input.CommitResult.WritePlan.TableName,
            SourceRowCount: input.SourceRowCount,
            PreparedRowCount: input.CommitResult.Persistence.PreparedRowCount,
            StageTraces: input.StageTraces,
            Issues: [],
            Persistence: input.CommitResult.Persistence);

    SirdContinuingEducationAndExchangeStudentsStatisticsImportOutcome IStage<SirdContinuingEducationAndExchangeStudentsStatisticsCommitResult, SirdContinuingEducationAndExchangeStudentsStatisticsImportOutcome>.Execute(
        SirdContinuingEducationAndExchangeStudentsStatisticsCommitResult input)
    {
        var pipelineContext = RequiredContext();
        var outcome = Project(new SirdContinuingEducationAndExchangeStudentsStatisticsProjectResultInput(
            pipelineContext.SourceRowCount,
            pipelineContext.SnapshotStageTraces(),
            input));
        pipelineContext.RecordSuccess("ProjectResult", input.WritePlan.Rows.Count, outcome.PreparedRowCount);
        return outcome with { StageTraces = pipelineContext.SnapshotStageTraces() };
    }

    private SirdContinuingEducationAndExchangeStudentsStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

public sealed record SirdContinuingEducationAndExchangeStudentsStatisticsBusinessRulesResult(
    IReadOnlyList<SirdContinuingEducationAndExchangeStudentsStatisticsRow> Rows,
    string UniversityResolutionMode,
    string EducationSystemResolutionMode,
    string ReportMasterResolutionMode);

public sealed record SirdContinuingEducationAndExchangeStudentsStatisticsPrepareWriteInput(
    SirdContinuingEducationAndExchangeStudentsStatisticsBatch Batch,
    bool DryRun);

public sealed record SirdContinuingEducationAndExchangeStudentsStatisticsProjectResultInput(
    int SourceRowCount,
    IReadOnlyList<SirdContinuingEducationAndExchangeStudentsStatisticsStageTrace> StageTraces,
    SirdContinuingEducationAndExchangeStudentsStatisticsCommitResult CommitResult);
