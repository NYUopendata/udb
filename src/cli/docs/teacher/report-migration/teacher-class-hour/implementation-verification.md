# 教4-1 逐人匯入實作驗證

範圍：114 技專／高教第三次來源的逐人明細。下表為 build、unit 與隔離功能行為證據；**沒有**原件逐值對帳、資料庫資料驗收、正式寫入或報表 view 驗收。

## Behavior RED → GREEN

各 RED 均先確認 build 成功、test discovery 成功、測試 process exit 非零且 TRX 為預期 assertion failure；下列 GREEN 以最終 scoped suite 驗證，不把先前已過案例當新 RED。[精簡 RED 證據](red-evidence.json)在 repo 內記錄每次原始 source/test SHA、build/discovery/test exit、TRX counters、失敗 assertion、log/TRX SHA 與重跑命令；九批原始完整 log/TRX 收於[持久證據附件](evidence/behavior-red-logs-trx.tar.gz)。表中 RED 路徑為該附件成員，GREEN 為[最終驗證附件](evidence/final-verification.tar.gz)的 `scoped-green.trx`。

| 行為 | 新 RED 案數 | RED TRX | RED 完整 log | GREEN 依據 |
| --- | ---: | --- | --- | --- |
| 原列、零時數、同值列、表頭與 ACTIVE | 4 | `red/results.trx` | `red/{build,discovery,test}.log` | `scoped-green.trx` |
| 來源 profile、原件與 normalized SHA、原列映射 | 3 | `provenance-red/results.trx` | `provenance-red/{build,discovery,test}.log` | 同上 |
| source master UNIVERSITY_KEY 與 SYS_RPT_MST 參照 | 3 | `reference-red/results.trx` | `reference-red/{build,discovery,test}.log` | 同上 |
| 45 欄欄位投影與核定預設／別名 | 1 | `shape-red/results.trx` | `shape-red/{build,discovery,test}.log` | 同上 |
| 重複批次、失敗回滾及交易順序 | 3 | `transaction-red/results.trx` | `transaction-red/{build,discovery,test}.log` | 同上 |
| DataTable 型別、同值列獨立寫入 | 1 | `table-red/results.trx` | `table-red/{build,discovery,test}.log` | 同上 |
| manifest 固定表頭／欄映射／checksum／report SHA | 3 | `manifest-red/results.trx` | `manifest-red/{build,discovery,test}.log` | 同上 |
| 平面 reader 保留空白／同值列並拒錯 sheet | 2 | `reader-red/results.trx` | `reader-red/{build,discovery,test}.log` | 同上 |
| JSON 預覽原列／SHA 與拒覆寫 | 2 | `json-red/results.trx` | `json-red/{build,discovery,test}.log` | 同上 |

九批共有 **22 個新測試 assertion failure**；manifest 批次另有先前已通過的 3 個回歸控制，RED TRX 因此是 3 failed／3 passed。後續 identity 44 欄映射、importer 七階段串接、架構註冊及命令路由測試為 schema 查證後新增的 GREEN 行為測試；不宣稱有對應的歷史 RED。最終教4-1 scoped suite **29 passed／0 failed**。

## 功能與回歸

- 共用 Python：高教小型實際 XLS 轉檔 regression，加 accounting/student/entrypoint 相關測試，隔離 venv 使用 `src/cli/tests/python/requirements-dev.txt`；相關 65 passed，全 `src/cli/tests/python` **285 passed、28 subtests passed**。
- 兩份核定原件前處理：見[前處理功能紀錄](preprocessing-functional-check.json)。原檔 SHA、轉檔中間檔 SHA、manifest/report/output SHA 均核對；這不是獨立逐值資料驗收。
- 兩份真 normalized 產物的 reader→manifest→Validate→Rules→Shape 隔離跑測：見[CLI 功能紀錄](cli-functional-smoke.json)。不連 DB。
- 架構 Observed：從編譯後 `TeacherClassHourImporter.Definition.Nodes` 擷取[七階段圖](observed-graph.json)，名稱、角色、順序及 StageAttribute 與 [Expected Graph](expected-graph.md) 全相符；Importer 實際呼叫 `TrackedPipelineExecutor.Execute(Definition, input)` 已核對原始碼。此為 runtime 註冊反射與原始碼審查，不聲稱 Roslyn 全依賴掃描。
- 正式 schema：只查 metadata，見[唯讀紀錄](formal-schema-readonly-check.json)；確認 `RPT_SEQ IDENTITY(1,1)`、45 欄及無索引／PK／unique。
- 最終重新 build UnitTests 專案：**0 warning／0 error**；其後 `--no-build` 執行完整 CLI UnitTests **1,340 passed／0 failed／0 skipped**。完整 Python 再跑 **285 passed／28 subtests passed**。build/test log 與 TRX 在[最終驗證附件](evidence/final-verification.tar.gz)。

資料驗收及正式庫寫入依使用者本輪範圍未執行；完整 migration 仍未關閉。

## SOP 關卡限制

Expected Graph 已與實作後 Observed Graph 比對，但現有紀錄無法證明它在實作前完成審查鎖定；此事前關卡不得以事後比對補算通過。RED 的完整 log／TRX 已保存，審查先於各批 fill 的過程未另有獨立簽核紀錄。資料驗收依本輪授權排除，故本提交只代表匯入實作，不代表 SOP 的完整 migration closeout。
