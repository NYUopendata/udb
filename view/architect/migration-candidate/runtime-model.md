# Runtime Model

## 一個報表就是一組容器

新架構下，一張報表不應等於一個專屬 Web controller，而應等於一個「可被初始化的容器實例」。

## 容器初始化參數

建議最小集合如下：

```json
{
  "apiBaseUrl": "https://report.api",
  "category": "學生類",
  "reportId": "StatStudent",
  "locale": "zh-TW",
  "pageSize": 50,
  "defaultFilters": {},
  "viewMode": "full",
  "embedMode": false
}
```

## 容器生命週期

### 1. Bootstrap

- 接收外部初始化參數
- 驗證必要欄位
- 建立 container state

### 2. Metadata Hydration

依序取得：

- category/report 基本資料
- filters
- headers
- definitions

### 3. Interactive Query

- 使用者改變 filter
- 容器轉成 API query request
- 取得 paged result
- 更新 table / pager / export state

### 4. Export / Download

- 容器提交 export request 或讀取可下載附件
- 依 API 回傳決定同步下載或導向下載位址

## 建議的容器內部狀態

```text
ContainerState
  - init
  - reportIdentity
  - catalog
  - filters
  - headers
  - definitions
  - queryRequest
  - queryResult
  - paging
  - downloads
  - error
```

## 為什麼要外部參數驅動

若容器啟動依賴外部參數，而不是硬寫 `HomeController.Index("學生類","StatStudent")`，就能支援：

- 同一支 `report.web` 承載多張報表
- 由 portal / CMS / iframe / route 動態嵌入
- 不同宿主傳入不同初始查詢條件
- 報表切換不需重新部署 web 容器
