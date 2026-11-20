# Design Patterns - Detailed Implementation

> **Parent Document**: [README.md](../../README.md)
> **Purpose**: Comprehensive guide to design patterns used throughout the codebase

---

## Overview

IP_Web employs 10 core design patterns consistently across the codebase. These patterns provide structural consistency, promote code reuse, and ensure maintainability at scale.

---

## 3.1 Repository Pattern

**Purpose:** Abstract data access logic from business logic

### Implementation

- **Generic Repository** with LINQ support
- **Factory Pattern** for repository creation
- **Separation** of read-only and write repositories

### Usage Example

```csharp
// Creating a repository
IRepository<STUDENT> studentRepo = _factory.Create<STUDENT>();

// Querying with LINQ
var activeStudents = studentRepo
    .GetAll(s => s.STATUS == "ACTIVE")
    .OrderBy(s => s.STUDENT_ID)
    .ToList();

// Fallback to SQL when needed
var results = repo.SqlQuery("SELECT * FROM STUDENT WHERE ...", parameters);
```

### Benefits
- Testability through mock repositories
- Consistent query interface
- Centralized data access logic

---

## 3.2 Unit of Work Pattern

**Purpose:** Manage transaction boundaries and coordinate multiple repositories

### Implementation

- `IUnitOfWork` manages transaction boundaries
- Coordinates SaveChanges across multiple repositories
- Centralized commit/rollback logic

### Usage Example

```csharp
using (var scope = new DbContextScope())
{
    _studentService.Add(student);
    _enrollmentService.Add(enrollment);
    // Automatic SaveChanges on dispose
}
```

### Benefits
- Atomic transactions across aggregates
- Simplified transaction management
- Prevents partial updates

---

## 3.3 Factory Pattern

**Purpose:** Create objects without specifying exact classes

### Implementations

| Factory | Creates | Purpose |
|---------|---------|---------|
| `DbContextFactory` | DbContext instances | Database connection management |
| `GenericRepositoryFactory` | Typed repositories | Repository instantiation |
| `DbContextScopeFactory` | Ambient scope containers | Transaction scope management |

### Usage Example

```csharp
// Create DbContext
var context = _dbContextFactory.Create<IPEntities>();

// Create Repository
var repo = _repositoryFactory.Create<STUDENT>();

// Create Scope
using (var scope = _scopeFactory.Create())
{
    // Operations within transaction scope
}
```

---

## 3.4 Service Locator Pattern

**Purpose:** Retrieve DbContext instances by context type (used with Entity Framework)

### Implementation

```csharp
// Retrieve IP context
var ipContext = ContextManager.GetObjectContext(DataAccessContext.DataAccessIP) as IPEntities;

// Retrieve HEIP context
var heipContext = ContextManager.GetObjectContext(DataAccessContext.DataAccessHEIP) as HEIPEntities;
```

### Features
- Supports multiple database contexts (IP, HEIP)
- Ambient context for per-request state
- Centralized context management

### Trade-offs
- **Advantage:** Simple context retrieval
- **Disadvantage:** Hidden dependencies (violates Dependency Inversion)
- **Mitigation:** Limited to data access layer only

---

## 3.5 Template Method Pattern

**Purpose:** Define operation skeleton in base class, let subclasses override specific steps

### Implementation

BaseService hierarchy defines operation templates:

```csharp
public abstract class BaseService<T> : IService<T> where T : class
{
    // Template method
    public virtual IResult Create(T entity)
    {
        // 1. Validation
        var validation = Validation(entity);
        if (!validation.Success) return validation;

        // 2. Pre-processing (overridable)
        BeforeCreate(entity);

        // 3. Persistence
        Repository.Add(entity);

        // 4. Post-processing (overridable)
        AfterCreate(entity);

        return Result.Success();
    }

    // Hooks for subclasses
    protected virtual void BeforeCreate(T entity) { }
    protected virtual void AfterCreate(T entity) { }
    protected abstract IResult Validation(T entity);
}
```

### Subclass Customization

```csharp
public class StudentService : BaseService<STUDENT>
{
    protected override void BeforeCreate(STUDENT entity)
    {
        // Custom logic: Generate student ID
        entity.STUDENT_ID = GenerateStudentId();
    }

    protected override IResult Validation(STUDENT entity)
    {
        // Custom validation logic
        if (string.IsNullOrEmpty(entity.NAME))
            return Result.Fail("Name is required");
        return Result.Success();
    }
}
```

### Benefits
- Standardizes CRUD operation contracts
- Enforces consistent workflow
- Allows customization at specific points

---

## 3.6 Strategy Pattern

**Purpose:** Define family of algorithms, make them interchangeable

### Implementations

#### A. Multiple DbContext Strategies
```csharp
public enum DataAccessContext
{
    DataAccessIP,      // Strategy 1: IP database
    DataAccessHEIP     // Strategy 2: HEIP database
}

// Select strategy at runtime
var context = ContextManager.GetObjectContext(selectedStrategy);
```

#### B. Validation Rules as Strategies
```csharp
public interface IValidationRule
{
    IResult Validate(object entity);
}

public class RequiredFieldRule : IValidationRule { ... }
public class RangeValidationRule : IValidationRule { ... }

// Compose validation strategies
var validator = new CompositeValidator(
    new RequiredFieldRule(),
    new RangeValidationRule()
);
```

#### C. Export Strategies
```csharp
public interface IExportStrategy
{
    void Export(IEnumerable<object> data, string filePath);
}

public class GemBoxExportStrategy : IExportStrategy { ... }
public class LinqToExcelExportStrategy : IExportStrategy { ... }
public class DapperExportStrategy : IExportStrategy { ... }
```

### Benefits
- Runtime algorithm selection
- Easy to add new strategies
- Follows Open/Closed Principle

---

## 3.7 Specification Pattern

**Purpose:** Encapsulate business rules as composable specifications

### Implementation

```csharp
public interface ISpecification<T>
{
    bool IsSatisfiedBy(T entity);
    ISpecification<T> And(ISpecification<T> other);
    ISpecification<T> Or(ISpecification<T> other);
    ISpecification<T> Not();
}

// Example specifications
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

// Compose specifications
var activeIn2024 = new ActiveStudentSpec()
    .And(new EnrolledInYearSpec("2024"));

var eligibleStudents = students.Where(s => activeIn2024.IsSatisfiedBy(s));
```

### Benefits
- Business rules as first-class objects
- Composable and reusable
- Testable in isolation
- Domain-driven validation

---

## 3.8 Adapter Pattern

**Purpose:** Convert interface of a class into another interface clients expect

### Implementation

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
        // Adapts Excel row data to Command object
        // Maps by property name or HeaderAttribute
        // Returns strongly-typed command
    }
}
```

#### B. Data Source Integration Adapters

```csharp
public interface IDataSourceAdapter
{
    IEnumerable<TEntity> FetchData<TEntity>();
}

public class IPDataSourceAdapter : IDataSourceAdapter { ... }
public class HEIPDataSourceAdapter : IDataSourceAdapter { ... }
public class OpenDataAdapter : IDataSourceAdapter { ... }
```

#### C. Format Conversion Adapters

```csharp
public interface IFormatConverter
{
    string Convert(object data);
}

public class JsonConverter : IFormatConverter { ... }
public class XmlConverter : IFormatConverter { ... }
public class ExcelConverter : IFormatConverter { ... }
```

### Benefits
- Decouples external data formats from domain models
- Supports multiple data sources
- Simplifies integration

---

## 3.9 Command Pattern

**Purpose:** Encapsulate request as object (used in ImportExcel)

### Implementation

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
        // Import student data
        var entities = _data.Select(MapToEntity);
        _repository.BatchInsert(entities);
    }

    public void Undo()
    {
        // Rollback import
        var ids = _data.Select(d => d.StudentId);
        _repository.DeleteRange(s => ids.Contains(s.STUDENT_ID));
    }
}

// Command queue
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

### Features
- Deferred execution
- Command queuing
- Undo/redo support structure

### Benefits
- Decouples invoker from executor
- Supports transactional operations
- Enables audit trail

---

## 3.10 Parser Pattern (YAML-Driven)

**Purpose:** Parse structured data (Excel rows) into typed objects using YAML specifications

### Implementation

#### YAML Specification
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

#### Parser Implementation
```csharp
public sealed class ExcelToCommandParserService : IExcelToCommandParser
{
    public TCommand Parse<TCommand>(
        string[] columnValues,
        string[] contentHeaders,
        bool findByColumnAttribute = false)
        where TCommand : class, new()
    {
        // 1. Create instance using Expression Tree
        var newExpression = Expression.New(typeof(TCommand));
        var bindings = new List<MemberBinding>();

        // 2. Map properties to columns
        foreach (var property in typeof(TCommand).GetProperties())
        {
            string rawValue = FindColumnValue(property, contentHeaders,
                columnValues, findByColumnAttribute);
            if (rawValue == null) continue;

            // 3. Type conversion via TypeDescriptor
            var converter = TypeDescriptor.GetConverter(property.PropertyType);
            var converted = converter.ConvertFrom(rawValue.Trim());

            // 4. Build member binding
            bindings.Add(Expression.Bind(property,
                Expression.Constant(converted, property.PropertyType)));
        }

        // 5. Compile and execute
        var memberInit = Expression.MemberInit(newExpression, bindings);
        var lambda = Expression.Lambda<Func<TCommand>>(memberInit);
        return lambda.Compile()();
    }
}
```

### Design Constraints
- **Stateless** domain service
- **No dependencies** on infrastructure or Excel libraries
- **Expression Tree** used (not reflection-based setters) for performance
- **Missing columns** ignored; only mapped properties bound

### Benefits
- Type-safe parsing
- Performance-optimized (Expression Trees compiled once)
- YAML-driven behavior specification
- Traceability and documentation

---

## Pattern Selection Guidelines

| When to Use | Preferred Pattern |
|-------------|-------------------|
| Data access abstraction | Repository + Unit of Work |
| Algorithm selection at runtime | Strategy |
| Business rule composition | Specification |
| Transaction management | Unit of Work |
| Object creation complexity | Factory |
| Operation template with customization | Template Method |
| External data integration | Adapter |
| Undo/redo operations | Command |
| Structured data parsing | Parser (YAML-Driven) |

---

## Anti-Patterns to Avoid

### ❌ Avoid: God Objects
**Instead:** Break into smaller, focused services following Single Responsibility Principle

### ❌ Avoid: Anemic Domain Models
**Instead:** Encapsulate business logic in domain entities

### ❌ Avoid: Direct DbContext Usage in Services
**Instead:** Always use Repository pattern

### ❌ Avoid: Mixed Concerns in Layers
**Instead:** Respect layer boundaries strictly

---

*Last Updated: 2026-01-15*
