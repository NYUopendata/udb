# Session Worklog

**Repository:** `/home/cys/core/projects/udb-teacher`
**Branch:** `refactor/teacher`

## Summary

教師 worktree 已盤點23個暫定表冊／51來源profile，首張教1-2依v1.0.5完成架構、完整green、真來源隔離SQL雙輪與rollback/retry，root最終PASS_WITH_DISCLOSED_LIMITS。本地commit 3c7c305ffa730646a185eb5dc86ad1a4f671f89c，未push；其餘22張未實作，正式reference未連線。

## Completed Work

- 完整讀取47 XLSX與4 XLS候選來源，保留hash/header及多source profile。
- 新CLI以shared Seed support七階段實作17欄→22欄，沿UniversityQueryService；三rank只轉換新列。
- manifest三方hash+absolute原始path分類；表冊reader保留physical Blank語意；JSON CreateNew。
- DB identity與SYS_SEQ獨立；Period原INT欄明確varchar投影以供Dapper string DTO。
- 147校、58,098真來源兩輪共116,196列、PART1 9,996與view 2,793 cells每輪逐欄相符。
- 真CHECK bulk fail、CP950容量溢位、school/period null四案例全列與SEQ回滾；2列合法retry通過，哨兵舊rank未修改。

## Recent Commits

- `3c7c305ff feat: 完成教1-2教師整合匯入與隔離報表驗收`
- `00bbda94f feat: 遷移學生表冊 CLI 並整合共用查詢、正規化與隔離驗收流程 (#323)`
- `5721e8607 <feat>:(調整css路徑&更新單位)</feat> (#322)`
- `32a9d31da 新增一覽表截圖工具 (#321)`
- `0254b0ee1 <feat>:(更新jason)</feat> (#317)`
- `f1ed183ac 資訊查詢清單表格列高調整 (#320)`
- `f37e256de feat: 完成技專校務評鑑第二週期匯入與正式切換治理 (#316)`
- `ab022d227 feat: 新增校務評鑑 CLI 匯入 (#312)`
- `e9326f370 [codex] 初始化治理 scaffold (#310)`
- `df5332186 <feat>:(評1-3統計說明更新)</feat> (#313)`

## Verification Summary

Unit1305、Functional205、Architecture37、Analyzer9、Integration本機64＋實際隔離Period1、Python227全PASS；freshRoslyn7bindings/0diagnostics。原始normalized987,666 cells、JSON22/SQL22、兩輪多層報表、schema/identity/null/collation/rollback/retry PASS。root獨立live readonly SQL與oracle3tests亦PASS。10指定案例隔離remediation RED經root審後GREEN10/10，原tests bytes不變。66file exact scope及cachedcheck PASS，無active hook，freshbuild0diagnostics。正式reference NOT_RUN，schema identity及school keys為明示offline模擬。

## Retained Issues / Follow-up

- 其他22教師表冊須逐張SOP，不因共源target完成而標DONE。
- 10例NotImplemented stub歷史RED缺口保留，不以remediation追認原test-first合規。
- 第一輪CLI stdout未保留，已透過不重匯的唯讀recovery核對全欄；receipt明載。
- FreeTDS CP950解碼需SQL nvarchar投影，未變更資料庫來源內容。

## Governance Delta

採使用者核准三rank本次新列轉換，保留舊資料；sharedCurrent lookup與legacy current:false差異、lookup error precedence、identity overlay均明列，不執行ACTIVE發布。任務count/date/port只留slice配置與.local操作，不混入長期測試。

## Evidence Refs

- `src/cli/docs/teacher/report-migration/teacher-integration/isolated-acceptance.json`
- `src/cli/docs/teacher/report-migration/teacher-integration/verification-progress.json`
- `src/cli/docs/teacher/report-migration/teacher-integration/architecture-observed.json`

## File Refs

- `src/cli/docs/teacher/report-migration/inventory.json`
- `src/cli/docs/contracts/teacher-stat-teacher-integration.contract.yaml`

## Command Refs

- `python3 src/cli/.local/teacher-integration-acceptance-task.py verify-first`
- `python3 src/cli/.local/teacher-integration-acceptance-task.py second`
- `python3 src/cli/.local/teacher-integration-rollback-task.py`
- `git diff --check`
