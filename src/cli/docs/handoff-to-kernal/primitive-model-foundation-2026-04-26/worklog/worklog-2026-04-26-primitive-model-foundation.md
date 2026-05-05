# Worklog — Primitive Model Foundation (2026-04-26)

**Session**：primitive model / Roslyn 邊界治理整理  
**Agent**：Codex (GPT-5)  
**來源工作區**：`IP_Web.Git/src/cli`

---

## 本輪工作性質

本輪為 **跨 repo 基礎建設交接整理**。  
目標不是直接在 `IP_Web.Git` 落 code，而是把本輪對 primitive model 的討論整理成可移交給 `kernal` 的基礎設計文件。

---

## 本輪主要決策

### 1. 術語定調

- 主體術語採用 `primitive model`
- 不預設使用 DDD 詞彙作為主敘事
- 外部 `domain primitive` / `value object` 僅作概念對照

### 2. 方法論定調

- 主體仍為 `contract-driven`
- primitive model 的治理責任落在：
  - contract
  - canonical factory
  - analyzer
  - boundary governance

### 3. 設計原則

- 不允許已知語意值以裸 language primitive 偷渡進 business contract
- 不允許 factory 外的 silent normalize
- raw input 與 unwrap 必須落在明確邊界
- storage constraint 不進型別名稱

### 4. Roslyn 設計方向

新增：

- `[PrimitiveModel]`
- `[PrimitiveCanonicalFactory]`
- `[PrimitiveRawBoundary]`
- `[PrimitiveUnwrapBoundary]`

規則分層：

- `PM100x` shape
- `PM110x` construction
- `PM120x` boundary
- `PM130x` normalization

---

## 本輪產出

### staging 資料夾

- `src/cli/docs/handoff-to-kernal/primitive-model-foundation-2026-04-26/`

### 文件

- `README.md`
- `context/primitive-model-contract-driven-foundation-2026-04-26.md`
- `worklog/worklog-2026-04-26-primitive-model-foundation.md`
- `handoff-next/handoff-2026-04-26-primitive-model-foundation.md`

---

## 本輪確認到的現況

### 現有 analyzer 能力

`src/cli` 已有 analyzer 基礎：

- `ContractShapeAnalyzer`
- `StageShapeAnalyzer`
- `StageExecutionAnalyzer`

因此 primitive model 治理不是從零開始，而是在既有 analyzer 軌道上擴充。

### 現有 business contract 問題

`Row` / `WritePlanRow` / persistence model 內仍存在大量裸 `string` 語意欄位，例如：

- `DataSource`
- `UniversityKey`
- `TransactionUserKey`
- `TRX_DATE`

這代表 immutable contract 已建立，但 primitive semantic governance 尚未建立。

---

## 判定應由 `kernal` 承接的理由

- primitive model 不是單一報表需求
- 它影響 contract authoring、analyzer authoring、boundary policy 與測試策略
- 若留在單一業務 repo 內先行各自演化，最後容易產生多套不相容 wrapper

---

## 本輪未做事項

- 未在 `IP_Web.Git` 直接修改 runtime / contract / analyzer code
- 未新增 primitive model 實作到 production project
- 未在 `kernal` repo 內直接落檔

原因：

- 這輪目標是先完成交接包與責任界線整理
- `kernal` 不在本次可寫 sandbox 根目錄內，直接搬移需另處理
