# 校3 RPT_MST_KEY 隔離 SQL 驗收

## 範圍與結果

2026-10-07 已在新的 loopback-only SQL Server 驗收庫完成 CLI 欄位映射重驗。來源 `YEAR` 字串原值寫入正式欄名 `RPT_MST_KEY`，不查詢 `SYS_RPT_MST`。正式匯入程式與正式資料庫均未連線、未修改。

驗收容器 `udb-acceptance-school3-rptmstkey-20261007`，endpoint `127.0.0.1,14385`，database `IPWEB_SCHOOL3_RPTMSTKEY_20261007`。隔離 schema 使用 `RPT_MST_KEY nvarchar(12) NOT NULL`、`RPT_SEQ IDENTITY(1,1)`、20欄正式順序及核准的空值／numeric(10,2)形狀；參照資料為由來源衍生的 synthetic fixture。

兩個11410第三次來源均以目前共用 mapping 重新產生 normalized XLSX 與 manifest，來源 SHA-256 未變。驗收 runner 獨立讀原始 OOXML 建立預期資料，並由 CLI 逐列比對 JSON 與 SQL 的20欄、AREA、業務鍵及學分分類合計。

| 來源 | 原始列 | 每次寫入目標列 | AREA 配額 |
| --- | ---: | ---: | ---: |
| HEDB | 5,713 | 57,130 | 5,713 |
| TVEDB | 3,104 | 31,010 | 3,104 |

schema 長度負向案例以 `TargetSchemaMismatch` 拒絕；`SEQ_RPT=-1` 與耗盡值分別以 `InvalidSequence`、`SequenceExhausted` 拒絕且恢復原狀。兩來源各完成兩輪不重設追加，並各自完成一次真實 bulk constraint failure、整批資料及 sequence 回滾、移除 constraint 後重試。既存 sentinel 未變；失敗配置造成的 identity 缺號保留。JSON preview 未改變資料庫狀態。

SQL 最終狀態為264,421列（含1列 sentinel）、`SEQ_RPT=290,872`。來源、normalized XLSX 與 mapping hashes 均維持一致。驗收 receipt SHA-256：`31df73d4a3adbf1713ad52f1a2d93b38a6d21acf4ad033b539db3a8d0abad682`。

完整機器產物位於本機忽略目錄 `src/cli/.local/udb-acceptance-school3-rptmstkey-20261007/acceptance-replay-v2/`；bootstrap 與 normalized 輸入位於相鄰的 `school3-rptmstkey-20261007-bootstrap/`、`school3-rptmstkey-20261007-normalized/`。此收據記錄離線驗收結果，不替代正式參照驗收、正式匯入切換或部署；正式匯入仍保留舊程式，Issue #327 持續追蹤該邊界。
