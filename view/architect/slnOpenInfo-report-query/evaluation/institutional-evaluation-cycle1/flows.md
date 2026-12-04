# InstitutionalEvaluationCycle1Controller Flows

## Base Flow

```mermaid
flowchart TD
  A[GET Index] --> B[Initial]
  B --> C[Render ReportBasePage]
  C --> D[POST Filter/Read]
  D --> E[ReadOnlyAppReportService.GetAll]
  E --> F[domain ReadOnlyReportService.FilterExecuting]
  F --> G[PartialView(DisplayForm)]
  G --> H[POST Export]
  H --> I[Download]
```

## Public Actions

- `FilterExecuting`
- `Initial`
- `TestExport`
- `DebugExportInfo`
- `DebugDataInfo`

## Traits

- `has_custom_filterexecuting`: `true`
- `has_test_export`: `true`
- `has_debug_action`: `true`
- `has_validate_antiforgery`: `false`

*最後更新：2026-07-09*
