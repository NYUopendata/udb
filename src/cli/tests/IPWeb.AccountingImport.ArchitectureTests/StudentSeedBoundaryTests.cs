using System.Reflection;
using ArchUnitNET.Domain;
using ArchUnitNET.Loader;
using ArchUnitNET.xUnit;
using IPWeb.AccountingImport.Cli.Student;
using IPWeb.AccountingImport.Contracts.Student;
using static ArchUnitNET.Fluent.ArchRuleDefinition;

namespace IPWeb.AccountingImport.ArchitectureTests;

public sealed class StudentSeedBoundaryTests
{
    private static readonly Architecture Architecture = new ArchLoader()
        .LoadAssemblies(typeof(StatForeignStudentStatisticsImporter).Assembly,
            typeof(IStatForeignStudentStatisticsPersistence).Assembly)
        .Build();

    /// <summary>
    /// 測試目標：確認所有學生 importer 僅持有對應 Seed pipeline，避免保留第二套編排相依。
    /// </summary>
    [Fact]
    public void Student_importers_hold_only_their_seed_pipeline()
    {
        var assembly = typeof(StatForeignStudentStatisticsImporter).Assembly;
        var importers = assembly.GetTypes()
            .Where(static type => type.IsPublic && type.Namespace == "IPWeb.AccountingImport.Cli.Student"
                && type.Name.EndsWith("Importer", StringComparison.Ordinal))
            .ToArray();

        Assert.NotEmpty(importers);
        foreach (var importer in importers)
        {
            var pipelineName = $"{importer.Namespace}.{importer.Name[..^"Importer".Length]}SeedPipeline";
            var pipeline = assembly.GetType(pipelineName);
            Assert.NotNull(pipeline);
            var field = Assert.Single(importer.GetFields(BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance));
            Assert.Equal(pipeline, field.FieldType);
        }
    }

    /// <summary>
    /// 測試目標：確認境外學生 importer 不直接呼叫 stage helper、reader 或 persistence 執行資料流程。
    /// </summary>
    [Fact]
    public void Foreign_student_importer_does_not_call_stage_implementations_or_commit_port()
    {
        Classes().That().Are(typeof(StatForeignStudentStatisticsImporter)).Should().NotCallAny(
            MethodMembers().That().AreDeclaredIn(typeof(StatForeignStudentStatisticsPipelineStages)))
            .Check(Architecture);
        Classes().That().Are(typeof(StatForeignStudentStatisticsImporter)).Should().NotCallAny(
            MethodMembers().That().AreDeclaredIn(typeof(StatForeignStudentStatisticsWorksheetReader))
                .And().HaveNameContaining("Read"))
            .Check(Architecture);
        Classes().That().Are(typeof(StatForeignStudentStatisticsImporter)).Should().NotCallAny(
            MethodMembers().That().AreDeclaredIn(typeof(IStatForeignStudentStatisticsPersistence)))
            .Check(Architecture);
    }
}
