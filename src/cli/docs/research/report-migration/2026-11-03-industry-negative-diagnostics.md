# 研1 負值診斷補齊驗收（2026-11-03）

本次修復研1遷移漏失的 Legacy 負值診斷。Legacy `FrmSirdIndustryCooperativeResearchProject` 與 `NegativeNumberVerfiedDomainEventHandler` 對四捨五入後小於零的金額產生錯誤紀錄，仍繼續寫入；原 CLI 保留負值，卻沒有將診斷及問題列輸出。修復後每個負值金額產生一筆 `NegativeAmount`，透過 outcome `warnings` 及 JSON write plan `Warnings` 提供完整 normalized 標頭／資料列。

契約見 [研1 contract 1.4.0](../../contracts/research-industry-cooperative-research-project.contract.yaml)。範圍只包含研1診斷與來源定位資訊，不改 SQL persistence、配號、交易、十二桶對應及 signed amount。工作區原已有 CLI namespace 改名；該改名不屬於本次修復。

## 實作與架構

七階段仍為 ReadSource → Validate → ApplyBusinessRules → ShapeTarget → PrepareWrite → Commit → ProjectResult。ReadSource 解析 hash 綁定 manifest 的來源工作表、來源列宣告；Rules 在既有金額解析／四捨五入後建立診斷，不新增 IO；Shape／PrepareWrite 透傳診斷。每次 Import 建立獨立 warning state，逐筆附加，成功及後續失敗 outcome 均保留已檢出的紀錄。CommitResult 及 persistence 邏輯未改。

診斷的 `sourceRow` 是實際 normalized 實體列號；`declaredSourceRows` 是 manifest 宣告的來源列。`rowMappingEvidence=manifest-declared` 只表示採用宣告，並不表示逐格比對原件；沒有映射時為 `unavailable` 且來源列清單為空。若 manifest 的來源是格式轉接檔，`sourcePath` 指向該檔，不能據此聲稱持有最初原件完整列。完整 `normalizedHeaders`／`normalizedValues` 可重建本次受驗輸入列，由外部錯誤資料匯出回查最初原件。

## 驗證結果

| 驗證 | 結果 |
|---|---|
| RED build／discovery | 成功，10 個測試案例可發現 |
| 有效 RED | 7 個缺少 warning 的行為 assertion 失敗；3 個非負值控制通過；主 agent 已審查後才填充 |
| 最終研1 functional | 31 通過、0 失敗、0 略過，其中本次新增 13 個案例 |
| 最終研1 unit | 55 通過、0 失敗、0 略過 |
| TV-30 真實 normalized 來源 JSON replay | 73 來源列、876 準備列；1 筆負值 warning |
| 與原 preview 欄位對帳 | 876 筆所有持久化欄位逐筆一致，僅排除每次生成的 TRX_DATE |
| 寫入副作用 | provider=json；committedRowCount=0；hasDatabaseSideEffects=false |

回歸涵蓋同列多負值、括號／千分位解析、`-0.4 → 0` 不警告、`-0.5 → -1` 警告、零／正值控制、完整問題列 JSON、Shape 容量失敗、模擬 Commit 失敗、明示／未知來源列映射、不合法來源列在 lookup 前拒絕、同 importer 連續匯入不污染後次結果。狀態隔離及不合法映射共三案是初次 GREEN 後補強，未冒列於原 RED。

真實 replay 的唯一 warning 為技專 TV-30，normalized 第 72 列，政府部門資助委訓計畫 `G/D=-255102`。診斷包含 16 個標頭與 16 個儲存格；金額保留不變。此 replay 使用正式學校參照唯讀 lookup，並未重新匯入正式庫。

## 證據與限制

證據位於核准本機資料區：`/home/cys/external/plan-work/匯入資料/11511/1103高教/COE負值遷移修正/研1/`。原件與完整問題列資料不收入 repository。

- `red-receipt.json`、`red.trx`、`root-red-review.json`：有效 RED、當時 snapshot hash 及主 agent review。
- `final-test-receipt.json`、`functional-final.trx`、`unit-final.trx`：最終命令與測試結果。
- `expected-warning-architecture.json`、`observed-warning-architecture.json`：修復前預期職責、實作宣告及實際 runtime stage trace 對照；未宣稱執行全 repository Roslyn graph 掃描。
- `actual-tvedb-preview.execution.json`、`actual-tvedb-preview.json`、`actual-tvedb-outcome.json`、`actual-tvedb-parity.json`：JSON-only replay 命令、含 warning 的寫入計畫／outcome、欄位對帳及完整 normalized 問題列。
- `completion-receipt.json`：本次檔案 hash、測試及驗收摘要。

本次未執行正式資料寫入、隔離 SQL 重匯／rollback 重驗、其他表冊全量測試、部署、stage 或 commit。SQL adapter 未修改；本次新增診斷的 Commit 失敗保留行為由模擬 persistence 驗證。最初原件完整錯誤 Excel、正式既存負值唯讀核對與整批交付由主 agent 另行留證，不能以此 JSON replay 取代。是否發布及後續正式匯入仍屬後續工作。
