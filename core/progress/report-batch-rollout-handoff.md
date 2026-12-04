# 表冊批次機制導入（115 年第二批匯入）Handoff

## Metadata

- item_type: `handoff`
- status: `in_progress`（第二批、第三批、人事處、統計處、學16 正式庫 Draft 匯入完成；2026-12-03 已只留每組最新 Draft，高教研1 改匯專任教師（1178）；12-03 下午補教師流水號、修學4／研5 快照表、職3-1 高教改匯高教司新版（1179）、教6 重匯（1180）；發布待使用者決定；第二批部分原件驗證未完成）
- owner: 使用者（決策）／Claude（執行）
- layer: `core.progress`
- created_at: `2026-11-24`
- modified_by: `claude`
- source:
  - 使用者指示：第二批（115.11.20 校庫、115.11.19 技專）以 REPORT_DATA_BATCH 批次機制匯入；「執行，授權，不用詢問，禁止變更Y的資料」
  - 決策紀錄 D1～D16：`/home/cys/external/plan-work/匯入資料/11511/1120校庫第二次/批次試做/A1_決策紀錄.md`
- related_artifacts:
  - CLI 批次服務：`src/cli/src/IPWeb.ReportImport.Cli/Infrastructure/Batch/`（`SqlReportBatchService`、`ReportBatchScope`、`ReportBatchSourceManifest`）
  - 表冊對照：`src/cli/src/IPWeb.ReportImport.Cli/report-batch-catalog.json`
  - 各命令契約的 `report_batch:` 段：`src/cli/docs/contracts/*.contract.yaml`
  - 新命令契約：`src/cli/docs/contracts/student-sird-international-university-collaboration.contract.yaml`
  - 第二批來源設定：`src/cli/config/current-source/1151119/`（技專）、`1151120/`（校庫）

## 外部證據位置（未進 repo）

- 逐表工作資料夾（規格、SQL、隔離／正式執行紀錄、快照、B8 比對、時間紀錄）：`/home/cys/external/plan-work/匯入資料/11511/批次匯入/01_校13` … `32_校12學雜費減免`
- 刪除第一批 SQL（只寫未執行）：各表 `sql/DEL_刪除第一批_*.sql`。不刪 MAT，已不適用，改用下方「只留最新批次」重新產生的 DEL
- 執行工具：`/home/cys/external/plan-work/匯入資料/11511/批次匯入/工具/`
- 摩擦紀錄 #1～#71：`/home/cys/external/plan-work/匯入資料/11511/批次匯入/摩擦紀錄.md`
- 逐表 checklist：`/home/cys/external/plan-work/匯入資料/11511/第二批匯入checklist.md`

## 現行狀態（2026-11-24）

1. 正式庫 `HEIP_114_PRODUCTION`：第二批清單上的表冊與追加的校10 A 類、校12 皆已以 Draft 批次寫入（批號 1001～1150，SEQUENCE `SEQ_REPORT_BATCH_ID`）。ACTIVE 一律維持 `N`；每張表以執行前後快照證明 ACTIVE=Y 原始資料與網站 view 的 Y 輸出未變。未發布任何批次。
2. 每張表的作法：raw 表加 `BATCH_ID`（UK 納入）→ 補登 11/03 第一批為 Draft → 新版 CLI 匯入第二批（同交易配號、蓋批號、記事件）→ 由 view 產生 `MAT_` 表／`MAT_SRC_` 函式／`MAT_REFRESH_` 程序 → 隔離與正式庫雙軌比對（B8）。現行網站 view 未改。
3. 已知限制：審核者模式（看 ACTIVE=N）會混入同期多批 Draft；學10／學10-2 因子表依 id 加總，該模式下 114 年數字會加倍（摩擦 #59）。使用者指示暫不處理。
4. 本輪新增或調整的 CLI 能力：
   - 批次服務與表冊對照（含 `rowScope`、`reportScopes` 依列值分流）；
   - D8／D9 期別規則（同學年上下學期合批；教11／12「下上」跨學年合批）；
   - D10 子表帶 `BATCH_ID`（學10／學10-2）；
   - D12 新命令 `student-sird-international-university-collaboration`（寫入網站實際使用的 COLLABORATION 表，113 年原件重跑 6,618/6,618 相符）；
   - D16 校12 `--source-profile ministry|schooldb`（校庫原件由 CLI 彙總，113 年原件重跑 720/720 相符；RPT_SEQ 允許 IDENTITY）。

## 資料來源修正（2026-11-24）

- 缺陷：第二批高教原件路徑無「高教」，校14學分、校15、研9、研4經費的 CLI 依路徑判斷失敗，批次 1058／1064／1076／1082 寫入空白 DATA_SOURCE（摩擦 #72）。
- 資料：使用者授權後以單一交易改為 HEDB 並重整 MAT、記 DataCorrected 事件（共 209,000 列，Y 不變；`批次匯入/資料來源修正_20261124/`）。
- 程式：commit `b41a480f5`。標準化工具依 `target.dataSource` 在檔名加「高教-／技專-」並寫入 manifest `dataSource`；CLI 共用 `DataSourceResolver`（契約 `shared.data_source_resolution`），判斷不出或矛盾即拒絕。

## 合計驗證（report_validation 模組，2026-11-24）

- 原件 vs 資料庫：高教 13 張相符（`批次匯入/第二批驗證/第二批/`）。
- 標準化檔 vs 資料庫：高教 10 張相符（`批次匯入/第二批驗證/標準化檔驗證結果_20261124.md`）。使用者指示 report_validation 須讀原件才算交叉比對，此結果不計入原件驗證。
- 尚未以原件驗證：學2-1、學11、校19、校21、校22、學10、教1、教11、教12、校10-2、學10-2、職3-1、校10 A 類、校12、技專學生類 16 張。

## 第三批、人事處、統計處、學基庫（2026-12-01）

- 決策：[ADR 2026-12-01](../decisions/adr/records/2026-12-01-third-batch-personnel-stat-batch-rollout.md)。
- 期別鍵：HEIP 115/1 由 000013365FA4 統一為 0000221BCEF0（7 張表、516,179 列及主檔 1 列；Y 不變；`/home/cys/external/plan-work/匯入資料/11511/期別鍵統一_20261201/`）。
- 正式庫 Draft 批次（ACTIVE 皆 N，未發布）：
  - 第三批高教／技專：1151～1161（設定 `src/cli/config/current-source/1151130/` HE-／TV-）。
  - 人事處：教14 1163、教15 1165、教16 1167、教17 1169、教18 1170、教9 1177。
  - 統計處：學12-1 1162、學12-2 1164、學12-3 1166、教1 1168、教5 1173、教6 1172（2026-12-03 由 1180 取代並刪除）。
  - 學基庫學16：1176（1201 版）。
  - 已依使用者命令刪除：1171（教5 捨入偏差舊批）、1175（學16 11/16 初版）。
- 原件 report_validation：第三批 11 批、人事處、統計處、學16 全部相符或以自建逐列核對補足（模組缺陷不修）；報告在 `批次匯入第三批/驗證/`。
- 外部紀錄：`/home/cys/external/plan-work/匯入資料/11511/批次匯入第三批/`（C_人事處_紀錄.md、E_統計處_紀錄.md、各表資料夾、DEL 備用 SQL）。
- 待辦：115 學1 匯入後重製教5（1173）MAT；教10 接批次；第二批原件驗證未完成項目仍如上。

## 只留最新批次（2026-12-02～12-03）

- 決策：[ADR 2026-12-02](../decisions/adr/records/2026-12-02-keep-latest-draft-batch.md)，取代第二批 D1（並存保留）。
- 正式庫刪除 30 個原始表的 58 個舊 Draft（含學20-1 的 1144，保留 1160），每組只留批號最大者，ACTIVE 全部是 N。
- 刪除量：原始列 1,009,845、MAT 113,044、子表 96,865、論文明細 60,645、批次列 85、事件 128。
- 每組都先在隔離庫演練（用完即 DROP）；正式庫逐批演練回滾後比對，再提交並比對；Y 與 view Y 雜湊不變（本次實測）。
- 紀錄：`/home/cys/external/plan-work/匯入資料/11511/批次匯入第三批/F_只留最新批次_紀錄.md`、`60_只留最新批次/`。
- 摩擦：research `external/observe/frictions/` G-20261203-094810～094819、131707；整理見 `external/observe/udb-importer-keep-latest-2026-12-02/analysis.md`。
- 高教研1（2026-12-03）：
  - 第三批原件拆成專任教師（F～P）和其他人員（Q～AA）；使用者指示「研一只匯入專任教師的資料」「只做F-P欄」。
  - 新設定 `src/cli/config/current-source/1151130/HE-R01.json` 只取 A～P。
  - 正式 Draft 批次 1178（1,020 列，合計與原件 E～P 相同），第二批合計數 1076 已刪除。
  - 技專研1 1155 原件沒有拆分，依使用者決定維持。
  - 紀錄：plan-work `批次匯入第三批/F_只留最新批次_紀錄.md`、`61_研1高教專任/`。

## 第三批追加（2026-12-03 下午）

- 紀錄：plan-work `批次匯入第三批/F_1203_教師流水號_快照表_職3-1_教6_紀錄.md`。正式庫寫入皆由使用者以 `!` 執行；ACTIVE 皆 N。
- 教4-1 技專教師流水號：統計處 115 教師類檔「教師流水號」51,132 列寫入 EXTERNAL_TECH_TEACHER（YEAR=115）；MAT 1116 → 1,262／73；view Y 不變（`62_教師流水號/`）。
- 學4、研5 網站快照表：網站 view 讀 `*_TABLE` 快照表，12/02 重建時新舊 Draft 並存、刪舊批後未重建，N 列重複計入。已以 `63_快照表重建/` SQL 只重建 N 列：學4 87,235 → 43,620、研5 85,779,614,715 → 29,704,847,477；兩表 Y 不變；其餘 12 張快照表一致。
- 職3-1（教8-1）高教：改匯高教司 115.11.20（115.10期）新版，設定 `src/cli/config/current-source/1151203/HE-T04.json`；「本表無資料」與 NULL 依使用者決定寫 0。Draft 1179（74 列，逐校與原件相符），1126 已刪除；技專 1125 不動（`64_職3-1高教司/`、`60_只留最新批次/groups/G32/`）。
- 教6：長榮 115 -7.27 是雙重捨入（CLI 存 4 位 -7.2650、view ROUND 2 位）。統計處重新提供 2 位小數的 `教6.xlsx`，設定 `src/cli/config/current-source/1151203/STAT-T06.json`；Draft 1180，與 1172 只差長榮 -7.27 → -7.26；1172 已刪除。程式與契約未改（`65_教6重匯/`、`groups/G33/`）。
- 教5：原始 1173 已在（147 列），但網站 view 以同學年學1（STAT_STUDENT_STATISTICS 日間在學）重算學生數，115 學1 未提供，所以 view／MAT 0 列（12/01 已知並同意先接受）。
- 摩擦：research `external/observe/frictions/` G-20261203-171138、171155～171159。

## 驗證（本次實測）

- 審查修正後：單元測試 3,596、功能測試 1,043 全部通過；整合測試 99 通過、44 略過（2026-11-24）。
- 2026-12-01 全部變更：單元測試 3,734 全部通過（本次實測）；功能 1,043、分析器 9 通過、架構 1 項（StudentSeedBoundaryTests，base 即失敗）為子代理實測紀錄；整合測試未跑。
- 各表隔離彩排與正式庫 B8、Y 不變快照：見各表 `iso.log`、`prod.log`、`正式執行/`。
- 未驗證：網站畫面實際呈現（未讀 MAT）；發布流程；刪除第一批 SQL 只做過演練（學10-2、校10-2 有演練紀錄，其餘於隔離彩排演練）。

## 程式審查（2026-11-24，/code-review medium）

已修正（使用者逐項同意）：

1. 批次期別不再以期別鍵回查 HEIP：校12、助學在取得期別鍵時就帶學年學期（鍵可能來自 IP 庫，兩庫同期鍵可能不同）。
2. 表冊顯示表資料庫改由 `AppSettings:ReportDisplayDatabase` 設定（正式／測試／debug 均為 `IP_114_PRODUCTION`），未設定或名稱不合法即拒絕；隔離庫實寫驗證通過。
3. 學11 COLLABORATION 路徑同時含高教／校庫與技專／技職標記時拒絕（AmbiguousDataSource）。
4. 學11 新命令 `--help` 補 `--manifest`。
5. 共用原始表列範圍（學2-1）只在已遷移時檢查。
6. 校12 表結構錯誤訊息改為與 IDENTITY 放寬一致。
7. 校12 schooldb 格式拒絕負數（ministry 格式維持 signed Int32）。
8. 表上已有 BATCH_ID 卻未登記表冊對照時拒絕（BatchCatalogMissing），不再靜默照舊寫入。
9. `SEQ_RPT` 配號的 SYS_SEQ 資料庫改由 `AppSettings:ReportSequenceDatabase` 設定（原寫死 `IP_114_PRODUCTION`）；隔離庫實寫驗證配號接續正確。年度改名時只改設定檔的 `ReportDisplayDatabase`、`ReportSequenceDatabase` 兩行。

已知限制（不改）：

- 教11／教12 以「期別＋來源＋寫入秒＋BATCH_ID IS NULL」補蓋批號；同秒若有其他程式寫入同期資料，會因筆數不符而整批失敗（不會蓋錯）。
- 學11 舊命令 COOPERATION 的路徑判斷順序未改（只修新命令）。

## 待使用者決定

1. 各表冊發布哪一批（發布需另行下令；同表冊／年度／學期／來源至多一個 Published，D7）。
2. 被取代的舊已發布資料刪除或保留（舊 Draft 已於 2026-12-03 只留最新）。
3. 審核者模式下多批 Draft 混入的處理（目前每組只剩一批，機制未改；之後再匯入同期資料仍會發生）。
4. 只留最新批次的摩擦處理順序（隔離 clone 生命週期與耗時、刪除範本納入 MAT）。
5. 教5：等 115 學1 匯入後重製 1173 的 MAT（建議），或改 view 直接用原件學生數與生師比（契約變更，需先比對歷年）。
6. 批次刪除／重匯流程是否納入網站快照表重建（G-20261203-171138）。

## 待辦

1. CLI 批次與審查修正已提交並 push（至 `c2267fe07`）；資料來源修正 `b41a480f5` 已提交、未 push。
2. 第一批／第二批原件逐表比對腳本移入長期交付區（目前在 plan-work）。
3. plan-work 執行工具（`批次匯入/工具/`）是否收斂為 repo 正式工具，另議。
