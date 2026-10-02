# Contract Narrative: Accounting CLI Runtime Environment

Document metadata:
- Version: 2.0.0
- Status: implemented
- Last updated: 2026-10-02
- Changelog:
  - 2.0.0 / 2026-10-02: Remove the accounting-only artificial lookup selector; record ten direct pipelines and report-local parser authority.
  - 1.2.2 / 2026-10-02: Declare readonly-query accounting Rules stages as Effect without changing runtime behavior.
  - 1.2.1 / 2026-04-29: Removed remaining local legacy pipeline residue from analyzer compatibility checks, Seed wrapper naming, and transition-only constructor tests.
  - 1.2.0 / 2026-04-29: Started direct Seed-stage convergence by removing the local `IStage` contract and rebinding analyzer stage execution rules to `[Stage]`.
  - 1.1.0 / 2026-04-27: Added `Infrastructure.Seed.DataPipeline` adapter-mode adoption for accounting import orchestration.
  - 1.0.0 / 2026-04-24: Established semantic bindings for CLI environment profiles, named connection resolution, target policy, and readiness gates.

## Version 2.0.0

十個會計command只有一個學校查詢行為，沿用shared university lookup 2.1的CURRENT／IS_OLD規則。移除`--university-lookup`，舊參數不論值、缺值、大小寫或等號形式皆在讀設定／來源與建立adapter前，以`UnsupportedOption`／exit2拒絕；既有help優先規則保持。呼叫端移除mode分支，既有共用resolver的`Legacy`僅保留為相容trace名稱，不表示另有舊查詢路徑。學生command及其共用resolver API本批不變。現有腳本需刪除該參數，不能僅改成另一個值。

十個會計pipeline均直接實作Seed介面，無八條adapter尚待移轉。每report的ValueParser保留為純報表文法及欄位診斷，由自家Rules及其私有方法使用；不可擁有IO、QueryService、寫入、跨report呼叫或另一個pipeline入口。百分比倍率、rounding、金額文法及錯誤差異不因helper外觀相似而合併。既有parser回歸測試是長期交付，不能因由重構任務產生就刪除。

## Version 1.2.2

十條會計 pipeline 的 Rules stage 皆透過既有 resolver 與 QueryService 讀取外部資料，必須宣告 Effect；唯讀不等於 Pure。ReadSource／Commit 維持 Effect，Validate／ShapeTarget／PrepareWrite／ProjectResult 維持 Pure。

本批只修正十處 governance metadata，不改 SQL、CURRENT／IS_OLD、查詢順序、來源解析、展列、write plan、Seed 泛型接線、public trace、JSON 或交易語意。驗證須先有十個效果宣告 assertion red、其餘六十個 stage controls，再比對修正後所有來源檔在還原該標記後與基準逐 byte 相同，並取得 fresh Roslyn 七十個 binding 與 executor definition 不變的證據。

只有證明 runtime 不消費此 governance attribute，才可採 metadata-only 豁免，不重播真實 Excel／MSSQL；不得將舊資料驗收升格為本批重播。五條展列職責、十個 parser helper、學校查詢公開選項及 FinancialSituation materialization 另批治理。全體 role/helper 架構尚未通過，不因效果修正完成而關閉。

## Version 1.2.1

The direct Seed-stage convergence cleanup removed the remaining local legacy pipeline residue from active source and tests. `IPAC013` no longer recognizes the deleted `IPWeb.AccountingImport.Contracts.Pipeline.IStage` interface and no longer grants a broad exception to arbitrary `Executor` or `PipelineExecutor` type names. The only direct `[Stage].Execute()` bridge remains a class implementing an `Infrastructure.Seed.DataPipeline` stage interface.

Transition-only constructor tests that checked the deleted local `TrackedPipelineExecutor` type name were replaced by an architecture boundary test that positively verifies every public accounting importer delegates to its report-specific Seed pipeline. Seed adapter wrappers now describe the wrapped report class as stage behavior instead of legacy stage.

## Version 1.2.0

All active accounting importers have Seed DataPipeline definitions. The local `TrackedPipelineExecutor` and transition boundary test were removed after the final importer migrated. Direct Seed-stage convergence has now started by deleting the local `IPWeb.AccountingImport.Contracts.Pipeline.IStage` contract.

Report stage behavior classes remain `[Stage]`-attributed, sealed classes with one public `Execute` method, but they no longer implement a repository-local stage interface. Analyzer policy now identifies protected stage execution through `[Stage]`, not through `IStage<TInput,TOutput>`. Ordinary direct calls to stage `Execute` remain blocked by `IPAC013`; Seed DataPipeline adapter stages remain the only approved bridge.

## Version 1.1.0

The accounting CLI runtime now recognizes `Infrastructure.Seed.DataPipeline` from `kernal` version 3.2.0 as the target bottom-layer pipeline foundation. Adoption starts in adapter mode: a report can keep its existing stage behavior while Seed owns stage ordering, halt-on-failure execution, and internal step status.

The dependency is the `Infrastructure.Seed` package at version 3.2.0. This repository resolves it from `src/cli/packages` unless a future approved package feed replaces the repository-local package source.

## Version 1.0.0
`accounting-cli-runtime.contract.yaml` defines the shared runtime profile used by all accounting import commands. The YAML stores profile ids, file order, alias keys, target policy, secret placement, and readiness references only. Human-readable interpretation lives in this narrative.

## Context Bindings
- `ImportExcel/App.config` and `ImportExcel/Infrastructure/OpendataContext.cs` are the legacy references for `appSettings -> connectionStrings` resolution.
- All accounting CLI commands share one runtime configuration path instead of each command inventing its own connection loading rule.
- `Opendata` remains the logical connection name consumed by QueryService and MSSQL persistence.

## Profile Bindings
- `Debug` is the default runtime profile when no explicit environment override is supplied.
- `Debug` is a non-writing profile. It allows JSON output only and rejects explicit database-write targets.
- `Test` is the docker-backed integration profile. It allows JSON and MSSQL targets.
- `Production` is the real-import profile. It allows JSON and MSSQL targets, but its live connection string must come from a local override or process environment selection.

## Resolution Bindings
- Environment selection follows this precedence: `IPWEB_ACCOUNTING_IMPORT_ENVIRONMENT`, then `DOTNET_ENVIRONMENT`, then `appsettings.local.json:EnvironmentName`, then `appsettings.json:EnvironmentName`.
- Settings files are loaded in this order: base file, environment file, local file, then environment-local file.
- `AppSettings:opendata` maps the logical `Opendata` connection to a named connection string, matching ImportExcel semantics.
- A direct `ConnectionStrings:Opendata` entry remains a backward-compatible fallback.
- When both direct and alias-based values exist, the newest loaded alias path wins if its binding is at least as new as the direct connection value.

## Secret Bindings
- Tracked profile files declare profile shape and alias names only; they do not carry live production credentials.
- Local override files are the only repository-side place where live connection strings may be materialized.
- `docker/accounting-import-mssql/write-cli-appsettings-local.sh` writes a local override that selects the `Test` profile and fills the test aliases.

## Pipeline Bindings
- Seed stage roles are the canonical runtime vocabulary: `ReadSource`, `Validate`, `ApplyBusinessRules`, `ShapeTarget`, `PrepareWrite`, `Commit`, and `ProjectResult`.
- Adapter-mode importers may bridge report stage behavior only from classes that implement Seed DataPipeline stage interfaces. General direct calls to `[Stage]` behavior `Execute` remain blocked by `IPAC013`.
- Arbitrary executor type names do not bypass `IPAC013`; the allow-list is semantic and bound to Seed DataPipeline stage interfaces.
- Local `IStage<TInput,TOutput>` is no longer part of the runtime contract.
- The public CLI outcome remains the compatibility surface. Seed step traces are the internal execution-status authority; CLI `StageTrace` remains the existing successful-stage count projection until all commands are migrated.
- Legacy pipeline removal is gated by `src/cli/docs/shared-cli-runtime/infrastructure-seed-adoption-plan.md`.

## Readiness Bindings
- `Test` readiness depends on the docker bootstrap contract and requires `SYS_SEQ`, `SYS_B_UNIVERSITY`, and `ACCOUNTING_CASH_FLOWS_STATEMENT` to be queryable.
- `SEQ_RPT` must exist in `SYS_SEQ` because all migrated accounting report writers allocate report keys through that sequence.
- The legacy university lookup SQL remains the readiness probe for read-side equivalence.
- `Production` readiness is not inferred from the tracked profile files. It requires an actually reachable database plus the same queryable objects as `Test`.
