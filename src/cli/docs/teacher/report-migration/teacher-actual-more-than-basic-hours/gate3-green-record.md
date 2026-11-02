# 教20-1 Gate 3 GREEN 與程式邊界

狀態：**Gate 3 候選，待主 agent 複核；Gate 4 尚未放行。** [Gate 2 有效 RED](gate2-red-record.md)保留原始 41/41 assertion failure 的 log／TRX／來源快照，不以 GREEN 覆寫。新實作的 [Observed Graph](observed-graph.md)與[Expected Graph](expected-graph.md)已逐節點對照。

## 實作與單元核對

公開 `teacher-actual-more-than-basic-hours import` 接收平面 Excel、manifest、mapping、target 及錯誤 CSV；來源讀取鎖核定原件與 mapping SHA、列界、報告、資料格 checksum，拒絕原始多層檔直接使用。技職預聚合列與 MOE 個別列分別解析，MOE 只在核定七欄鍵聚合；助教排除，`1195`／`1148` 保留，系名只 trim 邊界、字形原樣，講師為 `Lecturer`。每個有效群輸出四個 `count int` 原因列；JSON target 保留原列及預覽狀態，沒有寫入。mssql target 使用既有 `SqlAccountingDbContext` 單交易，交易內重核期間／校鍵，四原因完整同值保留、整群缺失補入、異值／部分原因／雙鍵拒絕；SQL 執行或驗證失敗不呼叫 Commit，Dispose 負責 rollback。

主 agent 提醒的兩個風險已在程式與測試中處理：來源 `113/下→113/2→00001F02B421`、`114/上→114/1→00002090C5F2` 的核定期間鍵精確核對，交易內再次比對來源年期；`0007` 既存不同校鍵僅在同來源校碼且 `IS_OLD=Y`、四原因完整同值時保留，任意不同校鍵拒絕。單元測試另驗正式 DataTable 的 `count` 型別為 int、原因字串 1–4、ACTIVE=N/Robot，以及模擬插入故障時沒有 Commit。SQL 真實回滾與字形唯一鍵仍需 Gate 4 實測。

[Gate 3 重播腳本](oracle/replay_gate3_green.py)按順序執行 build、教20-1 單元及整套架構測試，保存命令、stdout、stderr、exit 與 TRX；[來源快照](evidence/gate3-green-review-candidate.json)列七個程式／測試檔的 SHA，前後相同。

| 證據 | 真實結果 |
| --- | --- |
| `evidence/gate3-build.*` | build exit **0**；0 warning、0 error |
| `evidence/gate3-unit.*`、[單元 TRX](evidence/teacher20-1-gate3-unit.trx) | 50/50 通過，0 skip/error；TRX SHA `94959d8e1d821e7e27662113bd62bdcf11e189def07ec6cd20f8fda20c6481ad` |
| `evidence/gate3-architecture.*`、[架構 TRX](evidence/teacher20-1-gate3-architecture.trx) | 37/37 通過，0 skip/error；TRX SHA `39059202495a9de3eb6c43032fcf0aeb891a8f0da2fc0f84f46c93f00beac11f` |

Gate 3 的 GREEN 是程式邊界與模擬 persistence 的證據。原件→平面→CLI JSON 逐值核對、隔離庫既存資料同值重匯、字形 `料`／`料` 在正式 collation 的唯一鍵行為、真 SQL 故障 rollback/retry、view 可見性都尚未驗收；正式庫沒有寫入。
