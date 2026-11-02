# Session Handoff

**Repository:** `/home/cys/core/projects/udb-research`
**Branch:** `refactor/research`

## Current State

共享lookup3.0為 INCLUDED_IN_THIS_COMMIT。使用者已核准提交，root執行最終commit；其他dirty保留，不push。

## Next Recommended Actions

- root核對最終staged tree與commit-closeout後提交。
- 若需全來源新版驗收，另按報表profile建立獨立庫重播，不升格舊證據。

## Guardrails / Decisions to Preserve

- 只取消CURRENT；padding/英數、ACTIVE/IS_OLD、DISTINCT、exact-ID及各表missing保持。
- 正式DB零連線、原Excel唯讀；其他DB與dirty不得reset。

## Unresolved Blockers

_(none)_

## Open Questions

_(none)_

## Evidence Refs

- `src/cli/docs/shared-source-university-lookup/2026-10-05/acceptance.md`
- `/tmp/source-lookup-staged-build.log`
- `/tmp/source-lookup-staged-dotnet.log`
- `/tmp/source-university-roslyn.json`

## File Refs

- `src/cli/docs/contracts/shared-university-lookup.contract.yaml`
- `src/cli/src/IPWeb.AccountingImport.Cli/Queries/DapperUniversityQueryService.cs`

## Command Refs

- `build execute --target cli-solution`
- `test run --type dotnet --solution src/cli/IPWeb.AccountingImport.slnx`
- `test run --type pytest --project src/cli/tests/python`
- `git diff --cached --check`
