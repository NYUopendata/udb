# Migration Architecture Overview

## 核心命題

新的報表遷移架構不是把舊 `slnOpenInfo` MVC 頁面搬到新站，而是把報表系統重組成兩個角色：

- `report.web`
  通用報表容器，負責畫面組裝、容器生命週期、外部初始化參數接收、前端互動。
- `report.api`
  報表資源中心，負責定義所有可供容器使用的報表資源與查詢契約。

## 核心原則

### 1. 容器與資源分離

- `report.web` 不應內嵌某張報表的靜態 filter、definition、header 或 query schema。
- 所有報表知識都應由 `report.api` 提供。

### 2. 一個報表就是一組容器

每一張報表在 runtime 上是一組可初始化的容器實例，至少包含：

- container identity
- category
- report id
- API base URL
- UI mode
- 初始查詢條件
- 權限或可見性上下文

### 3. API 先於 UI

`report.api` 先定義報表 contract，`report.web` 再依 contract 呈現：

- filters
- headers
- definitions
- data rows
- pagination
- export/download entries

### 4. 外部參數驅動啟動

容器不應靠 hard-coded controller action 來決定報表，而應由外部參數啟動：

- query string
- route parameter
- host page inject
- environment variable
- embed config

### 5. 報表是資源，不是頁面

在新架構下，報表應先被視為 API 資源：

- 類別資源
- 報表資源
- 報表 metadata 資源
- 報表查詢資源
- 匯出資源

Web 頁面只是這些資源的呈現器。

## 邏輯架構

```mermaid
flowchart LR
    Host[Host / Entry URL / Embed Source]
    Host --> Init[Container Init Parameters]
    Init --> Web[report.web]

    Web --> Catalog[report.api categories / reports]
    Web --> Meta[report.api definitions / headers / filters]
    Web --> Query[report.api paged query]
    Web --> Export[report.api export / download metadata]

    Catalog --> ResourceStore[Report Resource Center]
    Meta --> ResourceStore
    Query --> ResourceStore
    Export --> ResourceStore
```

## 建議職責切分

### `report.web`

- 接收啟動參數
- 建立報表容器 state
- 先抓 metadata，再抓 data
- 根據 API response render filter / header / result / definition / pager
- 處理使用者互動，但不持有報表業務規則

### `report.api`

- 定義 category 與 report registry
- 定義每張報表的 filter schema
- 定義每張報表的 header schema
- 定義每張報表的 definition schema
- 接收查詢條件，回傳分頁結果
- 提供 export / download contract

## 新架構與舊架構的本質差異

### 舊架構

- 一張報表接近一個 controller + partial + service 組合
- 查詢條件與顯示結構往往散在 controller、ViewBag、ViewModel、匯出設定
- UI 與報表知識綁得很深

### 新架構

- 一張報表先是 API 資源，再被容器實例化
- UI 只負責消費 contract
- 報表知識集中在 `report.api`

## 對報表系統的價值

- 可重用同一個 web 容器承載多張報表
- 可把資料、定義、標題、分頁與下載統一成標準 contract
- 可逐步替換舊報表來源，而不必同步重寫整個 UI 殼層
