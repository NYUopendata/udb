# Verification Qa Open Data Stat Form Rules

## 業務邏輯

- `Initial` 依使用者角色切換清單範圍：大學端只看 `SECTION = First`；非大學端可用 `FilterParameters` 做報表名稱 contains 篩選。
- `BeforeAddorUpdate` 會準備期數、報表、階段、作業模式等下拉資料；若有 `PrimaryKey`，還會用反射找 definition version 並放到 `ViewData["Definition"]`。
- `Preview` 在大學端會先重算 `UniversityAuditCurrentStatus`，再用 `AuditResultViewModel` 包裝預覽資料。
- `Commit` 不是更新主表，而是對每筆勾選主表新增一筆檢核結果明細。
- `ProxyReportRead` 目前只組 iframe URL，沒有真正 server-side 代理 HTTP 請求。

## 禁止

- 不可把 `Commit` 誤解成直接把主表狀態設 Finished；那是 `Close` 的責任。
- 不可假設下載任意使用者檔案是合法；controller 只允許 `user == User.Identity.Name`。
- 不可把 `FilterParameters` 視為完整查詢 DSL；這裡只用它做 `REPORT_NAME` 關鍵字。

## 條件

- `IQaOpenDataStatFormAuditService`、`IQaOpenDataCurrentStatusService`、`IQaOpenDataStatAuditResultService`、`ISysUserService`、`IUniversityMtlService`、`ISysSequenceService` 必須可注入。
- `Download` 需要本機 `~/Download/University/{school}.{ext}` 檔案存在。

*最後更新：2026-07-09*
