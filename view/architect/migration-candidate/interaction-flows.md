# Interaction Flows

## 1. 容器啟動流程

```mermaid
flowchart TD
    A[Host passes init parameters] --> B[report.web bootstrap]
    B --> C[validate category / reportId / apiBaseUrl]
    C --> D[load catalog metadata]
    D --> E[load filters]
    E --> F[load headers]
    F --> G[load definitions]
    G --> H[render container]
```

## 2. 查詢與分頁流程

```mermaid
flowchart TD
    A[User changes filters] --> B[report.web builds request DTO]
    B --> C[report.api query endpoint]
    C --> D[apply report-specific data logic]
    D --> E[return index size totalItems results]
    E --> F[render rows and pager]
```

## 3. 下載流程

```mermaid
flowchart TD
    A[User clicks xlsx/ods/csv] --> B[report.web submits export intent]
    B --> C[report.api returns file metadata or job]
    C --> D[report.web resolves download URL]
    D --> E[file download]
```

## 4. 定義與表頭流程

```mermaid
flowchart TD
    A[report.web requests headers] --> B[report.api returns header tree]
    B --> C[HeaderHelper computes spans]
    C --> D[render dynamic table header]

    E[report.web requests definitions] --> F[report.api returns definition tree]
    F --> G[render statistical definition section]
```

## 5. 新架構下的請求順序建議

建議順序：

1. categories / report basic info
2. headers
3. filters
4. definitions
5. query data

理由：

- headers 先到，容器就能決定結果區塊的形狀
- filters 與 definitions 是輔助 metadata
- query data 最後載入，避免 UI 尚未 ready 時先拉大筆資料
