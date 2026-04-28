# Accounting CLI Runtime Handoff

Document metadata:
- Version: 1.4.8
- Status: active
- Last updated: 2026-04-28
- Changelog:
  - 1.4.8 / 2026-04-28: Recorded completed W3 `財2-6` private-all-incomes Seed adapter migration and acceptance.
  - 1.4.7 / 2026-04-28: Recorded completed W3 `財2-8` private-capital-expenditure Seed adapter migration and acceptance.
  - 1.4.6 / 2026-04-28: Recorded completed W3 `財2-7` private-current-expenditure Seed adapter migration and acceptance.
  - 1.4.5 / 2026-04-28: Recorded completed W1 `財2-1` cash-flow Seed adapter migration and acceptance.
  - 1.4.4 / 2026-04-28: Recorded completed W1 `財2-2` tuition-fees-income Seed adapter migration and acceptance.
  - 1.4.3 / 2026-04-28: Recorded completed W1 `財2-3` balance-sheet Seed adapter migration and acceptance.
  - 1.4.2 / 2026-04-28: Recorded `AccountingSeedPipelineSupport` as the shared helper for migrated Seed adapter importers.
  - 1.4.1 / 2026-04-28: Tightened the transition test sunset trigger to detect when no importer still uses the local legacy executor.
  - 1.4.0 / 2026-04-28: Added transition architecture guard for migrated importer boundaries and its sunset deletion rule.
  - 1.3.0 / 2026-04-28: Recorded completed W3 `財2-10` balance-of-payments Seed adapter migration and acceptance.
  - 1.2.0 / 2026-04-28: Recorded completed W2 `財1-5` related-ratio Seed adapter migration and acceptance.
  - 1.1.0 / 2026-04-27: Recorded completed W4 `財2-9/114年全部畫面` real workbook acceptance after Seed adapter wiring.
  - 1.0.0 / 2026-04-27: Captured next-step guidance for Seed adapter-mode pipeline adoption.

## Current State

- `financial-situation import` is the first Seed adapter-mode importer.
- `related-ratio import` is the second Seed adapter-mode importer.
- `balance-of-payments import` is the third Seed adapter-mode importer.
- `balance-sheet import` is the fourth Seed adapter-mode importer.
- `tuitions-fees-income import` is the fifth Seed adapter-mode importer.
- `cash-flows import` is the sixth Seed adapter-mode importer.
- `private-current-expenditure import` is the seventh Seed adapter-mode importer.
- `private-capital-expenditure import` is the eighth Seed adapter-mode importer.
- `private-all-incomes import` is the ninth Seed adapter-mode importer.
- 財1-6 and 財2-9 behavior still comes from the existing financial-situation stages.
- 財1-5 behavior still comes from the existing related-ratio stages.
- 財2-10 behavior still comes from the existing balance-of-payments stages.
- 財2-3 behavior still comes from the existing balance-sheet stages.
- 財2-2 behavior still comes from the existing tuition-fees-income stages.
- 財2-1 behavior still comes from the existing cash-flow stages.
- 財2-7 behavior still comes from the existing private-current-expenditure stages.
- 財2-8 behavior still comes from the existing private-capital-expenditure stages.
- 財2-6 behavior still comes from the existing private-all-incomes stages.
- Seed now owns the orchestration path for those nine importers.
- `AccountingSeedPipelineSupport` now owns the shared Seed context, stage execution wrapper, and Seed error mapping used by the nine migrated importers.
- The shared exception type is now `AccountingImportException`; the old cash-flow-specific exception name was removed from source and tests.
- Other accounting importers still use the legacy local executor.
- Real W4 `財2-9/114年全部畫面` JSON and MSSQL acceptance passed after adapter wiring.
- MSSQL verifier confirmed 36 source rows expanded to 100 database rows with matched `COUNT`, `RPT_SEQ`, and `YEAR` sums.
- Real W2 `財1-5` JSON and MSSQL acceptance passed after adapter wiring.
- MSSQL verifier confirmed 46 source rows expanded to 184 database rows with matched `RPT_SEQ` and `ACCOUNTING_PERCENT` sums.
- Real W3 `財2-10` JSON and MSSQL acceptance passed after adapter wiring.
- MSSQL verifier confirmed 102 source rows mapped to 102 database rows with matched `RPT_SEQ`, `INCOME`, `EXPENDITURE`, `SURPLUS_OR_DEFICIT`, and `ACCUMULATED_PROFIT_AND_LOSS` sums.
- Real W1 `財2-3` JSON and MSSQL acceptance passed after adapter wiring.
- MSSQL verifier confirmed 102 source rows mapped to 102 database rows with matched `SEQ_RPT`, `LIABILITIES`, `ASSETS`, and `BALANCE_PERCENT` sums.
- Real W1 `財2-2` JSON and MSSQL acceptance passed after adapter wiring.
- MSSQL verifier confirmed 102 source rows mapped to 102 database rows with matched `SEQ_RPT`, `TUITION_INCOME`, `TOTAL_INCOME`, and `INCOME_PERCENT` sums.
- Real W1 `財2-1` JSON and MSSQL acceptance passed after adapter wiring.
- MSSQL verifier confirmed 102 source rows mapped to 102 database rows with matched `SEQ_RPT`, `AVAILABLE_FUNDS`, `BUSINESS`, `INVESTMENT`, `FINANCING`, `REMITTANCE_SPREAD`, and `TOTAL` sums.
- Real W3 `財2-7` JSON and MSSQL acceptance passed after adapter wiring.
- MSSQL verifier confirmed 102 source rows expanded to 1020 database rows with matched `SEQ_RPT`, `RPT_SEQ`, `NT`, and `EXPENDITURE_PERCENT` sums.
- Real W3 `財2-8` JSON and MSSQL acceptance passed after adapter wiring.
- MSSQL verifier confirmed 102 source rows expanded to 714 database rows with matched `SEQ_RPT`, `RPT_SEQ`, and `NT` sums.
- Real W3 `財2-6` JSON and MSSQL acceptance passed after adapter wiring.
- MSSQL verifier confirmed 102 source rows expanded to 816 database rows with matched `SEQ_RPT`, `RPT_SEQ`, `NT`, and `INCOMES_PERCENT` sums.

## Keep

- Keep the public CLI outcome stable until all importers migrate.
- Keep `IPAC013` active; the adapter exception is intentionally narrow.
- Keep the local legacy executor until every importer has a Seed definition and equivalent tests.
- Keep `MigratedImporterBoundaryTests` only during the mixed migrated/non-migrated period.
- Keep `AccountingSeedPipelineSupport` report-neutral; do not move report-specific input wrappers or outcome construction into it without a separate contract review.
- Keep three-round contract review and three-round QA gate as mandatory for the next importer.
- For fields inferred from file name, run the verifier against the same normalized workbook path used by the CLI import.

## Next Steps

1. Run the full `src/cli` suite one final time before commit if code changes continue after this handoff.
2. Use `AccountingSeedPipelineSupport` for the next importer and avoid adding another report-specific Seed context, stage adapter, or error mapper.
3. Update `MigratedImporterBoundaryTests` whenever another importer is migrated during adapter mode.
4. Remove the legacy executor, legacy pipeline tests, and `MigratedImporterBoundaryTests` only after the gates in `infrastructure-seed-adoption-plan.md` pass.

## Risks

- `Infrastructure.Seed` is currently resolved from the repository-local `src/cli/packages` source. Future upgrades should replace the nupkg intentionally and bump the contract version.
- Seed internal step traces are not yet surfaced in CLI JSON; only the existing successful-stage `StageTrace` projection is public.
- The ninth importer still repeats service registration and report-specific prepare/commit/project wrappers. Revisit whether a second shared helper is justified only if the next importer family repeats the same shape.
- The fourth, fifth, and sixth importers confirmed the normalized workbook path must be used by verifiers when `YEAR_TYPE` or `DATA_SOURCE` are inferred from file name.
- `MigratedImporterBoundaryTests` is transitional by design. If no accounting importer still references `TrackedPipelineExecutor`, or if `TrackedPipelineExecutor` is removed while this test still exists, the test fails and instructs maintainers to run the legacy-removal cleanup and delete it.
