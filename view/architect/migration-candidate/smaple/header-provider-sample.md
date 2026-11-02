# Header Provider Sample

## 目的

這份 sample 示範如何把舊報表的表頭來源，例如：

- `ReadOnlyAppReportService.ExportSheetHeader(...)`
- `ReportDisplayForm.GetExportSheetColumn(...)`
- 舊畫面或匯出欄位設定

收斂成新架構中的 `IReportHeaderProvider`。

重點是讓表頭成為 API 可回傳的結構化資源，而不是只存在於匯出欄位設定或畫面 HTML。

## 想解決的問題

舊架構中，表頭資訊常常分散在：

- 匯出欄位陣列
- 匯出表頭陣列
- partial view
- 額外 helper

這種模式的問題是：

- Web 難以做動態表頭 render
- API 難以直接提供多層 header tree
- 匯出與畫面表頭邏輯可能不一致

## 新架構收斂方式

```text
legacy export/header source
-> legacy header adapter
-> IReportHeaderProvider
-> ReportHeaderDto[]
-> report.api /headers endpoint
```

## 建議介面

```csharp
public interface IReportHeaderProvider
{
    Task<IReadOnlyList<ReportHeaderDto>> GetHeadersAsync(ReportContext context, CancellationToken ct);
}
```

## DTO 建議

```csharp
public sealed class ReportHeaderDto
{
    public string Id { get; init; } = string.Empty;
    public string Text { get; init; } = string.Empty;
    public string? Align { get; init; }
    public string? VerticalAlign { get; init; }
    public int? RowSpan { get; init; }
    public int? ColSpan { get; init; }
    public IReadOnlyList<ReportHeaderDto> SubHeaders { get; init; }
        = Array.Empty<ReportHeaderDto>();
}
```

## `StatStudent` sample

```csharp
public sealed class StatStudentHeaderProvider : IReportHeaderProvider
{
    private readonly IStatStudentLegacyHeaderAdapter _adapter;

    public StatStudentHeaderProvider(IStatStudentLegacyHeaderAdapter adapter)
    {
        _adapter = adapter;
    }

    public Task<IReadOnlyList<ReportHeaderDto>> GetHeadersAsync(ReportContext context, CancellationToken ct)
    {
        var headers = _adapter.BuildHeaders();
        return Task.FromResult<IReadOnlyList<ReportHeaderDto>>(headers);
    }
}
```

## adapter 範例

```csharp
public interface IStatStudentLegacyHeaderAdapter
{
    IReadOnlyList<ReportHeaderDto> BuildHeaders();
}
```

```csharp
public sealed class StatStudentLegacyHeaderAdapter : IStatStudentLegacyHeaderAdapter
{
    public IReadOnlyList<ReportHeaderDto> BuildHeaders()
    {
        return new[]
        {
            new ReportHeaderDto
            {
                Id = "year",
                Text = "學年度",
                Align = "center",
                VerticalAlign = "middle",
                RowSpan = 2
            },
            new ReportHeaderDto
            {
                Id = "buildType",
                Text = "設立別",
                Align = "center",
                VerticalAlign = "middle",
                RowSpan = 2
            },
            new ReportHeaderDto
            {
                Id = "universityType",
                Text = "學校類別",
                Align = "center",
                VerticalAlign = "middle",
                RowSpan = 2
            },
            new ReportHeaderDto
            {
                Id = "universityName",
                Text = "學校名稱",
                Align = "center",
                VerticalAlign = "middle",
                RowSpan = 2
            },
            new ReportHeaderDto
            {
                Id = "departmentName",
                Text = "系所名稱",
                Align = "center",
                VerticalAlign = "middle",
                RowSpan = 2
            },
            new ReportHeaderDto
            {
                Id = "educationSystem",
                Text = "學制班別",
                Align = "center",
                VerticalAlign = "middle",
                RowSpan = 2
            },
            new ReportHeaderDto
            {
                Id = "student",
                Text = "在學學生數",
                Align = "center",
                VerticalAlign = "middle",
                ColSpan = 3,
                SubHeaders = new[]
                {
                    new ReportHeaderDto
                    {
                        Id = "subtotal",
                        Text = "小計",
                        Align = "center",
                        VerticalAlign = "middle"
                    },
                    new ReportHeaderDto
                    {
                        Id = "male",
                        Text = "男",
                        Align = "center",
                        VerticalAlign = "middle"
                    },
                    new ReportHeaderDto
                    {
                        Id = "female",
                        Text = "女",
                        Align = "center",
                        VerticalAlign = "middle"
                    }
                }
            }
        };
    }
}
```

## 舊系統來源對位

`StatStudent` 舊系統表頭來源可能來自：

- `ReadOnlyAppReportService.ExportSheetHeader(FormName, IsAuthenticated)`
- `ReadOnlyAppReportService.ExportSheetColumn(IsAuthenticated)`
- `ReportDisplayForm.GetExportSheetColumn(...)`
- 舊 partial / 匯出表頭規則

新架構下，這些來源必須被整理成：

- `ReportHeaderDto[]`

## 設計重點

### 1. API 回傳的是 header tree，不是匯出字串陣列

舊系統常用：

- `string[] header`
- `string[] column`

但新架構需要的是：

- 可表達多層巢狀 header 的結構

### 2. span 可由 API 指定，也可由 Web helper 補足

`report.api` 可以直接提供：

- `rowSpan`
- `colSpan`

若未完全提供，也可由 `report.web` 的 `HeaderHelper` 補計算。

### 3. 畫面與匯出應共享同一個語意來源

即使匯出與畫面呈現方式不同，它們仍應共享同一份 header semantic model，而不是各自維護一套。

## 與舊架構差異

### 舊架構

- 表頭常偏向匯出用途
- 畫面表頭與匯出表頭未必同構
- 結構不易直接 API 化

### 新架構

- `IReportHeaderProvider` 輸出統一 header tree
- `report.web` 用它 render 畫面
- `report.api` 也可用它支撐 export metadata

## 測試重點

至少要驗證：

1. 多層 header 結構是否正確
2. leaf 與 group header 是否正確映射
3. `id` 是否與 query result 欄位對應
4. `HeaderHelper` 能否正確處理 API 回傳結構

## 最後結論

`IReportHeaderProvider` 是讓舊表頭設定脫離 MVC/匯出細節、變成通用報表資源的關鍵元件。

若這層做好：

- `report.web` 可以真正動態 render header
- `report.api` 可以提供穩定 header contract
- 表頭不再綁死在匯出陣列或局部 view
