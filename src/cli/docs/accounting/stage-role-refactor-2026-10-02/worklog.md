# Session Worklog

**Repository:** `/home/cys/core/projects/udb`
**Branch:** `refactor/accounting`

## Summary

d91019db3e51994d89d10fafbb32a3500bd92793 完成 FinancialSituation 永久驗收器及 identity SQL fixtures；不修改匯入 runtime，未 push、未存取正式資料庫。

## Completed Work

- 永久 source oracle、純 upsert 預期及 readonly transport 分離；before snapshot 全欄、主表與 LOG identity 分別核對
- 保留 ACTIVE=N、YEAR+UNIVERSITY_KEY、舊值 LOG、第一筆 incoming 文字語意；不更改 runtime
- 雙 LOG 模式 SQL fixtures 驗證 mixed insert/update、晚期失敗 main／LOG／SYS_SEQ 回滾及 identity gap 後成功 retry
- 修復 sheet 尾端空白、filename DATA_SOURCE、空表 JSON、reference 分類及 CLOCK literal 誤判；皆有回歸
- 更新 contracts、audit board、COE、可追溯 facts；Financial 前批待辦完成

## Recent Commits

- `d91019db3 fix: 完善財務狀況自增序號永久驗收與回滾測試`
- `b80319519 docs: 更新會計自增序號修復驗證與交接`
- `7a46b20f3 fix: 分離會計資料庫自增序號與業務配號驗收`
- `39aedf080 docs: 更新會計離線驗證結果與後續修正交接`
- `299ddc737 test: 完成會計離線 identity 雙模式來源驗證`
- `3f8732c90 docs: 更正 identity 修復交接並保留正式 schema 連線待辦`
- `520aaea3c fix: 保留 ERD 自動遞增 metadata 並更正會計驗收歸因`
- `4896d6dd5 docs: 交接全會計驗收結果與追加寫入修復順序`
- `8517fc4f7 test: 記錄全會計來源驗收與五個寫入器主鍵衝突`
- `33fc490c6 docs: 更新會計測試隔離交接與全來源驗收待辦`

## Verification Summary

.NET 1879 通過／0 失敗／1 正式 lookup 略過，Python 373 通過；build PASS，Roslyn 266 bindings 與前批完全一致。三來源雙模式兩輪 12 次 Financial standalone 通過；各模式 13 來源回歸及 shared Web 150 列通過，四 Excel 未變。

## Retained Issues / Follow-up

- 正式 identity metadata 未核實；main(101,3)、LOG copy/identity(1001,7) 是離線測試假設
- 尚需追蹤名單維持 DOMAIN_DECISION；整體 SOP NOT_COMPLETE

## Governance Delta

Contract／QA → red → fill → Roslyn → post-fill review → green → offline replay → final staged review PASS；23 檔 scoped commit。coding 同 lineage 更新 worklog／handoff。

## Evidence Refs

- `src/cli/docs/accounting/stage-role-refactor-2026-10-02/financial-identity-facts.json`

## File Refs

- `src/cli/docs/accounting/stage-role-refactor-2026-10-02/audit-board.yaml`
- `src/cli/docs/contracts/accounting-financial-identity-acceptance.contract.yaml`
- `plan/reviews/migration-batch-closeout/2026-10-03-financial-identity-review.md`
- `src/cli/tools/README.md`

## Command Refs

- `python3 plan/reviews/migration-batch-closeout/2026-10-03-accounting-offline-replay.py --log-mode plain --phase financial-final --reset`
- `python3 plan/reviews/migration-batch-closeout/2026-10-03-accounting-offline-replay.py --log-mode identity --phase financial-final --reset`
