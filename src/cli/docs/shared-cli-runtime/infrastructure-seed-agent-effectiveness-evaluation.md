# Infrastructure.Seed Agent Effectiveness Evaluation

Document metadata:
- Version: 1.4.6
- Status: active
- Last updated: 2026-10-02
- Owner: Accounting CLI migration
- Scope: 評估 `Infrastructure.Seed` 與 contract-driven typed pipeline 對 agent 實作限制、缺陷提早暴露、review 效率的效益。
- Changelog:
  - 1.4.6 / 2026-10-02: Added SH01 PrivateCurrentExpenditure role, ToEven, repeated import and oracle precision evaluation.
  - 1.4.5 / 2026-10-02: Added SH01 PrivateAllIncomes role-boundary, user-approved ToEven correction and repeated-import/rollback evaluation.
  - 1.4.4 / 2026-10-02: Added SH01 RelatedRatio source-grain/Shape refactor evaluation with real repeated-import and rollback evidence; historical evaluations remain scoped to their original batches.
  - 1.4.3 / 2026-04-29: Added W1 `財2-2` tuition-fees-income direct Seed-stage convergence evaluation after adapter wrapper removal.
  - 1.4.2 / 2026-04-29: Added W1 `財2-1` cash-flow direct Seed-stage convergence evaluation after adapter wrapper removal.
  - 1.4.1 / 2026-04-29: Added legacy pipeline residue cleanup evaluation after direct Seed-stage convergence review.
  - 1.4.0 / 2026-04-29: Added direct Seed-stage convergence evaluation for removing local `IStage`.
  - 1.3.9 / 2026-04-28: Added shared W2/W3 web-address evaluation after the tenth Seed adapter migration and recorded local executor sunset cleanup.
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
- direct `[Stage].Execute()` 呼叫是否仍被擋下？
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

## 13. W2/W3 Web-Address Evaluation

Importer:
- Command: `web-address import`
- Source profiles: W2 `財1-4`, W3 `財2-4(0130已提供)`
- Target table: `ACCOUNTING_WEB_ADDRESS`
- Migration mode: Seed adapter mode with existing shared web-address stages as behavior source.
- Acceptance workbooks:
  - `/tmp/ipweb-web-address-seed-acceptance-0Fw6Jb/w2/公立學校-會計處-國立學校財務報表公告網址-財1-4-accounting-public-web-address-da54f1e5c7e2.normalized.xlsx`
  - `/tmp/ipweb-web-address-seed-acceptance-0Fw6Jb/w3/私立學校-會計處-私立學校財務報表公告網址-財2-4_0130已提供_-accounting-private-web-address-c1cb2d7b10e6.normalized.xlsx`

Pipeline shape result:
- effective: yes.
- observed benefit: Seed definition now owns the seven-stage order for the shared W2/W3 web-address importer, while both source variants still use one destination and one importer surface.
- observed defect: The adapter still repeats service registration and report-specific prepare/commit/project wrappers.
- required Seed/API/test change: No bottom-layer Seed API change from this batch. The next required change is direct Seed-stage convergence planning, not another adapter abstraction.

Typed boundary result:
- effective: yes.
- compile-time issue found: Adding the migrated importer inventory before implementation exposed the missing `WebAddressSeedPipeline`.
- runtime issue found: None after adapter wiring. The first verifier attempt failed only because Python did not receive the MSSQL password.
- type/model change needed: None; existing `WebAddressBusinessRulesResult`, shaped batch, write plan, commit result, and outcome types were sufficient.

Contract traceability result:
- effective: yes.
- contract clause: `accounting.web_address.import` 1.1.0 pipeline section.
- related test: `WebAddressImporterFunctionalTests.Importer_constructor_no_longer_exposes_legacy_pipeline_executor` and public stage trace/fail-stop assertions.
- related acceptance evidence: JSON import and MSSQL verifier completed for W2 46 rows and W3 104 rows.
- review finding: The three-role contract review confirmed W2 and W3 must stay one shared importer and target table. It also identified the sunset cleanup: remove the local executor and transition boundary test once the last importer migrates.

Shortcut prevention result:
- effective: partial.
- shortcut attempted or possible: Before implementation, `WebAddressImporter` could still appear behaviorally correct while retaining the local executor dependency.
- guard that caught it: Red-first boundary test rejected `TrackedPipelineExecutor` on `WebAddressImporter`; the transition architecture test rejected the missing `WebAddressSeedPipeline`.
- missing guard: Local `IStage` remains in adapter-mode stage classes. Removing that requires direct Seed-stage convergence and replacement tests, not another transition inventory test.

Error localization result:
- effective: partial.
- failing stage: Missing required school-code header fails after `ReadSource`; public trace projects only successful stages.
- public issue code: `MissingRequiredHeader`.
- skipped side-effect stage: `PrepareWrite` and `Commit`.
- trace improvement needed: Seed `NotRun` remains internal; do not expose it until CLI contract explicitly changes.

Acceptance strength result:
- effective: yes.
- JSON evidence: W2 success true, sourceRowCount 46, preparedRowCount 46, seven public traces, no DB side effects; W3 success true, sourceRowCount 104, preparedRowCount 104, seven public traces, no DB side effects.
- MSSQL evidence: W2 success true, committedRowCount 46; W3 success true, committedRowCount 104.
- verifier evidence: W2 success true, databaseRowCount 46, `actualSeqRptNowValue` 46, `RPT_SEQ` sum 1035; W3 success true, databaseRowCount 104, `actualSeqRptNowValue` 104, `RPT_SEQ` sum 5356.
- missing acceptance: None for this adapter batch; full `src/cli` suite passed after documentation closeout.

Seed API usability result:
- effective: partial.
- repeated adapter pattern: `AccountingSeedPipelineSupport` again avoided creating another report-specific context, stage adapter, and error mapper.
- difficult mapping: The final shared importer still repeats service registration and wrapper stages, but no correctness defect came from this repetition.
- proposed Seed improvement: Do not change `Infrastructure.Seed` API from adapter-mode evidence alone. Plan direct Seed-stage convergence and remove local `IStage` before proposing package changes.
- apply now or after more importers: After all active importers migrated, stop importer-by-importer adapter work and shift to cleanup gates.

Verdict:
- continue adapter mode: yes, for current production behavior.
- extract common abstraction now: no; the remaining work is direct Seed-stage convergence, not another adapter helper.
- propose Infrastructure.Seed change: not yet.
- contract/test changes before next importer: no remaining active importer. Before direct Seed-stage convergence, add replacement tests for Seed `NotRun`, fail-stop behavior, error mapping, and CLI trace projection.

## 14. Direct Seed-Stage Convergence Evaluation - Local IStage Removal

Scope:
- Removed local `IPWeb.AccountingImport.Contracts.Pipeline.IStage`.
- Kept report behavior classes as `[Stage]`-attributed sealed classes.
- Rebound analyzer direct-execution detection from `IStage` to `[Stage]`.

Pipeline shape result:
- effective: yes.
- observed benefit: Pipeline authority is no longer split between `Infrastructure.Seed.DataPipeline` and a repository-local stage interface.
- observed defect: Seed adapter wrapper classes still call report behavior classes through a helper; this is adapter-mode debt, not a local contract dependency.
- required Seed/API/test change: Add future tests for Seed `NotRun` visibility before changing public CLI trace projection.

Typed boundary result:
- effective: partial.
- compile-time issue found: Red-first analyzer tests exposed that `[Stage]` without `IStage` still failed `IPAC010` before the analyzer update.
- runtime issue found: None in targeted importer functional tests.
- type/model change needed: None for report DTOs or write plans.

Contract traceability result:
- effective: yes.
- contract clause: `accounting.cli_runtime.environment` 1.2.0 pipeline runtime section.
- related test: `StageAnalyzerTests.Stage_no_longer_requires_local_istage_contract` and `StageAnalyzerTests.Direct_stage_execute_call_reports_diagnostic`.
- related acceptance evidence: Targeted analyzer tests and selected importer functional tests passed.
- review finding: `尚需追蹤名單1` remains outside implementation; direct convergence is runtime-governance only.

Shortcut prevention result:
- effective: yes.
- shortcut attempted or possible: Removing `IStage` could have allowed ordinary direct calls to stage `Execute`.
- guard that caught it: Red-first analyzer test for direct `[Stage].Execute()` calls failed before implementation and passed after rebinding `IPAC013`.
- missing guard: Future direct Seed implementation should add stronger tests for Seed internal `NotRun` status and wrapper removal.

Error localization result:
- effective: partial.
- failing stage: Analyzer failure localizes to `IPAC010`/`IPAC013`.
- public issue code: Not applicable; this slice does not change CLI validation issue projection.
- skipped side-effect stage: Not applicable.
- trace improvement needed: Public CLI still projects only successful `StageTrace`; Seed internal status remains private.

Acceptance strength result:
- effective: partial.
- JSON evidence: Not rerun for every workbook in this slice because business behavior did not change.
- MSSQL evidence: Not rerun for every workbook in this slice because persistence behavior did not change.
- verifier evidence: Existing importer acceptance remains the evidence baseline.
- missing acceptance: None for this convergence slice; full `src/cli` suite passed after documentation closeout.

Seed API usability result:
- effective: partial.
- repeated adapter pattern: Service registration and wrapper stage duplication remain.
- difficult mapping: None introduced by removing local `IStage`.
- proposed Seed improvement: Do not change `Infrastructure.Seed` package until wrapper duplication and Seed `NotRun` projection are evaluated in the next cleanup slice.
- apply now or after more importers: Apply after full suite passes and docs are closed.

Verdict:
- continue adapter mode: yes.
- extract common abstraction now: not in this slice.
- propose Infrastructure.Seed change: not yet.
- contract/test changes before next cleanup: add replacement tests for wrapper reduction and Seed `NotRun`/fail-stop projection before removing adapter exceptions.

## 15. Legacy Pipeline Residue Cleanup Evaluation

Scope:
- Removed analyzer compatibility logic for the deleted local `IStage` contract.
- Removed the broad `Executor`/`PipelineExecutor` analyzer exception.
- Renamed Seed wrapper constructor parameters from legacy-stage terminology to stage behavior terminology.
- Replaced transition-only constructor tests that asserted the deleted local executor type name with Seed pipeline boundary architecture coverage.

Pipeline shape result:
- effective: yes.
- observed benefit: Active orchestration evidence now points to Seed pipeline boundaries instead of absence of the old local executor.
- observed defect: Seed adapter wrappers still repeat report-specific service registration and input wrapping.
- required Seed/API/test change: Seed `NotRun`/fail-stop projection tests remain the next prerequisite before reducing wrapper duplication.

Typed boundary result:
- effective: yes.
- compile-time issue found: A non-Seed executor sample would have bypassed `IPAC013` before the cleanup because the analyzer allowed generic executor type names.
- runtime issue found: None expected; business import behavior was not changed.
- type/model change needed: None.

Contract traceability result:
- effective: yes.
- contract clause: `accounting.cli_runtime.environment` 1.2.1 pipeline runtime section.
- related test: `StageAnalyzerTests.Non_seed_executor_cannot_call_stage_behavior_directly` and `AccountingSeedSupportBoundaryTests.Public_accounting_importers_delegate_to_seed_pipeline_boundary`.
- related acceptance evidence: Targeted analyzer and architecture tests must pass before full suite closeout.
- review finding: After this cleanup, remaining `legacy` wording in active source/tests belongs to ImportExcel parity, legacy university lookup, or historical business compatibility, not to the local pipeline runtime.

Shortcut prevention result:
- effective: yes.
- shortcut attempted or possible: Keeping constructor string tests could make the suite look migrated while still carrying transition-only test design.
- guard that caught it: Three-role review separated runtime removal from test residue and required a Seed-era positive boundary test.
- missing guard: Add package-level `NotRun` status assertions before replacing adapter wrappers.

Verdict:
- continue adapter mode: yes.
- extract common abstraction now: not yet.
- propose Infrastructure.Seed change: not from this cleanup alone.
- contract/test changes before next cleanup: preserve Seed pipeline boundary coverage and add fail-stop/`NotRun` tests before wrapper reduction.

## 16. Direct Seed-Stage Convergence Evaluation - Cash-Flows

Importer:
- Command: `cash-flows import`
- Source profile: W1 `財2-1`
- Target table: `ACCOUNTING_CASH_FLOWS_STATEMENT`
- Migration mode: direct Seed-stage convergence after adapter-mode acceptance.
- Acceptance workbook: Existing W1 `財2-1` normalized workbook evidence remains the data acceptance baseline; this slice changes orchestration binding only.

Pipeline shape result:
- effective: yes.
- observed benefit: `CashFlowsSeedPipeline` now binds the seven Seed stage roles directly to cash-flow report stage classes, so the report no longer needs `CashFlowsSeed*Stage` adapter wrappers.
- observed defect: The direct stages still need a public `AccountingSeedPipelineContext` because public stage constructors accept the context for Seed execution while preserving unit-test constructors.
- required Seed/API/test change: Add more direct-stage slices before proposing a package-level helper; one importer is enough to prove feasibility, not enough to change `Infrastructure.Seed`.

Typed boundary result:
- effective: yes.
- compile-time issue found: Direct Seed interfaces require explicit implementation of `Infrastructure.Contract.Pipeline.IStage<,>`, not only the role-specific `Infrastructure.Seed.DataPipeline` interface names.
- runtime issue found: None in targeted cash-flow functional and unit tests.
- type/model change needed: No DTO, write-plan, or persistence model changes.

Contract traceability result:
- effective: yes.
- contract clause: `accounting.cash_flows_statement.import` 3.4.0 direct Seed-stage convergence.
- related test: `AccountingSeedSupportBoundaryTests.Direct_seed_importers_do_not_keep_adapter_stage_wrappers`.
- related acceptance evidence: Existing cash-flow JSON/MSSQL/verifier acceptance remains valid because source interpretation, write plan, target table, and persistence port did not change.
- review finding: Global analyzer adapter exception must remain until the remaining nine report wrappers are converted.

Shortcut prevention result:
- effective: yes.
- shortcut attempted or possible: Removing wrapper classes could have reintroduced ordinary direct calls to public stage `Execute` methods from importer code.
- guard that caught it: `IPAC013` remains active, and the cash-flow direct implementation routes Seed execution through explicit stage interface implementations.
- missing guard: Add a broader architecture test later to verify direct-stage importers do not use `AccountingSeedStageAdapter`.

Error localization result:
- effective: partial.
- failing stage: Red-first architecture failure localized to the `CashFlowsSeed*Stage` wrapper list.
- public issue code: Existing cash-flow validation issue codes remain unchanged.
- skipped side-effect stage: Existing missing-header functional coverage still proves no write-stage projection.
- trace improvement needed: Seed internal `NotRun` status remains internal; public `StageTrace` is still the compatibility projection.

Acceptance strength result:
- effective: partial.
- JSON evidence: Existing W1 `財2-1` JSON acceptance remains the baseline.
- MSSQL evidence: Existing W1 `財2-1` MSSQL acceptance remains the baseline.
- verifier evidence: Existing source-to-database verifier evidence remains the baseline.
- missing acceptance: None after the full `src/cli` suite passed; no new real workbook run is required for this runtime-only direct-stage slice.

Seed API usability result:
- effective: partial.
- repeated adapter pattern: Removed for cash-flow only; nine adapter-mode importers still use wrappers.
- difficult mapping: `ProjectResultStage` needed a private projection helper so explicit Seed interface execution would not look like a forbidden direct call to public stage `Execute`.
- proposed Seed improvement: No package change yet. Track whether multiple direct-stage conversions repeat the same context and projection helper pattern.
- apply now or after more importers: After at least two direct-stage slices show the same friction.

Verdict:
- continue adapter mode: yes, for the remaining nine importers.
- extract common abstraction now: no; keep the direct-stage pattern visible through one more importer first.
- propose Infrastructure.Seed change: not yet.
- contract/test changes before next importer: require red-first wrapper-removal coverage, targeted functional/unit tests, and a three-round contract plus QA review gate.

## 17. Direct Seed-Stage Convergence Evaluation - Tuitions-Fees-Income

Importer:
- Command: `tuitions-fees-income import`
- Source profile: W1 `財2-2`
- Target table: `ACCOUNTING_TUITIONS_FEES_INCOME`
- Migration mode: direct Seed-stage convergence after adapter-mode acceptance.
- Acceptance workbook: Existing W1 `財2-2` normalized workbook evidence remains the data acceptance baseline; this slice changes orchestration binding only.

Pipeline shape result:
- effective: yes.
- observed benefit: `TuitionsFeesIncomeSeedPipeline` now binds the seven Seed stage roles directly to tuition-fees-income report stage classes, so the report no longer needs `TuitionsFeesIncomeSeed*Stage` adapter wrappers.
- observed defect: The same context-in-constructor pattern from cash-flow repeated, confirming this is a direct-stage implementation concern rather than a cash-flow-only detail.
- required Seed/API/test change: Track one more direct-stage importer before extracting a package or local helper for context injection.

Typed boundary result:
- effective: yes.
- compile-time issue found: Direct Seed interfaces again require explicit implementation of `Infrastructure.Contract.Pipeline.IStage<,>` for the Seed executor.
- runtime issue found: None in targeted tuition-fees-income functional tests.
- type/model change needed: No DTO, write-plan, percent parsing, or persistence model changes.

Contract traceability result:
- effective: yes.
- contract clause: `accounting.tuitions_fees_income.import` 1.2.0 direct Seed-stage convergence.
- related test: `AccountingSeedSupportBoundaryTests.Direct_seed_importers_do_not_keep_adapter_stage_wrappers`.
- related acceptance evidence: Existing tuition-fees-income JSON/MSSQL/verifier acceptance remains valid because source interpretation, write plan, target table, and persistence port did not change.
- review finding: Global analyzer adapter exception must remain until the remaining eight report wrappers are converted.

Shortcut prevention result:
- effective: yes.
- shortcut attempted or possible: Removing wrapper classes could have made importer code call public stage `Execute` methods directly.
- guard that caught it: `IPAC013` remains active, and the direct implementation routes Seed execution through explicit stage interface implementations.
- missing guard: Add a direct-stage architecture guard later to verify direct-stage importers do not use `AccountingSeedStageAdapter`.

Error localization result:
- effective: partial.
- failing stage: Red-first architecture failure localized to the `TuitionsFeesIncomeSeed*Stage` wrapper list.
- public issue code: Existing tuition-fees-income validation issue codes remain unchanged.
- skipped side-effect stage: Existing missing-`總收入` functional coverage still proves no write-stage projection.
- trace improvement needed: Seed internal `NotRun` status remains internal; public `StageTrace` is still the compatibility projection.

Acceptance strength result:
- effective: partial.
- JSON evidence: Existing W1 `財2-2` JSON acceptance remains the baseline.
- MSSQL evidence: Existing W1 `財2-2` MSSQL acceptance remains the baseline.
- verifier evidence: Existing source-to-database verifier evidence remains the baseline.
- missing acceptance: None after the full `src/cli` suite passed; no new real workbook run is required for this runtime-only direct-stage slice.

Seed API usability result:
- effective: partial.
- repeated adapter pattern: Removed for cash-flow and tuition-fees-income; eight adapter-mode importers still use wrappers.
- difficult mapping: `ProjectResultStage` again needed a private projection helper so explicit Seed interface execution would not look like a forbidden direct call to public stage `Execute`.
- proposed Seed improvement: If the next direct-stage importer repeats the same context and projection helper pattern, consider a local direct-stage helper before proposing an `Infrastructure.Seed` package change.
- apply now or after more importers: After one more direct-stage slice.

Verdict:
- continue adapter mode: yes, for the remaining eight importers.
- extract common abstraction now: not yet; one more direct-stage slice should confirm whether the helper shape is stable.
- propose Infrastructure.Seed change: not yet.
- contract/test changes before next importer: require red-first wrapper-removal coverage, targeted functional/unit tests, and a three-round contract plus QA review gate.

## 18. Required Evaluation Record For Next Importer Or Direct Seed Conversion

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

## 19. Decision Rules

- One importer finding may update tests or contract wording, but should not force a bottom-layer abstraction by itself.
- Two repeated findings across different importers justify shared adapter helper design.
- Three repeated findings justify proposing `Infrastructure.Seed` API change or typed pipeline contract change.
- A correctness defect that causes side effects in the wrong stage must block the current importer immediately.
- A weak-test finding must update the test plan before the next importer starts.

## 20. SH01 RelatedRatio Role Refactor — 2026-10-02

範圍：`related-ratio import`／115來源財1-5／ACCOUNTING_RELATED_RATIO；既有direct Seed stages的職責重整，不是再次adapter遷移。基線a01e3800a；import及persistence contract 2.0.0。第5節2026-04的判定只對當時批次有效，不能作為本次職責或重複匯入正確性的證明。

### Pipeline shape

Partial。七階段definition穩定約束順序，卻未阻止Rules擁有4N展開、Shape只是包裝。此次fresh Roslyn＋契約對照抓出具體constructor位置；4target constructors移至Shape後，7 bindings及executor definition不变。不以類別名稱或存在七階段宣稱完整符合。

### Typed boundary

Effective for this slice。新增具名`RelatedRatioBusinessRow`使Rules保持N粒度，Shape才產出4N target rows；不重用raw DTO／persistence model。先編譯成功的red證明舊Rules粒度不符，並非用編譯錯誤冒充red。唯讀init-only由source review確認，型別本身仍不能替代角色語意審查。

### Contract traceability

Effective。import 2.0的role_boundaries／trace對應T01–T08；persistence 2.0的非零配號及materialization對應T09–T14。契約三輪先於red，架構review先於fullgreen。PO-perspective為agent代理觀點，不宣稱真人PO簽核；SQL配號與public trace為明示差異，不假稱全部相容。

### Shortcut prevention

Partial。沿用Seed入口、QueryService及persistence boundary，未新增executor或lookup旁路；SQL私有ReportSequence只負責核准的adapter映射。現有analyzer加上scoped Roslyn與獨立source review補足，未證明全域所有helper/delegate路徑均受控；HP01仍另審。

### Error localization and fail-stop

Effective for tested boundaries。T04–T08確認必要值、lookup、year與百分比解析優先序；首exception的全部Issues依來源序保留，後列錯誤阻止整批Commit。公開trace只含完成階段的限制維持，不新增Seed NotRun投影。SQLmaterialization及PK例外另用完整資料＋SEQ回滾驗證，而非只看summary失敗。

### Acceptance strength

Effective。真實來源46列→184列，連續兩輪→368列，12欄逐值、RPT_SEQ／百分比加總與SEQ終值全符，TRX_DATE另驗格式；JSON僅排除指定artifactPath即全同。Before重播抓出既有第二輪PK碰撞；QA抓出正式verifier非零起點未同步（不能只在replay補值），Python兩個red後修正非零配號及五位decimal投影。Schema metadata與model/DataTable對照完成；兩個真實SQL rollback均非skip。這些是本次新證據，不能沿用metadata-only免重播。

### Seed API and usability

本次不改Seed API／package、不增加共用adapter。既有typed interfaces已可表達來源粒度與Shape；先於後續2–3個importer再次確認是否有重複缺口，再判斷是否需要底層調整。共用allocator既有Int32容量風險另列audit-board，由shared_cli_infrastructure_maintainer建立獨立contract及真實SQL邊界red後處理，不以本次fake-key上界案例宣稱解決。

證據：[RelatedRatio驗收](../accounting/stage-role-refactor-2026-10-02/related-ratio/acceptance.md)、[架構](../accounting/stage-role-refactor-2026-10-02/related-ratio/architecture.md)。其他SH01四importer與HP01／QL01／MT01／DOC01未完成。

## 21. SH01 PrivateAllIncomes Role Refactor — 2026-10-02

範圍：`private-all-incomes import`／115來源財2-6／ACCOUNTING_PRIVATE_ALL_INCOMES。基線00306cdca，import及persistence contract 2.0.0。第12節只代表2026-04 adapter批次，不能證明本次Rules／Shape職責、重複匯入或所有rounding與legacy一致。

### Pipeline shape

Partial。Seed固定七階段順序，但不能單靠binding阻止Rules提早8N展開。Fresh Roslyn與角色契約審查確認before loop一target callsite移成Shape八callsite；七binding及executor definition不變。真實trace由Rules102→816改為102→102，Shape102→816。

### Typed boundary

Effective for this slice。新增BusinessRow含16具名decimal，Rules保留来源grain、Shape擁有八類映射。P01 compiled red證明舊粒度錯誤，P02完整值核對阻止換欄／換序與重算TOTAL。無新增共享context或泛型入口，不能只以record名稱代替角色審查。

### Contract traceability

Effective。P01–P07對應role／錯誤順序，P08–P14對應配號／schema／transaction／oracle，P15對應legacy midpoint。Round1發現CLI AwayFromZero無明示核准依據，先暫停並取得使用者同意恢復ToEven，再完成Round2/3、compiled red與fill。原oracle ToEven保留，沒有修改oracle來掩蓋差異。Agent PO-perspective不等同真人PO簽核。

### Shortcut prevention

Partial。維持Seed、University QueryService及Commit port，Shape不lookup／parse／round。刪掉無caller的stage expansion spec及rawswitch；保留有caller的report parser，只修核准rounding。私有SQLkey helper負責adapter投影，不形成替代pipeline。Roslyn及source review屬scoped證據，不宣稱全域helper都已治理；HP01另審。

### Error localization and fail-stop

Effective for tested boundaries。全required優先、lookup早於year、每組amount早於percent且先於後組、跨列issues保序由P04–P07控制；合法前列不能因後列失敗而部分提交。SQL late materialization與PKcollision用真實transaction驗證全部row與SEQ共同回滾。公開trace仍只顯示成功階段，不擴張NotRun契約。

### Acceptance strength

Effective。直接normalized workbook-to-DB：102→816，連續兩輪1632列／SEQ1632，14欄及三項總和一致、TRX_DATE格式與schema另核。Before第二轮collision提供實際根因證據；Python red抓出oracle非零offset及NT四位投影問題。真實corpus JSON全同，但不能證明未出現的midpoint；正負1.225／1.235另外測，金額五位保留另測。兩項本批SQL rollback未skip。Target schema是documented ERD，references為既有snapshot，不冒稱本次live正式庫擷取。

### Seed API and usability

現有typed interfaces足以表達N→8N，無須改Seed API／package。兩個SH01案例均出現SQL batch-local PK及DataTable約束缺口，但屬persistence技術邊界，不能據此推導新增Seed abstraction。Sharedallocator unchecked Int32容量仍由shared_cli_infrastructure_maintainer另以獨立contract及真實SQL red處理；本批fakekey上界不代表allocator已修。

證據：[PrivateAllIncomes驗收](../accounting/stage-role-refactor-2026-10-02/private-all-incomes/acceptance.md)、[架構](../accounting/stage-role-refactor-2026-10-02/private-all-incomes/architecture.md)。接續PrivateCurrentExpenditure仍須完整SOP；SH01其餘三張及HP01／QL01／MT01／DOC01未完成。跨slice注意：TOTAL是否驗證用取決於legacy用途，不能套用別張規則刪除；rounding差異先取得裁決，不以真實corpus恰無midpoint當成等價證明。


## 22. SH01 PrivateCurrentExpenditure Role Refactor — 2026-10-02

範圍：財2-7，基線48ff43153，import／persistence2.0。先前三輪契約 review 後 compiled red，fresh Roslyn／獨立架構 PASS 後才完整 green。

- Pipeline shape：partial。Seed 固定七 binding，但原 Rules 仍展開10N；本張將十類 constructor 移到 Shape，Rules102→102、Shape102→1020。型別／接線存在不能取代角色行為審查。
- Typed boundary：本張有效。二十具名 decimal business record 隔離 raw／target；兩校全欄測試與 TOTAL 非 detail sum fixture 保護配對和順序，沒有新增 shared context。
- Contract traceability：本張有效。C01–C07 角色與錯誤序、C08–C14 配號／schema／交易／oracle、C15 正負中點。使用者本張核准 ToEven，未外推財2-6 授權，也不將本次核准延伸財2-8。Agent PO-perspective 不等於真人全面簽核。
- Shortcut prevention：partial。沿既有 Seed、readonly QueryService、Commit port；私有 adapter 配號 helper 沒有開替代 pipeline。Roslyn scoped 證據不能代替全域 HP01 helper 審查。
- Error localization／fail-stop：本張受測邊界有效。整列 required、lookup、year、交錯 amount／percent 與跨列 issues 保持；後列錯誤零 persistence。真實 late materialization／PK collision 全部 rows 與 SEQ 回滾。public trace 仍只顯示成功 stages。
- Acceptance strength：本張有效。before 第二輪碰撞，after 兩輪2040列／SEQ2040，十四欄／三 sums／schema／日期／JSON 均符。QA 發現 C14 只有 SQL 字串 guard，補 XLSX 1.23456 經 database-row reader／compare 的等值與1.23455差值案例；真實整數 corpus 不能證明第五位精度。正負 midpoint 亦另測。
- Seed API usability：本張不須變更 Seed API；第三個 SH01 slice 重複的 PK／schema 缺口屬 persistence 層，不推導新 Seed abstraction。Shared allocator 容量仍另批 contract／真實 SQL 邊界 red，本批 fake-key 只驗 adapter。

證據：[驗收](../accounting/stage-role-refactor-2026-10-02/private-current-expenditure/acceptance.md)、[架構](../accounting/stage-role-refactor-2026-10-02/private-current-expenditure/architecture.md)。本次再核 SOP 五項 guardrail 無新增適用類型；精度注意事項：corpus 若均整數，須補可觀察第五位正反 oracle 案例，僅 SQL 字串斷言不足。後續 PrivateCapitalExpenditure 與 FinancialSituation 仍需各自完整 SOP；HP01／QL01／MT01／DOC01 未完成。
