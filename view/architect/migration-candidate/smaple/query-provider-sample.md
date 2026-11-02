# Query Provider Sample

## 目的

這份 sample 示範如何把舊 `ReadOnlyAppReportService<TViewModel>` / `IStatStudentService` 這類查詢鏈，收斂成新架構中的 `IReportQueryProvider`。

重點不是改寫舊邏輯，而是把它包進單一查詢邊界，對外輸出統一 `PagedReportResultDto`。

## 想解決的問題

舊架構中，單張報表資料查詢通常會經過：

```text
Controller
-> ReportBaseController<TViewModel>
-> IReadOnlyAppService<TViewModel>
-> ReadOnlyAppReportService<TViewModel>
-> IReadOnlyReportService<TViewModel>
-> Domain Service
-> Repository / View
```

這條鏈對新架構最大問題不是它不能用，而是它不能直接暴露給 `report.web`。

## 新架構收斂方式

```text
report.api
-> IReportQueryProvider
-> old adapter
-> ReadOnlyAppReportService<TViewModel> / old service chain
-> map to PagedReportResultDto
```

## 建議介面

```csharp
public interface IReportQueryProvider
{
    Task<PagedReportResultDto> QueryAsync(ReportQueryRequest request, CancellationToken ct);
}
```

## `StatStudent` sample

```csharp
public sealed class StatStudentQueryProvider : IReportQueryProvider
{
    private readonly IReadOnlyAppService<StatStudentViewModel> _readOnlyAppService;

    public StatStudentQueryProvider(IReadOnlyAppService<StatStudentViewModel> readOnlyAppService)
    {
        _readOnlyAppService = readOnlyAppService;
    }

    public Task<PagedReportResultDto> QueryAsync(ReportQueryRequest request, CancellationToken ct)
    {
        var legacyParameter = BuildLegacyParameter(request);
        var rows = _readOnlyAppService.GetAll(legacyParameter).ToList();

        var totalItems = rows.Count;
        var pagedRows = rows
            .Skip((request.PageIndex - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(MapRow)
            .ToList();

        return Task.FromResult(new PagedReportResultDto
        {
            Index = request.PageIndex,
            Size = request.PageSize,
            TotalItems = totalItems,
            Results = pagedRows
        });
    }

    private static string BuildLegacyParameter(ReportQueryRequest request)
    {
        var payload = new
        {
            PageNumber = request.PageIndex,
            PageSize = request.PageSize,
            Year = request.Filters.TryGetValue("year", out var year) ? year : null,
            BuildType = request.Filters.TryGetValue("buildType", out var buildType) ? buildType : null,
            UniversityType = request.Filters.TryGetValue("universityType", out var universityType) ? universityType : null,
            UniversityKey = request.Filters.TryGetValue("universityKey", out var universityKey) ? universityKey : null,
            DepartmentName = request.Filters.TryGetValue("departmentName", out var departmentName) ? departmentName : null,
            EduSystem = request.Filters.TryGetValue("eduSystem", out var eduSystem) ? eduSystem : null
        };

        return JsonSerializer.Serialize(payload);
    }

    private static IDictionary<string, object?> MapRow(StatStudentViewModel row)
    {
        return new Dictionary<string, object?>
        {
            ["year"] = row.YEAR,
            ["buildType"] = row.BUILD_TYPE,
            ["universityType"] = row.UNIVERSITY_TYPE,
            ["universityName"] = row.UNIVERSITY_CHT_NAME,
            ["departmentName"] = row.ISCED_NAME,
            ["educationSystem"] = row.HEIP_EDU_SYSTEM_NAME,
            ["subtotal"] = row.STUDENT_COUNT,
            ["male"] = row.MALE_COUNT,
            ["female"] = row.FEMALE_COUNT
        };
    }
}
```

## 關鍵設計點

### 1. 新舊 request 分離

- `report.api` 對外只接受 `ReportQueryRequest`
- 舊系統需要的 JSON parameter 在 provider 內部轉換

這樣可以避免：

- `report.web` 被迫知道舊 `ParameterRequest` 格式
- API contract 跟舊 DTO 綁死

### 2. 新舊 response 分離

- 舊系統回傳 `StatStudentViewModel`
- 新 API 對外回傳 `PagedReportResultDto`

這樣可以避免：

- 前端被舊 ViewModel 欄位命名綁架
- 不同報表的 legacy model 直接外漏

### 3. provider 是 anti-corruption layer

`StatStudentQueryProvider` 的價值不在於「多包一層」，而在於它把：

- request mapping
- old service call
- response mapping

收斂成單一責任物件。

## 如果要更乾淨

若不想讓 provider 本身知道太多 legacy mapping，可再拆成：

```text
StatStudentQueryProvider
-> IStatStudentLegacyQueryAdapter
-> IReadOnlyAppService<StatStudentViewModel>
```

例如：

```csharp
public interface IStatStudentLegacyQueryAdapter
{
    string BuildLegacyParameter(ReportQueryRequest request);
    PagedReportResultDto ToPagedResult(IReadOnlyList<StatStudentViewModel> rows, ReportQueryRequest request);
}
```

這樣可把 provider 再縮小成 orchestration。

## 與舊架構的差異

### 舊架構

- controller 發出查詢
- 依賴基底類別做 paging / filter
- response 主要面向 MVC partial render

### 新架構

- API provider 收 query request
- provider 決定如何接舊系統
- response 一律轉成統一 API contract

## 測試重點

這個 sample 至少要驗證：

1. `ReportQueryRequest` 能正確轉成 legacy parameter
2. paging 行為與舊系統預期一致
3. `StatStudentViewModel` 能正確映射成 API result row
4. 舊查詢失敗時，provider 能回傳一致錯誤語意

## 最後結論

`IReportQueryProvider` 是把舊查詢鏈隔離起來的核心元件。

若這層做得好：

- `report.web` 不用知道舊查詢格式
- `report.api` 對外維持統一 contract
- 舊查詢邏輯仍可逐步替換，而不需要一次重寫全部報表
