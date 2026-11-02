# Smaple

本資料夾保存 composition-based report architecture 的具體 sample。

目前提供：

1. [stat-student-composition.md](/home/cys/core/projects/程式碼/udb/view/architect/migration-candidate/smaple/stat-student-composition.md:1)
   以 `StatStudent` 為例，示範一張報表如何由多個 provider 組合而成。
2. [stat-student-metadata.json](/home/cys/core/projects/程式碼/udb/view/architect/migration-candidate/smaple/stat-student-metadata.json:1)
   sample metadata，並附上引用來源。
3. [report-registry-sample.md](/home/cys/core/projects/程式碼/udb/view/architect/migration-candidate/smaple/report-registry-sample.md:1)
   示範 `category + reportId -> IComposableReport` 的集中註冊與解析方式。
4. [report-registry-metadata.json](/home/cys/core/projects/程式碼/udb/view/architect/migration-candidate/smaple/report-registry-metadata.json:1)
   registry sample 的 metadata 與引用來源。
5. [query-provider-sample.md](/home/cys/core/projects/程式碼/udb/view/architect/migration-candidate/smaple/query-provider-sample.md:1)
   示範如何把舊查詢鏈收斂到 `IReportQueryProvider`。
6. [query-provider-metadata.json](/home/cys/core/projects/程式碼/udb/view/architect/migration-candidate/smaple/query-provider-metadata.json:1)
   query provider sample 的 metadata 與引用來源。
7. [filter-provider-sample.md](/home/cys/core/projects/程式碼/udb/view/architect/migration-candidate/smaple/filter-provider-sample.md:1)
   示範如何把舊 `Initial()` / `ViewBag` filter 初始化收斂到 `IReportFilterProvider`。
8. [filter-provider-metadata.json](/home/cys/core/projects/程式碼/udb/view/architect/migration-candidate/smaple/filter-provider-metadata.json:1)
   filter provider sample 的 metadata 與引用來源。
9. [header-provider-sample.md](/home/cys/core/projects/程式碼/udb/view/architect/migration-candidate/smaple/header-provider-sample.md:1)
   示範如何把舊表頭設定收斂到 `IReportHeaderProvider`。
10. [header-provider-metadata.json](/home/cys/core/projects/程式碼/udb/view/architect/migration-candidate/smaple/header-provider-metadata.json:1)
   header provider sample 的 metadata 與引用來源。
11. [definition-provider-sample.md](/home/cys/core/projects/程式碼/udb/view/architect/migration-candidate/smaple/definition-provider-sample.md:1)
   示範如何把舊統計定義來源收斂到 `IReportDefinitionProvider`。
12. [definition-provider-metadata.json](/home/cys/core/projects/程式碼/udb/view/architect/migration-candidate/smaple/definition-provider-metadata.json:1)
   definition provider sample 的 metadata 與引用來源。
13. [stat-student-end-to-end-sample.md](/home/cys/core/projects/程式碼/udb/view/architect/migration-candidate/smaple/stat-student-end-to-end-sample.md:1)
   將 `StatStudent` 的 registry/composition/metadata/filter/header/definition/query 串成完整 end-to-end 流程。
14. [stat-student-end-to-end-metadata.json](/home/cys/core/projects/程式碼/udb/view/architect/migration-candidate/smaple/stat-student-end-to-end-metadata.json:1)
   end-to-end sample 的 metadata 與引用來源。

## 說明

- 目錄名稱依你的要求使用 `smaple/`。
- sample 的目的是示範組合方式，不是宣稱 `Report.API` 已有對應實作。
- `metadata` 內已加入 `references` 欄位，明確標示來源檔案。
