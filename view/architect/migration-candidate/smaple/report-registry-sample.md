# Report Registry Sample

## 目的

這份 sample 示範在 composition-based report architecture 中，如何用單一 registry 管理：

- `category + reportId` 映射
- `IComposableReport` 解析
- category list / report list 查詢

這是避免 mapping 分散在 controller、config、service locator 的關鍵。

## 核心設計

### registry 對外介面

```csharp
public interface IReportRegistry
{
    IComposableReport Resolve(string category, string reportId);
    IReadOnlyList<ReportCategoryDto> ListCategories();
    IReadOnlyList<ReportIdentity> ListByCategory(string category);
}
```

## 建議實作

```csharp
public sealed class ReportRegistry : IReportRegistry
{
    private readonly IReadOnlyDictionary<string, IComposableReport> _reports;

    public ReportRegistry(IEnumerable<IComposableReport> reports)
    {
        _reports = reports.ToDictionary(
            x => BuildKey(x.Identity.Category, x.Identity.ReportId),
            x => x,
            StringComparer.OrdinalIgnoreCase);
    }

    public IComposableReport Resolve(string category, string reportId)
    {
        var key = BuildKey(category, reportId);
        if (_reports.TryGetValue(key, out var report))
            return report;

        throw new KeyNotFoundException($"Report not found: {category}/{reportId}");
    }

    public IReadOnlyList<ReportCategoryDto> ListCategories()
    {
        return _reports.Values
            .Select(x => x.Identity.Category)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(x => x)
            .Select(x => new ReportCategoryDto { Name = x })
            .ToList();
    }

    public IReadOnlyList<ReportIdentity> ListByCategory(string category)
    {
        return _reports.Values
            .Where(x => string.Equals(x.Identity.Category, category, StringComparison.OrdinalIgnoreCase))
            .Select(x => x.Identity)
            .OrderBy(x => x.ReportId)
            .ToList();
    }

    private static string BuildKey(string category, string reportId)
        => $"{category}::{reportId}";
}
```

## DI 註冊方式

```csharp
services.AddSingleton<IComposableReport, StatStudentReport>();
services.AddSingleton<IComposableReport, StatSuspendStudentReport>();
services.AddSingleton<IComposableReport, AccountingPublicFinanceRatioReport>();
services.AddSingleton<IReportRegistry, ReportRegistry>();
```

設計重點：

- registry 不自己 new report
- report 由 DI 建構
- registry 只做索引與解析

## Web / API 使用方式

### API controller 使用方式

```csharp
public sealed class ReportMetadataController : ControllerBase
{
    private readonly IReportRegistry _registry;

    public ReportMetadataController(IReportRegistry registry)
    {
        _registry = registry;
    }

    [HttpGet("/api/v1/report/categories/{category}/{report}/headers")]
    public async Task<IActionResult> GetHeaders(string category, string report, CancellationToken ct)
    {
        var composableReport = _registry.Resolve(category, report);
        var context = new ReportContext
        {
            Identity = composableReport.Identity
        };

        var headers = await composableReport.Headers.GetHeadersAsync(context, ct);
        return Ok(new { version = composableReport.Identity.Version, headers });
    }
}
```

### catalog endpoint 使用方式

```csharp
[HttpGet("/api/v1/report/categories")]
public IActionResult GetCategories()
{
    return Ok(new { categories = _registry.ListCategories() });
}

[HttpGet("/api/v1/report/categories/{category}")]
public IActionResult GetReports(string category)
{
    return Ok(new { reports = _registry.ListByCategory(category) });
}
```

## 與舊架構比較

### 舊架構常見映射位置

- route name
- controller name
- `RptType`
- `FormModel.ControllerName`
- `DefinitionCollection`
- `SBR_REPORT_DISPLAY.REPORT_ID`

### 新架構收斂後

所有外部解析都先經過：

```text
category + reportId
-> IReportRegistry
-> IComposableReport
-> specific provider
```

這樣的好處：

- mapping 單一
- 可測試
- 不依賴 controller class naming
- 對 `report.web` / `report.api` 都是統一入口

## 建議的 metadata 來源整合

registry 不一定要自己保存完整 metadata，但它至少要掌握：

- category
- reportId
- version

若需要更完整的 catalog，可延伸成：

```csharp
public interface IReportCatalogProvider
{
    Task<IReadOnlyList<ReportCategoryDto>> GetCategoriesAsync(CancellationToken ct);
    Task<IReadOnlyList<ReportCatalogItemDto>> GetReportsAsync(string category, CancellationToken ct);
}
```

此時 registry 專心做解析，catalog provider 專心做展示資料。

## 測試重點

這個 registry 至少要驗證：

1. 相同 `category + reportId` 不可重複註冊
2. 查無報表時有明確錯誤
3. category 查詢大小寫規則一致
4. registry 不會偷偷建構具副作用物件

## 最後結論

若 composition-based report architecture 要真正落地，`IReportRegistry` 幾乎是必要元件。

它的角色不是業務邏輯中心，而是：

- mapping 中央化
- 解析一致化
- 降低其他人找不到報表入口的成本
