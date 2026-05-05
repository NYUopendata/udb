# Primitive Model — Contract-Driven Foundation Proposal

**文件定位**：這份文件是給 `kernal` 基礎建設專案的正式技術報告。  
**用途**：定義 primitive model 的術語、治理目標、Roslyn 規則、底層 interface 與可行的落地順序。  
**主體方法論**：`contract-driven`。  
**非目標**：不把 DDD 架構詞當作母體敘事；外部的 `domain primitive` / `value object` 僅作為相近概念參照。

---

## 一句話結論

**primitive model 應被定義為：由 contract 宣告語意與不變量、由 canonical factory 保證建立合法性、由 analyzer 限制 raw/unwrap 邊界的最小語意組件。**

---

## 問題背景

目前 `IP_Web.Git/src/cli` 已有：

- contract shape analyzer
- stage shape / execution analyzer
- 大量 immutable `DataContract`

但實務上仍存在一個核心缺口：

- 已知語意值仍可用裸 `string` 在 business contract 中流動
- 這些值的合法性沒有集中在單一建立入口
- raw input 與 `.Value` 解包邊界未被機器限制
- normalization 規則可散落在 parser、mapper、persistence
- 測試可能只驗 row value，看不到 schema / type / boundary 漂移

`TRX_DATE` 類問題已證明：只有 immutable record 與欄位名稱一致，仍不足以防止語意值治理失敗。

---

## 術語定義

### Primitive Model

本提案中的 `primitive model` 定義為：

- 一個最小語意組件
- 沒有獨立 identity
- immutable
- 不允許無效值存在
- 必須經過 canonical factory 才能建立
- raw input 與 unwrap 都必須受邊界治理

### Canonical Factory

primitive model 的唯一正式建立入口。  
它負責：

- 驗證不變量
- 套用允許的 normalization policy
- 回傳成功值或結構化錯誤

### Raw Boundary

允許接觸外部原始值的入口邊界，例如：

- parser
- deserializer
- Excel / SQL row reader

### Unwrap Boundary

允許把 primitive model 解包成底層 raw 值的出口邊界，例如：

- DataTable builder
- SQL parameter mapper
- serializer adapter

---

## 設計目標

- 保證 primitive model 不能以裸 language primitive 在 business contract 中偷渡
- 保證 primitive model 只能經過 canonical factory 建立
- 保證 raw input 與 `.Value` 解包只發生在明確邊界
- 保證 normalization 規則集中、可測、可審核
- 不把 storage constraint 直接塞進型別名稱

---

## 設計原則

### 1. 型別名稱只表達語意

不要把 `varchar(12)`、`varchar(19)` 這類 storage 細節塞進 primitive model 名稱。  

正確做法：

- `UniversityKey`
- `AuditTimestamp`
- `DataSourceCode`

長度、格式、nullable、SQL type 應由：

- canonical factory policy
- schema contract
- schema test

負責。

### 2. 無效值不可存在

primitive model 不應允許：

- 先建立物件，再呼叫 `Validate()`
- 先 `new`，後補錯誤
- 半初始化實例與外掛 error 並存

### 3. 禁止 silent normalize

禁止在 factory 外做這類修值：

- `Substring(...)`
- 補長度
- 硬截長度
- `PadLeft(...)` 偽裝合法 key
- 將不合法字串自動壓成看似合法格式

若有 normalization，必須：

- 發生在 canonical factory
- 文件化
- 可測

### 4. 邊界要可觀測

raw input 與 unwrap 不應是慣例，而應是明確受治理的邊界。

---

## 建議新增 Attribute

```csharp
namespace IPWeb.AccountingImport.Contracts.Governance;

[AttributeUsage(AttributeTargets.Class)]
public sealed class PrimitiveModelAttribute(string id) : Attribute
{
    public string Id { get; } = id;
}

[AttributeUsage(AttributeTargets.Method)]
public sealed class PrimitiveCanonicalFactoryAttribute : Attribute
{
}

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public sealed class PrimitiveRawBoundaryAttribute(string? reason = null) : Attribute
{
    public string? Reason { get; } = reason;
}

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public sealed class PrimitiveUnwrapBoundaryAttribute(string? reason = null) : Attribute
{
    public string? Reason { get; } = reason;
}
```

### 設計理由

- `[PrimitiveModel]`
  - 標記受治理的 primitive model 本體
- `[PrimitiveCanonicalFactory]`
  - 避免 analyzer 猜哪個 `Create/Parse/TryCreate` 才是唯一正式入口
- `[PrimitiveRawBoundary]`
  - 讓 analyzer 知道哪裡可以接 raw string / int / decimal
- `[PrimitiveUnwrapBoundary]`
  - 讓 analyzer 知道哪裡可以合法存取 `.Value`

---

## 建議底層 Interface

```csharp
public interface IPrimitiveValue<TRaw>
{
    TRaw Value { get; }
}

public interface IPrimitiveFactory<TPrimitive, TRaw>
    where TPrimitive : class, IPrimitiveValue<TRaw>
{
    static abstract PrimitiveResult<TPrimitive> Create(TRaw raw);
}

public interface IPrimitiveError
{
    string Code { get; }
    string Message { get; }
}
```

搭配：

```csharp
public sealed record PrimitiveError(string Code, string Message) : IPrimitiveError;

public sealed record PrimitiveResult<T>(
    T? Value,
    IReadOnlyList<IPrimitiveError> Errors)
    where T : class
{
    public bool IsSuccess => Errors.Count == 0;

    public static PrimitiveResult<T> Success(T value)
        => new(value, Array.Empty<IPrimitiveError>());

    public static PrimitiveResult<T> Failure(params IPrimitiveError[] errors)
        => new(null, errors);
}
```

### 設計理由

- `IPrimitiveValue<TRaw>`
  - 只描述「這是一個有 raw representation 的 primitive」
- `IPrimitiveFactory<TPrimitive, TRaw>`
  - 只描述「這個 primitive 的正式建立入口」
- 不採用 instance self-check interface
  - 因為那代表無效值可先存在，與本提案衝突
- 不在 v1 強制導入大型函數式依賴
  - `Option` 適合 absence，不適合 validation failure

---

## Roslyn 規則分層

建議新增獨立 diagnostics，不與現有 `IPAC001/002/010/011/012/013` 混用。

### PM100x Shape

- `PM1001`
  - `[PrimitiveModel]` 必須是 `sealed record class`
- `PM1002`
  - `[PrimitiveModel]` 不可有 public constructor
- `PM1003`
  - `[PrimitiveModel]` 不可有 public setter / init setter
- `PM1004`
  - `[PrimitiveModel]` 不可繼承另一個 `[PrimitiveModel]`

### PM110x Construction

- `PM1101`
  - `[PrimitiveModel]` 必須實作 `IPrimitiveValue<TRaw>`
- `PM1102`
  - `[PrimitiveModel]` 必須且只能有一個 `[PrimitiveCanonicalFactory]`
- `PM1103`
  - canonical factory 必須是 `public static`
- `PM1104`
  - canonical factory 回傳型別必須是 `PrimitiveResult<TPrimitive>`
- `PM1105`
  - primitive 本體外不可有 bypass 建構路徑

### PM120x Boundary

- `PM1201`
  - business contract 不得用裸 `string/int/decimal/...` 承載已知 primitive 語意欄位
- `PM1202`
  - `.Value` 只能出現在 `[PrimitiveUnwrapBoundary]`
- `PM1203`
  - raw primitive input 只應在 `[PrimitiveRawBoundary]` 進入
- `PM1204`
  - boundary 外禁止把 primitive 退化回 raw primitive 再傳遞

### PM130x Normalization

- `PM1301`
  - 禁止在 factory 外做 silent normalize
- `PM1302`
  - 禁止截長度、補長度、`PadLeft`、偽裝合法格式
- `PM1303`
  - 若需 normalization，只能在 canonical factory 內，且必須可測

---

## 可行性評估

### 高可行

- shape 檢查
- public ctor / mutable member 禁止
- canonical factory existence
- `.Value` 解包位置檢查

### 中可行

- `PM1201`
  - analyzer 需要知道哪些欄位屬於 primitive 候選
  - v1 可先用 naming registry 或顯式 member annotation
- `PM1301~1303`
  - 可抓明顯模式，但不能完全理解所有語意修值

### 低可行

- reflection
- dynamic
- serializer framework 繞過 private ctor
- `null!` 的所有 runtime 變形

這些問題不能只靠 Roslyn，仍需：

- private ctor
- custom converter
- runtime tests
- schema tests

---

## 實作範例

以下示範 `UniversityKey`：

```csharp
using System.Text.RegularExpressions;
using IPWeb.AccountingImport.Contracts.Governance;

namespace IPWeb.AccountingImport.Contracts.Primitives;

[PrimitiveModel("primitive.university_key")]
public sealed record class UniversityKey :
    IPrimitiveValue<string>,
    IPrimitiveFactory<UniversityKey, string>
{
    private static readonly Regex Pattern =
        new("^[A-Z0-9\\-]{1,12}$", RegexOptions.Compiled);

    public string Value { get; }

    private UniversityKey(string value)
    {
        Value = value;
    }

    [PrimitiveCanonicalFactory]
    public static PrimitiveResult<UniversityKey> Create(string raw)
    {
        if (string.IsNullOrWhiteSpace(raw))
        {
            return PrimitiveResult<UniversityKey>.Failure(
                new PrimitiveError("UniversityKey.Empty", "UniversityKey 不可為空白。"));
        }

        if (!Pattern.IsMatch(raw))
        {
            return PrimitiveResult<UniversityKey>.Failure(
                new PrimitiveError("UniversityKey.InvalidFormat", "UniversityKey 格式不合法。"));
        }

        return PrimitiveResult<UniversityKey>.Success(new UniversityKey(raw));
    }

    public override string ToString() => Value;
}
```

### Raw boundary 範例

```csharp
[PrimitiveRawBoundary("Excel row parsing")]
internal static class UniversityKeyParser
{
    public static PrimitiveResult<UniversityKey> Parse(string rawUniversityKey)
        => UniversityKey.Create(rawUniversityKey);
}
```

### Unwrap boundary 範例

```csharp
[PrimitiveUnwrapBoundary("DataTable materialization")]
internal static class BalanceOfPaymentsDataModelMapper
{
    public static BalanceOfPaymentsDataModel Map(
        BalancePaymentsKey key,
        UniversityKey universityKey,
        DataSourceCode dataSource,
        AuditTimestamp trxDate,
        decimal income,
        decimal expenditure,
        decimal surplus,
        decimal accumulated)
        => new(
            RPT_SEQ: 0,
            BALANCE_PAYMENTS_KEY: key.Value,
            BALANCE_PAYMENTS_SERIAL_KEY: 1,
            YEAR: 114,
            DATA_SOURCE: dataSource.Value,
            UNIVERSITY_KEY: universityKey.Value,
            INCOME: income,
            EXPENDITURE: expenditure,
            SURPLUS_OR_DEFICIT: surplus,
            HAVE_DATA: "Y",
            ACTIVE: "T",
            TRX_DATE: trxDate.Value,
            TRX_USER_KEY: "Robot",
            TRX_USER_SERIAL_KEY: 1,
            ACCUMULATED_PROFIT_AND_LOSS: accumulated);
}
```

---

## 對現有 `src/cli` 的建議試點

第一批 primitive model 建議只挑兩個：

1. `UniversityKey`
2. `AuditTimestamp`

理由：

- 都是跨報表共用
- 都有明確語意
- 都能快速驗證 boundary 與 factory 治理是否真的成立

第二批再擴到：

- `DataSourceCode`
- `TransactionUserKey`
- 各種 `LegacyReportKey`

---

## 建議落地順序

1. 新增 governance attributes
2. 新增 primitive interfaces 與 `PrimitiveResult<T>`
3. 新增 `PM100x` 與 `PM110x`
4. 先在一條 report flow 試點 `UniversityKey` / `AuditTimestamp`
5. 再導入 `PM120x`
6. 最後補 `PM130x` 與 schema contract tests

---

## 最終建議

這套 primitive model 治理值得放進 `kernal`，而不是留在單一業務專案內部演化。  
原因不是它「像 DDD」，而是它本質上屬於：

- contract governance
- analyzer governance
- boundary governance
- canonical construction governance

也就是典型的基礎建設責任。
