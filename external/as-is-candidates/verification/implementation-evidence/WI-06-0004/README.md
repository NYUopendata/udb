# WI-06-0004：舊表優先的可寫結構測試庫

## 交付與來源

- 固定目標 `VerificationLegacyEnhanced`，位於已核對身分、volume、網路及 loopback 埠的 `udb-verification-migration-sql` 容器。使用 [`legacy-enhanced.py`](../../local-db/legacy-enhanced.py) 建立；腳本沒有正式資料庫連線參數。
- 結構取自 `IP.edmx` SSDL／歷史 View 定義，並受 [2026-11-17 現行資料庫唯讀 snapshot](../../read-only/snapshot.json) 的 SHA、模型比對及 28 個 unique constraint 約束；不是正式資料庫備份。新測試庫無現行資料或實體檔案。
- 目前只建立 legacy 主表結構；增強表、舊鍵與新資源映射、API Repository 寫入及同交易驗證仍待後續切片。既有 25 表 `VerificationMigration` 原型尚未轉接。

## 實測（2026-11-19）

| 步驟 | 結果 | 限制 |
| --- | --- | --- |
| 首次 `legacy-enhanced.py apply` | PASS：29 表、2 View、28 個來源 UK | 固定本地容器；無現行資料 |
| `legacy-enhanced.py verify` | PASS：逐表欄位／collation／PK／UK、全表空、開發帳號寫入與交易 rollback probe | 只驗結構與可寫能力，不驗業務交易 |
| 重複 `apply`／`verify` | PASS：`ALREADY_APPLIED`，結構仍一致、全表空 | 不代表有資料時的升版／回退完成 |
| 參考庫與原型庫角色查詢 | PASS：`VerificationLegacyReference`、`VerificationLegacyCatalog` 的開發帳號仍是唯讀；`VerificationMigration` 保留既有 db_owner | 只查詢權限，未改寫三庫 |
| API 一般回歸 | PASS，無失敗 | 與本次 Python 結構腳本沒有直接行為覆蓋；測試數不作品質指標 |
| `.NET SQL solution` 建置 | PASS，0 warning／error；先前與一般回歸並行建置曾因共享 `obj` cache 鎖衝突失敗，依序重跑後通過 | SQL 測試本輪 NOT_RUN |

現行資料庫仍只讀，沒有套用 DDL。此輪只證明後續可在舊表結構上做隔離寫入實驗；WI-06 正式持久化、相容查詢、故障回復、歷史映射及獨立複核維持 PARTIAL。下一輪需先設計最小增強表與 FORM／RESULT 寫入契約，再以合成校期表冊驗證同交易與舊表相容讀取。正式部署位置、舊站並行寫入及來源異常處理仍是放行門檻。
