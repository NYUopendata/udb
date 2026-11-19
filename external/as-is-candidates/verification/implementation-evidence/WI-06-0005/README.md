# WI-06-0005：舊期別／FORM 與新 API 資源的隔離映射

## 交付

在 `VerificationLegacyEnhanced` 依序套用[第一版增強 DDL](../../local-db/legacy-enhanced-001.sql)與[第二版不可改指約束](../../local-db/legacy-enhanced-002.sql)，並由[受保護容器入口](../../local-db/legacy-enhanced.py)執行及驗證。原 `dbo.SYS_B_PERIOD`、`dbo.QA_OPENDATA_STAT_AUDIT_FORM` 保留原欄位、PK 及來源 UK，僅各加一個支援 scope FK 的複合唯一索引；沒有更動其他 legacy 表。新 `verification_ext.PeriodBinding` 綁定 canonical period name 與確切舊期別 `RPT_SEQ`，`ReportBinding` 綁定 config／report name、階段與確切舊 FORM `RPT_SEQ`。新表的唯一鍵防止同一期階段表冊出現兩個新有效設定，且每個舊 FORM 列只可被綁定一次。

複合 FK 使已綁定舊列的期別與階段不能被無聲改寫；新表 trigger 在建立或更新 FORM binding 時檢查它所屬的 period key 與 `First`／`Second` 階段。`CHECK_STATUS` 仍存在於舊 FORM；它不再單獨判定新 API 設定是否唯一或完成。這是明確映射，不把舊 `FORM_KEY`、`QA_OPENDATA_STAT_KEY` 或 `*_SERIAL_KEY` 猜作新資源 ID、版本或 rowversion。

## 隔離實測（2026-11-19）

| 情境 | 預期／實際 |
| --- | --- |
| 首次 `extend`／第二版升級 | PASS；第一版建立 `verification_ext`、版本帳本與 2 張映射表，第二版禁止映射更新；各版在交易中提交。腳本 hash：v1 `aa8e235a…676d9d`，v2 `9c109453…e2a5b` |
| `verify-extension`、重複 `extend` | PASS；兩版帳本、實際結構與腳本一致；最新 schema hash `e3dbeff3…9308f`，重跑回 `ALREADY_APPLIED` |
| 合法期別／First FORM 綁定 | PASS；從新 config 名稱沿 mapping 讀回原期別 `PERIOD_KEY` 與 FORM `FORM_KEY` |
| 舊 FORM 以不同 `CHECK_STATUS` 允許同表冊重列 | PASS；第二筆舊列可存在，但同一 `(period,stage,report)` 新 binding 拒絕重複 |
| FORM 屬另一 period 或 First FORM 被綁為 Second | PASS；新 binding 拒絕，合成列回滾 |
| 嘗試更新已建立的 PeriodBinding／ReportBinding | PASS；兩種改寫均拒絕，合成列回滾 |
| 回滾後清查 | PASS；期別、FORM 與 binding 合成列均未留下；現行 DB 未連線 |

這些是**結構與合成映射證據**，不是新 API Repository／正式入口驗收。第二版處理了映射改指，但 RESULT 的有效回報、資料版本與撤回；SIGNATURE／FILE 的檔案組；NOTIFY 的逐次派送；期程、角色、稽核及冪等交易仍未改接。既有 25 表原型未刪除或轉接。舊站若繼續寫入，可能建立未綁定的 FORM 或變更其狀態；新讀取必須明確只取已綁定且有效的列，切換前需單一寫入權威與對帳。現行資料的異常不由此 DDL 修正；正式目標、帶資料升版與回退仍需 DBA／資料負責單位複核。WI-06 維持 PARTIAL。
