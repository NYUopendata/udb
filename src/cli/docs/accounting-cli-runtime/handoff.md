# Accounting CLI Runtime Handoff

Document metadata:
- Version: 1.1.0
- Status: active
- Last updated: 2026-04-27
- Changelog:
  - 1.1.0 / 2026-04-27: Recorded completed W4 `財2-9/114年全部畫面` real workbook acceptance after Seed adapter wiring.
  - 1.0.0 / 2026-04-27: Captured next-step guidance for Seed adapter-mode pipeline adoption.

## Current State

- `financial-situation import` is the first Seed adapter-mode importer.
- 財1-6 and 財2-9 behavior still comes from the existing financial-situation stages.
- Seed now owns the orchestration path for that importer.
- Other accounting importers still use the legacy local executor.
- Real W4 `財2-9/114年全部畫面` JSON and MSSQL acceptance passed after adapter wiring.
- MSSQL verifier confirmed 36 source rows expanded to 100 database rows with matched `COUNT`, `RPT_SEQ`, and `YEAR` sums.

## Keep

- Keep the public CLI outcome stable until all importers migrate.
- Keep `IPAC013` active; the adapter exception is intentionally narrow.
- Keep the local legacy executor until every importer has a Seed definition and equivalent tests.
- Keep three-round contract review and three-round QA gate as mandatory for the next importer.

## Next Steps

1. Run the full `src/cli` suite one final time before commit if code changes continue after this handoff.
2. Migrate a second low-risk importer before extracting a common adapter abstraction.
3. Remove the legacy executor and legacy pipeline tests only after the gates in `infrastructure-seed-adoption-plan.md` pass.

## Risks

- `Infrastructure.Seed` is currently resolved from the repository-local `src/cli/packages` source. Future upgrades should replace the nupkg intentionally and bump the contract version.
- Seed internal step traces are not yet surfaced in CLI JSON; only the existing successful-stage `StageTrace` projection is public.
