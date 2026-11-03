using IPWeb.AccountingImport.Cli.Teacher;
using Infrastructure.Seed.DataPipeline;
using System.Reflection;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class TeacherClassHourArchitectureTests
{
    [Fact]
    public void Tracked_pipeline_exposes_seven_ordered_stage_contracts()
    {
        var stages = new (Type Type, string Name, string Contract)[]
        {
            (typeof(TeacherClassHourTrackedReadSourceStage), "ReadSource", "IReadSourceStage`2"),
            (typeof(TeacherClassHourTrackedValidateStage), "Validate", "IValidateStage`2"),
            (typeof(TeacherClassHourTrackedApplyBusinessRulesStage), "ApplyBusinessRules", "IApplyBusinessRulesStage`2"),
            (typeof(TeacherClassHourTrackedShapeTargetStage), "ShapeTarget", "IShapeTargetStage`2"),
            (typeof(TeacherClassHourTrackedPrepareWriteStage), "PrepareWrite", "IPrepareWriteStage`2"),
            (typeof(TeacherClassHourTrackedCommitStage), "Commit", "ICommitStage`2"),
            (typeof(TeacherClassHourTrackedProjectResultStage), "ProjectResult", "IProjectResultStage`2")
        };

        var field = typeof(TeacherClassHourImporter).GetField("Definition", BindingFlags.Static | BindingFlags.NonPublic);
        var graph = Assert.IsType<TrackedPipelineDefinition<TeacherClassHourImportInput, TeacherClassHourResult>>(field!.GetValue(null));
        Assert.Equal("teacher.class_hour.import", graph.Name);
        Assert.Equal(stages.Select(s => s.Type), graph.Nodes.Select(node => node.StageType));
        Assert.Equal(stages.Select(s => s.Name), graph.Nodes.Select(node => node.Role.ToString()));
        Assert.Equal(Enumerable.Range(1, 7), graph.Nodes.Select(node => node.Order));
        Assert.Equal(7, stages.Length);
        foreach (var (type, name, contract) in stages)
        {
            var stage = Assert.Single(type.GetCustomAttributesData(), a => a.AttributeType.Name == "StageAttribute");
            Assert.Equal(name, stage.ConstructorArguments[0].Value);
            Assert.Contains(type.GetInterfaces(), i => i.IsGenericType && i.GetGenericTypeDefinition().Name == contract);
            Assert.Single(type.GetMethods(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance |
                System.Reflection.BindingFlags.DeclaredOnly), m => m.Name == "Execute");
        }
    }
}
