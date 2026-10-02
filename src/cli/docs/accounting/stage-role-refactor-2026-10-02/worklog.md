# Session Worklog

**Repository:** `/home/cys/core/projects/udb`
**Branch:** `refactor/accounting`

## Summary

完成測試隔離f23e73101與交接33fc490c6，並以8517fc4f7124e4ae3c9f55d42b889e8c2d12a3e1提交全部會計真實來源失敗基線。十命令十三來源已全部實跑，但五個尚未修正的寫入器第二輪會主鍵衝突，因此會計整體仍未完成。

## Completed Work

- 保留十一舊SQL業務案例改自有fixture，真實commit跨連線驗證；移除任務DB與日期腳本依賴
- 四份Excel重新normalize，14配置validation成功，選13CLI_DONE進行驗收，未決追蹤名單排除
- 透過core/operations建立獨立loopback14342容器，沿用已審核reference快照與文件化HEIP DDL，非新擷取正式資料
- 七份來源兩輪通過：RelatedRatio、三類私校收入/支出、三份FinancialSituation；append舊全欄保留，financial舊LOG全欄比對
- 確認其餘六來源對應五個writer有RPT_SEQ批內序號寫實體PK的缺陷，保存原始錯誤及rollback證據

## Recent Commits

- `8517fc4f7 test: 記錄全會計來源驗收與五個寫入器主鍵衝突`
- `33fc490c6 docs: 更新會計測試隔離交接與全來源驗收待辦`
- `f23e73101 refactor: 隔離會計 SQL 測試環境並抽出可重用驗收 oracle`
- `6f196ee27 docs: 更新容量修正與測試交付待辦交接`
- `371f31b29 fix: 防止共用配號與財務查核版本號整數溢位`
- `4523199ec docs: 更新會計維護批次與測試交付審查交接`
- `c540c9294 fix: 收斂會計學校查詢選項並釐清解析器與現行架構`
- `0d2a4cdfe docs: 更新財務查核欄位與混合交易驗收交接`
- `50561b4ee fix: 補齊財務查核欄位約束與混合寫入交易驗證`
- `5a6a1592b docs: 更新財務查核日期修正的提交交接`

## Verification Summary

前批完整.NET1873passed/1formal lookup skipped、17會計SQL實跑、Python246passed、build及Roslyn零診斷。此批runtime與測試輸入未改，不重稱重跑.NET。新container18表bootstrap PASS；11target/LOG schema比對PASS；4原始檔hash不變。十三份JSON/首次SQL值、ordered values及numeric sums全通過，第二輪7passed/6failed；六次RPT_SEQ0 PK失敗前後完整狀態及SEQ相同。任務脚本py_compile、diffcheck與獨立preflight/QA/evidence review PASS，但source acceptance明確FAIL。

## Retained Issues / Follow-up

- CashFlows、TuitionsFeesIncome、BalanceSheet、WebAddress、BalanceOfPayments五個writer尚未修復；Web公私來源共用writer故6profile失敗
- 獨立WebAddress verifier把YEAR字串與Decimal相加；本任務wrapper只做同值型別轉換，永久工具與regression仍須修
- 修復後須驗公私網址共享表不清空的跨來源情境，及全部13來源重播
- 尚需追蹤名單1仍DOMAIN_DECISION/CLI_PENDING；正式lookup連線測試仍1skip；未push

## Governance Delta

test與migration-batch-closeout將任務編排保留plan/reviews、長期oracle保留tools/acceptance；每批依coding提交並渲染同lineage worklog/handoff。本批只交付失敗證據，不補寫不存在的runtime修復或signoff；已開OPEN COE。

## Evidence Refs

- `src/cli/docs/accounting/stage-role-refactor-2026-10-02/full-source-facts.json`
- `src/cli/docs/accounting/stage-role-refactor-2026-10-02/test-isolation-facts.json`

## File Refs

- `plan/reviews/migration-batch-closeout/2026-10-02-accounting-full-acceptance-review.md`
- `Docs/COE/2026-10-02-accounting-append-rpt-seq-collision.md`
- `src/cli/docs/accounting/stage-role-refactor-2026-10-02/audit-board.yaml`
- `src/cli/tests/IPWeb.AccountingImport.IntegrationTests/LOCAL_SQL_TESTS.md`

## Command Refs

- `python3 plan/reviews/migration-batch-closeout/2026-10-02-accounting-full-prepare.py`
- `python3 core/operations/import-acceptance-db/run.py --artifacts src/cli/.local/accounting-full-20261002/bootstrap --name udb-acceptance-accounting-full-20261002 --port 14342`
- `python3 plan/reviews/migration-batch-closeout/2026-10-02-accounting-full-replay.py --phase verified-baseline --reset`
