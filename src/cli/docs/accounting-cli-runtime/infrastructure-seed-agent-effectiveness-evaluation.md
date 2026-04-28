# Infrastructure.Seed Agent Effectiveness Evaluation

Document metadata:
- Version: 1.3.8
- Status: active
- Last updated: 2026-04-28
- Owner: Accounting CLI migration
- Scope: 評估 `Infrastructure.Seed` 與 contract-driven typed pipeline 對 agent 實作限制、缺陷提早暴露、review 效率的效益。
- Changelog:
  - 1.3.8 / 2026-04-28: Added W3 `財2-6` private-all-incomes evaluation after the ninth Seed adapter migration and third post-cash-flow row-expansion validation.
  - 1.3.7 / 2026-04-28: Added W3 `財2-8` private-capital-expenditure evaluation after the eighth Seed adapter migration and second post-cash-flow row-expansion validation.
  - 1.3.6 / 2026-04-28: Added W3 `財2-7` private-current-expenditure evaluation after the seventh Seed adapter migration and first post-cash-flow row-expansion validation.
  - 1.3.5 / 2026-04-28: Added W1 `財2-1` cash-flow evaluation after the sixth Seed adapter migration and shared exception rename.
  - 1.3.4 / 2026-04-28: Added W1 `財2-2` tuition-fees-income evaluation after the fifth Seed adapter migration and second shared-helper-from-start validation.
  - 1.3.3 / 2026-04-28: Added W1 `財2-3` balance-sheet evaluation after the fourth Seed adapter migration and shared-helper validation.
  - 1.3.2 / 2026-04-28: Recorded the shared accounting Seed support helper as the first abstraction extracted after three migrated importers.
  - 1.3.1 / 2026-04-28: Tightened the migrated-importer boundary test sunset trigger to fail when no importer still references the local legacy executor.
  - 1.3.0 / 2026-04-28: Recorded the reusable migrated-importer boundary architecture test and sunset deletion rule.
  - 1.2.0 / 2026-04-28: Added W3 `財2-10` balance-of-payments evaluation after the third Seed adapter migration and recorded the shared-helper trigger.
  - 1.1.0 / 2026-04-28: Added W2 `財1-5` related-ratio evaluation after the second Seed adapter migration.
  - 1.0.0 / 2026-04-28: Established post-importer evaluation items after the W4 `財2-9/114年全部畫面` Seed adapter pilot.

## 1. Purpose

本文件不是 legacy parity 分析。

本文件用來評估：套用 `Infrastructure.Seed.DataPipeline` 與 contract-driven typed pipeline 後，是否真的降低 agent 實作錯誤、讓缺陷更早被發現、讓 reviewer 更容易判斷偏移。

每完成一個表冊的 Seed migration，就要填寫本評估。不要等全部表冊完成才分析。

## 2. Evaluation Timing

### Per Importer

每個表冊完成後立即記錄：

- agent 實作時被 Seed / typed boundary 擋下的錯誤。
- contract 或 test 沒有先描述清楚而造成的錯誤。
- analyzer 是否有效禁止 shortcut。
- acceptance/verifier 是否發現 implementation-only tests 沒抓到的問題。
- adapter code 是否出現重複、難寫、容易寫錯的模式。

### After Two To Three Importers

完成 2 到 3 個表冊後，做第一次底層效益判斷：

- 是否需要抽共用 Seed adapter abstraction。
- 是否需要調整 typed pipeline input/output model。
- 是否需要修改 `Infrastructure.Seed` API。
- 是否需要把 analyzer rule 從 adapter exception 收斂到更嚴格的 direct Seed-stage policy。
- 是否需要修改 contract template 或 review gate。

### After All Importers

全部表冊完成後才做最終收斂：

- 是否移除 temporary adapter policy。
- 是否移除 local legacy executor / local stage contract。
- 是否把 evaluation findings 回饋到 kernal / Seed package。

## 3. Evaluation Dimensions

### 3.1 Pipeline Shape Constraint

評估問題：

- 七段 canonical roles 是否讓 agent 不容易漏階段？
- stage order 是否由 Seed definition 固定，而不是由 agent 手寫流程記憶維持？
- validation failure 是否自然停止在 `Validate` 或更早 stage？
- side effect 是否只出現在 `Commit` 或明確的 write boundary？
- CLI `StageTrace` 是否能穩定投影，不依賴散落的 imperative flow？

紀錄格式：

```text
Pipeline shape result:
- effective: yes/no/partial
- observed benefit:
- observed defect:
- required Seed/API/test change:
```

### 3.2 Typed Boundary Constraint

評估問題：

- stage input/output type 是否讓資料 shape 更清楚？
- agent 是否因 type mismatch 在 compile/test 階段提早被擋下？
- 是否仍有過大的 context object 讓 agent 可以繞過 typed boundary？
- adapter mode 是否因 legacy stage 型別而降低 typed pipeline 效益？
- 是否需要更細的 typed records 區分 `ValidatedSource`、`BusinessRulesResult`、`WritePlan`、`CommitResult`？

紀錄格式：

```text
Typed boundary result:
- effective: yes/no/partial
- compile-time issue found:
- runtime issue found:
- type/model change needed:
```

### 3.3 Contract-Driven Traceability

評估問題：

- contract amendment 是否能直接導出 red-first tests？
- tests 是否能回指 contract 條款？
- implementation 是否只落實 contract 允許的行為？
- acceptance report 是否能證明 contract 的 observable behavior？
- PO / System Architecture / QA review 是否各自抓到不同類型問題？

紀錄格式：

```text
Contract traceability result:
- effective: yes/no/partial
- contract clause:
- related test:
- related acceptance evidence:
- review finding:
```

### 3.4 Agent Shortcut Prevention

評估問題：

- analyzer 是否阻止 direct legacy stage execution？
- interface-typed `IStage<TInput,TOutput>.Execute()` 是否也被擋下？
- Seed adapter exception 是否足夠窄？
- agent 是否仍能透過 helper、service locator、static method 繞過 pipeline？
- package / DLL reference 是否避免 agent 依賴 sibling checkout 或 submodule？

紀錄格式：

```text
Shortcut prevention result:
- effective: yes/no/partial
- shortcut attempted or possible:
- guard that caught it:
- missing guard:
```

### 3.5 Error Localization And Fail-Stop

評估問題：

- failure 是否能定位到 Seed stage？
- public `StageTrace` 是否足以讓 operator 看出停在哪裡？
- Seed internal trace 是否比 legacy trace 更適合成為下一階段 public contract？
- validation issue code 是否穩定？
- failure 後是否沒有進入 write stages？

紀錄格式：

```text
Error localization result:
- effective: yes/no/partial
- failing stage:
- public issue code:
- skipped side-effect stage:
- trace improvement needed:
```

### 3.6 Acceptance Strength

評估問題：

- JSON target 是否證明 data shaping 與 stage trace？
- MSSQL target 是否證明 write model？
- verifier 是否比 functional tests 更能抓到 source-to-database mismatch？
- numeric sums 是否覆蓋該表冊關鍵數據？
- 是否需要新增 report-specific verifier 規則？

紀錄格式：

```text
Acceptance strength result:
- effective: yes/no/partial
- JSON evidence:
- MSSQL evidence:
- verifier evidence:
- missing acceptance:
```

### 3.7 Seed API And Adapter Usability

評估問題：

- adapter code 是否重複到需要抽共用 helper？
- error mapping 是否每個 importer 都重寫？
- typed input/output wiring 是否過於繁瑣？
- Seed API 是否缺少常用 stage adapter primitive？
- direct Seed-stage implementation 是否已比 adapter mode 更合適？

紀錄格式：

```text
Seed API usability result:
- effective: yes/no/partial
- repeated adapter pattern:
- difficult mapping:
- proposed Seed improvement:
- apply now or after more importers:
```

## 4. W4 財2-9 Pilot Evaluation

Importer:

- Command: `financial-situation import`
- Source profile: W4 `財2-9/114年全部畫面`
- Migration mode: Seed adapter mode
- Status: completed

### 4.1 Observed Benefits

- Seed definition fixed the seven-stage orchestration sequence.
- Functional tests could assert successful stage trace and fail-stop stage trace without inspecting implementation internals.
- Analyzer policy could allow only Seed adapter boundary while still rejecting direct stage execution elsewhere.
- Real workbook verifier found the source-to-database result after adapter wiring:
  - 36 source rows.
  - 100 expanded database rows.
  - `COUNT`, `RPT_SEQ`, and `YEAR` sums matched.

### 4.2 Observed Limitations

- Adapter mode still calls legacy stage `Execute()` internally, so typed boundary benefit is partial.
- Seed internal step traces are not yet the public CLI contract; CLI still exposes legacy-compatible successful `StageTrace`.
- Adapter code is importer-specific. Do not abstract yet from one pilot only.
- The current analyzer exception is temporary and should be reviewed again after 2 to 3 importers.

### 4.3 Initial Verdict

財 2-9 pilot supports continuing the experiment.

Current verdict:

- Pipeline shape constraint: effective.
- Typed boundary constraint: partial.
- Contract traceability: effective.
- Shortcut prevention: effective for direct stage calls.
- Error localization: partial, because public trace still hides Seed `NotRun` details.
- Acceptance strength: effective for W4 財2-9.
- Seed API usability: undecided until the second importer.

## 5. W2 財1-5 Related-Ratio Evaluation

Importer:

- Command: `related-ratio import`
- Source profile: W2 `財1-5`
- Target table: `ACCOUNTING_RELATED_RATIO`
- Migration mode: Seed adapter mode
- Acceptance workbook: normalized `accounting-public-related-ratio` workbook
- Status: completed

Pipeline shape result:

- effective: yes.
- observed benefit: Seed definition now owns the seven-stage order; the importer no longer manually sequences the local executor.
- observed defect: None in behavior tests or acceptance.
- required Seed/API/test change: Keep the public seven-stage trace tests for each migrated importer.

Typed boundary result:

- effective: partial.
- compile-time issue found: The red-first boundary test exposed that `RelatedRatioImporter` still accepted the legacy executor before adapter wiring.
- runtime issue found: None after adapter wiring.
- type/model change needed: Not required for this importer; adapter mode still limits full typed-boundary benefit because legacy stage records remain the behavior source.

Contract traceability result:

- effective: yes.
- contract clause: `accounting.related_ratio.import` 1.1.0 `pipeline.stage_order`, `failure_policy`, and `test_scenarios`.
- related test: `RelatedRatioImporterFunctionalTests`.
- related acceptance evidence: JSON import and MSSQL verifier both completed with 46 source rows and 184 prepared/database rows.
- review finding: The three-role contract review forced a red-first constructor boundary test before implementation.

Shortcut prevention result:

- effective: partial.
- shortcut attempted or possible: A migrated importer could keep accepting the local executor and appear behaviorally correct.
- guard that caught it: Red-first boundary test rejecting `TrackedPipelineExecutor` on `RelatedRatioImporter`.
- missing guard: No generalized analyzer yet forbids migrated importers from retaining the local executor; keep this as a candidate after more importers migrate.

Error localization result:

- effective: partial.
- failing stage: Missing required cash-flow ratio header fails after `ReadSource`; public trace projects only `ReadSource`.
- public issue code: `MissingRequiredHeader`.
- skipped side-effect stage: `PrepareWrite` and `Commit`.
- trace improvement needed: Seed `NotRun` remains internal; do not expose it until CLI contract explicitly changes.

Acceptance strength result:

- effective: yes.
- JSON evidence: success true, sourceRowCount 46, preparedRowCount 184, seven public traces, no DB side effects.
- MSSQL evidence: success true, committedRowCount 184, database side effects true.
- verifier evidence: success true, databaseRowCount 184, expandedRowCount 184, `RPT_SEQ` sum 16836, `ACCOUNTING_PERCENT` sum 22844.56.
- missing acceptance: None for this adapter batch.

Seed API usability result:

- effective: partial.
- repeated adapter pattern: Related-ratio repeats the financial-situation adapter context, stage wrapper, and error mapper pattern.
- difficult mapping: `PrepareWrite`, `Commit`, and `ProjectResult` each need report-specific wrapper input construction.
- proposed Seed improvement: Consider a shared accounting adapter helper or a Seed-provided adapter primitive after the third importer confirms the same pattern.
- apply now or after more importers: After one more importer; do not extract inside this batch.

Additional finding:

- Verifier source path matters for fields inferred from file name. `DATA_SOURCE` must be verified against the same normalized workbook path used by CLI import, otherwise the verifier can report false mismatches when the original workbook file name and normalized file name infer different sources.

Verdict:

- continue adapter mode: yes.
- extract common abstraction now: no.
- propose Infrastructure.Seed change: not yet.
- contract/test changes before next importer: carry forward a verifier-path check for file-name-inferred fields and keep the migrated-importer boundary test until a generalized analyzer exists.

## 6. W3 財2-10 Balance-Of-Payments Evaluation

Importer:

- Command: `balance-of-payments import`
- Source profile: W3 `財2-10`
- Target table: `ACCOUNTING_BALANCE_OF_PAYMENTS`
- Migration mode: Seed adapter mode
- Acceptance workbook: normalized `accounting-balance-of-payments` workbook
- Status: completed

Pipeline shape result:

- effective: yes.
- observed benefit: Seed definition now owns the seven-stage order for a direct one-row mapping importer.
- observed defect: None in behavior tests or acceptance.
- required Seed/API/test change: Keep the public seven-stage trace tests for every migrated importer.

Typed boundary result:

- effective: partial.
- compile-time issue found: The red-first boundary test exposed that `BalanceOfPaymentsImporter` still accepted the legacy executor before adapter wiring.
- runtime issue found: None after adapter wiring.
- type/model change needed: No report model change required; adapter mode still limits full typed-boundary benefit because legacy stages remain the behavior source.

Contract traceability result:

- effective: yes.
- contract clause: `accounting.balance_of_payments.import` 1.1.0 `pipeline.stage_order`, `failure_policy`, and `test_scenarios`.
- related test: `BalanceOfPaymentsImporterFunctionalTests`.
- related acceptance evidence: JSON import and MSSQL verifier both completed with 102 source rows and 102 prepared/database rows.
- review finding: The three-role contract review required red-first constructor boundary, success trace order, and missing-header halt tests before implementation closeout.

Shortcut prevention result:

- effective: partial.
- shortcut attempted or possible: A migrated importer can still appear behaviorally correct while retaining a local executor dependency.
- guard that caught it: Red-first boundary test rejecting `TrackedPipelineExecutor` on `BalanceOfPaymentsImporter`.
- missing guard: Closed by the transition architecture test `MigratedImporterBoundaryTests`; keep it updated until all importers migrate. When no importer still references the local legacy executor, this test must fail and trigger legacy-removal cleanup.

Error localization result:

- effective: partial.
- failing stage: Missing required accumulated-profit-and-loss header fails after `ReadSource`; public trace projects only `ReadSource`.
- public issue code: `MissingRequiredHeader`.
- skipped side-effect stage: `PrepareWrite` and `Commit`.
- trace improvement needed: Seed `NotRun` remains internal; do not expose it until CLI contract explicitly changes.

Acceptance strength result:

- effective: yes.
- JSON evidence: success true, sourceRowCount 102, preparedRowCount 102, seven public traces, no DB side effects.
- MSSQL evidence: success true, committedRowCount 102, database side effects true.
- verifier evidence: success true, databaseRowCount 102, expandedRowCount 102, `RPT_SEQ` sum 5151, `INCOME` sum 125200529, `EXPENDITURE` sum 118210721, `SURPLUS_OR_DEFICIT` sum 6989808, `ACCUMULATED_PROFIT_AND_LOSS` sum 139427648.
- missing acceptance: None for this adapter batch.

Seed API usability result:

- effective: partial.
- repeated adapter pattern: The same pipeline context, stage wrapper, and error mapper pattern now appears in financial-situation, related-ratio, and balance-of-payments.
- difficult mapping: `PrepareWrite`, `Commit`, and `ProjectResult` repeatedly need report-specific wrapper input construction.
- proposed Seed improvement: First extract a repo-local helper before proposing a bottom-layer Seed change.
- applied helper: `AccountingSeedPipelineSupport` now owns shared context, stage success trace recording, legacy exception mapping, and Seed error mapping.
- remaining duplication: service registration and report-specific prepare/commit/project wrapper construction remain local to each importer.
- apply now or after more importers: Use the helper for the fourth importer; revisit the remaining duplication only after one more importer.

Verdict:

- continue adapter mode: yes.
- extract common abstraction now: first helper implemented; no bottom-layer change proposed yet.
- propose Infrastructure.Seed change: not yet; first try a repo-local accounting helper.
- contract/test changes before next importer: update `MigratedImporterBoundaryTests` for the next migrated importer; delete it when all importers have migrated and no importer still references the local legacy executor.

## 7. W1 財2-3 Balance-Sheet Evaluation

Importer:

- Command: `balance-sheet import`
- Source profile: W1 `財2-3`
- Target table: `ACCOUNTING_BALANCE_SHEET`
- Migration mode: Seed adapter mode
- Acceptance workbook: normalized `accounting-balance-sheet` workbook
- Status: completed

Pipeline shape result:

- effective: yes.
- observed benefit: Seed definition owns the same seven-stage order for a direct one-source-row to one-target-row importer, and public `StageTrace` remained compatible after migration.
- observed defect: None in behavior tests or acceptance.
- required Seed/API/test change: Keep success trace order and fail-stop tests on every migrated importer.

Typed boundary result:

- effective: partial.
- compile-time issue found: The red-first boundary test exposed that `BalanceSheetImporter` still accepted `TrackedPipelineExecutor` before Seed adapter wiring.
- runtime issue found: None after adapter wiring.
- type/model change needed: No report model change required; full typed-boundary value is still limited by adapter mode because legacy stage records remain the behavior source.

Contract traceability result:

- effective: yes.
- contract clause: `accounting.balance_sheet.import` 1.2.0 `pipeline.stage_order`, `failure_policy`, and `test_scenarios`.
- related test: `BalanceSheetImporterFunctionalTests`, `MigratedImporterBoundaryTests`, and `AccountingSeedSupportBoundaryTests`.
- related acceptance evidence: JSON import and MSSQL verifier both completed with 102 source rows and 102 prepared/database rows.
- review finding: The three-role contract review required red-first constructor boundary, success trace order, and missing-header halt tests before implementation closeout.

Shortcut prevention result:

- effective: partial.
- shortcut attempted or possible: A migrated importer can still appear behaviorally correct while retaining a local executor dependency.
- guard that caught it: Red-first boundary test rejecting `TrackedPipelineExecutor` on `BalanceSheetImporter`, plus `MigratedImporterBoundaryTests` requiring the migrated importer to reference its Seed pipeline.
- missing guard: The transition test still requires manual updates for each migrated importer; keep this until all importers migrate, then delete it with the legacy executor.

Error localization result:

- effective: partial.
- failing stage: Missing required `資產金額` header fails after `ReadSource`; public trace projects only `ReadSource`.
- public issue code: `MissingRequiredHeader`.
- skipped side-effect stage: `PrepareWrite` and `Commit`.
- trace improvement needed: Seed `NotRun` remains internal; do not expose it until CLI contract explicitly changes.

Acceptance strength result:

- effective: yes.
- JSON evidence: success true, sourceRowCount 102, preparedRowCount 102, seven public traces, no DB side effects.
- MSSQL evidence: success true, committedRowCount 102, database side effects true.
- verifier evidence: success true, databaseRowCount 102, sourceRowCount 102, `LIABILITIES` sum 48226906, `ASSETS` sum 642967491, `BALANCE_PERCENT` sum 662.75.
- missing acceptance: None for this adapter batch.

Seed API usability result:

- effective: partial.
- repeated adapter pattern: `AccountingSeedPipelineSupport` avoided creating another report-specific context, stage adapter, and error mapper for the fourth importer.
- difficult mapping: Service registration and report-specific `PrepareWrite`, `Commit`, and `ProjectResult` wrapper construction still remain local to each importer.
- proposed Seed improvement: Do not propose a bottom-layer `Infrastructure.Seed` API change yet; use one more importer to verify whether the remaining duplication is stable.
- apply now or after more importers: Use the shared helper for the fifth importer; evaluate service registration and wrapper duplication after that migration.

Additional finding:

- Verifier source path must equal the normalized workbook path actually imported by the CLI when file-name-inferred fields such as `YEAR_TYPE` and `DATA_SOURCE` are part of verification. Verifying against the original workbook path can produce false mismatches even when persisted numeric data is correct.

Verdict:

- continue adapter mode: yes.
- extract common abstraction now: no additional abstraction yet; the shared helper is sufficient for the fourth importer.
- propose Infrastructure.Seed change: not yet.
- contract/test changes before next importer: require the next migrated importer to use `AccountingSeedPipelineSupport`, update `MigratedImporterBoundaryTests`, update the shared-support boundary prefix list, and record verifier-path evidence in acceptance.

## 8. W1 財2-2 Tuition-Fees-Income Evaluation

Importer:

- Command: `tuitions-fees-income import`
- Source profile: W1 `財2-2`
- Target table: `ACCOUNTING_TUITIONS_FEES_INCOME`
- Migration mode: Seed adapter mode
- Acceptance workbook: normalized `accounting-tuitions-fees-income` workbook
- Status: completed

Pipeline shape result:

- effective: yes.
- observed benefit: Seed definition owns the same seven-stage order for another direct one-source-row to one-target-row importer, and public `StageTrace` remained compatible after migration.
- observed defect: None in behavior tests or acceptance.
- required Seed/API/test change: Keep success trace order and fail-stop tests on every migrated importer.

Typed boundary result:

- effective: partial.
- compile-time issue found: The red-first boundary test exposed that `TuitionsFeesIncomeImporter` still accepted `TrackedPipelineExecutor` before Seed adapter wiring.
- runtime issue found: None after adapter wiring.
- type/model change needed: No report model change required; adapter mode still limits full typed-boundary benefit because legacy stage records remain the behavior source.

Contract traceability result:

- effective: yes.
- contract clause: `accounting.tuitions_fees_income.import` 1.1.0 `pipeline.stage_order`, `failure_policy`, and `test_scenarios`.
- related test: `TuitionsFeesIncomeImporterFunctionalTests`, `MigratedImporterBoundaryTests`, and `AccountingSeedSupportBoundaryTests`.
- related acceptance evidence: JSON import and MSSQL verifier both completed with 102 source rows and 102 prepared/database rows.
- review finding: The three-role contract review required red-first constructor boundary, success trace order, and missing-header halt tests before implementation closeout.

Shortcut prevention result:

- effective: partial.
- shortcut attempted or possible: A migrated importer can still appear behaviorally correct while retaining a local executor dependency.
- guard that caught it: Red-first boundary test rejecting `TrackedPipelineExecutor` on `TuitionsFeesIncomeImporter`, plus `MigratedImporterBoundaryTests` requiring the migrated importer to reference its Seed pipeline.
- missing guard: The transition test still requires manual updates for each migrated importer; keep this until all importers migrate, then delete it with the legacy executor.

Error localization result:

- effective: partial.
- failing stage: Missing required `總收入` header fails after `ReadSource`; public trace projects only `ReadSource`.
- public issue code: `MissingRequiredHeader`.
- skipped side-effect stage: `PrepareWrite` and `Commit`.
- trace improvement needed: Seed `NotRun` remains internal; do not expose it until CLI contract explicitly changes.

Acceptance strength result:

- effective: yes.
- JSON evidence: success true, sourceRowCount 102, preparedRowCount 102, seven public traces, no DB side effects.
- MSSQL evidence: success true, committedRowCount 102, database side effects true.
- verifier evidence: success true, databaseRowCount 102, sourceRowCount 102, `TUITION_INCOME` sum 52780099, `TOTAL_INCOME` sum 125190432, `INCOME_PERCENT` sum 4463.65.
- missing acceptance: None for this adapter batch.

Seed API usability result:

- effective: partial.
- repeated adapter pattern: `AccountingSeedPipelineSupport` again avoided creating another report-specific context, stage adapter, and error mapper.
- difficult mapping: Service registration and report-specific `PrepareWrite`, `Commit`, and `ProjectResult` wrapper construction still remain local to each importer.
- proposed Seed improvement: Do not propose a bottom-layer `Infrastructure.Seed` API change yet; one more importer should confirm whether the remaining duplication is stable across direct and row-expansion reports.
- apply now or after more importers: Use the shared helper for the sixth importer; evaluate service registration and wrapper duplication after that migration.

Additional finding:

- The normalized workbook path rule remains important. Verifier input should be the same workbook path imported by the CLI when `YEAR_TYPE` or `DATA_SOURCE` are inferred from file name.

Verdict:

- continue adapter mode: yes.
- extract common abstraction now: no additional abstraction yet; the shared helper is sufficient for the fifth importer.
- propose Infrastructure.Seed change: not yet.
- contract/test changes before next importer: require the next migrated importer to use `AccountingSeedPipelineSupport`, update `MigratedImporterBoundaryTests`, update the shared-support boundary prefix list, and record verifier-path evidence in acceptance.

## 9. W1 財2-1 Cash-Flows Evaluation

Importer:

- Command: `cash-flows import`
- Source profile: W1 `財2-1`
- Target table: `ACCOUNTING_CASH_FLOWS_STATEMENT`
- Migration mode: Seed adapter mode
- Acceptance workbook: normalized `accounting-cash-flows-statement` workbook
- Status: completed

Pipeline shape result:

- effective: yes.
- observed benefit: Seed definition owns the same seven-stage order for the original cash-flow importer, including its provider-selected persistence and dry-run compatibility surface.
- observed defect: None in behavior tests or acceptance.
- required Seed/API/test change: Keep success trace order and fail-stop tests on every migrated importer.

Typed boundary result:

- effective: partial.
- compile-time issue found: The red-first boundary test exposed that `CashFlowsImporter` still accepted `TrackedPipelineExecutor` before Seed adapter wiring.
- runtime issue found: None after adapter wiring.
- type/model change needed: No report model change required; adapter mode still limits full typed-boundary benefit because legacy stage records remain the behavior source.

Contract traceability result:

- effective: yes.
- contract clause: `accounting.cash_flows_statement.import` 3.3.0 `pipeline.stage_order`, `failure_policy`, and `test_scenarios`.
- related test: `CashFlowsImporterFunctionalTests`, `MigratedImporterBoundaryTests`, and `AccountingSeedSupportBoundaryTests`.
- related acceptance evidence: JSON import and MSSQL verifier both completed with 102 source rows and 102 prepared/database rows.
- review finding: The three-role contract review required red-first constructor boundary, success trace order, missing-header halt tests, and shared-helper report-neutral proof before implementation closeout.

Shortcut prevention result:

- effective: partial.
- shortcut attempted or possible: A migrated importer can still appear behaviorally correct while retaining a local executor dependency.
- guard that caught it: Red-first boundary test rejecting `TrackedPipelineExecutor` on `CashFlowsImporter`, plus `MigratedImporterBoundaryTests` requiring the migrated importer to reference its Seed pipeline.
- missing guard: The transition test still requires manual updates for each migrated importer; keep this until all importers migrate, then delete it with the legacy executor.

Error localization result:

- effective: partial.
- failing stage: Missing required business cash-flow header fails after `ReadSource`; public trace projects only `ReadSource`.
- public issue code: `MissingRequiredHeader`.
- skipped side-effect stage: `PrepareWrite` and `Commit`.
- trace improvement needed: Seed `NotRun` remains internal; do not expose it until CLI contract explicitly changes.

Acceptance strength result:

- effective: yes.
- JSON evidence: success true, sourceRowCount 102, preparedRowCount 102, seven public traces, no DB side effects.
- MSSQL evidence: success true, committedRowCount 102, database side effects true.
- verifier evidence: success true, databaseRowCount 102, sourceRowCount 102, `AVAILABLE_FUNDS` sum 125279753, `BUSINESS` sum 3630613, `INVESTMENT` sum -9268768, `FINANCING` sum -1376470, `REMITTANCE_SPREAD` sum -10013, `TOTAL` sum -7024638.
- missing acceptance: None for this adapter batch.

Seed API usability result:

- effective: partial.
- repeated adapter pattern: `AccountingSeedPipelineSupport` again avoided creating another report-specific context, stage adapter, and error mapper.
- difficult mapping: Service registration and report-specific `PrepareWrite`, `Commit`, and `ProjectResult` wrapper construction still remain local to each importer.
- proposed Seed improvement: Do not propose a bottom-layer `Infrastructure.Seed` API change yet; remaining non-migrated row-expansion and shared-table reports should confirm whether another helper is justified.
- apply now or after more importers: Use the shared helper for the seventh importer; evaluate service registration and wrapper duplication after one row-expansion importer migrates.

Additional finding:

- `CashFlowsImportException` was actually shared accounting import failure infrastructure. Once cash-flow itself entered the migrated prefix list, the report-neutral boundary exposed this naming debt. Renaming it to `AccountingImportException` strengthened the helper boundary without changing import behavior.
- The normalized workbook path rule remains important. Verifier input should be the same workbook path imported by the CLI when `YEAR_TYPE` or `DATA_SOURCE` are inferred from file name.

Verdict:

- continue adapter mode: yes.
- extract common abstraction now: no additional abstraction yet; the shared helper is sufficient for the sixth importer.
- propose Infrastructure.Seed change: not yet.
- contract/test changes before next importer: require the next migrated importer to use `AccountingSeedPipelineSupport`, update `MigratedImporterBoundaryTests`, update the shared-support boundary prefix list, and record verifier-path evidence in acceptance.

## 10. W3 財2-7 Private-Current-Expenditure Evaluation

Importer:
- Command: `private-current-expenditure import`
- Source profile: W3 `財2-7`
- Target table: `ACCOUNTING_PRIVATE_CURRENT_EXPENDITURE`
- Migration mode: Seed adapter mode with existing report stages as behavior source.
- Acceptance workbook: `/tmp/ipweb-private-current-expenditure-seed-acceptance-1777366497/私立學校-會計處-私立學校各項經常支出情形-財2-7-accounting-private-current-expenditure-4bd9e42b736c.normalized.xlsx`

Pipeline shape result:
- effective: yes.
- observed benefit: Seed definition owns the same seven-stage order for a row-expansion importer where 102 source rows become 1020 target rows.
- observed defect: The adapter still repeats service registration and report-specific prepare/commit/project wrappers.
- required Seed/API/test change: Keep success trace order and fail-stop tests on every migrated importer.

Typed boundary result:
- effective: yes.
- compile-time issue found: Adding the migrated importer inventory before implementation exposed the missing `PrivateCurrentExpenditureSeedPipeline`.
- runtime issue found: None after adapter wiring.
- type/model change needed: None; existing `PrivateCurrentExpenditureBusinessRulesResult`, shaped batch, write plan, commit result, and outcome types were sufficient.

Contract traceability result:
- effective: yes.
- contract clause: `accounting.private_current_expenditure.import` 1.1.0 pipeline section.
- related test: `PrivateCurrentExpenditureImporterFunctionalTests.Importer_constructor_no_longer_exposes_legacy_pipeline_executor` and `MigratedImporterBoundaryTests`.
- related acceptance evidence: JSON import and MSSQL verifier both completed with 102 source rows and 1020 prepared/database rows.
- review finding: The three-role contract review required no expansion order changes, shared-helper reuse, and red-first constructor boundary evidence before implementation closeout.

Shortcut prevention result:
- effective: partial.
- shortcut attempted or possible: A migrated importer can still appear behaviorally correct while retaining a local executor dependency.
- guard that caught it: Red-first boundary test rejecting `TrackedPipelineExecutor` on `PrivateCurrentExpenditureImporter`, plus `MigratedImporterBoundaryTests` requiring the migrated importer to reference its Seed pipeline.
- missing guard: The transition test still requires manual updates for each migrated importer; keep this until all importers migrate, then delete it with the legacy executor.

Error localization result:
- effective: partial.
- failing stage: Missing required percent header fails after `ReadSource`; public trace projects only successful stages.
- public issue code: `MissingRequiredHeader`.
- skipped side-effect stage: `PrepareWrite` and `Commit`.
- trace improvement needed: Seed `NotRun` remains internal; do not expose it until CLI contract explicitly changes.

Acceptance strength result:
- effective: yes.
- JSON evidence: success true, sourceRowCount 102, preparedRowCount 1020, seven public traces, no DB side effects.
- MSSQL evidence: success true, committedRowCount 1020, database side effects true.
- verifier evidence: success true, databaseRowCount 1020, expandedRowCount 1020, sourceRowCount 102, `RPT_SEQ` sum 519690, `NT` sum 236421442, `EXPENDITURE_PERCENT` sum 20399.98.
- missing acceptance: None for this adapter batch; full `src/cli` suite passed after documentation closeout.

Seed API usability result:
- effective: partial.
- repeated adapter pattern: `AccountingSeedPipelineSupport` again avoided creating another report-specific context, stage adapter, and error mapper.
- difficult mapping: Row-expansion itself fit the existing adapter; duplication remains in service registration and wrapper stages.
- proposed Seed improvement: Do not propose a bottom-layer `Infrastructure.Seed` API change yet; migrate another row-expansion importer before extracting a second helper.
- apply now or after more importers: Use the shared helper for the eighth importer; evaluate wrapper duplication again after `private-all-incomes` or `private-capital-expenditure` migrates.

Verdict:
- continue adapter mode: yes.
- extract common abstraction now: no additional abstraction yet; one row-expansion importer is not enough evidence.
- propose Infrastructure.Seed change: not yet.
- contract/test changes before next importer: require the next migrated importer to use `AccountingSeedPipelineSupport`, update `MigratedImporterBoundaryTests`, update the shared-support boundary prefix list, and record verifier-path evidence in acceptance.

## 11. W3 財2-8 Private-Capital-Expenditure Evaluation

Importer:
- Command: `private-capital-expenditure import`
- Source profile: W3 `財2-8`
- Target table: `ACCOUNTING_PRIVATE_CAPITAL_EXPENDITURE`
- Migration mode: Seed adapter mode with existing report stages as behavior source.
- Acceptance workbook: `/tmp/ipweb-private-capital-expenditure-seed-acceptance-1777367406/私立學校-會計處-私立學校各項資本支出情形-財2-8-accounting-private-capital-expenditure-5d28e9ffb9d2.normalized.xlsx`

Pipeline shape result:
- effective: yes.
- observed benefit: Seed definition owns the same seven-stage order for the second row-expansion importer in this sequence, where 102 source rows become 714 target rows.
- observed defect: The adapter still repeats service registration and report-specific prepare/commit/project wrappers.
- required Seed/API/test change: Keep success trace order and fail-stop tests on every migrated importer.

Typed boundary result:
- effective: yes.
- compile-time issue found: Adding the migrated importer inventory before implementation exposed the missing `PrivateCapitalExpenditureSeedPipeline`.
- runtime issue found: None after adapter wiring.
- type/model change needed: None; existing `PrivateCapitalExpenditureBusinessRulesResult`, shaped batch, write plan, commit result, and outcome types were sufficient.

Contract traceability result:
- effective: yes.
- contract clause: `accounting.private_capital_expenditure.import` 1.1.0 pipeline section.
- related test: `PrivateCapitalExpenditureImporterFunctionalTests.Importer_constructor_no_longer_exposes_legacy_pipeline_executor` and `MigratedImporterBoundaryTests`.
- related acceptance evidence: JSON import and MSSQL verifier both completed with 102 source rows and 714 prepared/database rows.
- review finding: The three-role contract review required no expansion order changes, preservation of the legacy `LIBEARY` token, shared-helper reuse, and red-first constructor boundary evidence before implementation closeout.

Shortcut prevention result:
- effective: partial.
- shortcut attempted or possible: A migrated importer can still appear behaviorally correct while retaining a local executor dependency.
- guard that caught it: Red-first boundary test rejecting `TrackedPipelineExecutor` on `PrivateCapitalExpenditureImporter`, plus `MigratedImporterBoundaryTests` requiring the migrated importer to reference its Seed pipeline.
- missing guard: The transition test still requires manual updates for each migrated importer; keep this until all importers migrate, then delete it with the legacy executor.

Error localization result:
- effective: partial.
- failing stage: Missing required total header fails after `ReadSource`; public trace projects only successful stages.
- public issue code: `MissingRequiredHeader`.
- skipped side-effect stage: `PrepareWrite` and `Commit`.
- trace improvement needed: Seed `NotRun` remains internal; do not expose it until CLI contract explicitly changes.

Acceptance strength result:
- effective: yes.
- JSON evidence: success true, sourceRowCount 102, preparedRowCount 714, seven public traces, no DB side effects.
- MSSQL evidence: success true, committedRowCount 714, database side effects true.
- verifier evidence: success true, databaseRowCount 714, expandedRowCount 714, sourceRowCount 102, `RPT_SEQ` sum 254541, `NT` sum 27053746.
- missing acceptance: None for this adapter batch; full `src/cli` suite passed before documentation closeout.

Seed API usability result:
- effective: partial.
- repeated adapter pattern: `AccountingSeedPipelineSupport` again avoided creating another report-specific context, stage adapter, and error mapper.
- difficult mapping: Row-expansion again fit the existing adapter; duplication remains in service registration and wrapper stages.
- proposed Seed improvement: Do not propose a bottom-layer `Infrastructure.Seed` API change yet; migrate one more importer to confirm whether wrapper duplication should become a helper.
- apply now or after more importers: Use the shared helper for the ninth importer; evaluate wrapper duplication again after `private-all-incomes` or `web-address` migrates.

Verdict:
- continue adapter mode: yes.
- extract common abstraction now: not yet; two row-expansion importers show repetition, but the next importer should confirm whether the same wrapper shape holds for another report family.
- propose Infrastructure.Seed change: not yet.
- contract/test changes before next importer: require the next migrated importer to use `AccountingSeedPipelineSupport`, update `MigratedImporterBoundaryTests`, update the shared-support boundary prefix list, and record verifier-path evidence in acceptance.

## 12. W3 財2-6 Private-All-Incomes Evaluation

Importer:
- Command: `private-all-incomes import`
- Source profile: W3 `財2-6`
- Target table: `ACCOUNTING_PRIVATE_ALL_INCOMES`
- Migration mode: Seed adapter mode with existing report stages as behavior source.
- Acceptance workbook: `/tmp/ipweb-private-all-incomes-seed-acceptance-YOMyqo/私立學校-會計處-私立學校各項收入情形-財2-6-accounting-private-all-incomes-4ae04a6ec116.normalized.xlsx`

Pipeline shape result:
- effective: yes.
- observed benefit: Seed definition owns the same seven-stage order for another row-expansion importer, where 102 source rows become 816 target rows.
- observed defect: The adapter still repeats service registration and report-specific prepare/commit/project wrappers.
- required Seed/API/test change: Keep success trace order and fail-stop tests on every migrated importer; do not change bottom-layer Seed APIs only from this repetition.

Typed boundary result:
- effective: yes.
- compile-time issue found: Adding the migrated importer inventory before implementation exposed the missing `PrivateAllIncomesSeedPipeline`.
- runtime issue found: None after adapter wiring.
- type/model change needed: None; existing `PrivateAllIncomesBusinessRulesResult`, shaped batch, write plan, commit result, and outcome types were sufficient.

Contract traceability result:
- effective: yes.
- contract clause: `accounting.private_all_incomes.import` 1.1.0 pipeline section.
- related test: `PrivateAllIncomesImporterFunctionalTests.Importer_constructor_no_longer_exposes_legacy_pipeline_executor` and `MigratedImporterBoundaryTests`.
- related acceptance evidence: JSON import and MSSQL verifier both completed with 102 source rows and 816 prepared/database rows.
- review finding: The three-role contract review required no expansion order changes, shared-helper reuse, and red-first constructor boundary evidence before implementation closeout.

Shortcut prevention result:
- effective: partial.
- shortcut attempted or possible: A migrated importer can still appear behaviorally correct while retaining a local executor dependency.
- guard that caught it: Red-first boundary test rejecting `TrackedPipelineExecutor` on `PrivateAllIncomesImporter`, plus `MigratedImporterBoundaryTests` requiring the migrated importer to reference its Seed pipeline.
- missing guard: The transition test still requires manual updates for each migrated importer; keep this until all importers migrate, then delete it with the legacy executor.

Error localization result:
- effective: partial.
- failing stage: Missing required percent header fails after `ReadSource`; public trace projects only successful stages.
- public issue code: `MissingRequiredHeader`.
- skipped side-effect stage: `PrepareWrite` and `Commit`.
- trace improvement needed: Seed `NotRun` remains internal; do not expose it until CLI contract explicitly changes.

Acceptance strength result:
- effective: yes.
- JSON evidence: success true, sourceRowCount 102, preparedRowCount 816, seven public traces, no DB side effects.
- MSSQL evidence: success true, committedRowCount 816, database side effects true.
- verifier evidence: success true, databaseRowCount 816, expandedRowCount 816, sourceRowCount 102, `RPT_SEQ` sum 332520, `NT` sum 250401058, `INCOMES_PERCENT` sum 20400.
- missing acceptance: None for this adapter batch; full `src/cli` suite passed after implementation and before documentation closeout.

Seed API usability result:
- effective: partial.
- repeated adapter pattern: `AccountingSeedPipelineSupport` again avoided creating another report-specific context, stage adapter, and error mapper.
- difficult mapping: Row-expansion again fit the existing adapter; duplication remains in service registration and wrapper stages.
- proposed Seed improvement: Do not propose a bottom-layer `Infrastructure.Seed` API change yet; wrapper duplication is local and does not currently cause correctness drift.
- apply now or after more importers: Keep the current helper. Revisit only if the next remaining importer family repeats the same wrapper shape and a small repo-local abstraction can reduce maintenance without hiding report-specific contracts.

Verdict:
- continue adapter mode: yes.
- extract common abstraction now: no; three row-expansion migrations show repetition, but the remaining shape difference should be checked before adding another abstraction.
- propose Infrastructure.Seed change: not yet.
- contract/test changes before next importer: require the next migrated importer to use `AccountingSeedPipelineSupport`, update `MigratedImporterBoundaryTests`, update the shared-support boundary prefix list, and record verifier-path evidence in acceptance.

## 13. Required Evaluation Record For Next Importer

For each next importer, add a new section with this template:

```text
## <Importer> Evaluation

Importer:
- Command:
- Source profile:
- Target table:
- Migration mode:
- Acceptance workbook:

Pipeline shape result:
- effective:
- observed benefit:
- observed defect:
- required Seed/API/test change:

Typed boundary result:
- effective:
- compile-time issue found:
- runtime issue found:
- type/model change needed:

Contract traceability result:
- effective:
- contract clause:
- related test:
- related acceptance evidence:
- review finding:

Shortcut prevention result:
- effective:
- shortcut attempted or possible:
- guard that caught it:
- missing guard:

Error localization result:
- effective:
- failing stage:
- public issue code:
- skipped side-effect stage:
- trace improvement needed:

Acceptance strength result:
- effective:
- JSON evidence:
- MSSQL evidence:
- verifier evidence:
- missing acceptance:

Seed API usability result:
- effective:
- repeated adapter pattern:
- difficult mapping:
- proposed Seed improvement:
- apply now or after more importers:

Verdict:
- continue adapter mode:
- extract common abstraction now:
- propose Infrastructure.Seed change:
- contract/test changes before next importer:
```

## 14. Decision Rules

- One importer finding may update tests or contract wording, but should not force a bottom-layer abstraction by itself.
- Two repeated findings across different importers justify shared adapter helper design.
- Three repeated findings justify proposing `Infrastructure.Seed` API change or typed pipeline contract change.
- A correctness defect that causes side effects in the wrong stage must block the current importer immediately.
- A weak-test finding must update the test plan before the next importer starts.
