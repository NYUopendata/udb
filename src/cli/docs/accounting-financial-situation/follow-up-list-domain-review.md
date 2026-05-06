# 尚需追蹤名單1 Domain Review

Document metadata:
- Version: 1.0.0
- Status: reviewed-deferred
- Last updated: 2026-04-29
- Scope: W4 `尚需追蹤名單1` / `accounting-private-cpa-follow-up-list`.
- Changelog:
  - 1.0.0 / 2026-04-29: Completed PO, system architecture, and QA domain review before starting Seed direct-stage convergence.

## Review Input

- Source workbook: `財2-9  114年委託會計師查核第1版公告(截至115.3.31改善情形).xlsx`
- Source sheet: `尚需追蹤名單1`
- Normalization config: `accounting-private-cpa-follow-up-list`
- Normalized row count: 44
- Candidate legacy form: `FrmAccountingFinancialSituation.cs`
- Candidate target table: `ACCOUNTING_FINANCIAL_SITUATION`
- Current checklist status: `NORMALIZATION_READY`, `CLI_PENDING`, `DOMAIN_DECISION`

## Round 1 - PO Review

- Status: defer importer.
- Finding: The sheet title is `尚需追蹤改善名單`, which is not the same operator-facing report as W4 `114年全部畫面`.
- Finding: The columns include follow-up-list fields such as `備註` and `尚未改善結案`; this differs from the accepted W4 private CPA audit row-expansion persistence behavior.
- Decision: Do not silently merge this sheet into `financial-situation import`.
- Required business decision: PO must define whether this sheet is a standalone follow-up report, a filtered view of `ACCOUNTING_FINANCIAL_SITUATION`, or non-import reference evidence.

## Round 2 - System Architecture Review

- Status: defer importer.
- Finding: Although the candidate target is `ACCOUNTING_FINANCIAL_SITUATION`, the current persistence contract does not define how `尚未改善結案` maps to existing columns, LOG behavior, or upsert keys.
- Finding: Normalization is safe because it preserves one header row and 44 data rows without declared transforms.
- Decision: Keep the sheet normalization-only until a contract amendment defines target semantics, keys, and write behavior.
- Required architecture decision: If PO chooses import, create a separate contract amendment before code. The amendment must define whether it reuses `financial-situation import` or creates a separate command.

## Round 3 - QA Review

- Status: defer importer.
- Finding: Existing acceptance for W4 `114年全部畫面` proves 36 rows expand to 100 persisted rows; it does not prove `尚需追蹤名單1` semantics.
- Finding: A test that only checks 44 rows can be parsed would be weak because it would not prove target-table correctness.
- Decision: No importer test should be added until expected persistence behavior is known.
- Required QA decision: Acceptance must include normalized workbook JSON output, MSSQL persistence, source-to-database verifier rules, and mismatch evidence for follow-up-specific fields.

## Final Decision

`尚需追蹤名單1` is reviewed and intentionally deferred.

Do not implement it as the next importer in this batch. Keep it in checklist status `NORMALIZATION_READY`, `CLI_PENDING`, `DOMAIN_DECISION` until PO/domain confirms one of these options:

1. Standalone follow-up-list import contract.
2. Explicit amendment to `accounting.financial_situation.import`.
3. Support/reference-only classification with no persistence.

After this review, the accounting importer-by-importer Seed adapter migration is considered complete for active importers. The next technical work is direct Seed-stage convergence: remove local `IStage` dependency, retire adapter-only analyzer exceptions, and keep public CLI behavior guarded by replacement Seed-era tests.
