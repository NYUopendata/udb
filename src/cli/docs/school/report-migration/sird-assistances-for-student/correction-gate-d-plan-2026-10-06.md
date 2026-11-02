# 校10／11 修訂隔離驗收計畫

新庫 `IPWEB_SCHOOL1011_CORRECTION_20261006`，新容器 `udb-acceptance-school1011-correction-20261006`，僅 `127.0.0.1:14382`。現有容器／驗收庫不重用、不刪除、不 reset。正式環境不連線、不寫入。

資料夾 `/tmp/udb-school1011-correction-evidence/bootstrap` 由 `school_sird_assistances_correction_acceptance.py render` 產生。審查後透過 `core/operations/import-acceptance-db/run.py` 套用 00／01／02／03／90 一次；02 的 DROP 只在 operation 建立的新空庫內，04 不執行。

16 欄型別／nullable／PK 依既有 ERD 加正式唯讀快照的 identity(1,1) 與五欄唯一約束。CP950 由 bootstrap 資料庫 collation 提供。參照學校 146 筆及 `113/1=RPTMST1131` 是明示 synthetic，與正式鍵值不同；正式快照僅投影 columns／keys／foreign_keys／unique_index_details，未打包 login 或 server 設定。

四個來源正規化檔與 v2 manifest 在 `normalized/`。原件不修改，113/1 明示批次設定；技專明細保留 7,329 列，由 runtime 排除 A 並彙總。四 JSON 預期 134／748／146／672 筆。

驗收 runner 在 `acceptance/` 留下每 profile 的：

- `*-json.artifact.json` 及原始 process/stdout/stderr、啟動前兩連線設定 pin。
- `*-failure-before/after.json`：加入只禁止 Female 的 CHECK，Male 段之後真實失敗，rows／SEQ 回滾、identity gaps 另列。
- `*-retry-before/after.json`、`*-retry.rows.json`：移除該 test CHECK 後首次成功，完整 16 SQL 欄位與來源核對。
- `*-duplicate-before/after.json`：同庫完整重複輸入，由 unique constraint 拒絕整批，rows／SEQ 不變。
- `mixed-before/after.json`：以明示 synthetic derivative 的新 key 在前、既有 key 在後，證明部分可新增也全部回滾。
- `empty-before/after.json`：明示 synthetic non-A profile 僅含 A，JSON 空 plan 與 SQL no-op 不改 rows／SEQ／identity。
- `schema.json`、`keys.json`、`university-reference.json`、`master-reference.json` 與 after 對照；`sentinel.json`、`final-state.json`、`receipt.json`。

最終預期 1,700 來源結果＋1 sentinel＝1,701 rows，SEQ_RPT=1,701；identity 因故障及重複拒絕可能大於此值，不回補空號。各來源學年度／sector／canonical kind／gender／人數／兩經費／audit值逐筆比對。原件 SHA 與 reference/schema 前後一致。
