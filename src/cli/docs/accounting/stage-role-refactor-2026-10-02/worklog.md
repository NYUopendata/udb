# Session Worklog

**Repository:** `/home/cys/core/projects/udb`
**Branch:** `refactor/accounting`

## Summary

7a46b20f3aef131caf4411863eacf84ca57426df 已完成四個展開 writer 多餘配號清理、九個追加式永久驗收器及四組 identity SQL fixtures。保留 SYS_SEQ 真正業務配號與容量防護。本批只做離線本機驗證，沒有 push 或正式資料庫存取。

## Completed Work

- 四個 writer 移除 key-minus-one，保留 DataTable placeholder；不改來源展開、學校查詢、百分比或業務 key
- 九個追加式 verifier CLI 必填獨立identity第一值與正增量；source API無identity參數仍為批內ordinal
- Web年度字串加總改 exact Decimal、SQL decimal保留五位；SQLCMDPASSWORD以環境傳遞並使用-b
- 四個case-owned SQL fixtures改為IDENTITY(101,3)，使用測試專用業務key UNIQUE注入bulk failure，驗證rows／SYS_SEQ回滾與兩輪原列完整保持
- 兩模式13來源重播不再由任務wrapper補RPT_SEQ或YEAR；20次直接standalone驗收通過
- 更新contracts3.0、identity acceptance1.0、SOP、board、COE與facts；本批追加式範圍完成，整體仍NOT_COMPLETE

## Recent Commits

- `7a46b20f3 fix: 分離會計資料庫自增序號與業務配號驗收`
- `39aedf080 docs: 更新會計離線驗證結果與後續修正交接`
- `299ddc737 test: 完成會計離線 identity 雙模式來源驗證`
- `3f8732c90 docs: 更正 identity 修復交接並保留正式 schema 連線待辦`
- `520aaea3c fix: 保留 ERD 自動遞增 metadata 並更正會計驗收歸因`
- `4896d6dd5 docs: 交接全會計驗收結果與追加寫入修復順序`
- `8517fc4f7 test: 記錄全會計來源驗收與五個寫入器主鍵衝突`
- `33fc490c6 docs: 更新會計測試隔離交接與全來源驗收待辦`
- `f23e73101 refactor: 隔離會計 SQL 測試環境並抽出可重用驗收 oracle`
- `6f196ee27 docs: 更新容量修正與測試交付待辦交接`

## Verification Summary

Roslyn1718 types、四個ReportSequence helper刪除、266 bindings完全不變、0 diagnostics；新版.NET solution build PASS。完整.NET1872通過／0失敗／1正式lookup略過，Python326通過。兩LOG模式各13份JSON／兩輪SQL及共享Web150列全通過；九個standalone entrypoints各模式10來源直接PASS；原始四Excel hash不變。

## Retained Issues / Follow-up

- FinancialSituation專用長期verifier與mixed insert/update/LOG identity rollback fixture仍待獨立SOP批次；三來源雙LOG重播通過不取代永久測試修正
- 正式identity metadata未重新取得；主表(101,3)、LOG兩模式是明示離線假設，不能宣稱正式schema等價
- 尚需追蹤名單仍DOMAIN_DECISION，不在13份已實作CLI來源內

## Governance Delta

contract／QA先於red與fill，post-fill Roslyn獨立review PASS後完整green，final review PASS。migration-batch-closeout限47檔提交、保留其他dirty。coding以同lineage更新worklog與handoff。SOP1.20更正identity／SYS_SEQ守則，撤回nonidentity fixture錯誤缺陷歸因。

## Evidence Refs

- `src/cli/docs/accounting/stage-role-refactor-2026-10-02/identity-cleanup-facts.json`
- `src/cli/docs/accounting/stage-role-refactor-2026-10-02/offline-acceptance-facts.json`

## File Refs

- `src/cli/docs/accounting/stage-role-refactor-2026-10-02/audit-board.yaml`
- `src/cli/docs/contracts/accounting-identity-acceptance.contract.yaml`
- `src/cli/tools/README.md`
- `plan/reviews/migration-batch-closeout/2026-10-03-accounting-identity-cleanup-review.md`
- `plan/reviews/migration-batch-closeout/2026-10-03-accounting-offline-replay.py`
- `Docs/COE/2026-10-02-accounting-append-rpt-seq-collision.md`

## Command Refs

- `python3 plan/reviews/migration-batch-closeout/2026-10-03-accounting-offline-replay.py --log-mode plain --phase cleanup --reset`
- `python3 plan/reviews/migration-batch-closeout/2026-10-03-accounting-offline-replay.py --log-mode identity --phase cleanup --reset`
- `test.py run --repo . --state-root /tmp/accounting-cleanup-dotnet-green --verification-plan-file /tmp/accounting-isolation-green-plan.json`
