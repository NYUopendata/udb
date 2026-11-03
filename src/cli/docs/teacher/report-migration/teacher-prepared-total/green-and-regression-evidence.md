# 教1-3 純 oracle 回歸驗證

正式新增行為的初始九案 RED 與鎖定 snapshot 見 `red-evidence.json`，root 已核實九案皆為實際 assertion failure，並批准 fill。不是 compiler、collection failure 或 NotImplementedException。

## PadLeft 回歸

Root 審查首次 fill 發現 `zfill(4)` 對帶負號校碼與 .NET `PadLeft(4, '0')` 不同。加入 P10，compile / discovery 成功，實際 assertion 比較 `00-1` 與 `-001` 失敗後，root 才批准改為 `rjust(4, '0')`。

- 前版 oracle SHA：`0e6206e9b7bbede9b1f26b526a352277f899b2cad0c35346a7d3ef66191ccdf8`。
- 現版 oracle SHA：`6fdfa68d9e4ac72d26ba097e4ec0b19faea118887fcd7fc0b277508b34dc812a`。
- 13 案測試 SHA：`d4b7512adbc0357b5186b6454de66c12bcf631953cd146a7764c1d49c59b3d56`。
- 紅燈證據：`src/cli/.local/teacher-prepared-total-padding-red/` 的 compile.json、discovery.json、red.json、red.xml 及 snapshot。
- P11 short / wide 與 P12 unknown appointment 共三案是補充 domain guard characterization，並非聲稱先 RED 的新增產品行為。

## GREEN

Test skill 執行全 Python 測試，實際 runner exit 0，240 passed，其中教1-3 為 13 passed。永久本地證據副本：`src/cli/.local/teacher-prepared-total-full-green/events/root/2026-10-03/events.json`，包含 runner command、returncode 與 stdout。原 state-root `/tmp/teacher-prepared-total-padding-green`。

Root 另以 test skill 獨立重跑教1-3 的 13 案，全部通過，state-root `/tmp/teacher-prepared-root-green-20261003`。這不取代 SQL 或正式參考庫驗收。

SQL 完成後同批最新驗證：test skill runner exit 0，240 passed in 5.51s；本地完整 event 保存 `src/cli/.local/teacher-prepared-total-final-green/`。Build skill 新建置 CLI 成功，0 diagnostics，保存 `src/cli/.local/teacher-prepared-total-full-green/build-log.json` 及 `build-diagnostics.json`。

本張沒有 C# runtime 變更。逐 byte SHA 重核教1-2 architecture-observed.json 的 12 個 runtime sources 全相符；沿用既有 7 個 bindings、0 diagnostics，不宣稱新跑 Roslyn。原架構證據 SHA `d9ca049fe8ede10444bb595c93ccf5d62b1e00d05ed0e7da5b1d4e40a9cf2a5c`。

## SQL 前置 gate 攔截

首次 attempt 在 CREATE VIEW 前，CTE fixture 型別比對攔下 `CONTRACT_RANK` 錯宣告為 varchar(30)，真值及 repo DDL 均為 nvarchar(30)。沒有修改 schema 或 runtime。

首次 before snapshot、原 runner 與工具 traceback 復原（明示不是原始 redirected log）保存在 `src/cli/.local/udb-acceptance-teacher-20261003/prepared-total/`。修正後唯讀 attempt2 六案關聯 characterization 全通過，target / SYS_SEQ / 三 reference snapshots 不變，view 仍不存在；逐欄 metadata 與 receipt 保存在相鄰 `prepared-total-readonly-attempt2/`。
