using IPWeb.AccountingImport.Cli.Teacher;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class TeacherClassHourShapeTests
{
    [Fact]
    public void Shape_target_projects_all_45_columns_with_approved_defaults_and_aliases()
    {
        var raw = new TeacherClassHourRow(4, "114", "1", "0001", "某師", "F", "TW", "編制內", "Full", "011", "某系", null, null, "一般教師", "", "教授", "0.50", "續聘", null, "新聘", "學術單位");
        var business = Assert.Single(new TeacherClassHourApplyBusinessRulesStage().Execute([raw], TeacherClassHourSourceKind.Hedb));
        var target = Assert.Single(new TeacherClassHourShapeTargetStage().Execute([business]));
        var columns = Assert.IsAssignableFrom<IReadOnlyDictionary<string, object?>>(target.Columns);
        Assert.Equal(45, columns.Count);
        Assert.Equal("N", columns["ACTIVE"]);
        Assert.Equal("N", columns["EXTERNAL_TEACHER_ID"]);
        Assert.Equal("N", columns["EXTERNAL_DEPARTMENT_ID"]);
        Assert.Equal("011", columns["ISCED_ID"]);
        Assert.Null(columns["HOST_HIRES_ID"]);
        Assert.Equal("Newhire", columns["ADJUNT_TEACHER_APPOINTMENT_STATUS"]);
        Assert.Equal(0.50m, columns["CLASS_HOUR"]);
        Assert.Equal("-", columns["BIRTH_DATE"]);
        Assert.Equal("N", columns["ACTIVE"]);
    }

    [Fact]
    public void Present_but_empty_isced_id_remains_empty_like_legacy_import()
    {
        var raw = new TeacherClassHourRow(4, "114", "1", "0001", "某師", "F", "TW", "編制內", "Full", "", "某系", null, null, "一般教師", "", "教授", "0", "續聘", null, "", "學術單位");
        var business = Assert.Single(new TeacherClassHourApplyBusinessRulesStage().Execute([raw], TeacherClassHourSourceKind.Hedb));
        var target = Assert.Single(new TeacherClassHourShapeTargetStage().Execute([business]));
        Assert.Equal("", target.Columns!["ISCED_ID"]);
        Assert.Equal("", target.Columns["TEMPORARILY"]);
    }
}
