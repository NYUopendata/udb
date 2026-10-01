using Infrastructure.Contract.Pipeline;
using Infrastructure.Seed.DataPipeline;
using Infrastructure.Seed.Errors.ServiceErrors;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Governance;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

[Stage("ReadSource", StageBoundary.Effect)]
public sealed class MoePartTimeStudentAssistantAvgSalaryReadSourceStage(
    MoePartTimeStudentAssistantAvgSalaryWorksheetReader reader,
    MoePartTimeStudentAssistantAvgSalarySeedPipelineContext? context = null)
    : IReadSourceStage<MoePartTimeStudentAssistantAvgSalaryImportRequest, MoePartTimeStudentAssistantAvgSalarySourceWorkbook>
{
    public MoePartTimeStudentAssistantAvgSalarySourceWorkbook Execute(MoePartTimeStudentAssistantAvgSalaryImportRequest input) => reader.Read(input);

    ErrorCollection<MoePartTimeStudentAssistantAvgSalarySourceWorkbook> IStage<MoePartTimeStudentAssistantAvgSalaryImportRequest, ErrorCollection<MoePartTimeStudentAssistantAvgSalarySourceWorkbook>>.Execute(MoePartTimeStudentAssistantAvgSalaryImportRequest input)
        => MoePartTimeStudentAssistantAvgSalarySeedStageExecution.Execute(
            "ReadSource",
            Execute,
            input,
            RequiredContext(),
            static _ => 1,
            static output => output.Rows.Count,
            output => RequiredContext().SetSourceRowCount(output.Rows.Count));

    private MoePartTimeStudentAssistantAvgSalarySeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("Validate")]
public sealed class MoePartTimeStudentAssistantAvgSalaryValidateStage(MoePartTimeStudentAssistantAvgSalarySeedPipelineContext? context = null)
    : IValidateStage<MoePartTimeStudentAssistantAvgSalarySourceWorkbook, MoePartTimeStudentAssistantAvgSalaryValidatedSourceWorkbook>
{
    public MoePartTimeStudentAssistantAvgSalaryValidatedSourceWorkbook Execute(MoePartTimeStudentAssistantAvgSalarySourceWorkbook input)
    {
        var issues = new List<MoePartTimeStudentAssistantAvgSalaryValidationIssue>();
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
            throw new MoePartTimeStudentAssistantAvgSalaryImportException(issues);
        }

        return new MoePartTimeStudentAssistantAvgSalaryValidatedSourceWorkbook(
            input,
            MoePartTimeStudentAssistantAvgSalaryHeaderMapBuilder.Build(input.Headers));
    }

    ErrorCollection<MoePartTimeStudentAssistantAvgSalaryValidatedSourceWorkbook> IStage<MoePartTimeStudentAssistantAvgSalarySourceWorkbook, ErrorCollection<MoePartTimeStudentAssistantAvgSalaryValidatedSourceWorkbook>>.Execute(MoePartTimeStudentAssistantAvgSalarySourceWorkbook input)
        => MoePartTimeStudentAssistantAvgSalarySeedStageExecution.Execute(
            "Validate",
            Execute,
            input,
            RequiredContext(),
            static source => source.Rows.Count,
            static output => output.Source.Rows.Count);

    private MoePartTimeStudentAssistantAvgSalarySeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("ApplyBusinessRules", StageBoundary.Effect)]
public sealed class MoePartTimeStudentAssistantAvgSalaryApplyBusinessRulesStage(
    IUniversityKeyResolver universityKeyResolver,
    MoePartTimeStudentAssistantAvgSalarySeedPipelineContext? context = null)
    : IApplyBusinessRulesStage<MoePartTimeStudentAssistantAvgSalaryValidatedSourceWorkbook, MoePartTimeStudentAssistantAvgSalaryBusinessRulesResult>
{
    public MoePartTimeStudentAssistantAvgSalaryBusinessRulesResult Execute(MoePartTimeStudentAssistantAvgSalaryValidatedSourceWorkbook input)
    {
        var rows = new List<MoePartTimeStudentAssistantAvgSalaryRow>();
        var issues = new List<MoePartTimeStudentAssistantAvgSalaryValidationIssue>();
        var dataSource = MoePartTimeStudentAssistantAvgSalaryValueParser.InferDataSource(input.Source.FilePath);

        foreach (var row in input.Source.Rows)
        {
            try
            {
                var raw = ReadRawRow(row, input.HeaderMap);
                var year = MoePartTimeStudentAssistantAvgSalaryValueParser.ParseYear(raw.Year, raw.SourceRowNumber);
                var universityId = MoePartTimeStudentAssistantAvgSalaryValueParser.NormalizeUniversityId(raw.UniversityId, raw.SourceRowNumber);
                var universityKey = universityKeyResolver.Resolve(universityId, raw.SourceRowNumber);
                if (string.IsNullOrWhiteSpace(universityKey))
                {
                    throw new MoePartTimeStudentAssistantAvgSalaryImportException(
                    [
                        new("UniversityLookupNotFound", $"Cannot resolve university key for '{universityId}'.", raw.SourceRowNumber, MoePartTimeStudentAssistantAvgSalaryField.UniversityId.ToString()),
                    ]);
                }

                var workingMonth = MoePartTimeStudentAssistantAvgSalaryValueParser.NormalizeWorkingMonth(raw.WorkingMonth, raw.SourceRowNumber);
                rows.AddRange(
                [
                    CreateRow(raw, year, dataSource, universityId, universityKey, workingMonth, MoePartTimeStudentAssistantAvgSalaryValueParser.AwardAssistantType, MoePartTimeStudentAssistantAvgSalaryValueParser.Below3000SalaryType, raw.AwardBelow3000Count, MoePartTimeStudentAssistantAvgSalaryField.AwardBelow3000Count),
                    CreateRow(raw, year, dataSource, universityId, universityKey, workingMonth, MoePartTimeStudentAssistantAvgSalaryValueParser.AwardAssistantType, MoePartTimeStudentAssistantAvgSalaryValueParser.Salary3001To6000Type, raw.Award3001To6000Count, MoePartTimeStudentAssistantAvgSalaryField.Award3001To6000Count),
                    CreateRow(raw, year, dataSource, universityId, universityKey, workingMonth, MoePartTimeStudentAssistantAvgSalaryValueParser.AwardAssistantType, MoePartTimeStudentAssistantAvgSalaryValueParser.Salary6001To9000Type, raw.Award6001To9000Count, MoePartTimeStudentAssistantAvgSalaryField.Award6001To9000Count),
                    CreateRow(raw, year, dataSource, universityId, universityKey, workingMonth, MoePartTimeStudentAssistantAvgSalaryValueParser.AwardAssistantType, MoePartTimeStudentAssistantAvgSalaryValueParser.Salary9001ToHalfBaseType, raw.Award9001ToHalfBaseCount, MoePartTimeStudentAssistantAvgSalaryField.Award9001ToHalfBaseCount),
                    CreateRow(raw, year, dataSource, universityId, universityKey, workingMonth, MoePartTimeStudentAssistantAvgSalaryValueParser.AwardAssistantType, MoePartTimeStudentAssistantAvgSalaryValueParser.SalaryHalfBaseToBaseType, raw.AwardHalfBaseToBaseCount, MoePartTimeStudentAssistantAvgSalaryField.AwardHalfBaseToBaseCount),
                    CreateRow(raw, year, dataSource, universityId, universityKey, workingMonth, MoePartTimeStudentAssistantAvgSalaryValueParser.AwardAssistantType, MoePartTimeStudentAssistantAvgSalaryValueParser.SalaryBaseAndAboveType, raw.AwardBaseAndAboveCount, MoePartTimeStudentAssistantAvgSalaryField.AwardBaseAndAboveCount),
                    CreateRow(raw, year, dataSource, universityId, universityKey, workingMonth, MoePartTimeStudentAssistantAvgSalaryValueParser.LaborAssistantType, MoePartTimeStudentAssistantAvgSalaryValueParser.Below3000SalaryType, raw.LaborBelow3000Count, MoePartTimeStudentAssistantAvgSalaryField.LaborBelow3000Count),
                    CreateRow(raw, year, dataSource, universityId, universityKey, workingMonth, MoePartTimeStudentAssistantAvgSalaryValueParser.LaborAssistantType, MoePartTimeStudentAssistantAvgSalaryValueParser.Salary3001To6000Type, raw.Labor3001To6000Count, MoePartTimeStudentAssistantAvgSalaryField.Labor3001To6000Count),
                    CreateRow(raw, year, dataSource, universityId, universityKey, workingMonth, MoePartTimeStudentAssistantAvgSalaryValueParser.LaborAssistantType, MoePartTimeStudentAssistantAvgSalaryValueParser.Salary6001To9000Type, raw.Labor6001To9000Count, MoePartTimeStudentAssistantAvgSalaryField.Labor6001To9000Count),
                    CreateRow(raw, year, dataSource, universityId, universityKey, workingMonth, MoePartTimeStudentAssistantAvgSalaryValueParser.LaborAssistantType, MoePartTimeStudentAssistantAvgSalaryValueParser.Salary9001ToHalfBaseType, raw.Labor9001ToHalfBaseCount, MoePartTimeStudentAssistantAvgSalaryField.Labor9001ToHalfBaseCount),
                    CreateRow(raw, year, dataSource, universityId, universityKey, workingMonth, MoePartTimeStudentAssistantAvgSalaryValueParser.LaborAssistantType, MoePartTimeStudentAssistantAvgSalaryValueParser.SalaryHalfBaseToBaseType, raw.LaborHalfBaseToBaseCount, MoePartTimeStudentAssistantAvgSalaryField.LaborHalfBaseToBaseCount),
                    CreateRow(raw, year, dataSource, universityId, universityKey, workingMonth, MoePartTimeStudentAssistantAvgSalaryValueParser.LaborAssistantType, MoePartTimeStudentAssistantAvgSalaryValueParser.SalaryBaseAndAboveType, raw.LaborBaseAndAboveCount, MoePartTimeStudentAssistantAvgSalaryField.LaborBaseAndAboveCount),
                ]);
            }
            catch (MoePartTimeStudentAssistantAvgSalaryImportException ex)
            {
                issues.AddRange(ex.Issues);
            }
            catch (AccountingImportException ex)
            {
                issues.AddRange(ex.Issues.Select(static issue => new MoePartTimeStudentAssistantAvgSalaryValidationIssue(
                    issue.Code,
                    issue.Message,
                    issue.SourceRowNumber,
                    issue.Field)));
            }
        }

        if (issues.Count > 0)
        {
            throw new MoePartTimeStudentAssistantAvgSalaryImportException(issues);
        }

        return new MoePartTimeStudentAssistantAvgSalaryBusinessRulesResult(rows, universityKeyResolver.Mode);
    }

    private static MoePartTimeStudentAssistantAvgSalaryRow CreateRow(
        MoePartTimeStudentAssistantAvgSalaryRawRow raw,
        int year,
        string dataSource,
        string universityId,
        string universityKey,
        string workingMonth,
        string assistantType,
        string salaryType,
        string rawCount,
        MoePartTimeStudentAssistantAvgSalaryField countField)
        => new(
            raw.SourceRowNumber,
            year,
            dataSource,
            universityId,
            universityKey,
            workingMonth,
            assistantType,
            salaryType,
            MoePartTimeStudentAssistantAvgSalaryValueParser.ParseCountOrZero(rawCount, raw.SourceRowNumber, countField));

    private static MoePartTimeStudentAssistantAvgSalaryRawRow ReadRawRow(
        MoePartTimeStudentAssistantAvgSalaryWorksheetRow row,
        IReadOnlyDictionary<MoePartTimeStudentAssistantAvgSalaryField, int> map)
        => new(
            row.RowNumber,
            GetRequired(row, map, MoePartTimeStudentAssistantAvgSalaryField.Year),
            GetRequired(row, map, MoePartTimeStudentAssistantAvgSalaryField.UniversityId),
            GetRequired(row, map, MoePartTimeStudentAssistantAvgSalaryField.WorkingMonth),
            GetValue(row, map, MoePartTimeStudentAssistantAvgSalaryField.AwardBelow3000Count),
            GetValue(row, map, MoePartTimeStudentAssistantAvgSalaryField.Award3001To6000Count),
            GetValue(row, map, MoePartTimeStudentAssistantAvgSalaryField.Award6001To9000Count),
            GetValue(row, map, MoePartTimeStudentAssistantAvgSalaryField.Award9001ToHalfBaseCount),
            GetValue(row, map, MoePartTimeStudentAssistantAvgSalaryField.AwardHalfBaseToBaseCount),
            GetValue(row, map, MoePartTimeStudentAssistantAvgSalaryField.AwardBaseAndAboveCount),
            GetValue(row, map, MoePartTimeStudentAssistantAvgSalaryField.LaborBelow3000Count),
            GetValue(row, map, MoePartTimeStudentAssistantAvgSalaryField.Labor3001To6000Count),
            GetValue(row, map, MoePartTimeStudentAssistantAvgSalaryField.Labor6001To9000Count),
            GetValue(row, map, MoePartTimeStudentAssistantAvgSalaryField.Labor9001ToHalfBaseCount),
            GetValue(row, map, MoePartTimeStudentAssistantAvgSalaryField.LaborHalfBaseToBaseCount),
            GetValue(row, map, MoePartTimeStudentAssistantAvgSalaryField.LaborBaseAndAboveCount));

    private static string GetRequired(
        MoePartTimeStudentAssistantAvgSalaryWorksheetRow row,
        IReadOnlyDictionary<MoePartTimeStudentAssistantAvgSalaryField, int> map,
        MoePartTimeStudentAssistantAvgSalaryField field)
    {
        var value = GetValue(row, map, field);
        if (!string.IsNullOrWhiteSpace(value))
        {
            return value;
        }

        throw new MoePartTimeStudentAssistantAvgSalaryImportException(
        [
            new("MissingCellValue", $"Missing required value for {field}.", row.RowNumber, field.ToString()),
        ]);
    }

    private static string GetValue(
        MoePartTimeStudentAssistantAvgSalaryWorksheetRow row,
        IReadOnlyDictionary<MoePartTimeStudentAssistantAvgSalaryField, int> map,
        MoePartTimeStudentAssistantAvgSalaryField field)
        => map.TryGetValue(field, out var index) && index < row.Cells.Count
            ? row.Cells[index].Trim()
            : string.Empty;

    ErrorCollection<MoePartTimeStudentAssistantAvgSalaryBusinessRulesResult> IStage<MoePartTimeStudentAssistantAvgSalaryValidatedSourceWorkbook, ErrorCollection<MoePartTimeStudentAssistantAvgSalaryBusinessRulesResult>>.Execute(MoePartTimeStudentAssistantAvgSalaryValidatedSourceWorkbook input)
        => MoePartTimeStudentAssistantAvgSalarySeedStageExecution.Execute(
            "ApplyBusinessRules",
            Execute,
            input,
            RequiredContext(),
            static source => source.Source.Rows.Count,
            static output => output.Rows.Count);

    private MoePartTimeStudentAssistantAvgSalarySeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("ShapeTarget")]
public sealed class MoePartTimeStudentAssistantAvgSalaryShapeTargetStage(MoePartTimeStudentAssistantAvgSalarySeedPipelineContext? context = null)
    : IShapeTargetStage<MoePartTimeStudentAssistantAvgSalaryBusinessRulesResult, MoePartTimeStudentAssistantAvgSalaryBatch>
{
    public MoePartTimeStudentAssistantAvgSalaryBatch Execute(MoePartTimeStudentAssistantAvgSalaryBusinessRulesResult input)
        => new(input.Rows, input.UniversityResolutionMode);

    ErrorCollection<MoePartTimeStudentAssistantAvgSalaryBatch> IStage<MoePartTimeStudentAssistantAvgSalaryBusinessRulesResult, ErrorCollection<MoePartTimeStudentAssistantAvgSalaryBatch>>.Execute(MoePartTimeStudentAssistantAvgSalaryBusinessRulesResult input)
        => MoePartTimeStudentAssistantAvgSalarySeedStageExecution.Execute(
            "ShapeTarget",
            Execute,
            input,
            RequiredContext(),
            static source => source.Rows.Count,
            static output => output.Rows.Count);

    private MoePartTimeStudentAssistantAvgSalarySeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("PrepareWrite")]
public sealed class MoePartTimeStudentAssistantAvgSalaryPrepareWriteStage(MoePartTimeStudentAssistantAvgSalarySeedPipelineContext? context = null)
    : IPrepareWriteStage<MoePartTimeStudentAssistantAvgSalaryBatch, MoePartTimeStudentAssistantAvgSalaryWritePlan>
{
    private const string TableName = "MOE_PART_TIME_STUDENT_ASSISTANT_AVG_SALARY";

    public MoePartTimeStudentAssistantAvgSalaryWritePlan Execute(MoePartTimeStudentAssistantAvgSalaryPrepareWriteInput input)
    {
        var rows = input.Batch.Rows.Select((row, index) => new MoePartTimeStudentAssistantAvgSalaryWritePlanRow(
            RptSeq: index,
            TemporaryAssistantImplementationKey: $"DRYRUN-MOE-PART-TIME-STUDENT-ASSISTANT-AVG-SALARY-{index + 1:000000}",
            AssistantImplementationSerialKey: 1,
            Year: row.Year,
            DataSource: row.DataSource,
            UniversityKey: row.UniversityKey,
            WorkingMonth: row.WorkingMonth,
            AssistantType: row.AssistantType,
            SalaryType: row.SalaryType,
            Count: row.Count,
            HaveData: "Y",
            Active: "N",
            TransactionUserKey: "Robot",
            TransactionUserSerialKey: 1)).ToArray();

        return new MoePartTimeStudentAssistantAvgSalaryWritePlan(
            TableName,
            input.DryRun,
            input.Batch.UniversityResolutionMode,
            rows);
    }

    ErrorCollection<MoePartTimeStudentAssistantAvgSalaryWritePlan> IStage<MoePartTimeStudentAssistantAvgSalaryBatch, ErrorCollection<MoePartTimeStudentAssistantAvgSalaryWritePlan>>.Execute(MoePartTimeStudentAssistantAvgSalaryBatch input)
    {
        var pipelineContext = RequiredContext();
        return MoePartTimeStudentAssistantAvgSalarySeedStageExecution.Execute(
            "PrepareWrite",
            Execute,
            new MoePartTimeStudentAssistantAvgSalaryPrepareWriteInput(input, pipelineContext.Request.Target == MoePartTimeStudentAssistantAvgSalaryPersistenceTarget.Json),
            pipelineContext,
            static source => source.Batch.Rows.Count,
            static output => output.Rows.Count);
    }

    private MoePartTimeStudentAssistantAvgSalarySeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("Commit", StageBoundary.Effect)]
public sealed class MoePartTimeStudentAssistantAvgSalaryCommitStage(
    IMoePartTimeStudentAssistantAvgSalaryPersistence persistence,
    MoePartTimeStudentAssistantAvgSalarySeedPipelineContext? context = null)
    : ICommitStage<MoePartTimeStudentAssistantAvgSalaryWritePlan, MoePartTimeStudentAssistantAvgSalaryCommitResult>
{
    public MoePartTimeStudentAssistantAvgSalaryCommitResult Execute(MoePartTimeStudentAssistantAvgSalaryCommitInput input)
        => new(persistence.Commit(input.WritePlan, input.Request), input.WritePlan);

    ErrorCollection<MoePartTimeStudentAssistantAvgSalaryCommitResult> IStage<MoePartTimeStudentAssistantAvgSalaryWritePlan, ErrorCollection<MoePartTimeStudentAssistantAvgSalaryCommitResult>>.Execute(MoePartTimeStudentAssistantAvgSalaryWritePlan input)
    {
        var pipelineContext = RequiredContext();
        return MoePartTimeStudentAssistantAvgSalarySeedStageExecution.Execute(
            "Commit",
            Execute,
            new MoePartTimeStudentAssistantAvgSalaryCommitInput(input, pipelineContext.Request),
            pipelineContext,
            static source => source.WritePlan.Rows.Count,
            static output => output.WritePlan.Rows.Count);
    }

    private MoePartTimeStudentAssistantAvgSalarySeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("ProjectResult")]
public sealed class MoePartTimeStudentAssistantAvgSalaryProjectResultStage(MoePartTimeStudentAssistantAvgSalarySeedPipelineContext? context = null)
    : IProjectResultStage<MoePartTimeStudentAssistantAvgSalaryCommitResult, MoePartTimeStudentAssistantAvgSalaryImportOutcome>
{
    public MoePartTimeStudentAssistantAvgSalaryImportOutcome Execute(MoePartTimeStudentAssistantAvgSalaryProjectResultInput input)
        => Project(input);

    private static MoePartTimeStudentAssistantAvgSalaryImportOutcome Project(MoePartTimeStudentAssistantAvgSalaryProjectResultInput input)
        => new(
            Success: true,
            TableName: input.CommitResult.WritePlan.TableName,
            SourceRowCount: input.SourceRowCount,
            PreparedRowCount: input.CommitResult.Persistence.PreparedRowCount,
            StageTraces: input.StageTraces,
            Issues: [],
            Persistence: input.CommitResult.Persistence);

    MoePartTimeStudentAssistantAvgSalaryImportOutcome IStage<MoePartTimeStudentAssistantAvgSalaryCommitResult, MoePartTimeStudentAssistantAvgSalaryImportOutcome>.Execute(MoePartTimeStudentAssistantAvgSalaryCommitResult input)
    {
        var pipelineContext = RequiredContext();
        var outcome = Project(new MoePartTimeStudentAssistantAvgSalaryProjectResultInput(
            pipelineContext.SourceRowCount,
            pipelineContext.SnapshotStageTraces(),
            input));
        pipelineContext.RecordSuccess("ProjectResult", input.WritePlan.Rows.Count, outcome.PreparedRowCount);
        return outcome with { StageTraces = pipelineContext.SnapshotStageTraces() };
    }

    private MoePartTimeStudentAssistantAvgSalarySeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

public sealed record MoePartTimeStudentAssistantAvgSalaryBusinessRulesResult(
    IReadOnlyList<MoePartTimeStudentAssistantAvgSalaryRow> Rows,
    string UniversityResolutionMode);

public sealed record MoePartTimeStudentAssistantAvgSalaryPrepareWriteInput(
    MoePartTimeStudentAssistantAvgSalaryBatch Batch,
    bool DryRun);

public sealed record MoePartTimeStudentAssistantAvgSalaryProjectResultInput(
    int SourceRowCount,
    IReadOnlyList<MoePartTimeStudentAssistantAvgSalaryStageTrace> StageTraces,
    MoePartTimeStudentAssistantAvgSalaryCommitResult CommitResult);
