# Accounting CLI Runtime Handoff

Document metadata:
- Version: 1.6.0
- Status: active
- Last updated: 2026-10-02
- Changelog:
  - 1.6.0 / 2026-10-02: Separate current ten-direct-pipeline state from the historical adapter handoff.
  - 1.5.3 / 2026-04-29: Recorded W1 `財2-2` tuition-fees-income as the second direct Seed-stage importer and kept the remaining eight importers in adapter mode.
  - 1.5.2 / 2026-04-29: Recorded W1 `財2-1` cash-flow as the first direct Seed-stage importer and kept the remaining nine importers in adapter mode.
  - 1.5.1 / 2026-04-29: Removed remaining local legacy pipeline residue from analyzer compatibility checks, Seed wrapper naming, and transition-only constructor tests.
  - 1.5.0 / 2026-04-29: Recorded `尚需追蹤名單1` domain review and first direct Seed-stage convergence slice removing local `IStage`.
  - 1.4.9 / 2026-04-28: Recorded completed shared W2 `財1-4` and W3 `財2-4` web-address Seed adapter migration plus local executor sunset cleanup.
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

十個會計 importer 均為 direct Seed stages，共70個stage bindings；local executor、local IStage與adapter bridge已移除。共用context、trace與錯誤映射仍由AccountingSeedPipelineSupport負責，不再擁有adapter執行橋接。資料查詢遵循shared-university-lookup2.1，不由legacy/dapper名稱選擇另一套SQL。

目前進度與驗收以 [audit board](../accounting/stage-role-refactor-2026-10-02/audit-board.yaml) 及該目錄最新worklog／handoff為準；本文件不將四月驗收視為本次重新驗收。`尚需追蹤名單1`仍屬domain decision，不因runtime重整自動新增importer。

## Next Steps

依audit board未完成項目繼續SOP；不得再安排已完成的八條adapter→direct遷移。維持source／domain／persistence分離、Seed fail-stop及正式DB禁止寫入界線。CLI腳本應移除會計`--university-lookup`參數。

## Historical Snapshot — 2026-04-29

以下為當時移轉與驗收紀錄，不是目前架構或待執行指令。

- `financial-situation import` is the first Seed adapter-mode importer.
- `related-ratio import` is the second Seed adapter-mode importer.
- `balance-of-payments import` is the third Seed adapter-mode importer.
- `balance-sheet import` is the fourth Seed adapter-mode importer.
- `tuitions-fees-income import` was the fifth Seed adapter-mode importer and is now the second direct Seed-stage importer.
- `cash-flows import` was the sixth Seed adapter-mode importer and is now the first direct Seed-stage importer.
- `private-current-expenditure import` is the seventh Seed adapter-mode importer.
- `private-capital-expenditure import` is the eighth Seed adapter-mode importer.
- `private-all-incomes import` is the ninth Seed adapter-mode importer.
- `web-address import` is the tenth Seed adapter-mode importer.
- 財1-6 and 財2-9 behavior still comes from the existing financial-situation stages.
- 財1-5 behavior still comes from the existing related-ratio stages.
- 財2-10 behavior still comes from the existing balance-of-payments stages.
- 財2-3 behavior still comes from the existing balance-sheet stages.
- 財2-2 behavior still comes from the existing tuition-fees-income stages.
- 財2-1 behavior still comes from the existing cash-flow stages.
- 財2-7 behavior still comes from the existing private-current-expenditure stages.
- 財2-8 behavior still comes from the existing private-capital-expenditure stages.
- 財2-6 behavior still comes from the existing private-all-incomes stages.
- 財1-4 and 財2-4 behavior still comes from the existing web-address stages.
- Seed now owns the orchestration path for all ten active accounting importers.
- `AccountingSeedPipelineSupport` now owns the shared Seed context, adapter execution helper, direct-stage execution helper, and Seed error mapping used by the migrated importers.
- The shared exception type is now `AccountingImportException`; the old cash-flow-specific exception name was removed from source and tests.
- No active accounting importer uses the legacy local executor.
- The local `TrackedPipelineExecutor` and `MigratedImporterBoundaryTests` were removed after sunset.
- Local `IStage` was removed on 2026-04-29. Report behavior classes remain `[Stage]`-attributed sealed classes with one public `Execute` method. Cash-flow and tuition-fees-income stages implement Seed stage interfaces directly; the remaining eight importers still invoke behavior through Seed adapter stages.
- Analyzer rules no longer contain the deleted local pipeline contract compatibility branch; arbitrary executor type names no longer bypass `IPAC013`.
- Transition-only constructor tests that asserted the deleted local executor type name were replaced by architecture coverage proving every public importer delegates to its report Seed pipeline.
- `尚需追蹤名單1` completed domain review and remains intentionally deferred; do not implement it until PO/domain chooses standalone, financial-situation amendment, or support-only semantics.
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
- Real W2 `財1-4` JSON and MSSQL acceptance passed after adapter wiring.
- MSSQL verifier confirmed 46 source rows mapped to 46 database rows with matched `SEQ_RPT` and `RPT_SEQ` sum `1035`.
- Real W3 `財2-4(0130已提供)` JSON and MSSQL acceptance passed after adapter wiring.
- MSSQL verifier confirmed 104 source rows mapped to 104 database rows with matched `SEQ_RPT` and `RPT_SEQ` sum `5356`.

### Historical Keep

- Keep the public CLI outcome stable until all importers migrate.
- Keep `IPAC013` active; direct stage execution is allowed only through Seed DataPipeline stage implementations.
- Do not reintroduce the local legacy executor; orchestration authority is now `Infrastructure.Seed.DataPipeline`.
- Keep `AccountingSeedPipelineSupport` report-neutral; do not move report-specific input wrappers or outcome construction into it without a separate contract review.
- Keep three-round contract review and three-round QA gate as mandatory for any future importer or direct Seed-stage conversion.
- For fields inferred from file name, run the verifier against the same normalized workbook path used by the CLI import.
- For Python MSSQL verifier runs, pass `--password` or set `MSSQL_SA_PASSWORD`; CLI local appsettings do not supply that to Python.

### Historical Next Steps

1. Run the full `src/cli` suite one final time before commit if code changes continue after this handoff.
2. Treat importer-by-importer Seed adapter migration as complete for the ten active accounting importers.
3. Continue direct Seed-stage convergence one importer at a time, using cash-flow as the reference slice.
4. Keep `尚需追蹤名單1` out of importer work until its domain decision is complete.

### Historical Risks

- `Infrastructure.Seed` is currently resolved from the repository-local `src/cli/packages` source. Future upgrades should replace the nupkg intentionally and bump the contract version.
- Seed internal step traces are not yet surfaced in CLI JSON; only the existing successful-stage `StageTrace` projection is public.
- Eight adapter-mode Seed pipeline files still repeat service registration and report-specific prepare/commit/project wrappers. Revisit whether a second shared helper is justified only after more direct Seed-stage slices are complete.
- The fourth, fifth, and sixth importers confirmed the normalized workbook path must be used by verifiers when `YEAR_TYPE` or `DATA_SOURCE` are inferred from file name.
- Seed adapter wrappers still call report behavior `Execute` inside the approved Seed adapter boundary for the remaining eight importers. Replacing those wrappers requires the same direct Seed-stage SOP used by cash-flow and tuition-fees-income.
