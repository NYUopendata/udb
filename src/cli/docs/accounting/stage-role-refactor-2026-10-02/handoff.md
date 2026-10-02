# Session Handoff

**Repository:** `/home/cys/core/projects/udb`
**Branch:** `refactor/accounting`

## Current State

refactor/accounting。ERD工具fix520aaea3c98d4c5f3274ee6753b00ab3a933c53c已提交；狀態TOOL_FIXED_FORMAL_SCHEMA_PENDING。FULL_SOURCE_REPLAY為SCHEMA_AUTHORITY_REVALIDATION_REQUIRED，whole NOT_COMPLETE。不要續做舊handoff的五writer手動RPT_SEQ配號計畫。

## Next Recommended Actions

- 待使用者確認DB網路/VPN恢復後，僅SELECT sys metadata核實10個主表與financial LOG之is_identity、seed、increment、NFR及完整schema，記錄可追溯快照；不讀業務rows、不寫正式DB
- 依真實metadata修正target ERD與驗收DDL、persistence contract與oracle；先review再red/fill。RPT_SEQ若identity應由DB管理，業務key SYS_SEQ仍是不同用途，不全面撤回其他有效修正
- 重審先前四個展開writer及FinancialSituation main/log/update，使用identity實體庫與真交易測試；依SOP完成架構gate
- 使用core/operations建fresh容器，不覆寫現有證據；正式Weboracle修復後重跑13來源與公私網址共享表連續匯入，完成後才能恢復signoff

## Guardrails / Decisions to Preserve

- 沒有正式metadata就不推測全部IDENTITY(1,1)，LOG不得套用主表identity假設
- 缺少identitymetadata的舊schema snapshot需重新capture，修正後renderer故意failclosed；view維持既有行為
- 先前22/21/100財務來源與7pass/6fail來源結果只證明舊fixture，非目前正式schema equivalence
- 生產只允許system catalog SELECT；不修改正式資料，不改原始Excel，不push；既有AGENTS/學生/報表矩陣dirty保留
- 測試/建置依序執行避免共用obj/bin競爭；不將規避warning的incremental結果說成既有warning已修復
- 工具Jinja2 dependency暫存在/tmp/accounting-identity-python-deps，執行toolpytest需將其與既有site-packages加入PYTHONPATH

## Unresolved Blockers

- 正式schema catalog連線不可達，無法安全完成targetDDL/runtime/驗收修正

## Open Questions

- 等待使用者確認目前網路/VPN是否可連正式資料庫；非要求正式写入權限

## Evidence Refs

- `src/cli/docs/accounting/stage-role-refactor-2026-10-02/identity-correction-facts.json`
- `src/cli/docs/accounting/stage-role-refactor-2026-10-02/full-source-facts.json`

## File Refs

- `plan/reviews/migration-batch-closeout/2026-10-03-accounting-identity-review.md`
- `.agents/skills/erd-maintain/references/identity-metadata-contract.md`
- `.agents/skills/erd-maintain/tests/test_identity_metadata.py`
- `Docs/COE/2026-10-02-accounting-append-rpt-seq-collision.md`

## Command Refs

- `test.py run --repo . --state-root /tmp/accounting-identity-erd-green --type pytest --project .agents/skills/erd-maintain/tests/test_identity_metadata.py`
- `test.py run --repo . --state-root /tmp/accounting-identity-dotnet-final --verification-plan-file /tmp/accounting-isolation-green-plan.json`
