# StatStudent End-To-End Sample

## 目的

這份 sample 把目前分散的 sample 串起來，示範 `StatStudent` 在 composition-based report architecture 中，如何從：

- registry resolve
- report composition
- metadata
- filters
- headers
- definitions
- query

一路組成一張完整可操作的報表。

## 全流程總覽

```mermaid
flowchart TD
    A[Host / report.web init parameters] --> B[report.api category=學生類 reportId=StatStudent]
    B --> C[IReportRegistry.Resolve]
    C --> D[StatStudentReport : IComposableReport]

    D --> E[Metadata provider]
    D --> F[Filter provider]
    D --> G[Header provider]
    D --> H[Definition provider]
    D --> I[Query provider]

    E --> J[metadata response]
    F --> K[filters response]
    G --> L[headers response]
    H --> M[definitions response]
    I --> N[paged query result]

    J --> O[report.web container render]
    K --> O
    L --> O
    M --> O
    N --> O
```

## 1. 初始化參數

```json
{
  "apiBaseUrl": "https://report.api",
  "category": "學生類",
  "reportId": "StatStudent",
  "pageSize": 50,
  "locale": "zh-TW"
}
```

這組參數由 `report.web` 或 host page 提供，避免再寫死在 controller 中。

## 2. Registry Resolve

```csharp
var report = _reportRegistry.Resolve("學生類", "StatStudent");
```

解析結果：

```text
category + reportId
-> IReportRegistry
-> StatStudentReport
```

對應 sample：

- [report-registry-sample.md](/home/cys/core/projects/程式碼/udb/view/architect/migration-candidate/smaple/report-registry-sample.md:1)

## 3. Report Composition

`StatStudentReport` 本身不做查詢邏輯，只組合能力：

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
}
```

對應 sample：

- [stat-student-composition.md](/home/cys/core/projects/程式碼/udb/view/architect/migration-candidate/smaple/stat-student-composition.md:1)

## 4. Metadata

metadata 主要回答：

- 這張報表叫什麼
- 屬於哪個 category
- 版本是什麼
- 是否有 tags / summary / attach

回傳示意：

```json
{
  "name": "學1-1.正式學籍在學學生人數",
  "summary": "示範以 composition-based architecture 組合單一報表所需的 metadata。",
  "tags": [
    "student",
    "query",
    "composition-sample"
  ]
}
```

對應 sample：

- [stat-student-metadata.json](/home/cys/core/projects/程式碼/udb/view/architect/migration-candidate/smaple/stat-student-metadata.json:1)

## 5. Filters

`StatStudentFilterProvider` 把舊 `Initial()` / `ViewBag` / `DropDownList` 收斂成 API filter schema。

回傳示意：

```json
[
  {
    "type": "select",
    "title": "學年度",
    "collection": [
      { "display": "106", "value": "106" },
      { "display": "107", "value": "107" }
    ]
  },
  {
    "type": "text",
    "title": "系所名稱",
    "collection": []
  }
]
```

對應 sample：

- [filter-provider-sample.md](/home/cys/core/projects/程式碼/udb/view/architect/migration-candidate/smaple/filter-provider-sample.md:1)

## 6. Headers

`StatStudentHeaderProvider` 把舊匯出表頭與畫面表頭規則收斂成 header tree。

回傳示意：

```json
[
  { "id": "year", "text": "學年度", "rowSpan": 2 },
  { "id": "buildType", "text": "設立別", "rowSpan": 2 },
  {
    "id": "student",
    "text": "在學學生數",
    "colSpan": 3,
    "subHeaders": [
      { "id": "subtotal", "text": "小計" },
      { "id": "male", "text": "男" },
      { "id": "female", "text": "女" }
    ]
  }
]
```

對應 sample：

- [header-provider-sample.md](/home/cys/core/projects/程式碼/udb/view/architect/migration-candidate/smaple/header-provider-sample.md:1)

## 7. Definitions

`StatStudentDefinitionProvider` 把 `DefinitionCollection` / static json fallback 收斂成 definition tree。

回傳示意：

```json
[
  {
    "title": "學年度",
    "items": [
      { "description": "係指【學年度】為篩選條件。", "items": [], "attach": [] }
    ]
  },
  {
    "title": "在學學生數",
    "items": [
      { "description": "係指學校當學年度具備正式學籍之在學學生總人數，包括男、女。", "items": [], "attach": [] }
    ]
  }
]
```

對應 sample：

- [definition-provider-sample.md](/home/cys/core/projects/程式碼/udb/view/architect/migration-candidate/smaple/definition-provider-sample.md:1)

## 8. Query

`StatStudentQueryProvider` 把新 `ReportQueryRequest` 轉成舊 JSON parameter，再呼叫舊 `IReadOnlyAppService<StatStudentViewModel>`。

request 示意：

```json
{
  "identity": {
    "category": "學生類",
    "reportId": "StatStudent",
    "version": "1.0"
  },
  "pageIndex": 1,
  "pageSize": 50,
  "filters": {
    "year": 111,
    "buildType": ["PUBLIC"]
  }
}
```

response 示意：

```json
{
  "index": 1,
  "size": 50,
  "totalItems": 9492,
  "results": [
    {
      "year": 111,
      "buildType": "公立",
      "universityType": "一般大學",
      "universityName": "國立政治大學",
      "departmentName": "教育學系",
      "educationSystem": "學士班(日間)",
      "subtotal": 218,
      "male": 78,
      "female": 140
    }
  ]
}
```

對應 sample：

- [query-provider-sample.md](/home/cys/core/projects/程式碼/udb/view/architect/migration-candidate/smaple/query-provider-sample.md:1)

## 9. API endpoint 對位

這張報表在 `report.api` 中，至少應有：

- `GET /api/v1/report/categories/學生類/StatStudent/headers`
- `GET /api/v1/report/categories/學生類/StatStudent/filters`
- `GET /api/v1/report/categories/學生類/StatStudent/definitions`
- `GET /api/v1/report/categories/學生類/StatStudent`

必要時再補：

- export / download endpoint

## 10. `report.web` 如何消費

`report.web` 不應知道：

- `StatStudentController`
- `ReadOnlyAppReportService<T>`
- `DefinitionCollection`
- `ViewBag`

它只知道：

- category
- reportId
- metadata / filters / headers / definitions / query result contract

這就是通用容器成立的前提。

## 11. 對舊系統的意義

這份 end-to-end sample 說明：

- 舊系統不是被直接重寫掉
- 而是被 provider + adapter 包進 `report.api`
- `report.web` 則只面對新的統一 contract

因此複雜度的降低方式是：

- 舊複雜度內聚到 API 內部
- 新對外介面保持單純

## 12. 最後結論

若 `StatStudent` 能用這種方式完整打通，代表這套 composition-based architecture 已經不是抽象概念，而是可逐張報表複製的落地模式。

這也是後續將更多舊報表搬入 `report.api` 的最小驗證單位。
