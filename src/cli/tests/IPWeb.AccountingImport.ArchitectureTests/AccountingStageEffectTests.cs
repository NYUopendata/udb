using System.Reflection;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Governance;

namespace IPWeb.AccountingImport.ArchitectureTests;

public sealed class AccountingStageEffectTests
{
    private static readonly string[] Roles =
    [
        "ReadSource", "Validate", "ApplyBusinessRules", "ShapeTarget",
        "PrepareWrite", "Commit", "ProjectResult",
    ];

    public static IEnumerable<object[]> AccountingStages()
        => typeof(CashFlowsImporter).Assembly.GetTypes()
            .Where(type => type.Namespace == typeof(CashFlowsImporter).Namespace)
            .Where(type => type.GetCustomAttribute<StageAttribute>() is not null)
            .OrderBy(type => type.FullName, StringComparer.Ordinal)
            .Select(type => new object[] { type });

    /// <summary>驗證十條會計 pipeline 的七角色皆納入效果保護，避免遺漏或空集合誤通過。</summary>
    [Fact]
    public void Effect_guard_covers_ten_stages_per_canonical_role()
    {
        var attributes = AccountingStages()
            .Select(row => ((Type)row[0]).GetCustomAttribute<StageAttribute>()!)
            .ToArray();
        Assert.Equal(70, attributes.Length);
        Assert.Equal(Roles.OrderBy(role => role), attributes.Select(a => a.Name).Distinct().OrderBy(role => role));
        foreach (var role in Roles)
            Assert.Equal(10, attributes.Count(attribute => attribute.Name == role));
    }

    /// <summary>驗證來源讀取、唯讀學校查詢與提交宣告 Effect，其餘純轉換角色維持 Pure。</summary>
    [Theory]
    [MemberData(nameof(AccountingStages))]
    public void Accounting_stage_effect_matches_external_resource_boundary(Type stage)
    {
        var attribute = stage.GetCustomAttribute<StageAttribute>()!;
        var expected = attribute.Name is "ReadSource" or "ApplyBusinessRules" or "Commit"
            ? StageBoundary.Effect
            : StageBoundary.Pure;
        Assert.Equal(expected, attribute.Boundary);
    }
}
