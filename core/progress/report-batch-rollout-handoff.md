# 表冊批次機制導入（115 年第二批匯入）Handoff

## Metadata

- item_type: `handoff`
- status: `in_progress`（正式庫 Draft 匯入完成；發布、刪除第一批、審核者模式待使用者決定；CLI 變更待審查與提交）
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
- 刪除第一批 SQL（只寫未執行）：各表 `sql/DEL_刪除第一批_*.sql`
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

## 驗證（本次實測）

- 審查修正後：單元測試 3,596、功能測試 1,043 全部通過；整合測試 99 通過、44 略過（2026-11-24）。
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
2. 是否執行「刪除第一批」SQL、被取代的舊已發布資料刪除或保留。
3. 審核者模式下多批 Draft 混入的處理。

## 待辦

1. CLI 變更審查後提交（目前全部未 commit）。
2. 第一批／第二批原件逐表比對腳本移入長期交付區（目前在 plan-work）。
3. plan-work 執行工具（`批次匯入/工具/`）是否收斂為 repo 正式工具，另議。
