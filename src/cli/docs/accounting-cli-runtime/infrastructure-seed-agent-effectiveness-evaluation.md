# Infrastructure.Seed Agent Effectiveness Evaluation

Document metadata:
- Version: 1.0.0
- Status: active
- Last updated: 2026-04-28
- Owner: Accounting CLI migration
- Scope: 評估 `Infrastructure.Seed` 與 contract-driven typed pipeline 對 agent 實作限制、缺陷提早暴露、review 效率的效益。
- Changelog:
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

## 5. Required Evaluation Record For Next Importer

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

## 6. Decision Rules

- One importer finding may update tests or contract wording, but should not force a bottom-layer abstraction by itself.
- Two repeated findings across different importers justify shared adapter helper design.
- Three repeated findings justify proposing `Infrastructure.Seed` API change or typed pipeline contract change.
- A correctness defect that causes side effects in the wrong stage must block the current importer immediately.
- A weak-test finding must update the test plan before the next importer starts.
