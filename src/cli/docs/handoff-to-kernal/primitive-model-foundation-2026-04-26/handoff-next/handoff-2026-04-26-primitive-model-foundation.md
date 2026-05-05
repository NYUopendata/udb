# Handoff — Primitive Model Foundation (2026-04-26)

**交接給**：`kernal` 基礎建設專案 / 下一位 Agent  
**前置工作**：見 `../worklog/worklog-2026-04-26-primitive-model-foundation.md`  
**主文件**：`../context/primitive-model-contract-driven-foundation-2026-04-26.md`

---

## 當前狀態一覽

| 區塊 | 狀態 |
|------|------|
| primitive model 術語定調 | ✅ 完成 |
| contract-driven 主體定調 | ✅ 完成 |
| Roslyn attribute 草案 | ✅ 完成 |
| 底層 interface 草案 | ✅ 完成 |
| analyzer 規則分層 | ✅ 完成 |
| 實作範例 | ✅ 完成 |
| `kernal` repo 實際落檔 | ❌ 待搬移 |
| `kernal` analyzer / contract code 實作 | ❌ 未開始 |

---

## 下一步優先順序

### 🔴 Priority 1 — 在 `kernal` 先建立 governance surface

先做最小可行結構，不要一開始就改所有 contract：

1. 新增 governance attributes：
   - `PrimitiveModelAttribute`
   - `PrimitiveCanonicalFactoryAttribute`
   - `PrimitiveRawBoundaryAttribute`
   - `PrimitiveUnwrapBoundaryAttribute`
2. 新增：
   - `IPrimitiveValue<TRaw>`
   - `IPrimitiveFactory<TPrimitive, TRaw>`
   - `PrimitiveResult<T>`
   - `PrimitiveError`

**先做 structure，不先做大規模 adoption。**

---

### 🔴 Priority 2 — 新增第一批 analyzer

先只做高可行規則：

- `PM1001` primitive 必須是 `sealed record class`
- `PM1002` 不可有 public constructor
- `PM1003` 不可有 public mutable member
- `PM1102` 必須且只能有一個 canonical factory
- `PM1103` canonical factory 必須是 `public static`

**不要第一輪就做 `PM1201` 全域禁裸 string。**
先把 shape / factory 打穩，避免規則一次過重。

---

### 🟡 Priority 3 — 做單一 primitive 試點

建議第一批只做兩個：

1. `UniversityKey`
2. `AuditTimestamp`

原因：

- 都是高價值、跨模組重用
- 都足以驗證 factory 與 boundary 模型
- 不會把第一輪設計複雜度拉太高

---

### 🟡 Priority 4 — 再做 boundary 規則

等第一批 primitive 跑通後，再加：

- `PM1202` `.Value` 只能在 unwrap boundary 使用
- `PM1203` raw input 只應在 raw boundary 進入

這一層需要配合實際 primitive 試點，不建議先空做。

---

### 🟡 Priority 5 — 最後才處理 normalization 偵測

`PM130x` 是有價值的，但實作成本與誤判風險較高。  
建議先從幾個明顯 anti-pattern 開始：

- `Substring`
- 補長度
- 硬截長度
- `PadLeft` 偽裝合法值

---

## 驗收條件

### Phase A：治理骨架

- `kernal` 有 primitive governance attributes
- `kernal` 有 primitive base result / interface
- analyzer tests 能驗到 `PM100x`、`PM110x`

### Phase B：試點 primitive

- `UniversityKey` 與 `AuditTimestamp` 有正式實作
- 只能經由 canonical factory 建立
- 有成功 / 失敗測試

### Phase C：邊界治理

- 至少一個 unwrap boundary 實例
- analyzer 能抓到 boundary 外 `.Value`

---

## 風險

### 1. 一次做太大

若第一輪就強制所有 `Row` / `WritePlanRow` 禁裸 `string`，會造成：

- adoption 阻力過高
- analyzer 噪音太大
- 討論從 primitive governance 變成全面重構

### 2. 只做 wrapper，不做治理

若只有 class 包一層 `string`，但：

- public ctor 還在
- `.Value` 到處可拆
- 沒有 canonical factory
- 沒有 analyzer

那 primitive model 只會退化成命名較長的 wrapper。

### 3. 把 schema 細節塞回型別名稱

像把 `varchar(19)`、`12-char key` 直接寫進型別名，會讓型別語意被 storage 汙染。  
應改由 contract / schema test 表達。

---

## 建議一句話

**先把 primitive model 當成 `contract-driven infrastructure governance` 建起來，再談大規模業務 adoption；不要反過來。**
