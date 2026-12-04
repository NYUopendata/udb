# Definition Provider Sample

## 目的

這份 sample 示範如何把舊報表的統計定義來源，例如：

- `DefinitionCollection`
- static json fallback
- 匯出統計說明

收斂成新架構中的 `IReportDefinitionProvider`。

重點是讓統計定義成為 API 可回傳的結構化資源，而不是只存在於 controller 注入物件、靜態檔案或局部 view。

## 想解決的問題

舊架構中，統計定義常常分散在：

- `StatStudentDefinitionCollection`
- `...DefinitionCollection`
- `Static/udata/json/...`
- 匯出統計說明
- 畫面說明區塊

這種模式的問題是：

- 定義來源不集中
- API 難以直接提供巢狀 definition tree
- 畫面與匯出說明可能不同步

## 新架構收斂方式

```text
legacy definition source
-> legacy definition adapter
-> IReportDefinitionProvider
-> ReportDefinitionDto[]
-> report.api /definitions endpoint
```

## 建議介面

```csharp
public interface IReportDefinitionProvider
{
    Task<IReadOnlyList<ReportDefinitionDto>> GetDefinitionsAsync(ReportContext context, CancellationToken ct);
}
```

## DTO 建議

```csharp
public sealed class ReportDefinitionDto
{
    public string Title { get; init; } = string.Empty;
    public IReadOnlyList<ReportDefinitionItemDto> Items { get; init; }
        = Array.Empty<ReportDefinitionItemDto>();
}

public sealed class ReportDefinitionItemDto
{
    public string Description { get; init; } = string.Empty;
    public IReadOnlyList<ReportDefinitionItemDto> Items { get; init; }
        = Array.Empty<ReportDefinitionItemDto>();
    public IReadOnlyList<ReportAttachDto> Attach { get; init; }
        = Array.Empty<ReportAttachDto>();
}

public sealed class ReportAttachDto
{
    public string Type { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
    public string Value { get; init; } = string.Empty;
}
```

## `StatStudent` sample

```csharp
public sealed class StatStudentDefinitionProvider : IReportDefinitionProvider
{
    private readonly IStatStudentLegacyDefinitionAdapter _adapter;

    public StatStudentDefinitionProvider(IStatStudentLegacyDefinitionAdapter adapter)
    {
        _adapter = adapter;
    }

    public Task<IReadOnlyList<ReportDefinitionDto>> GetDefinitionsAsync(ReportContext context, CancellationToken ct)
    {
        var definitions = _adapter.BuildDefinitions(context);
        return Task.FromResult<IReadOnlyList<ReportDefinitionDto>>(definitions);
    }
}
```

## adapter 範例

```csharp
public interface IStatStudentLegacyDefinitionAdapter
{
    IReadOnlyList<ReportDefinitionDto> BuildDefinitions(ReportContext context);
}
```

```csharp
public sealed class StatStudentLegacyDefinitionAdapter : IStatStudentLegacyDefinitionAdapter
{
    public IReadOnlyList<ReportDefinitionDto> BuildDefinitions(ReportContext context)
    {
        var fileDefinitions = TryLoadFromStaticJson(context);
        if (fileDefinitions.Count > 0)
            return fileDefinitions;

        return BuildFallbackDefinitions();
    }

    private static IReadOnlyList<ReportDefinitionDto> TryLoadFromStaticJson(ReportContext context)
    {
        // sample only: 實作上可依學年 / category / reportId 組路徑
        return Array.Empty<ReportDefinitionDto>();
    }

    private static IReadOnlyList<ReportDefinitionDto> BuildFallbackDefinitions()
    {
        return new[]
        {
            new ReportDefinitionDto
            {
                Title = "學年度",
                Items = new[]
                {
                    new ReportDefinitionItemDto
                    {
                        Description = "係指【學年度】為篩選條件。"
                    }
                }
            },
            new ReportDefinitionDto
            {
                Title = "在學學生數",
                Items = new[]
                {
                    new ReportDefinitionItemDto
                    {
                        Description = "係指學校當學年度具備正式學籍之在學學生總人數，包括男、女。"
                    },
                    new ReportDefinitionItemDto
                    {
                        Description = "本欄位不包括無學籍學生、休退學生、學分班、交換生等。"
                    }
                }
            }
        };
    }
}
```

## 舊系統來源對位

`StatStudent` 舊系統定義來源可能來自：

- `StatStudentDefinitionCollection`
- `Static/udata/json/{CurrentAcademicYear}/學生類/StatStudent.json`
- `ExportStatisticalDefinition(...)`

新架構下，這些來源必須被整理成：

- `ReportDefinitionDto[]`

## 設計重點

### 1. API 回傳的是 definition tree，不是 HTML 片段

舊系統的統計說明常常最後才在 view 中長成表格或清單。

新架構中，API 應先回傳：

- title
- item description
- nested items
- attachments

render 交給 `report.web`。

### 2. static json 只能是來源，不是 contract

舊 `Static/udata/json/...` 可以保留作來源，但它不應直接決定外部 API shape。

應由 adapter 將其轉成標準 DTO。

### 3. 畫面與匯出應共享同一份 definition semantic model

不論最後是：

- definition section
- export statistical notes
- downloadable document

都應該以同一份 definition tree 為語意來源。

## 與舊架構差異

### 舊架構

- definition 常綁在特定 controller 或 collection 類別
- static json fallback 對外不可見
- 畫面與匯出說明來源不一定一致

### 新架構

- `IReportDefinitionProvider` 輸出統一定義樹
- `report.api` 提供 `/definitions`
- `report.web` 可直接 render 統計說明區塊

## 測試重點

至少要驗證：

1. static json 與 fallback 是否能一致投影成 DTO
2. 巢狀 item 結構是否正確
3. attach 資訊是否完整
4. provider 不應直接輸出 HTML 或 view-specific 結構

## 最後結論

`IReportDefinitionProvider` 是把舊統計說明從 controller/collection/static file 模式，提升成 API-first 報表資源的關鍵元件。

若這層做好：

- `report.web` 可直接動態 render definition
- `report.api` 可穩定提供 `/definitions`
- 定義來源不再散落於 collection 類別與 view 之間
