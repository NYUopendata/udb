# 教19 raw 遷移交接

## 範圍與狀態

工作目錄 `/home/cys/core/projects/udb-teacher`，分支 `refactor/teacher`。本次只處理 11410 表冊的 `dbo.sird_regular_teacher_teaching_hours` raw 寫入路徑。使用者核定技職司原始檔 `教19`（147 原列，`TVEDB`）與教育部第二次 `工作表2`（149 原列，`MOE`）；涵蓋 113 下及 114 上，共 296 原列、1,184 筆四職級候選列。兩份原件 SHA、資料格 checksum、欄位與版本裁定見[決策紀錄](decision-record.md)與[契約](contract-candidate.md)。公開 CLI 為 `teacher-basic-teach-hours import`。

Gate 1 來源契約、Gate 2 真 RED、Gate 3 實作與測試、Gate 4 隔離 SQL 已完成並由主 agent 分關審查。本次 Gate 5 檔案已準備待主審及 scoped commit；正式資料庫僅做 schema、參照及既存值 SELECT，正式寫入數為 0。112／113 年來源、11410 其他版本、衍生 view、正式匯入及發布均未驗收。跨年度表冊身分仍是 provisional。

## 可重查證據

- [Gate 1 來源評估](gate1-source-assessment.md)、[核定決策](decision-record.md)、[正式唯讀調查](formal-readonly-evidence.json)：包含 11410 來源差異、校庫版本碼、正式 schema、索引、期間及 1,176 筆既存列的唯讀聚合。
- [Gate 2 v2 RED](gate2-red-v2-record.md)：34/34 真 assertion failure，獨立核定原件 SHA 與完整原列拒絕情境；原 RED 歷史保留。
- [Gate 3 實作](gate3-implementation-record.md)、[Observed Graph](observed-graph.md)：46/46 教19單元測試、37/37 架構測試；公開 CLI 對技職 147→588、教育部 149→596 的 JSON 預覽；兩來源偽造平面及配套 manifest/report 於公開路徑拒絕。
- [Gate 4 隔離驗收](gate4-isolated-replay-record.md)：原始 Excel 獨立 oracle 對 Python 平面、公開 CLI JSON、隔離 SQL 逐列逐欄零差。SQL 共 1,184 列×8 判定＝9,472 項，正式既存 1,176 列整列 SHA 不變；`1148`、`1R04` 各新增四列 `ACTIVE=N`，`0007` 八筆同值舊校鍵保留。重匯、完整群組補缺、異值／缺職級／雙鍵拒絕、真 SQL 故障 rollback 與 retry 通過。七個本機 allowlist 隔離資料庫由正式唯讀 schema/既存快照建立；原始命令、環境、SHA 與逐值結果見該紀錄的證據連結。本機完整逐列 log 位於 `/tmp/udb-teacher19-gate4/`。
- [Gate 5 收尾](gate5-closeout.md)：Release solution build、完整單元與架構測試結果、hook 與提交範圍。

## Gate 4 計數覆寫史

最初 SQL oracle 只累計每列四項，結果為 4,736。腳本後來擴為八項時，`evidence/gate4-main-sql-oracle.json` 曾被覆寫；原 4,736 檔案位元組未保留。[4,736 重建檔](evidence/gate4-main-sql-oracle-v1-reconstructed.json)明示是歷史重建，不能視為原始執行產物。[獨立新檔名 v2 唯讀重播](evidence/gate4-main-sql-oracle-v2.json)得到 9,472 項零差；[產物來源核對](evidence/gate4-artifact-provenance.json)記錄執行命令與目前檔案 SHA。這項證據歷史限制應隨後續審查保留。

## 後續審查界線

主 agent 審查 Gate 5 暫存檔與證據後，才決定是否建立本地 scoped commit。正式匯入前仍需另行核定正式寫入及衍生 view 驗收；本次隔離 PASS 不能當成正式資料已匯入。
