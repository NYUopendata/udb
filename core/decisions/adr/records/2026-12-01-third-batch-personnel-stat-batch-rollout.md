# 第三批、人事處、統計處表冊接批次與資料處理決策

## Metadata

- item_type: `adr`
- status: `accepted`
- date: `2026-12-01`
- decision: `115 上期別鍵統一，人事處／統計處／學基庫表冊接 REPORT_DATA_BATCH 及資料轉換規則`
- owner: 使用者（決策）／Claude（記錄）
- source:
  - 使用者逐項決定（2026-11-30～2026-12-01 對話），彙整於 `/home/cys/external/plan-work/匯入資料/11511/第三批盤點_20261130.md`「使用者決定」各節
  - 執行紀錄：`/home/cys/external/plan-work/匯入資料/11511/批次匯入第三批/C_人事處_紀錄.md`、`E_統計處_紀錄.md`；`/home/cys/external/plan-work/匯入資料/11511/期別鍵統一_20261201/紀錄.md`
- depends_on: `core/progress/report-batch-rollout-handoff.md`（第二批 D1～D16）
- affects:
  - `src/cli/docs/contracts/teacher-personnel-current-moe.contract.yaml`
  - `src/cli/docs/contracts/teacher-stat-current.contract.yaml`
  - `src/cli/docs/contracts/student-stat-*-registration-rate-statistics.contract.yaml`、`student-stat-student-retention-rate-statistics.contract.yaml`
  - `src/cli/src/IPWeb.ReportImport.Cli/report-batch-catalog.json`

## Context

第二批已將校庫、技專、高教多數表冊接上 `REPORT_DATA_BATCH`。人事處（教9、教14～18）、統計處（學12-1／12-2／12-3、教1 系列、教5、教6）與學基庫學16 仍直接寫入、寫死 114 年。HEIP 的 115 學年上學期期別鍵（`SYS_RPT_MST` 000013365FA4）與 IP `SYS_B_PERIOD`（0000221BCEF0）不一致。

## Decision

1. 期別鍵：HEIP 115/1 統一為 `0000221BCEF0`，所有引用列一併改鍵；`SYS_RPT_MST` 該 ACTIVE=Y 主檔列經使用者同意例外只改鍵值。不追查另建原因。期別鍵仍由 HEIP `SYS_RPT_MST` 解析，規則不變。
2. 人事處、統計處、學基庫學16 改為「年度由資料與設定決定、接批次」的當期路徑（帶 `--source`），舊 114 命令保留不改；歷年 Y 列不補登批號；既有未發布 N 列（學16 11/16 初版）補登為 Draft 批次。
3. 資料來源沿用：人事處 MOE、統計處 STAT、學基庫 STUDB。教1、教5 UK 含 `BATCH_ID`；教5、教6 允許同年度多個 Draft。
4. 教17 114 下＋115 上合為一批；教16 第二個 view 不列入 MAT／B8；統計處教師類只匯入整合表；教3-1／3-2 MAT 照 view 原邏輯併入外籍教師 106～109 年 Y 列。
5. 學12-1／12-2／12-3 忽略新增「30+大學試辦計畫實際註冊人數」欄，其餘照原欄寫入。
6. 教6 原件空白與「-」寫 0（網站 EF 實體人數欄為不可 NULL 的 int）。
7. 統計處當期路徑的小數：原件十進位值先取 15 位有效數字（Excel 顯示精度）再 AwayFromZero 捨入（教5 0144 9.5749999999999993 → 9.58，與舊 ImportExcel 一致）。
8. 教18 「■否／■是」由標準化（Python，PS-T18 mapText）轉成「否／是」；CLI 只收是／否。
9. 教9 「無是類職級」灰底格照 115 原件值存（金額＝公立標準、比率 100），不判斷顏色；固定寫 OFFICIAL_POST=In、TEACHER_KIND=Normal；教10 本輪不接批次。
10. 未決定的值一律拒絕，出現再議（教17 全部同意／部分同意／全部不同意／全部未完成、教18 ■是以外的未知值）。
11. 不修正 report_validation 模組缺陷（teacher_17、teacher_18、teacher_6、student_16 等），以自建逐列核對補充並標明。

## Consequences

- 115 上 HEIP 與 IP 期別鍵一致，CLI 與舊 ImportExcel 取得同一鍵；還原 SQL 以當次列數為準，之後新匯入會使其失效。
- 教10 舊命令寫入 `MOE_TEACHER_AVG_SALARY` 的列 `BATCH_ID` 為 NULL，需另行接批次。
- 教9 灰底格的數額意義與 114 公布值（只含學加）不同，跨年比較會跳動。
- 發布、刪除與審核者模式仍依第二批決定，需使用者另行下令。

## Downstream Impact

- 正式庫 Draft 批次：1162～1170、1172、1173、1176、1177（1171、1175 已依使用者命令刪除）。
- 契約、catalog、設定 `config/current-source/1151130/`、`1151201/` 與對應測試。
