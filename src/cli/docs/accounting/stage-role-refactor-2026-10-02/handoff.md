# Session Handoff

**Repository:** `/home/cys/core/projects/udb`
**Branch:** `refactor/accounting`

## Current State

refactor/accounting；22bfea021 修正 PR #325 三項 review，已本地 commit，未 push。GitHub PR仍指向85d15694b；APPEND_IDENTITY_CLEANUP及FINANCIAL_IDENTITY_ACCEPTANCE均VERIFIED_OFFLINE，整體SOP NOT_COMPLETE。

## Next Recommended Actions

- 取得本輪 push 指示後推送修正，回覆三項 GitHub review 並要求複審；未推送前勿標示遠端問題已解決
- 日後在有授權環境取得正式主表及 LOG identity／seed／increment／PK metadata，再對照 repository schema；不得把此缺口歸為 CLI bug
- 尚需追蹤名單先取得 domain 決策，不自行新增規則或擴增 CLI
- 若再重播，使用新 phase 名稱，保留 financial 與 financial-final 證據；無需再重做已完成的 Financial 永久驗收批次

## Guardrails / Decisions to Preserve

- RPT_SEQ 由目標 IDENTITY 產生，禁止恢復 key-minus-one；SYS_SEQ 僅供真正業務 key
- Financial verifier v3 必須使用匯入前完整 snapshot、獨立 main identity 參數與 LOG 模式；不得從 after MIN/MAX 推 expected
- Permanent SQL tests 使用 case-owned DB，不依賴外接磁碟／plan-work／固定 task DB；任務 orchestration 保留 plan/reviews
- 兩離線 container plain14343、identity14344 保留；原始 Excel 唯讀，密碼只用環境變數，不記錄憑證
- 保留 AGENTS、學生、report-migration、upsert-handoff、external/import與view/architect既有dirty；SQLite測試只覆蓋predicate/DISTINCT，SQL Server collation另以真SQL測試

## Unresolved Blockers

_(none)_

## Open Questions

- 正式 identity metadata 尚待核實
- 尚需追蹤名單 domain 規則未決

## Evidence Refs

- `src/cli/docs/accounting/stage-role-refactor-2026-10-02/pr325-review-facts.json`

## File Refs

- `plan/reviews/migration-batch-closeout/2026-10-03-pr325-review-fixes.md`
- `src/cli/docs/contracts/accounting-financial-identity-acceptance.contract.yaml`
- `Docs/COE/README.md`

## Command Refs

- `python3 plan/reviews/migration-batch-closeout/2026-10-03-accounting-offline-replay.py --log-mode plain --phase pr325-review --reset`
- `python3 plan/reviews/migration-batch-closeout/2026-10-03-accounting-offline-replay.py --log-mode identity --phase pr325-review --reset`
