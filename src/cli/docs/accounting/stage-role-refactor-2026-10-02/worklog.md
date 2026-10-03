# Session Worklog

**Repository:** `/home/cys/core/projects/udb`
**Branch:** `refactor/accounting`

## Summary

299ddc737da3349f4d09ed8662871c07e3c29a8f 完成會計離線 identity 雙模式來源驗證。使用者已明示離線作業，取代先前等待正式DB/VPN的計畫。本批不改CLI runtime，兩種LOG設定各13來源的JSON／兩輪SQL及公私網址同表全部通過。

## Completed Work

- 以repo ERD建立10個主表identity(101,3)，Financial LOG分別nonidentity與identity(1001,7)，所有假設明示且不覆寫正式ERD
- 新建localhost14343與14344隔離container，保留舊錯誤fixture與所有失敗證據
- 兩模式各13profiles的JSON、SQL兩輪及公私網址不reset連續匯入全部通過，identity與SYS_SEQ分別核對
- Financial三份來源22／21／100列，在兩LOG模式都通過update／舊快照核對
- 更新board／COE與可追溯facts，撤銷正式連線作為離線工作的blocker，維持整體NOT_COMPLETE

## Recent Commits

- `299ddc737 test: 完成會計離線 identity 雙模式來源驗證`
- `3f8732c90 docs: 更正 identity 修復交接並保留正式 schema 連線待辦`
- `520aaea3c fix: 保留 ERD 自動遞增 metadata 並更正會計驗收歸因`
- `4896d6dd5 docs: 交接全會計驗收結果與追加寫入修復順序`
- `8517fc4f7 test: 記錄全會計來源驗收與五個寫入器主鍵衝突`
- `33fc490c6 docs: 更新會計測試隔離交接與全來源驗收待辦`
- `f23e73101 refactor: 隔離會計 SQL 測試環境並抽出可重用驗收 oracle`
- `6f196ee27 docs: 更新容量修正與測試交付待辦交接`
- `371f31b29 fix: 防止共用配號與財務查核版本號整數溢位`
- `4523199ec docs: 更新會計維護批次與測試交付審查交接`

## Verification Summary

Build PASS，0 errors、98 warning entries（49 unique，既有測試nullable警告）；.NET1873passed／0failed／1formal lookup skipped，Python246passed。兩個新core operation容器各18表，11target/LOG完整重建schema核對通過。每模式13份JSON逐值與兩輪SQL逐值／加總通過；sharedWeb150列、SYS_SEQ37→187。四份原始Excel hash不變。獨立contract／QA／postfill／final review PASS。

## Retained Issues / Follow-up

- 四個展開writer的allocated-key衍生RPT_SEQ多餘邏輯尚未清理，須獨立SOP批次
- 長期identity-aware SQL fixtures／source oracles尚待修正，含standalone Web年度字串加總；本批wrapper不是永久修復
- 新identity fixture的交易失敗注入尚未執行；原17個SQL測試通過不可當成新identity rollback證明
- 網址表identity由EDMX支持，其他主表identity與全部seed/increment為明示離線假設；LOG兩模式通過不是辨識正式設定
- 尚需追蹤名單維持DOMAIN_DECISION，非13份已完成CLI範圍

## Governance Delta

erd-maintain只用於離線schema證據判讀，不執行正式連線。migration-batch-closeout獨立review先修正驗收器Path與LOG排序假設；test/build依序執行。coding以同lineage刷新worklog/handoff。任務腳本保留plan/reviews，不放入長期測試。

## Evidence Refs

- `src/cli/docs/accounting/stage-role-refactor-2026-10-02/offline-acceptance-facts.json`
- `src/cli/docs/accounting/stage-role-refactor-2026-10-02/full-source-facts.json`

## File Refs

- `plan/reviews/migration-batch-closeout/2026-10-03-accounting-offline-contract.md`
- `plan/reviews/migration-batch-closeout/2026-10-03-accounting-offline-prepare.py`
- `plan/reviews/migration-batch-closeout/2026-10-03-accounting-offline-replay.py`
- `plan/reviews/migration-batch-closeout/2026-10-03-accounting-offline-review.md`
- `Docs/COE/2026-10-02-accounting-append-rpt-seq-collision.md`

## Command Refs

- `python3 plan/reviews/migration-batch-closeout/2026-10-03-accounting-offline-replay.py --log-mode plain --phase first --reset`
- `python3 plan/reviews/migration-batch-closeout/2026-10-03-accounting-offline-replay.py --log-mode identity --phase first --reset`
- `test.py run --repo . --state-root /tmp/accounting-offline-dotnet --verification-plan-file /tmp/accounting-isolation-green-plan.json`
