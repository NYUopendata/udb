# Architectural Layers - Detailed Implementation

> **Parent Document**: [README.md](../../README.md)
> **Purpose**: Detailed implementation specifications for each architectural layer

---

## 2.1 Domain Layer (IP_Web.Domain.*)

### Projects Structure

| Project | Purpose |
|---------|---------|
| `IP_Web.Domain` | Core domain definitions |
| `IP_Web.Domain.Common` | Shared utilities, email services, SysSeq |
| `IP_Web.Domain.System` | System management entities |
| `IP_Web.Domain.Student` | Student-related entities |
| `IP_Web.Domain.Teacher` | Teacher-related entities |
| `IP_Web.Domain.School` | School/Institution entities |
| `IP_Web.Domain.Finance` | Financial management |
| `IP_Web.Domain.Evaluation` | Evaluation data |
| `IP_Web.Domain.ReportBase` | Report infrastructure |
| `IP_Web.Domain.ReportVerification` | Report validation |
| `IP_Web.Domain.UniversityMaterial` | University materials |
| `IP_Web.Domain.Research` | Research data |
| `IP_Web.Domain.Ulist` | University list management |
| `IP_Web.Domain.Manage` | General management |

### Responsibilities

- Define core domain models and business entities
- Encapsulate business rules and invariants
- Domain-level validation logic
- Event and notification patterns
- ViewModels for UI binding (use `AbstractViewModel` pattern)

### Key Patterns

**Entity Generation:**
- Entities are generated from Entity Framework (auto-generated from database schema)
- ViewModel pattern with `ColumnSequence` attributes for Excel export mapping
- Service locator pattern for cross-domain dependencies
- Inheritance hierarchy: `AbstractViewModel` → Domain-specific ViewModels

**Example ViewModel Pattern:**
```csharp
public abstract class AbstractViewModel : IFlattenValue
{
    public abstract bool UseGenerateValues { get; }
    public abstract IEnumerable<object> ManualFlattenValue();
    public IEnumerable<string> AutoFlattenValue(string[] columns)
}
```

---

## 2.2 Data Access Layer (IP_Web.DataAccess.*)

### A. IP_Web.DataAccess.IP

**Purpose:** Entity Framework generated classes from the IP database schema

**Characteristics:**
- Contains ~500+ entity classes representing database tables
- Examples: `SYS_B_USER`, `SYS_B_USER_GROUP`, `STUDENT`, `TEACHER`, etc.
- Includes database views and stored procedure results
- **No business logic** - purely data mapping

### B. IP_Web.DataAccess.Heip

**Purpose:** HEIP (Higher Education Information Platform) database integration

**Characteristics:**
- Similar structure to IP but for HEIP database
- Student records, financial data from HEIP source system
- Parallel data models for cross-system integration

### C. IP_Web.DataAccess.Repository

**Purpose:** Generic Repository Pattern Implementation

**Features:**
- Implements Unit of Work pattern
- Factory methods for DbContext creation

#### Key Interface Patterns

```csharp
public interface IRepository<TEntity>
{
    TEntity GetSingle(Expression<Func<TEntity, bool>> whereCondition);
    void Add(TEntity entity);
    void Delete(TEntity entity);
    IEnumerable<TEntity> GetAll(Expression<Func<TEntity, bool>> whereCondition);
    IQueryable<TEntity> GetQueryable();
    long Count(Expression<Func<TEntity, bool>> whereCondition);
}

public interface IBaseRepository<T> : IRepository<T> where T : class
{
    T Create(T obj);
    T Find(string key);
    bool Delete(string key);
    IList<T> Select(...);
}
```

#### DbContext Management

| Component | Responsibility |
|-----------|----------------|
| `DbContextFactory` | Creates and manages DbContext instances |
| `DbContextScope` | Ambient context for data access scope management |
| `ContextManager` | Centralized DbContext access by context type |
| **Supported Contexts** | IP and HEIP |

#### Unit of Work Pattern

- `IUnitOfWork` interface for transaction management
- SaveChanges coordination across repositories

---

## 2.3 Application/Service Layer (IP_Web.Service.*)

### Service Projects

| Project | Purpose |
|---------|---------|
| `IP_Web.Service.System` | System management services |
| `IP_Web.Service.ReportBase` | Reporting functionality |
| `IP_Web.Service.ReportVerification` | Report validation |
| `IP_Web.Service.Report` | Specific report services |
| `IP_Web.Service.Base` | Base classes for services |
| `IP_Web.Service.Common` | Common service utilities |
| `IP_Web.Service.Ulist` | University list management |

### Service Inheritance Hierarchy

#### Level 1: Single Entity Operations
```csharp
public abstract class BaseService<T> : IService<T> where T : class
{
    public IBaseRepository<T> Repository;
    public virtual T Create(T obj);
    public virtual T Find(string key);
    public virtual IList<T> Select(...);
}
```

#### Level 2: Entity + ViewModel Mapping
```csharp
public abstract class BaseService<T1, T2> : IService<T1, T2>, IViewFactory
    where T1 : class
    where T2 : class, new()
{
    // Handles mapping between entity and view model
    // Manages cross-cutting concerns (validation, logging)
}
```

#### Level 3: Complete CQRS-like Service
```csharp
public abstract class BaseService<TViewModel, TEntity, TRepository>
{
    TEntity Find(Expression<Func<TEntity, bool>> whereCondition);
    TViewModel GetSingle(...);
    IResult Validation(TViewModel entity);
    IResult Add(TViewModel entity);
}
```

### Example Service Implementation

```csharp
public class SysUserGroupService :
    ServiceBase<SysUserGroupViewModel, SYS_B_USER_GROUP, SysUserGroup, SYS_B_USER_GROUP_LOG>,
    ISysUserGroupService
{
    // Operates with:
    // - ViewModel (for UI)
    // - Entity (database entity)
    // - Domain Model (business logic)
    // - Log Entity (audit trail)
}
```

### Service Responsibilities

| Responsibility | Description |
|----------------|-------------|
| **CRUD Operations** | Orchestration of Create, Read, Update, Delete |
| **Business Logic** | Execution of domain rules and workflows |
| **Cross-Domain Coordination** | Managing interactions between bounded contexts |
| **Data Validation** | Input validation and business rule verification |
| **Data Transformation** | Converting between entities and ViewModels |
| **Logging** | Audit trail and diagnostic logging |

### Service Return Types

```csharp
public interface IResult
{
    bool Success { get; }
    string Message { get; }
    object Data { get; }
}
```

---

## 2.4 Infrastructure Layer

### Infrastructure Projects

| Project | Purpose |
|---------|---------|
| `Infrastructure` | Core utilities, helpers, validation, logging |
| `Infrastructure.Data` | Data access abstractions |
| `Infrastructure.Service` | Service-level utilities (email, etc.) |
| `Infrastructure.Shared` | Cross-cutting utilities |
| `Infrastructure.WebExtension` | Web-specific extensions |

### A. Helper & Utility Classes

```
Infrastructure/
├── Helper/
│   ├── Log/ (Logging, StopWatch)
│   ├── Password/ (PasswordGenerator)
│   ├── Validation/ (Validation framework)
│   ├── Extension/ (String, Int extensions)
│   ├── Result/ (Standardized response objects)
│   ├── PageParameter/ (Pagination support)
│   ├── Domain/ (DomainEvent, DomainEventHandle)
│   └── MemoryCache/ (Caching utilities)
├── DataAccess/
│   ├── Context/ (BaseContext, ContextManager)
│   ├── Repository/ (GenericRepository, ReadOnlyRepository)
│   └── DbFactory/ (IDbContextFactory)
├── Entity/ (BaseEntity for all domain objects)
└── Validation/ (ISelfValidation, IValidationRule)
```

### B. Validation Framework

| Component | Purpose |
|-----------|---------|
| `ISelfValidation` | Objects that validate themselves |
| `IValidationRule` | Reusable validation rules |
| `ValidationResult` | Structured error reporting |
| **Validation Styles** | Supports both attribute-based and fluent validation |

### C. Authorization

- `IOpenDataPrincipal` - Principal abstraction for access control
- Role-based access control patterns
- User group function mapping
- Unit-level (UNI_UNIT) authorization

### D. File & Export Utilities

| Component | Purpose |
|-----------|---------|
| `IReportReader` | Reading report templates |
| `ReportTemplatePrinter` | Printing/exporting functionality |
| **Integration** | GemBox.Document for document generation |

---

## Layer Dependencies

```
Service Layer
    ↓ depends on
Domain Layer + Infrastructure Layer
    ↓ depends on
Data Access Layer
    ↓ depends on
Persistence Layer (SQL Server)
```

## Best Practices

### Domain Layer
- Keep entities pure (no infrastructure dependencies)
- Use ViewModels for UI binding (never expose entities directly)
- Implement validation at domain level
- Use domain events for cross-aggregate communication

### Service Layer
- Follow BaseService inheritance patterns
- Always return IResult from operations
- Log all state-changing operations
- Use Unit of Work for transaction boundaries

### Data Access Layer
- Never bypass repository pattern
- Use LINQ queries (avoid raw SQL unless necessary)
- Implement proper DbContext scoping
- Support both IP and HEIP contexts consistently

### Infrastructure Layer
- Keep utilities stateless where possible
- Use dependency injection for infrastructure services
- Implement proper logging and monitoring
- Follow consistent error handling patterns

---

*Last Updated: 2026-01-15*
