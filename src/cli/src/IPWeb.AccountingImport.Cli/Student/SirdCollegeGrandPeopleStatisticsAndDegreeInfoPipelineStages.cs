using Infrastructure.Contract.Pipeline;
using Infrastructure.Seed.DataPipeline;
using Infrastructure.Seed.Errors.ServiceErrors;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Governance;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

[Stage("ReadSource", StageBoundary.Effect)]
public sealed class SirdCollegeGrandPeopleStatisticsAndDegreeInfoReadSourceStage(
    SirdCollegeGrandPeopleStatisticsAndDegreeInfoWorksheetReader reader,
    SirdCollegeGrandPeopleStatisticsAndDegreeInfoSeedPipelineContext? context = null)
    : IReadSourceStage<SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportRequest, SirdCollegeGrandPeopleStatisticsAndDegreeInfoSourceWorkbook>
{
    public SirdCollegeGrandPeopleStatisticsAndDegreeInfoSourceWorkbook Execute(SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportRequest input)
        => reader.Read(input);

    ErrorCollection<SirdCollegeGrandPeopleStatisticsAndDegreeInfoSourceWorkbook> IStage<SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportRequest, ErrorCollection<SirdCollegeGrandPeopleStatisticsAndDegreeInfoSourceWorkbook>>.Execute(
        SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportRequest input)
        => SirdCollegeGrandPeopleStatisticsAndDegreeInfoSeedStageExecution.Execute(
            "ReadSource",
            Execute,
            input,
            RequiredContext(),
            static _ => 1,
            static output => output.Rows.Count,
            output => RequiredContext().SetSourceRowCount(output.Rows.Count));

    private SirdCollegeGrandPeopleStatisticsAndDegreeInfoSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("Validate")]
public sealed class SirdCollegeGrandPeopleStatisticsAndDegreeInfoValidateStage(
    SirdCollegeGrandPeopleStatisticsAndDegreeInfoSeedPipelineContext? context = null)
    : IValidateStage<SirdCollegeGrandPeopleStatisticsAndDegreeInfoSourceWorkbook, SirdCollegeGrandPeopleStatisticsAndDegreeInfoValidatedSourceWorkbook>
{
    public SirdCollegeGrandPeopleStatisticsAndDegreeInfoValidatedSourceWorkbook Execute(
        SirdCollegeGrandPeopleStatisticsAndDegreeInfoSourceWorkbook input)
    {
        var issues = new List<SirdCollegeGrandPeopleStatisticsAndDegreeInfoValidationIssue>();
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
            throw new SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportException(issues);
        }

        return new SirdCollegeGrandPeopleStatisticsAndDegreeInfoValidatedSourceWorkbook(
            input,
            SirdCollegeGrandPeopleStatisticsAndDegreeInfoHeaderMapBuilder.Build(input.Headers));
    }

    ErrorCollection<SirdCollegeGrandPeopleStatisticsAndDegreeInfoValidatedSourceWorkbook> IStage<SirdCollegeGrandPeopleStatisticsAndDegreeInfoSourceWorkbook, ErrorCollection<SirdCollegeGrandPeopleStatisticsAndDegreeInfoValidatedSourceWorkbook>>.Execute(
        SirdCollegeGrandPeopleStatisticsAndDegreeInfoSourceWorkbook input)
        => SirdCollegeGrandPeopleStatisticsAndDegreeInfoSeedStageExecution.Execute(
            "Validate",
            Execute,
            input,
            RequiredContext(),
            static source => source.Rows.Count,
            static output => output.Source.Rows.Count);

    private SirdCollegeGrandPeopleStatisticsAndDegreeInfoSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("ApplyBusinessRules", StageBoundary.Effect)]
public sealed class SirdCollegeGrandPeopleStatisticsAndDegreeInfoApplyBusinessRulesStage(
    IUniversityKeyResolver universityKeyResolver,
    ISirdCollegeGrandPeopleStatisticsAndDegreeInfoEduSystemResolver eduSystemResolver,
    SirdCollegeGrandPeopleStatisticsAndDegreeInfoSeedPipelineContext? context = null)
    : IApplyBusinessRulesStage<SirdCollegeGrandPeopleStatisticsAndDegreeInfoValidatedSourceWorkbook, SirdCollegeGrandPeopleStatisticsAndDegreeInfoBusinessRulesResult>
{
    public SirdCollegeGrandPeopleStatisticsAndDegreeInfoBusinessRulesResult Execute(
        SirdCollegeGrandPeopleStatisticsAndDegreeInfoValidatedSourceWorkbook input)
    {
        var rows = new List<SirdCollegeGrandPeopleStatisticsAndDegreeInfoRow>();
        var issues = new List<SirdCollegeGrandPeopleStatisticsAndDegreeInfoValidationIssue>();
        var dataSource = SirdCollegeGrandPeopleStatisticsAndDegreeInfoValueParser.InferDataSource(input.Source.FilePath);

        foreach (var row in input.Source.Rows)
        {
            try
            {
                var raw = ReadRawRow(row, input.HeaderMap);
                var year = SirdCollegeGrandPeopleStatisticsAndDegreeInfoValueParser.ParseYear(raw.Year, raw.SourceRowNumber);
                var universityId = SirdCollegeGrandPeopleStatisticsAndDegreeInfoValueParser.NormalizeUniversityId(raw.UniversityId, raw.SourceRowNumber);
                var universityKey = universityKeyResolver.Resolve(universityId, raw.SourceRowNumber);
                if (string.IsNullOrWhiteSpace(universityKey))
                {
                    throw new SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportException(
                    [
                        new("UniversityLookupNotFound", $"Cannot resolve university key for '{universityId}'.", raw.SourceRowNumber, SirdCollegeGrandPeopleStatisticsAndDegreeInfoField.UniversityId.ToString()),
                    ]);
                }

                var resolvedSystem = eduSystemResolver.Resolve(raw.EducationSystemCode, raw.EducationSystemName, raw.SourceRowNumber);
                rows.Add(new SirdCollegeGrandPeopleStatisticsAndDegreeInfoRow(
                    raw.SourceRowNumber,
                    year,
                    dataSource,
                    universityId,
                    universityKey,
                    SirdCollegeGrandPeopleStatisticsAndDegreeInfoValueParser.NormalizeRequiredText(raw.CollegeName, raw.SourceRowNumber, SirdCollegeGrandPeopleStatisticsAndDegreeInfoField.CollegeName),
                    SirdCollegeGrandPeopleStatisticsAndDegreeInfoValueParser.NormalizeRequiredText(raw.DepartmentId, raw.SourceRowNumber, SirdCollegeGrandPeopleStatisticsAndDegreeInfoField.DepartmentId),
                    SirdCollegeGrandPeopleStatisticsAndDegreeInfoValueParser.NormalizeRequiredText(raw.DepartmentName, raw.SourceRowNumber, SirdCollegeGrandPeopleStatisticsAndDegreeInfoField.DepartmentName),
                    resolvedSystem.Key,
                    SirdCollegeGrandPeopleStatisticsAndDegreeInfoValueParser.NormalizeTextOrDash(raw.DepartmentGroup),
                    SirdCollegeGrandPeopleStatisticsAndDegreeInfoValueParser.NormalizeTextOrDash(raw.DegreeChineseName),
                    SirdCollegeGrandPeopleStatisticsAndDegreeInfoValueParser.NormalizeTextOrDash(raw.DegreeEnglishName),
                    SirdCollegeGrandPeopleStatisticsAndDegreeInfoValueParser.NormalizeDegreeShortNameOrDash(raw.DegreeEnglishShortName),
                    SirdCollegeGrandPeopleStatisticsAndDegreeInfoValueParser.ParseCount(raw.MaleCount, raw.SourceRowNumber, SirdCollegeGrandPeopleStatisticsAndDegreeInfoField.MaleCount),
                    SirdCollegeGrandPeopleStatisticsAndDegreeInfoValueParser.ParseCount(raw.FemaleCount, raw.SourceRowNumber, SirdCollegeGrandPeopleStatisticsAndDegreeInfoField.FemaleCount)));
            }
            catch (SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportException ex)
            {
                issues.AddRange(ex.Issues);
            }
            catch (AccountingImportException ex)
            {
                issues.AddRange(ex.Issues.Select(static issue => new SirdCollegeGrandPeopleStatisticsAndDegreeInfoValidationIssue(
                    issue.Code,
                    issue.Message,
                    issue.SourceRowNumber,
                    issue.Field)));
            }
        }

        if (issues.Count > 0)
        {
            throw new SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportException(issues);
        }

        return new SirdCollegeGrandPeopleStatisticsAndDegreeInfoBusinessRulesResult(
            rows,
            universityKeyResolver.Mode,
            eduSystemResolver.Mode);
    }

    private static SirdCollegeGrandPeopleStatisticsAndDegreeInfoRawRow ReadRawRow(
        SirdCollegeGrandPeopleStatisticsAndDegreeInfoWorksheetRow row,
        IReadOnlyDictionary<SirdCollegeGrandPeopleStatisticsAndDegreeInfoField, int> map)
        => new(
            row.RowNumber,
            GetRequired(row, map, SirdCollegeGrandPeopleStatisticsAndDegreeInfoField.Year),
            GetRequired(row, map, SirdCollegeGrandPeopleStatisticsAndDegreeInfoField.UniversityId),
            GetRequired(row, map, SirdCollegeGrandPeopleStatisticsAndDegreeInfoField.CollegeName),
            GetRequired(row, map, SirdCollegeGrandPeopleStatisticsAndDegreeInfoField.DepartmentId),
            GetRequired(row, map, SirdCollegeGrandPeopleStatisticsAndDegreeInfoField.DepartmentName),
            GetValue(row, map, SirdCollegeGrandPeopleStatisticsAndDegreeInfoField.EducationSystemCode),
            GetRequired(row, map, SirdCollegeGrandPeopleStatisticsAndDegreeInfoField.EducationSystemName),
            GetValue(row, map, SirdCollegeGrandPeopleStatisticsAndDegreeInfoField.DepartmentGroup),
            GetValue(row, map, SirdCollegeGrandPeopleStatisticsAndDegreeInfoField.DegreeChineseName),
            GetValue(row, map, SirdCollegeGrandPeopleStatisticsAndDegreeInfoField.DegreeEnglishName),
            GetValue(row, map, SirdCollegeGrandPeopleStatisticsAndDegreeInfoField.DegreeEnglishShortName),
            GetRequired(row, map, SirdCollegeGrandPeopleStatisticsAndDegreeInfoField.MaleCount),
            GetRequired(row, map, SirdCollegeGrandPeopleStatisticsAndDegreeInfoField.FemaleCount));

    private static string GetRequired(
        SirdCollegeGrandPeopleStatisticsAndDegreeInfoWorksheetRow row,
        IReadOnlyDictionary<SirdCollegeGrandPeopleStatisticsAndDegreeInfoField, int> map,
        SirdCollegeGrandPeopleStatisticsAndDegreeInfoField field)
    {
        var value = GetValue(row, map, field);
        if (!string.IsNullOrWhiteSpace(value))
        {
            return value;
        }

        throw new SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportException(
        [
            new("MissingCellValue", $"Missing required value for {field}.", row.RowNumber, field.ToString()),
        ]);
    }

    private static string GetValue(
        SirdCollegeGrandPeopleStatisticsAndDegreeInfoWorksheetRow row,
        IReadOnlyDictionary<SirdCollegeGrandPeopleStatisticsAndDegreeInfoField, int> map,
        SirdCollegeGrandPeopleStatisticsAndDegreeInfoField field)
        => map.TryGetValue(field, out var index) && index < row.Cells.Count
            ? row.Cells[index].Trim()
            : string.Empty;

    ErrorCollection<SirdCollegeGrandPeopleStatisticsAndDegreeInfoBusinessRulesResult> IStage<SirdCollegeGrandPeopleStatisticsAndDegreeInfoValidatedSourceWorkbook, ErrorCollection<SirdCollegeGrandPeopleStatisticsAndDegreeInfoBusinessRulesResult>>.Execute(
        SirdCollegeGrandPeopleStatisticsAndDegreeInfoValidatedSourceWorkbook input)
        => SirdCollegeGrandPeopleStatisticsAndDegreeInfoSeedStageExecution.Execute(
            "ApplyBusinessRules",
            Execute,
            input,
            RequiredContext(),
            static source => source.Source.Rows.Count,
            static output => output.Rows.Count);

    private SirdCollegeGrandPeopleStatisticsAndDegreeInfoSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("ShapeTarget")]
public sealed class SirdCollegeGrandPeopleStatisticsAndDegreeInfoShapeTargetStage(
    SirdCollegeGrandPeopleStatisticsAndDegreeInfoSeedPipelineContext? context = null)
    : IShapeTargetStage<SirdCollegeGrandPeopleStatisticsAndDegreeInfoBusinessRulesResult, SirdCollegeGrandPeopleStatisticsAndDegreeInfoBatch>
{
    public SirdCollegeGrandPeopleStatisticsAndDegreeInfoBatch Execute(SirdCollegeGrandPeopleStatisticsAndDegreeInfoBusinessRulesResult input)
        => new(input.Rows, input.UniversityResolutionMode, input.EducationSystemResolutionMode);

    ErrorCollection<SirdCollegeGrandPeopleStatisticsAndDegreeInfoBatch> IStage<SirdCollegeGrandPeopleStatisticsAndDegreeInfoBusinessRulesResult, ErrorCollection<SirdCollegeGrandPeopleStatisticsAndDegreeInfoBatch>>.Execute(
        SirdCollegeGrandPeopleStatisticsAndDegreeInfoBusinessRulesResult input)
        => SirdCollegeGrandPeopleStatisticsAndDegreeInfoSeedStageExecution.Execute(
            "ShapeTarget",
            Execute,
            input,
            RequiredContext(),
            static source => source.Rows.Count,
            static output => output.Rows.Count);

    private SirdCollegeGrandPeopleStatisticsAndDegreeInfoSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("PrepareWrite")]
public sealed class SirdCollegeGrandPeopleStatisticsAndDegreeInfoPrepareWriteStage(
    SirdCollegeGrandPeopleStatisticsAndDegreeInfoSeedPipelineContext? context = null)
    : IPrepareWriteStage<SirdCollegeGrandPeopleStatisticsAndDegreeInfoBatch, SirdCollegeGrandPeopleStatisticsAndDegreeInfoWritePlan>
{
    private const string TableName = "SIRD_COLLEGE_GRAND_PEOPLE_STATISTICS_AND_DEGREE_INFO";

    public SirdCollegeGrandPeopleStatisticsAndDegreeInfoWritePlan Execute(SirdCollegeGrandPeopleStatisticsAndDegreeInfoPrepareWriteInput input)
    {
        var rows = input.Batch.Rows.Select((row, index) => new SirdCollegeGrandPeopleStatisticsAndDegreeInfoWritePlanRow(
            RptSeq: index,
            Year: row.Year,
            DataSource: row.DataSource,
            UniversityKey: row.UniversityKey,
            CollegeName: row.CollegeName,
            DepartmentId: row.DepartmentId,
            DepartmentName: row.DepartmentName,
            EducationSystemId: row.EducationSystemId,
            DepartmentGroup: row.DepartmentGroup,
            DegreeChineseName: row.DegreeChineseName,
            DegreeEnglishName: row.DegreeEnglishName,
            DegreeEnglishShortName: row.DegreeEnglishShortName,
            GraduationMaleCount: row.MaleCount,
            GraduationFemaleCount: row.FemaleCount,
            HaveData: "Y",
            Active: "N",
            TransactionUserKey: "Robot",
            TransactionUserSerialKey: 1)).ToArray();

        return new SirdCollegeGrandPeopleStatisticsAndDegreeInfoWritePlan(
            TableName,
            input.DryRun,
            input.Batch.UniversityResolutionMode,
            input.Batch.EducationSystemResolutionMode,
            rows);
    }

    ErrorCollection<SirdCollegeGrandPeopleStatisticsAndDegreeInfoWritePlan> IStage<SirdCollegeGrandPeopleStatisticsAndDegreeInfoBatch, ErrorCollection<SirdCollegeGrandPeopleStatisticsAndDegreeInfoWritePlan>>.Execute(
        SirdCollegeGrandPeopleStatisticsAndDegreeInfoBatch input)
    {
        var pipelineContext = RequiredContext();
        return SirdCollegeGrandPeopleStatisticsAndDegreeInfoSeedStageExecution.Execute(
            "PrepareWrite",
            Execute,
            new SirdCollegeGrandPeopleStatisticsAndDegreeInfoPrepareWriteInput(
                input,
                pipelineContext.Request.Target == SirdCollegeGrandPeopleStatisticsAndDegreeInfoPersistenceTarget.Json),
            pipelineContext,
            static source => source.Batch.Rows.Count,
            static output => output.Rows.Count);
    }

    private SirdCollegeGrandPeopleStatisticsAndDegreeInfoSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("Commit", StageBoundary.Effect)]
public sealed class SirdCollegeGrandPeopleStatisticsAndDegreeInfoCommitStage(
    ISirdCollegeGrandPeopleStatisticsAndDegreeInfoPersistence persistence,
    SirdCollegeGrandPeopleStatisticsAndDegreeInfoSeedPipelineContext? context = null)
    : ICommitStage<SirdCollegeGrandPeopleStatisticsAndDegreeInfoWritePlan, SirdCollegeGrandPeopleStatisticsAndDegreeInfoCommitResult>
{
    public SirdCollegeGrandPeopleStatisticsAndDegreeInfoCommitResult Execute(SirdCollegeGrandPeopleStatisticsAndDegreeInfoCommitInput input)
        => new(persistence.Commit(input.WritePlan, input.Request), input.WritePlan);

    ErrorCollection<SirdCollegeGrandPeopleStatisticsAndDegreeInfoCommitResult> IStage<SirdCollegeGrandPeopleStatisticsAndDegreeInfoWritePlan, ErrorCollection<SirdCollegeGrandPeopleStatisticsAndDegreeInfoCommitResult>>.Execute(
        SirdCollegeGrandPeopleStatisticsAndDegreeInfoWritePlan input)
    {
        var pipelineContext = RequiredContext();
        return SirdCollegeGrandPeopleStatisticsAndDegreeInfoSeedStageExecution.Execute(
            "Commit",
            Execute,
            new SirdCollegeGrandPeopleStatisticsAndDegreeInfoCommitInput(input, pipelineContext.Request),
            pipelineContext,
            static source => source.WritePlan.Rows.Count,
            static output => output.WritePlan.Rows.Count);
    }

    private SirdCollegeGrandPeopleStatisticsAndDegreeInfoSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("ProjectResult")]
public sealed class SirdCollegeGrandPeopleStatisticsAndDegreeInfoProjectResultStage(
    SirdCollegeGrandPeopleStatisticsAndDegreeInfoSeedPipelineContext? context = null)
    : IProjectResultStage<SirdCollegeGrandPeopleStatisticsAndDegreeInfoCommitResult, SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportOutcome>
{
    public SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportOutcome Execute(SirdCollegeGrandPeopleStatisticsAndDegreeInfoProjectResultInput input)
        => Project(input);

    private static SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportOutcome Project(SirdCollegeGrandPeopleStatisticsAndDegreeInfoProjectResultInput input)
        => new(
            Success: true,
            TableName: input.CommitResult.WritePlan.TableName,
            SourceRowCount: input.SourceRowCount,
            PreparedRowCount: input.CommitResult.Persistence.PreparedRowCount,
            StageTraces: input.StageTraces,
            Issues: [],
            Persistence: input.CommitResult.Persistence);

    SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportOutcome IStage<SirdCollegeGrandPeopleStatisticsAndDegreeInfoCommitResult, SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportOutcome>.Execute(
        SirdCollegeGrandPeopleStatisticsAndDegreeInfoCommitResult input)
    {
        var pipelineContext = RequiredContext();
        var outcome = Project(new SirdCollegeGrandPeopleStatisticsAndDegreeInfoProjectResultInput(
            pipelineContext.SourceRowCount,
            pipelineContext.SnapshotStageTraces(),
            input));
        pipelineContext.RecordSuccess("ProjectResult", input.WritePlan.Rows.Count, outcome.PreparedRowCount);
        return outcome with { StageTraces = pipelineContext.SnapshotStageTraces() };
    }

    private SirdCollegeGrandPeopleStatisticsAndDegreeInfoSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

public sealed record SirdCollegeGrandPeopleStatisticsAndDegreeInfoBusinessRulesResult(
    IReadOnlyList<SirdCollegeGrandPeopleStatisticsAndDegreeInfoRow> Rows,
    string UniversityResolutionMode,
    string EducationSystemResolutionMode);

public sealed record SirdCollegeGrandPeopleStatisticsAndDegreeInfoPrepareWriteInput(
    SirdCollegeGrandPeopleStatisticsAndDegreeInfoBatch Batch,
    bool DryRun);

public sealed record SirdCollegeGrandPeopleStatisticsAndDegreeInfoProjectResultInput(
    int SourceRowCount,
    IReadOnlyList<SirdCollegeGrandPeopleStatisticsAndDegreeInfoStageTrace> StageTraces,
    SirdCollegeGrandPeopleStatisticsAndDegreeInfoCommitResult CommitResult);
