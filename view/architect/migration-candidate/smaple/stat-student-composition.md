# StatStudent Composition Sample

## 目的

這份 sample 示範 `StatStudent` 在新架構下，不再透過深度繼承，而是透過多個單一職責 provider 組合成一張報表。

## 報表識別

```json
{
  "category": "學生類",
  "reportId": "StatStudent",
  "version": "1.0"
}
```

## 建議組合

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

## provider 與來源對位

| Provider | 職責 | 舊系統可能來源 |
|---|---|---|
| `StatStudentMetadataProvider` | 報表基本資料 | `ReportController.DetailReportList`、`SBR_REPORT_DISPLAY` |
| `StatStudentFilterProvider` | 查詢條件與選單 | `StatStudentController.Initial()`、`DropDownList`、`SystemComboBoxList` |
| `StatStudentHeaderProvider` | 表格標題 | `ReadOnlyAppReportService.ExportSheetHeader()`、`ReportDisplayForm.GetExportSheetColumn()` |
| `StatStudentDefinitionProvider` | 統計定義 | `StatStudentDefinitionCollection`、static json fallback |
| `StatStudentQueryProvider` | 分頁資料查詢 | `ReadOnlyAppReportService<StatStudentViewModel>`、`IStatStudentService` |
| `StatStudentExportProvider` | 匯出/下載 | `ReportBaseController.Export()`、`Download()` |

## 互動流程

```mermaid
flowchart TD
    A[report.web init with category=學生類 reportId=StatStudent] --> B[report.api resolve report registry]
    B --> C[StatStudentReport]
    C --> D[Metadata provider]
    C --> E[Filter provider]
    C --> F[Header provider]
    C --> G[Definition provider]
    C --> H[Query provider]
    C --> I[Export provider]
```

## 為什麼這樣比舊架構好

- 不需要先理解 `ReportBaseController<TViewModel>` 才能改 filter。
- 不需要為了調整 definition 去碰 query service。
- 每個 provider 都能單獨測試。
- 其他人只要知道 `reportId` 與 contract，不必知道舊 `StatStudentController` 的整條依賴。

## 與 sample metadata 對照

對應 metadata sample 見：

- [stat-student-metadata.json](/home/cys/core/projects/程式碼/udb/view/architect/migration-candidate/smaple/stat-student-metadata.json:1)
