# Test Design — Institutional Evaluation

## Unit

1. Required headers map in the declared order and preserve the school code as text.
2. A row is rejected when cycle values differ from the third-cycle contract.
3. A row is rejected when category or recognition-result value is outside the declared value set.
4. A university id is normalized to exactly four characters before `UniversityQueryService` lookup; missing or unresolved schools stop before write planning.
5. The write plan preserves source order, creates one target row per source row, and applies all audit defaults.
6. The persistence data model and DataTable match the target DDL in column name, type, order, and nullability intent.

## Functional

1. The fixed valid ten-school, 20-row workbook produces 20 planned rows and the canonical seven-stage trace.
2. A missing required header stops after `ReadSource` and does not invoke persistence.
3. A duplicate cycle/school/category combination stops before persistence.
4. JSON target requires an output path and has no database side effects.
5. Dry-run combined with MSSQL target returns the stable target-conflict issue.

## Integration and acceptance

1. Bootstrap the target table, active school reference rows, and `SEQ_RPT`.
2. Replay the real 20-row workbook to JSON and compare all ordered target values.
3. Replay the same workbook to the acceptance SQL database and verify 20 target rows, 20 allocated keys, a contiguous `RPT_SEQ` range beginning after the pre-write maximum, `HEDB`, `ACTIVE=N`, nine six-year results, one three-year result, and ten remarks.

## Operator verification commands

The JSON dry-run performs a normalized university-id lookup through `UniversityQueryService` but makes no database writes. Configure a local, untracked `appsettings.local.json` with an `Opendata` connection mapping before running it.

```bash
dotnet run --project src/cli/src/IPWeb.AccountingImport.Cli -- \
  institutional-evaluation import \
  --file external/import/高教_114年度下半年第三週期大學校院校務評鑑認可結果_ImportExcel.xlsx \
  --sheet 校務評鑑 --target json --output /tmp/institutional-evaluation.json

dotnet test src/cli/tests/IPWeb.AccountingImport.FunctionalTests/IPWeb.AccountingImport.FunctionalTests.csproj \
  --filter FullyQualifiedName~InstitutionalEvaluation
```

For MSSQL acceptance, use the isolated acceptance connection and explicitly enable its `mssql` target. Verify the target rows and `SYS_SEQ` allocation within that environment; do not run the command against production as part of a dry-run.
