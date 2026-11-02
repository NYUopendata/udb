# API Resource Model

## API 的角色

`report.api` 不是單純的查詢 proxy，而是報表資源中心。它需要定義報表系統的完整資源面。

## 資源分層

### 1. Catalog 資源

- `GET /api/v1/report/categories`
- `GET /api/v1/report/categories/{categories}`

責任：

- 提供報表分類
- 提供分類下的報表清單
- 提供每張報表的基本識別資訊

### 2. Metadata 資源

- `GET /definitions`
- `GET /headers`
- `GET /filters`

責任：

- 定義報表怎麼查
- 定義報表怎麼顯示
- 定義報表怎麼解讀

### 3. Query 資源

- `GET /api/v1/report/categories/{categories}/{report}`

責任：

- 接收 filter request
- 回傳分頁結果
- 提供 total count 與 page boundary

### 4. Download / Export 資源

目前 OpenAPI 雛型只模糊表達下載能力，但新架構下應細分為：

- static attachments
- generated exports
- export job result
- download token / download URL

## 以 OpenAPI 雛型對位

使用者提供的 `openapi.yaml` 已涵蓋以下面向：

- categories
- report list
- definitions
- headers
- filters
- query results
- download

這代表 target contract 已具備完整骨架，只差：

- 路由細化
- request/response 正規化
- export/download lifecycle 明確化

## 報表資源最小資料模型

### ReportIdentity

```json
{
  "category": "學生類",
  "reportId": "StatStudent",
  "name": "學1-1.正式學籍在學學生人數",
  "version": "1.2"
}
```

### ReportMetadata

```text
ReportMetadata
  - summary
  - tags
  - filters
  - headers
  - definitions
  - exportOptions
```

### ReportQueryResult

```text
ReportQueryResult
  - index
  - size
  - totalItems
  - results[]
```

## 關鍵設計要求

- `filters` 必須是 UI 無關但足以渲染 UI 的 schema
- `headers` 必須能表達 multi-level table header
- `definitions` 必須能表達巢狀說明與附件
- `results` 必須支援分頁與多報表欄位差異
