# Implementation Order

## 目的

這份文件把目前的 migration candidate 與 sample，收斂成可執行的實作順序。

重點不是列理想架構，而是回答：

- 先做哪一層
- 每一步完成條件是什麼
- 哪些步驟不能顛倒

## 總原則

### 1. 先 contract，後畫面

必須先固定：

- identity
- metadata
- filters
- headers
- definitions
- query result

再讓 `report.web` 去消費。

### 2. 先單張打通，後多張擴散

不要一開始就試圖搬全部報表。應先用 `StatStudent` 當 spike，打通完整鏈路。

### 3. 先組合骨架，後接舊系統

先把：

- `IComposableReport`
- `IReportRegistry`
- provider interfaces

建立好，再逐步把舊系統接進 provider。

## 建議順序

## Phase 1: 固定核心契約

### 要做什麼

- 定義 `ReportIdentity`
- 定義 `ReportContext`
- 定義 `ReportQueryRequest`
- 定義 `PagedReportResultDto`
- 定義 `ReportMetadataDto`
- 定義 `ReportFilterDto`
- 定義 `ReportHeaderDto`
- 定義 `ReportDefinitionDto`

### 完成條件

- DTO 命名穩定
- 欄位能覆蓋 `openapi.yaml` 主要需求
- 不再直接沿用舊 `ViewModel` 當對外 contract

### 為什麼要先做

如果 contract 沒固定，後面的 provider 與 `report.web` 都會反覆改。

## Phase 2: 建立 composition 骨架

### 要做什麼

- 定義：
  - `IReportMetadataProvider`
  - `IReportFilterProvider`
  - `IReportHeaderProvider`
  - `IReportDefinitionProvider`
  - `IReportQueryProvider`
  - `IReportExportProvider`
- 定義 `IComposableReport`
- 定義 `IReportRegistry`

### 完成條件

- 一張報表可以被描述成組合物件
- registry 可以用 `category + reportId` 找到報表

### 依賴

- 依賴 Phase 1 的 DTO

## Phase 3: 先做 metadata / catalog 能力

### 要做什麼

- 做 `categories` endpoint
- 做 `reports by category` endpoint
- 讓 registry 或 catalog provider 可以列出報表

### 完成條件

- `GET /api/v1/report/categories`
- `GET /api/v1/report/categories/{category}`

都能回傳穩定結果。

### 為什麼先做

因為這是所有容器初始化的入口，也是 `report.web` 最容易先接上的部分。

## Phase 4: 先打通 `StatStudent` metadata providers

### 要做什麼

只針對 `StatStudent` 完成：

- `StatStudentMetadataProvider`
- `StatStudentFilterProvider`
- `StatStudentHeaderProvider`
- `StatStudentDefinitionProvider`

### 完成條件

- `/filters`
- `/headers`
- `/definitions`

三個 endpoint 對 `StatStudent` 都能回傳有效資料。

### 依賴

- 依賴 Phase 2 的 provider interfaces
- 依賴 Phase 3 的 registry / catalog

### 為什麼不先做 query

因為 metadata 比 query 單純，先打通能較早驗證通用容器是否成立。

## Phase 5: 讓 `report.web` 變成真正容器

### 要做什麼

- 移除 `HomeController.Index()` 中寫死的 `學生類/StatStudent`
- 改為外部初始化參數
- 接 `headers`、`filters`、`definitions`
- 把靜態 `_FilterForm.cshtml`、`_DefinitionForm.cshtml` 逐步改成 metadata-driven

### 完成條件

- 同一個 Web 容器可透過不同 `category + reportId` 啟動
- 不再依賴 hard-coded 報表 identity
- 不再依賴靜態 filter/definition HTML 才能運作

### 依賴

- 依賴 Phase 4 的 metadata endpoints

## Phase 6: 打通 `StatStudentQueryProvider`

### 要做什麼

- 建立 `StatStudentQueryProvider`
- 將 `ReportQueryRequest` 映射到舊 JSON parameter
- 呼叫舊 `IReadOnlyAppService<StatStudentViewModel>`
- 回傳 `PagedReportResultDto`

### 完成條件

- `GET /api/v1/report/categories/學生類/StatStudent`
  能依查詢條件回傳分頁結果

### 依賴

- 依賴 Phase 1 request/result DTO
- 依賴 Phase 4 filter/header 對位完成

## Phase 7: 補 export/download

### 要做什麼

- 定義 export request / response
- 區分：
  - static attachment
  - generated export
  - download link / token
- 建立 `IReportExportProvider`

### 完成條件

- `.xlsx` / `.ods` / `.csv` 有一致 contract
- `report.web` 不需知道舊下載路徑規則

## Phase 8: 擴散到第二張、第三張報表

### 要做什麼

- 再挑 2 到 3 張不同類型報表
- 驗證這套 provider 分解是否可重複使用

建議挑：

- 一張學生類
- 一張財務類
- 一張校務類或研究類

### 完成條件

- 能證明這不是 `StatStudent` 專案型特例
- provider 介面沒有被迫重構成報表專屬特例

## Phase 9: 批次遷移

### 要做什麼

- 逐類別批次搬移
- 優先搬 metadata 結構相似的報表
- 再搬 query 差異大的報表

### 完成條件

- 新增報表只需：
  - 註冊 report
  - 補 provider
  - 補必要 adapter

而不是新開一條繼承鏈。

## 不建議的順序

以下順序容易失敗：

### 1. 先做 Web UI，再補 API

結果通常會讓 `report.web` 又把報表知識硬寫回前端。

### 2. 先做所有 query，再補 metadata

結果通常會讓 query result 可以出來，但通用容器仍建立不起來。

### 3. 一開始就搬全部報表

結果通常會讓介面不停變動，最後 registry / provider 切分失控。

## 最小可行里程碑

### Milestone A

- DTO 完成
- provider interfaces 完成
- registry 完成

### Milestone B

- `StatStudent` metadata endpoints 完成
- `report.web` 可動態顯示 filters / headers / definitions

### Milestone C

- `StatStudent` query endpoint 完成
- end-to-end 可查詢與分頁

### Milestone D

- export/download 完成
- 至少 3 張報表成功遷移

## 最後建議

如果只想要一條最穩的落地路線，順序應該是：

1. 固定 DTO contract
2. 建立 registry + composition interfaces
3. 先做 `StatStudent` metadata providers
4. 讓 `report.web` 改成真正容器
5. 再接 `StatStudentQueryProvider`
6. 最後才擴到多張報表與 export

這條路線最能避免一開始就把舊系統複雜度整包搬進新架構。
