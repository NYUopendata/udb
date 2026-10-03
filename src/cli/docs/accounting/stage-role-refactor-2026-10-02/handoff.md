# Session Handoff

**Repository:** `/home/cys/core/projects/udb`
**Branch:** `refactor/accounting`

## Current State

refactor/accounting；本批commit299ddc737da3349f4d09ed8662871c07e3c29a8f。OFFLINE_IDENTITY_REPLAY為PASS_OFFLINE_HYPOTHESES：兩mode各13JSON/SQLfirst/SQLsecond與sharedWeb通過。whole NOT_COMPLETE。使用者指定離線，不等待VPN／正式DB，也不連正式端點。

## Next Recommended Actions

- 依獨立SOP先contract/QA/red，清理RelatedRatio、PrivateAllIncomes、PrivateCurrentExpenditure、PrivateCapitalExpenditure不必要的key-derived RPT_SEQ；真正SYS_SEQ業務key與溢位防護保留
- 將長期SQL fixture／source oracle改為明示identity模型，identity與業務序號分開；永久修復Web YEAR數值加總並加回歸
- 在identity實體庫補failedBulk／混合insert-update-LOG交易失敗驗證：rows/LOG/SYS_SEQ回滾，identity允許gap
- runtime修改後重新Roslyn gate、完整tests、兩mode source replay（使用新phase名稱）；依SOP每批commit及交接

## Guardrails / Decisions to Preserve

- 離線進度不需要最新正式metadata；但不得宣稱正式schema完全等價，metadata未知處須明示假設
- IDENTITY(101,3)與LOG(1001,7)是刻意與SYS_SEQ不同的測試設定，不是正式seed/increment
- 本批兩新container保留運作：udb-acceptance-accounting-offline-plain:14343與identity:14344；只用其.local設定，禁止顯示密碼
- 每profile間TRUNCATE owned target；同profile兩輪及公私共享表之間不得reset
- Financial QueryService沒有排序保證，LOGidentity以獨立集合驗證，業務快照按key/serial逐欄驗
- 不改原始Excel、不push、不碰使用者既有AGENTS／學生／report-migration／external／view變更
- 不要重新替五個writer增加手動RPT_SEQ配號；歷史6次PKfailure屬不完整nonidentity fixture

## Unresolved Blockers

_(none)_

## Open Questions

- 尚需追蹤名單的domain規則仍未決，與本批離線identity驗證分開處理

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
