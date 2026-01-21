# 設計模式 - 詳細實作

> **父文件**：[CLAUDE.md](../../CLAUDE.md)
> **目的**：程式碼庫中使用的設計模式完整指南

---

## 概覽

IP_Web 在整個程式碼庫中一致地採用 10 個核心設計模式。這些模式提供結構一致性、促進程式碼重用，並確保大規模的可維護性。

---

## 3.1 Repository Pattern

**用途：** 將資料存取邏輯從業務邏輯中抽象出來

### 實作

- 具 LINQ 支援的**泛型 Repository**
- repository 建立的 **Factory Pattern**
- 唯讀與寫入 repositories 的**分離**

### 使用範例

```csharp
// 建立 repository
IRepository<STUDENT> studentRepo = _factory.Create<STUDENT>();

// 使用 LINQ 查詢
var activeStudents = studentRepo
    .GetAll(s => s.STATUS == "ACTIVE")
    .OrderBy(s => s.STUDENT_ID)
    .ToList();

// 必要時回退至 SQL
var results = repo.SqlQuery("SELECT * FROM STUDENT WHERE ...", parameters);
```

### 優點
- 透過 mock repositories 提升可測試性
- 一致的查詢介面
- 集中化的資料存取邏輯

---

## 3.2 Unit of Work Pattern

**用途：** 管理交易邊界並協調多個 repositories

### 實作

- `IUnitOfWork` 管理交易邊界
- 協調多個 repositories 的 SaveChanges
- 集中化的 commit/rollback 邏輯

### 使用範例

```csharp
using (var scope = new DbContextScope())
{
    _studentService.Add(student);
    _enrollmentService.Add(enrollment);
    // dispose 時自動 SaveChanges
}
```

### 優點
- 跨聚合的原子性交易
- 簡化交易管理
- 防止部分更新

---

## 3.3 Factory Pattern

**用途：** 在不指定確切類別的情況下建立物件

### 實作

| Factory | 建立 | 用途 |
|---------|------|------|
| `DbContextFactory` | DbContext 實例 | 資料庫連接管理 |
| `GenericRepositoryFactory` | 型別化的 repositories | Repository 實例化 |
| `DbContextScopeFactory` | 環境範圍容器 | 交易範圍管理 |

### 使用範例

```csharp
// 建立 DbContext
var context = _dbContextFactory.Create<IPEntities>();

// 建立 Repository
var repo = _repositoryFactory.Create<STUDENT>();

// 建立 Scope
using (var scope = _scopeFactory.Create())
{
    // 交易範圍內的操作
}
```

---

## 3.4 Service Locator Pattern

**用途：** 依上下文類型取得 DbContext 實例（搭配 Entity Framework 使用）

### 實作

```csharp
// 取得 IP context
var ipContext = ContextManager.GetObjectContext(DataAccessContext.DataAccessIP) as IPEntities;

// 取得 HEIP context
var heipContext = ContextManager.GetObjectContext(DataAccessContext.DataAccessHEIP) as HEIPEntities;
```

### 特色
- 支援多個資料庫上下文（IP、HEIP）
- 每個請求狀態的環境上下文
- 集中化的上下文管理

### 權衡
- **優點：** 簡單的上下文取得
- **缺點：** 隱藏的相依性（違反依賴反轉）
- **緩解措施：** 僅限於資料存取層

---

## 3.5 Template Method Pattern

**用途：** 在基礎類別中定義操作骨架，讓子類別覆寫特定步驟

### 實作

BaseService 階層定義操作範本：

```csharp
public abstract class BaseService<T> : IService<T> where T : class
{
    // 範本方法
    public virtual IResult Create(T entity)
    {
        // 1. 驗證
        var validation = Validation(entity);
        if (!validation.Success) return validation;

        // 2. 前置處理（可覆寫）
        BeforeCreate(entity);

        // 3. 持久化
        Repository.Add(entity);

        // 4. 後置處理（可覆寫）
        AfterCreate(entity);

        return Result.Success();
    }

    // 供子類別使用的掛鉤
    protected virtual void BeforeCreate(T entity) { }
    protected virtual void AfterCreate(T entity) { }
    protected abstract IResult Validation(T entity);
}
```

### 子類別客製化

```csharp
public class StudentService : BaseService<STUDENT>
{
    protected override void BeforeCreate(STUDENT entity)
    {
        // 自訂邏輯：產生學生 ID
        entity.STUDENT_ID = GenerateStudentId();
    }

    protected override IResult Validation(STUDENT entity)
    {
        // 自訂驗證邏輯
        if (string.IsNullOrEmpty(entity.NAME))
            return Result.Fail("Name is required");
        return Result.Success();
    }
}
```

### 優點
- 標準化 CRUD 操作合約
- 強制執行一致的工作流程
- 允許在特定點進行客製化

---

## 3.6 Strategy Pattern

**用途：** 定義演算法家族，使其可互換

### 實作

#### A. 多個 DbContext 策略
```csharp
public enum DataAccessContext
{
    DataAccessIP,      // 策略 1：IP 資料庫
    DataAccessHEIP     // 策略 2：HEIP 資料庫
}

// 在執行階段選擇策略
var context = ContextManager.GetObjectContext(selectedStrategy);
```

#### B. 驗證規則作為策略
```csharp
public interface IValidationRule
{
    IResult Validate(object entity);
}

public class RequiredFieldRule : IValidationRule { ... }
public class RangeValidationRule : IValidationRule { ... }

// 組合驗證策略
var validator = new CompositeValidator(
    new RequiredFieldRule(),
    new RangeValidationRule()
);
```

#### C. 匯出策略
```csharp
public interface IExportStrategy
{
    void Export(IEnumerable<object> data, string filePath);
}

public class GemBoxExportStrategy : IExportStrategy { ... }
public class LinqToExcelExportStrategy : IExportStrategy { ... }
public class DapperExportStrategy : IExportStrategy { ... }
```

### 優點
- 執行階段演算法選擇
- 易於新增新策略
- 遵循開放/封閉原則

---

## 3.7 Specification Pattern

**用途：** 將業務規則封裝為可組合的規格

### 實作

```csharp
public interface ISpecification<T>
{
    bool IsSatisfiedBy(T entity);
    ISpecification<T> And(ISpecification<T> other);
    ISpecification<T> Or(ISpecification<T> other);
    ISpecification<T> Not();
}

// 規格範例
public class ActiveStudentSpec : ISpecification<STUDENT>
{
    public bool IsSatisfiedBy(STUDENT student)
        => student.STATUS == "ACTIVE";
}

public class EnrolledInYearSpec : ISpecification<STUDENT>
{
    private readonly string _year;
    public EnrolledInYearSpec(string year) => _year = year;

    public bool IsSatisfiedBy(STUDENT student)
        => student.ENROLLMENT_YEAR == _year;
}

// 組合規格
var activeIn2024 = new ActiveStudentSpec()
    .And(new EnrolledInYearSpec("2024"));

var eligibleStudents = students.Where(s => activeIn2024.IsSatisfiedBy(s));
```

### 優點
- 業務規則作為一級物件
- 可組合與可重用
- 可獨立測試
- Domain 驅動的驗證

---

## 3.8 Adapter Pattern

**用途：** 將類別的介面轉換為客戶端期望的另一個介面

### 實作

#### A. Excel Row → Command Object Adapter

```csharp
public class ExcelToCommandParserService : IExcelToCommandParser
{
    public TCommand Parse<TCommand>(
        string[] columnValues,
        string[] contentHeaders,
        bool findByColumnAttribute = false)
        where TCommand : class, new()
    {
        // 將 Excel 列資料轉接為 Command 物件
        // 依屬性名稱或 HeaderAttribute 對應
        // 回傳強型別的 command
    }
}
```

#### B. 資料來源整合 Adapters

```csharp
public interface IDataSourceAdapter
{
    IEnumerable<TEntity> FetchData<TEntity>();
}

public class IPDataSourceAdapter : IDataSourceAdapter { ... }
public class HEIPDataSourceAdapter : IDataSourceAdapter { ... }
public class OpenDataAdapter : IDataSourceAdapter { ... }
```

#### C. 格式轉換 Adapters

```csharp
public interface IFormatConverter
{
    string Convert(object data);
}

public class JsonConverter : IFormatConverter { ... }
public class XmlConverter : IFormatConverter { ... }
public class ExcelConverter : IFormatConverter { ... }
```

### 優點
- 解耦外部資料格式與領域模型
- 支援多個資料來源
- 簡化整合

---

## 3.9 Command Pattern

**用途：** 將請求封裝為物件（在 ImportExcel 中使用）

### 實作

```csharp
public interface ICommand
{
    void Execute();
    void Undo();
}

public class ImportStudentDataCommand : ICommand
{
    private readonly IEnumerable<StudentDto> _data;
    private readonly IRepository<STUDENT> _repository;

    public void Execute()
    {
        // 匯入學生資料
        var entities = _data.Select(MapToEntity);
        _repository.BatchInsert(entities);
    }

    public void Undo()
    {
        // 回復匯入
        var ids = _data.Select(d => d.StudentId);
        _repository.DeleteRange(s => ids.Contains(s.STUDENT_ID));
    }
}

// Command 佇列
public class CommandQueue
{
    private readonly Stack<ICommand> _history = new();

    public void Execute(ICommand command)
    {
        command.Execute();
        _history.Push(command);
    }

    public void UndoLast()
    {
        if (_history.Any())
        {
            var command = _history.Pop();
            command.Undo();
        }
    }
}
```

### 特色
- 延遲執行
- Command 佇列處理
- 復原/重做支援結構

### 優點
- 解耦調用者與執行者
- 支援交易操作
- 啟用稽核軌跡

---

## 3.10 Parser Pattern（YAML 驅動）

**用途：** 使用 YAML 規格將結構化資料（Excel 列）解析為型別化物件

### 實作

#### YAML 規格
```yaml
domain_service:
  name: ExcelToCommandParserService
  interface: IExcelToCommandParser
  responsibility:
    - Parse flat Excel row data into strongly-typed command objects
    - Map column values to properties by header name or HeaderAttribute
    - Perform type conversion without application-layer dependency

mapping_strategy:
  - Property name matching (default)
  - HeaderAttribute matching (optional)

conversion:
  mechanism: TypeDescriptor
  behavior:
    - trim_quotes: true
    - trim_whitespace: true
    - type_mismatch: throw FormatException
```

#### Parser 實作
```csharp
public sealed class ExcelToCommandParserService : IExcelToCommandParser
{
    public TCommand Parse<TCommand>(
        string[] columnValues,
        string[] contentHeaders,
        bool findByColumnAttribute = false)
        where TCommand : class, new()
    {
        // 1. 使用 Expression Tree 建立實例
        var newExpression = Expression.New(typeof(TCommand));
        var bindings = new List<MemberBinding>();

        // 2. 將屬性對應至欄位
        foreach (var property in typeof(TCommand).GetProperties())
        {
            string rawValue = FindColumnValue(property, contentHeaders,
                columnValues, findByColumnAttribute);
            if (rawValue == null) continue;

            // 3. 透過 TypeDescriptor 進行型別轉換
            var converter = TypeDescriptor.GetConverter(property.PropertyType);
            var converted = converter.ConvertFrom(rawValue.Trim());

            // 4. 建立成員繫結
            bindings.Add(Expression.Bind(property,
                Expression.Constant(converted, property.PropertyType)));
        }

        // 5. 編譯並執行
        var memberInit = Expression.MemberInit(newExpression, bindings);
        var lambda = Expression.Lambda<Func<TCommand>>(memberInit);
        return lambda.Compile()();
    }
}
```

### 設計限制
- **無狀態**的 domain 服務
- **無相依性**於 infrastructure 或 Excel 程式庫
- 使用 **Expression Tree**（非基於反射的 setters）以提升效能
- **遺失的欄位**被忽略；僅繫結已對應的屬性

### 優點
- 型別安全的解析
- 效能最佳化（Expression Trees 編譯一次）
- YAML 驅動的行為規格
- 可追溯性與文件化

---

## 模式選擇指南

| 使用時機 | 偏好模式 |
|----------|----------|
| 資料存取抽象 | Repository + Unit of Work |
| 執行階段演算法選擇 | Strategy |
| 業務規則組合 | Specification |
| 交易管理 | Unit of Work |
| 物件建立複雜性 | Factory |
| 具客製化的操作範本 | Template Method |
| 外部資料整合 | Adapter |
| 復原/重做操作 | Command |
| 結構化資料解析 | Parser（YAML 驅動） |

---

## 應避免的反模式

### ❌ 避免：God Objects
**替代：** 拆分為遵循單一職責原則的較小、專注的服務

### ❌ 避免：貧血領域模型
**替代：** 在領域實體中封裝業務邏輯

### ❌ 避免：在 Services 中直接使用 DbContext
**替代：** 總是使用 Repository 模式

### ❌ 避免：層級中的混合關注點
**替代：** 嚴格遵守層級邊界

---

*最後更新：2026-01-15*
