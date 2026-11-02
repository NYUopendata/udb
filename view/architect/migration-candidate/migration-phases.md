# Migration Phases

## Phase 0: 契約定版

目標：

- 固定 `report.api` 的最小資源集合
- 確認每類資源的路由與 response shape

輸出：

- 穩定版 `openapi.yaml`
- category/report identity 規格
- query request DTO 規格

## Phase 1: 讓 `report.web` 變成真正容器

目標：

- 移除 `HomeController.Index()` 中寫死的 `學生類` / `StatStudent`
- 把 category / reportId / apiBaseUrl 改為外部初始化參數

完成條件：

- 同一個 `Report.Frontend` 可切換不同報表
- 頁面不再內嵌固定報表名稱

## Phase 2: metadata API 完整化

目標：

- categories
- report list
- headers
- filters
- definitions

完成條件：

- `report.web` 的 filter/header/definition 都不再靠靜態 cshtml 範例支撐

## Phase 3: query/paging API 完整化

目標：

- 正式 query endpoint
- paging contract
- result DTO 規範

完成條件：

- UI 查詢結果與分頁完全由 `report.api` 驅動

## Phase 4: export/download 正規化

目標：

- 統一下載模式
- 區分靜態附件與動態匯出
- 定義 export request 與 download response

完成條件：

- `.xlsx` / `.ods` / `.csv` 均透過明確 API contract 提供

## Phase 5: 舊報表來源接軌

目標：

- 將舊 `slnOpenInfo` / `udb` 報表邏輯逐步封裝到 `report.api`
- 避免 `report.web` 直接認識舊系統結構

完成條件：

- 舊 domain/service 成為 API 內部實作細節
- 前端只認識 `report.api`
