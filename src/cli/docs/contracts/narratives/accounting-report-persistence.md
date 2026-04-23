# Accounting Report Persistence Port Narrative

Document metadata:
- Version: 1.1.0
- Status: implemented
- Last updated: 2026-04-23
- Contract binding: `../accounting-report-persistence.contract.yaml`
- Changelog:
  - 1.1.0 / 2026-04-23: Bound key allocation to the legacy SysSequenceService algorithm and interface boundary.
  - 1.0.0 / 2026-04-23: Added provider, transaction, bulk insert, and JSON artifact bindings.

## Version 1.1.0

MSSQL key allocation now follows the legacy `IP_Web.Service.System.SysSequenceService` behavior: read `SYS_SEQ.NOW_VALUE`, increment per requested key, format each value as uppercase hexadecimal padded to 12 characters, update `SYS_SEQ.NOW_VALUE`, and return the ordered key list through an interface. The CLI persistence adapter must depend on the interface, not on a concrete sequence implementation.

## Version 1.0.0

新增 CLI accounting report persistence port 的合約敘事。YAML 只保留 provider、capability、key allocator、failure code 與 data contract refs；這份 Markdown 說明設計語意。

## Context Bindings

本 persistence port 是 CLI pipeline 的 side-effect 邊界。Import pipeline 前段仍維持 read / validate / business / shape / prepare write 的 typed stages；正式 side effect 只允許集中在 Commit 階段的 provider adapter。

## Port Bindings

port 的輸入是 report write plan 與 import request，輸出是 persistence result。adapter 可以被替換，但不得讓 pipeline 直接依賴 JSON、SQL Server、`SqlBulkCopy` 或 sequence 實作細節。

## Provider Bindings

`json` provider 是 dry-run artifact path，沒有 database side effect。`mssql` provider 是正式 DB side effect，必須在 transaction 中配置 key、bulk insert、commit；任何例外都不得留下 partial rows。

`SEQ_RPT` uses the legacy `SYS_SEQ` table behavior. Docker test database setup must seed `SYS_SEQ` rather than relying on a SQL Server sequence object as the source of truth.
