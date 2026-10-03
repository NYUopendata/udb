# Session Handoff

**Repository:** `/home/cys/core/projects/udb`
**Branch:** `refactor/accounting`

## Current State

refactor/accounting；本批commit7a46b20f3aef131caf4411863eacf84ca57426df。APPEND_IDENTITY_CLEANUP=VERIFIED_OFFLINE：四writer／九verifier／四identity fixtures修復完成，13來源雙LOG模式兩輪與20 standalone通過。整體NOT_COMPLETE。離線作業，不等待VPN、不存取正式DB。

## Next Recommended Actions

- 下一個獨立SOP批次處理FinancialSituation專用長期verifier：分開主表與LOG identity，依更新時保留主表identity／LOG快照語意設計預期
- Financial mixed insert/update/LOG測試改明示identity fixture，補晚期失敗時main／LOG／SYS_SEQ共同回滾；identity消耗產生gap不得誤判失敗
- 依contract／QA／red／fill／fresh Roslyn／green／雙模式来源replay／獨立review順序驗證，完成後本地commit及同lineage交接
- 重播需使用全新phase名稱，cleanup目錄已有證據，不覆寫；正式metadata留日後有授權的環境再核對，不作離線工作blocker

## Guardrails / Decisions to Preserve

- 不要重新加入RPT_SEQ手動配號：目標IDENTITY且bulk無KeepIdentity時，DB產生實值；SYS_SEQ只配置真正業務key
- 九個append CLI必填expected-first-rpt-seq及expected-rpt-seq-increment；不得從actual MIN/MAX反推expected
- case-owned長期測試不得依賴任務外接磁碟／plan-work／固定task DB；13來源任務orchestration保留plan/reviews
- 兩個離線container保留14343/plain及14344/identity；只用忽略追蹤.local設定，禁止輸出密碼
- 每profile間可重設owned target，同profile两輪及公私共享表之間不得reset；原始Excel唯讀
- 正式metadata未知處明列假設；Financial兩種LOG模式通過不是辨識正式設定
- 保留AGENTS、學生、report-migration、financial upsert-handoff、external/import及view/architect既有變更；不push

## Unresolved Blockers

_(none)_

## Open Questions

- 尚需追蹤名單domain規則未決，與本批identity修復分開處理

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
