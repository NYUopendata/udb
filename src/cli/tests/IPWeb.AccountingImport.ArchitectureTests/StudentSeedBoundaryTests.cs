using System.Reflection;
using ArchUnitNET.Domain;
using ArchUnitNET.Loader;
using ArchUnitNET.xUnit;
using IPWeb.AccountingImport.Cli.Student;
using IPWeb.AccountingImport.Cli.Queries;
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
        Assert.Null(typeof(StatForeignStudentStatisticsImporter).Assembly.GetType(
            "IPWeb.AccountingImport.Cli.Student.StatForeignStudentStatisticsPipelineStages"));
        Classes().That().Are(typeof(StatForeignStudentStatisticsImporter)).Should().NotCallAny(
            MethodMembers().That().AreDeclaredIn(typeof(StatForeignStudentStatisticsWorksheetReader))
                .And().HaveNameContaining("Read"))
            .Check(Architecture);
        Classes().That().Are(typeof(StatForeignStudentStatisticsImporter)).Should().NotCallAny(
            MethodMembers().That().AreDeclaredIn(typeof(IStatForeignStudentStatisticsPersistence)))
            .Check(Architecture);
    }
    /// <summary>測試目標：報表 resolver 僅依賴 QueryService，不能取得 SQL 或 connection 的執行入口。</summary>
    [Fact]
    public void Foreign_report_master_resolver_does_not_execute_sql()
    {
        Classes().That().Are(typeof(DapperStatForeignStudentStatisticsRptMstKeyResolver)).Should().NotCallAny(
            MethodMembers().That().AreDeclaredIn(typeof(Dapper.SqlMapper))).Check(Architecture);
        var ctor = Assert.Single(typeof(DapperStatForeignStudentStatisticsRptMstKeyResolver).GetConstructors());
        Assert.Equal(typeof(IStatForeignStudentStatisticsReportMasterQueryService), Assert.Single(ctor.GetParameters()).ParameterType);
    }
}
