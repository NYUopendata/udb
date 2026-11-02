# Composition-Based Report Architecture Draft

## 目標

這份草案把「一張報表」從舊式深度繼承鏈，改成由多個單一職責元件組合而成的結構。

核心目標：

- 不再讓報表功能依賴 `BaseController -> BaseService -> BaseProvider` 式深繼承
- 將報表基本資料、選單、標題、定義、資料存取拆成單一職責
- 透過統一 interface + mapping registry + composition root 合成一張報表
- 降低新增報表與理解現有報表的門檻

## 核心概念

### 一張報表不是一個類別，而是一個組合結果

新架構下，一張報表應該由下列元件組成：

- identity
- metadata provider
- filter provider
- header provider
- definition provider
- query provider
- export provider

也就是：

```text
Report
= ReportIdentity
+ Metadata
+ Filters
+ Headers
+ Definitions
+ Query
+ Export
```

## 介面切分

## 1. 報表識別

```csharp
public sealed class ReportIdentity
{
    public string Category { get; init; } = string.Empty;
    public string ReportId { get; init; } = string.Empty;
    public string Version { get; init; } = string.Empty;
}
```

用途：

- 作為 registry key
- 作為 API route 的對應資源識別

## 2. 報表基本資料

```csharp
public interface IReportMetadataProvider
{
    Task<ReportMetadataDto> GetMetadataAsync(ReportContext context, CancellationToken ct);
}
```

責任：

- 報表名稱
- 說明
- tags
- 版本
- 附件資訊

## 3. 選單 / 查詢條件

```csharp
public interface IReportFilterProvider
{
    Task<IReadOnlyList<ReportFilterDto>> GetFiltersAsync(ReportContext context, CancellationToken ct);
}
```

責任：

- 提供 filter schema
- 提供 select option collection
- 不直接做資料查詢

## 4. 表格標題

```csharp
public interface IReportHeaderProvider
{
    Task<IReadOnlyList<ReportHeaderDto>> GetHeadersAsync(ReportContext context, CancellationToken ct);
}
```

責任：

- 提供多層表頭樹
- 不負責 render

## 5. 定義 / 統計說明

```csharp
public interface IReportDefinitionProvider
{
    Task<IReadOnlyList<ReportDefinitionDto>> GetDefinitionsAsync(ReportContext context, CancellationToken ct);
}
```

責任：

- 提供統計說明樹
- 可含附件或連結

## 6. 資料查詢

```csharp
public interface IReportQueryProvider
{
    Task<PagedReportResultDto> QueryAsync(ReportQueryRequest request, CancellationToken ct);
}
```

責任：

- 接收統一 query request
- 回傳統一 paging result
- 內部可呼叫舊 service / repository / query object

## 7. 匯出 / 下載

```csharp
public interface IReportExportProvider
{
    Task<IReadOnlyList<ReportExportOptionDto>> GetExportOptionsAsync(ReportContext context, CancellationToken ct);
    Task<ReportExportResultDto> ExportAsync(ReportExportRequest request, CancellationToken ct);
}
```

責任：

- 定義可匯出格式
- 執行匯出或回傳下載資訊

## 8. 報表組合入口

```csharp
public interface IComposableReport
{
    ReportIdentity Identity { get; }
    IReportMetadataProvider Metadata { get; }
    IReportFilterProvider Filters { get; }
    IReportHeaderProvider Headers { get; }
    IReportDefinitionProvider Definitions { get; }
    IReportQueryProvider Query { get; }
    IReportExportProvider Export { get; }
}
```

這個介面不是要做業務邏輯，而是把一張報表需要的能力明確收攏成單一組合物件。

## 物件關係

```mermaid
classDiagram
    class ReportIdentity
    class IComposableReport
    class IReportMetadataProvider
    class IReportFilterProvider
    class IReportHeaderProvider
    class IReportDefinitionProvider
    class IReportQueryProvider
    class IReportExportProvider
    class ReportRegistry
    class ReportContext
    class ReportQueryRequest

    IComposableReport --> ReportIdentity
    IComposableReport --> IReportMetadataProvider
    IComposableReport --> IReportFilterProvider
    IComposableReport --> IReportHeaderProvider
    IComposableReport --> IReportDefinitionProvider
    IComposableReport --> IReportQueryProvider
    IComposableReport --> IReportExportProvider
    ReportRegistry --> IComposableReport
    IReportMetadataProvider --> ReportContext
    IReportFilterProvider --> ReportContext
    IReportHeaderProvider --> ReportContext
    IReportDefinitionProvider --> ReportContext
    IReportQueryProvider --> ReportQueryRequest
```

## 組合方式

## 1. Report Registry

需要一個唯一註冊中心做 `category + reportId` 映射：

```csharp
public interface IReportRegistry
{
    IComposableReport Resolve(string category, string reportId);
    IReadOnlyList<ReportIdentity> ListByCategory(string category);
    IReadOnlyList<ReportCategoryDto> ListCategories();
}
```

責任：

- 統一管理 mapping
- 避免 mapping 分散在 controller / config / service locator

## 2. Composition Root

在 DI 啟動時註冊：

- 每個 provider implementation
- 每張報表的 `IComposableReport`
- registry

範例概念：

```csharp
services.AddSingleton<IComposableReport, StatStudentReport>();
services.AddSingleton<IComposableReport, StatSuspendStudentReport>();
services.AddSingleton<IReportRegistry, ReportRegistry>();
```

## 3. 單張報表實作

```csharp
public sealed class StatStudentReport : IComposableReport
{
    public ReportIdentity Identity => new()
    {
        Category = "學生類",
        ReportId = "StatStudent",
        Version = "1.0"
    };

    public IReportMetadataProvider Metadata { get; }
    public IReportFilterProvider Filters { get; }
    public IReportHeaderProvider Headers { get; }
    public IReportDefinitionProvider Definitions { get; }
    public IReportQueryProvider Query { get; }
    public IReportExportProvider Export { get; }

    public StatStudentReport(
        StatStudentMetadataProvider metadata,
        StatStudentFilterProvider filters,
        StatStudentHeaderProvider headers,
        StatStudentDefinitionProvider definitions,
        StatStudentQueryProvider query,
        StatStudentExportProvider export)
    {
        Metadata = metadata;
        Filters = filters;
        Headers = headers;
        Definitions = definitions;
        Query = query;
        Export = export;
    }
}
```

這種設計的重點是：

- 沒有 deep inheritance
- 每個 provider 只管一件事
- 最終再用 composition 合成報表

## 建議的共用上下文

```csharp
public sealed class ReportContext
{
    public ReportIdentity Identity { get; init; } = new();
    public string Locale { get; init; } = "zh-TW";
    public bool IsAuthenticated { get; init; }
    public string? UserId { get; init; }
    public IReadOnlyDictionary<string, string?> RuntimeParameters { get; init; }
        = new Dictionary<string, string?>();
}
```

用途：

- metadata / header / filter / definition provider 共用同一個上下文
- 避免每個 provider 自己去抓 `HttpContext` 或全域狀態

## request / response 標準化

## Query Request

```csharp
public sealed class ReportQueryRequest
{
    public ReportIdentity Identity { get; init; } = new();
    public int PageIndex { get; init; } = 1;
    public int PageSize { get; init; } = 50;
    public IReadOnlyDictionary<string, object?> Filters { get; init; }
        = new Dictionary<string, object?>();
}
```

## Query Result

```csharp
public sealed class PagedReportResultDto
{
    public int Index { get; init; }
    public int Size { get; init; }
    public int TotalItems { get; init; }
    public IReadOnlyList<IDictionary<string, object?>> Results { get; init; }
        = Array.Empty<IDictionary<string, object?>>();
}
```

## 舊系統接軌方式

新架構不是不允許舊邏輯存在，而是要把舊邏輯封裝在 provider 內部。

範例：

```text
StatStudentQueryProvider
-> adapter to old ReadOnlyAppReportService<StatStudentViewModel>
-> old domain/service/repository chain
-> map to PagedReportResultDto
```

重點：

- `report.web` 不認識舊 `ViewModel`
- `report.api` 對外不暴露舊泛型服務
- 舊差異被收斂在 query provider 或 definition/header/filter provider 內

## 與舊架構的差異

### 舊架構

```text
Controller
-> BaseController
-> AppService
-> ReadOnlyReportService
-> Domain Provider
```

### 新架構

```text
Registry
-> IComposableReport
-> Metadata / Filter / Header / Definition / Query / Export providers
-> old adapters only when necessary
```

差異在於：

- 舊架構靠繼承共享行為
- 新架構靠組合共享 contract

## 這種設計的優點

- 單一職責清楚
- 更容易測試單一 provider
- 容易替換某一塊能力，不影響整張報表
- 新人只需理解 registry、descriptor、provider contract

## 要避免的壞味道

### 1. God provider

不要做一個 provider 同時處理 metadata、headers、query。

### 2. God registry

registry 只做映射與解析，不做查詢邏輯。

### 3. 偽組合真繼承

不要表面上叫 provider，實際上還是 `BaseProvider<T>` 連續繼承 4 層。

### 4. Web 直接選實作類別

`report.web` 不應直接知道 `StatStudentQueryProvider` 這些類別名稱，只能透過 report identity 與 API contract 操作。

## 建議的最小落地步驟

1. 先定義 `ReportIdentity`、`ReportContext`、`ReportQueryRequest`、`PagedReportResultDto`
2. 再定義 6 類 provider interface
3. 建立 `IComposableReport` 與 `IReportRegistry`
4. 先用 1 張報表做 spike，例如 `StatStudent`
5. 驗證 filters / headers / definitions / query / export 是否都能獨立替換

## 最後結論

這個 composition-based 草案是合理的，而且比深度繼承更適合你要的目標：

- 降低實作複雜度
- 降低其他人上手門檻
- 把舊系統差異收斂到小範圍 adapter

真正的成功關鍵不是「用了 interface」，而是：

- interface 要小
- registry 要單一
- provider 要單責
- 對外 contract 要穩定
