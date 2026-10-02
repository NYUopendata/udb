# Session Worklog

**Repository:** `/home/cys/core/projects/udb`
**Branch:** `refactor/accounting`

## Summary

FinancialSituation日期投影已修正為varchar原值；三來源第二輪更新及LOG全欄parity通過。角色重構基準f62516d31；本次日期patch commit b081af93e88b70dcbd60526cbdfb1b5dba675ed2。完整SOP仍受schema enforcement與MT01阻擋。

## Completed Work

- QueryService唯一runtime變更為TRX_DATE AS TrxDate
- 固定隔離庫真SQL日期原值測試及三來源兩輪更新驗收
- 保留舊before/after artifact，新date-fix phase嚴格檢查成功
- COE日期根因已解，board保留schema/MT01未完成

## Recent Commits

- `b081af93e fix: 保留財務查核日期原值以修復更新日誌溢位`
- `3369b247e docs: 補齊財務查核角色重構與驗收阻擋交接`
- `f62516d31 refactor: 重整財務查核 Rules 與 Shape 並保留既有更新行為`
- `a239d45fd docs: 補齊私校資本支出驗收的提交交接紀錄`
- `95e692ac7 refactor: 重整私校資本支出階段並修正重複匯入配號`
- `bd19bf131 docs: 補齊私校經常支出驗收的提交交接紀錄`
- `ad5b7a065 refactor: 重整私校經常支出階段並修正配號與捨入`
- `48ff43153 docs: 補齊私校收入驗收的提交交接紀錄`
- `7bab1d788 refactor: 重整私校收入階段並修正配號與捨入`
- `00306cdca docs: 補齊財務比率驗收的提交交接紀錄`

## Verification Summary

D01真SQL red1fail後green；完整.NET1714passed/0failed/9skip（其他四張8rollback與formal lookup未設連線，D01已實跑），Python245passed；build0diagnostics，fresh Roslyn前後0diagnostics且calls/bindings全同。三來源22/21/100筆，兩輪成功；LOG逐欄含TRX_DATE等於更新前main，serial+1、key/SEQ不變、JSON全同。

## Retained Issues / Follow-up

- FinancialSituation DataTable length/nullability及AUDIT_RANGE annotation仍待修
- MT01混合insert/log materialization與joint rollback未完成
- HP01/QL01/DOC01/shared allocator容量待辦
- 不push、正式庫零存取、既有dirty保留

## Governance Delta

persistence2.0.1，使用者核准直接原值日期投影；test與migration-batch-closeout控制red-first及獨立審查，coding產生同lineage交接。依使用者每批完整SOP第25步啟用handoff gate，不改git facts。

## Evidence Refs

- `src/cli/docs/accounting/stage-role-refactor-2026-10-02/financial-situation/date-fix-facts.json`

## File Refs

- `src/cli/docs/accounting/stage-role-refactor-2026-10-02/audit-board.yaml`
- `Docs/COE/2026-10-02-financial-situation-existing-log-date-overflow.md`
- `plan/reviews/migration-batch-closeout/2026-10-02-financial-date-review.md`

## Command Refs

- `test.py run --repo . --verification-plan-file /tmp/financial-date-green-plan.json`
- `python3 plan/reviews/migration-batch-closeout/2026-10-02-financial-situation-replay.py --phase date-fix --reset`
