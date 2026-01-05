@CHARTER.md
@PRINCIPLES.md
@Implementation-principle.md

# IP_Web Codebase Architecture Overview

## Executive Summary

IP_Web is a comprehensive **Educational Data Management System** built on a layered architecture pattern with elements of Domain-Driven Design (DDD). The system manages institutional data for Taiwan's higher education institutions, with specialized modules for Excel import/export, reporting, student records, financial data, and university administration.

**Key Characteristics:**
- **Architecture Pattern:** Layered Architecture (4-5 tiers) with DDD principles
- **Tech Stack:** .NET Framework 4.8, Entity Framework 6, C# 8.0
- **Primary Database:** SQL Server via Entity Framework
- **Dual Development Model:** Legacy monolithic + Modern microservices (ServicesAndWebApps)

> **Note**: For information about the documentation structure itself (why we have PRINCIPLES.md, Implementation-principle.md, etc.), see [ADR-001: Documentation Structure for AI Agent Guidance](Docs/ADR/001-documentation-structure-for-ai-agents.md).

---

## 1. Overall Architecture Pattern

### Layered Architecture (4 Tiers)

```
┌─────────────────────────────────────────────────────┐
│  1. Presentation Layer (Forms/UI)                   │
│     - Windows Forms Applications (ImportExcel, etc.)│
│     - Web APIs (ServicesAndWebApps)                 │
├─────────────────────────────────────────────────────┤
│  2. Application Layer (Services/Business Logic)     │
│     - IP_Web.Service.* projects                     │
│     - Infrastructure.Service                        │
│     - ImportExcel AppServices                       │
├─────────────────────────────────────────────────────┤
│  3. Domain Layer (Business Rules & Models)          │
│     - IP_Web.Domain.* projects (context-specific)   │
│     - IP_Web.DataAccess.* projects                  │
│     - Core domain entities & repositories           │
├─────────────────────────────────────────────────────┤
│  4. Infrastructure Layer (Data Access & Utilities)  │
│     - Entity Framework DbContext (IP_Web.DataContext)
│     - IP_Web.DataAccess.IP (EF entities)            │
│     - IP_Web.DataAccess.Repository (patterns)       │
│     - Infrastructure helper classes                 │
├─────────────────────────────────────────────────────┤
│  5. Persistence Layer                               │
│     - SQL Server Database                           │
│     - Views (for reporting)                         │
└─────────────────────────────────────────────────────┘
```

---

## 2. Key Architectural Layers & Responsibilities

### 2.1 Domain Layer (IP_Web.Domain.*)

**Projects:**
- `IP_Web.Domain` (Core domain definitions)
- `IP_Web.Domain.Common` (Shared utilities, email services, SysSeq)
- `IP_Web.Domain.System` (System management entities)
- `IP_Web.Domain.Student` (Student-related entities)
- `IP_Web.Domain.Teacher` (Teacher-related entities)
- `IP_Web.Domain.School` (School/Institution entities)
- `IP_Web.Domain.Finance` (Financial management)
- `IP_Web.Domain.Evaluation` (Evaluation data)
- `IP_Web.Domain.ReportBase` (Report infrastructure)
- `IP_Web.Domain.ReportVerification` (Report validation)
- `IP_Web.Domain.UniversityMaterial` (University materials)
- `IP_Web.Domain.Research` (Research data)
- `IP_Web.Domain.Ulist` (University list management)
- `IP_Web.Domain.Manage` (General management)

**Responsibilities:**
- Define core domain models and business entities
- Encapsulate business rules and invariants
- Domain-level validation logic
- Event and notification patterns
- ViewModels for UI binding (use `AbstractViewModel` pattern)

**Key Patterns:**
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

### 2.2 Data Access Layer (IP_Web.DataAccess.*)

**Projects:**

#### A. IP_Web.DataAccess.IP
- Entity Framework generated classes from the IP database schema
- Contains ~500+ entity classes representing database tables
- Examples: `SYS_B_USER`, `SYS_B_USER_GROUP`, `STUDENT`, `TEACHER`, etc.
- Includes database views and stored procedure results
- **No business logic** - purely data mapping

#### B. IP_Web.DataAccess.Heip
- Similar to IP but for HEIP (Higher Education Information Platform) database
- Student records, financial data from HEIP source system
- Parallel data models for cross-system integration

#### C. IP_Web.DataAccess.Repository
- **Generic Repository Pattern Implementation**
- Implements Unit of Work pattern
- Factory methods for DbContext creation

**Key Patterns:**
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

**DbContext Management:**
- `DbContextFactory` - Creates and manages DbContext instances
- `DbContextScope` - Ambient context for data access scope management
- `ContextManager` - Centralized DbContext access by context type
- Supports both IP and HEIP contexts

**Unit of Work Pattern:**
- `IUnitOfWork` interface for transaction management
- SaveChanges coordination across repositories

---

### 2.3 Application/Service Layer (IP_Web.Service.*)

**Projects:**
- `IP_Web.Service.System` (System management services)
- `IP_Web.Service.ReportBase` (Reporting functionality)
- `IP_Web.Service.ReportVerification` (Report validation)
- `IP_Web.Service.Report` (Specific report services)
- `IP_Web.Service.Base` (Base classes for services)
- `IP_Web.Service.Common` (Common service utilities)
- `IP_Web.Service.Ulist` (University list management)

**Service Architecture:**

#### Service Inheritance Hierarchy
```csharp
// Single entity operations
public abstract class BaseService<T> : IService<T> where T : class
{
    public IBaseRepository<T> Repository;
    public virtual T Create(T obj);
    public virtual T Find(string key);
    public virtual IList<T> Select(...);
}

// Entity + ViewModel mapping
public abstract class BaseService<T1, T2> : IService<T1, T2>, IViewFactory
    where T1 : class
    where T2 : class, new()
{
    // Handles mapping between entity and view model
    // Manages cross-cutting concerns (validation, logging)
}

// Complete CQRS-like service
public abstract class BaseService<TViewModel, TEntity, TRepository>
{
    TEntity Find(Expression<Func<TEntity, bool>> whereCondition);
    TViewModel GetSingle(...);
    IResult Validation(TViewModel entity);
    IResult Add(TViewModel entity);
}
```

**Example Service Implementation:**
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

**Responsibilities:**
- CRUD operations orchestration
- Business logic execution
- Cross-domain coordination
- Data validation and transformation
- Logging and audit trail management
- Conversion between entities and ViewModels

**Service Return Types:**
```csharp
public interface IResult
{
    bool Success { get; }
    string Message { get; }
    object Data { get; }
}
```

---

### 2.4 Infrastructure Layer

**Projects:**
- `Infrastructure` - Core utilities, helpers, validation, logging
- `Infrastructure.Data` - Data access abstractions
- `Infrastructure.Service` - Service-level utilities (email, etc.)
- `Infrastructure.Shared` - Cross-cutting utilities
- `Infrastructure.WebExtension` - Web-specific extensions

**Key Components:**

#### A. Helper & Utility Classes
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

#### B. Validation Framework
- `ISelfValidation` - Objects that validate themselves
- `IValidationRule` - Reusable validation rules
- `ValidationResult` - Structured error reporting
- Supports both attribute-based and fluent validation

#### C. Authorization
- `IOpenDataPrincipal` - Principal abstraction for access control
- Role-based access control patterns

#### D. File & Export Utilities
- `IReportReader` - Reading report templates
- `ReportTemplatePrinter` - Printing/exporting functionality
- GemBox.Document integration for document generation

---

### 2.5 API/Web Layer (ServicesAndWebApps)

**Modern Microservices Architecture (Evolving):**

**Directory Structure:**
```
ServicesAndWebApps/
├── src/
│   ├── Infrastructure/
│   │   └── IP.Infrastructure.Domain/ (NET 5.0 - shared domain)
│   └── Services/
│       └── UniversityAffairs/
│           └── Universities/
│               ├── IP.Universities.Domain/ (DDD domain models)
│               ├── IP.Universities.Api/ (REST API endpoints)
│               ├── IP.Universities.Infrastructure/ (EF Core DbContext)
│               └── Tests/ (Unit & Functional tests)
```

**Technology Stack (Microservices):**
- .NET 5.0 (vs .NET Framework 4.8 in legacy)
- Entity Framework Core (vs EF 6)
- REST APIs
- Clean Architecture with DDD

**Service Example: Universities Service**
- Domain layer with aggregate roots and bounded contexts
- API layer with controllers
- Infrastructure with EF Core contexts
- Comprehensive test coverage

---

## 3. Key Design Patterns Used

### 3.1 Repository Pattern
- Generic repository with LINQ support
- Factory pattern for repository creation
- Read-only and write repositories separated

### 3.2 Unit of Work Pattern
- `IUnitOfWork` manages transaction boundaries
- Coordinates multiple repositories
- Centralized SaveChanges logic

### 3.3 Factory Pattern
- `DbContextFactory` - Creates DbContext instances
- `GenericRepositoryFactory` - Creates typed repositories
- `DbContextScopeFactory` - Creates ambient scope containers

### 3.4 Service Locator Pattern (with Entity Framework)
- `ContextManager.GetObjectContext(contextType)` - Retrieves DbContext
- Supports multiple database contexts (IP, HEIP)
- Ambient context for per-request state

### 3.5 Template Method Pattern
- `BaseService<T>` and `BaseService<T1, T2>` define operation templates
- Subclasses override specific behaviors
- Standardizes CRUD operation contracts

### 3.6 Strategy Pattern
- Multiple DbContext implementations (IP, HEIP)
- Interchangeable validation rules
- Different export strategies (GemBox, LinqToExcel, Dapper)

### 3.7 Specification Pattern
- `ISpecification<T>` for business rule evaluation
- Validation rules as composable specifications
- Domain-driven validation

### 3.8 Adapter Pattern
- Excel row data → Command object mapping (ExcelToCommandParserService)
- Multiple data source integrations (IP, HEIP, OpenData)
- Format conversion (JSON, Excel, XML)

### 3.9 Command Pattern (in ImportExcel)
- Excel import operations as commands
- Deferred execution and queuing
- Undo/redo support structure

### 3.10 Parser Pattern (YAML-Driven)
- `ExcelToCommandParserService` - Parses Excel rows to typed objects
- YAML specifications define parser behavior
- Type-safe expression tree-based binding

---

## 4. ImportExcel/ExportExcel Functionality

### 4.1 ImportExcel Project Structure

**Purpose:** Windows Forms application for importing Excel data into the system

**Key Components:**

#### A. Core Services
```
ImportExcel/
├── OpenDataInputModel/
│   ├── Shared/Services/
│   │   ├── ExcelToCommandParserService.cs
│   │   ├── IExcelToCommandParser.cs
│   │   └── ExcelToCommandParserService.yaml
│   ├── Student/
│   │   ├── SirdStudySituation/
│   │   ├── SirdContinuingEducationAndExchangeStudents/
│   │   ├── DepartmentRegistrationRate/
│   │   └── AppService (IAppService, AppService)
│   ├── Finance/
│   ├── Teacher/
│   └── Research/
├── Tool/
│   ├── DictService.cs (Dictionary utilities)
│   └── ExportService.cs (Export functionality)
├── Queries/
│   ├── UniversityQueryService.cs
│   ├── HistoryQueryService.cs
│   ├── NationQueryService.cs
│   └── OpenData/UniversityContactQueryService.cs
└── UlistInputModel/
    └── AppService/
        ├── IUlistAppService.cs
        └── UlistAppService.cs
```

#### B. ExcelToCommandParserService Architecture

**YAML Specification (v1.1.0):**

```yaml
domain_service:
  name: ExcelToCommandParserService
  interface: IExcelToCommandParser
  responsibility:
    - Parse flat Excel row data into strongly-typed command objects
    - Map column values to properties by header name or HeaderAttribute
    - Perform type conversion without application-layer dependency

interface:
  methods:
    - Parse<TCommand>(string[] columnValues, string[] contentHeaders, bool findByColumnAttribute)
      where TCommand : class, new()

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

**Implementation Pattern:**
```csharp
public sealed class ExcelToCommandParserService : IExcelToCommandParser
{
    public TCommand Parse<TCommand>(string[] columnValues, string[] contentHeaders, 
        bool findByColumnAttribute = false)
        where TCommand : class, new()
    {
        // 1. Create instance using reflection
        var newExpression = Expression.New(typeof(TCommand));
        var bindings = new List<MemberBinding>();

        // 2. For each property, find corresponding column
        foreach (var property in targetType.GetProperties())
        {
            // Map by HeaderAttribute or property name
            string rawValue = FindColumnValue(property, contentHeaders, columnValues, 
                findByColumnAttribute);

            if (rawValue == null) continue; // missing column

            // 3. Type conversion using TypeDescriptor
            var converter = TypeDescriptor.GetConverter(property.PropertyType);
            var converted = converter.ConvertFrom(trimmed); // includes error handling
            
            // 4. Build member binding using Expression Tree
            bindings.Add(Expression.Bind(property, 
                Expression.Constant(converted, property.PropertyType)));
        }

        // 5. Compile expression and execute
        var memberInit = Expression.MemberInit(newExpression, bindings);
        return memberInit.Compile()();
    }
}
```

**Design Constraints (from YAML spec):**
- Domain service must be stateless
- No dependency on infrastructure or Excel libraries
- Expression Tree used to avoid reflection-based setters
- Missing columns ignored; only mapped properties bound

#### C. App Services Pattern

Each domain (Student, Finance, Teacher, etc.) has:

```csharp
public interface IStudySituationAppService
{
    List<ImportResult> ImportFromExcel(string filePath);
    ValidationResult ValidateData(StudySituationCommand[] commands);
    void BatchInsert(StudySituationCommand[] commands);
}

public class StudySituationAppService : IStudySituationAppService
{
    private readonly ExcelToCommandParserService _parser;
    private readonly IRepository<STUDENT_STUDY_SITUATION> _repository;
    private readonly IValidationService _validation;
    
    public List<ImportResult> ImportFromExcel(string filePath)
    {
        var excel = LoadExcelFile(filePath);
        var headers = excel.Headers;
        var commands = new List<StudySituationCommand>();
        
        foreach (var row in excel.Rows)
        {
            var cmd = _parser.Parse<StudySituationCommand>(
                row.Values, headers, findByColumnAttribute: true);
            commands.Add(cmd);
        }
        
        var validationResults = _validation.Validate(commands);
        if (!validationResults.IsValid) return validationResults.Errors;
        
        _repository.BatchInsert(MapToEntities(commands));
        return successResults;
    }
}
```

### 4.2 ExportExcel Project Structure

**Purpose:** Export data to Excel for reporting and external consumption

**Key Features:**
- Multiple export formats (Excel, Word, PDF via GemBox.Document)
- Template-based export
- Data aggregation and formatting
- Schema-driven transformations

**Architecture:**
```
ExportExcel/
├── Teachers/
├── Students/
├── Finance/
├── Reports/
│   └── (Report-specific exporters)
├── Templates/
│   └── (Excel/Word templates)
└── Services/
    ├── ExportService
    ├── ReportExporter
    └── TemplateProcessor
```

---

## 5. Project Dependencies & Relationships

### 5.1 Dependency Graph (Layered)

```
Presentation
    ↓ (depends on)
Services (IP_Web.Service.*)
    ↓
Infrastructure + Domain
    ├── Infrastructure (helpers, validation, logging)
    ├── Domain (IP_Web.Domain.*)
    └── DataAccess
        ├── Repository (patterns)
        ├── IP (EF entities)
        └── HEIP (alternate DB entities)
            ↓
        DataContext (DbContext)
            ↓
        SQL Server Database
```

### 5.2 Key Module Dependencies

**IP_Web.Service.System** depends on:
- Infrastructure
- IP_Web.DataAccess.Heip
- IP_Web.DataAccess.IP
- IP_Web.DataAccess.Repository
- IP_Web.Domain.Common
- IP_Web.Domain.ReportBase
- IP_Web.Domain.System
- IP_Web.Service.ReportBase

**IP_Web.Domain.Common** depends on:
- Infrastructure
- IP_Web.Domain (core)
- IP_Web.DataAccess.IP
- IP_Web.DataAccess.Repository

**ImportExcel.AppService** depends on:
- IP_Web.Service.* (all domain services)
- ExcelToCommandParserService (shared)
- Domain entities

**ServicesAndWebApps Services** depend on:
- IP.Infrastructure.Domain (shared bounded context)
- Entity Framework Core (isolated stack)

---

## 6. Data Access Patterns

### 6.1 DbContext Management

**Multi-Database Support:**
```csharp
public enum DataAccessContext
{
    DataAccessIP,      // Main institutional database
    DataAccessHEIP     // HEIP (Higher Education) database
}

// Usage
var ipContext = ContextManager.GetObjectContext(DataAccessContext.DataAccessIP) as IPEntities;
var heipContext = ContextManager.GetObjectContext(DataAccessContext.DataAccessHEIP) as HEIPEntities;
```

**DbContextScope Pattern (Ambient Context):**
```csharp
using (var scope = new DbContextScope())
{
    // Automatic SaveChanges on dispose
    var service = new SomeService();
    service.DoWork();
} // SaveChanges called automatically
```

### 6.2 Repository Access

**Generic Repository Pattern:**
```csharp
// Type-safe, LINQ-based
IRepository<USER> userRepo = factory.Create<USER>();
var users = userRepo
    .GetAll(u => u.ACTIVE == "Y")
    .OrderBy(u => u.USER_NAME)
    .ToList();

// Direct SQL fallback
var results = repo.SqlQuery("SELECT * FROM USERS WHERE ...", parameters);
```

### 6.3 View-Based Reporting

- Materialized database views for complex queries
- Examples: `QA_OPENDATA_STAT_AUDIT_FORM_VIEW`, `SBRD_UNIVERSITY_MTL`
- Read-only repository support
- Supports aggregation without stored procedures

---

## 7. Important Architectural Decisions

### 7.1 ViewModel Pattern for UI Binding
**Decision:** Use ViewModels as projection layer between entities and UI
**Rationale:** Decouples domain entities from UI requirements; supports mapping across aggregate boundaries
**Implementation:** `AbstractViewModel` with `ColumnSequence` attributes

### 7.2 Multiple DbContext Strategy
**Decision:** Maintain separate DbContext for IP and HEIP databases
**Rationale:** Integrates external higher education data without coupling; allows independent scaling
**Trade-off:** Added complexity in context management

### 7.3 Expression Tree-Based Binding
**Decision:** Use LINQ Expression Trees in ExcelToCommandParserService instead of reflection-based setters
**Rationale:** Better performance for bulk operations; avoids repeated reflection; more testable
**Constraint:** Domain service remains infrastructure-agnostic

### 7.4 Dual Architecture (Legacy + Microservices)
**Decision:** Maintain legacy monolithic while building new microservices (ServicesAndWebApps)
**Rationale:** Gradual migration path; reduces risk; allows parallel development
**Migration Path:** Extract services one bounded context at a time

### 7.5 YAML-Driven Specifications
**Decision:** Document service contracts in YAML (not just code)
**Rationale:** Source of truth for behavior; enables code generation; improves traceability
**Usage:** ExcelToCommandParserService, Transformer specifications

### 7.6 Service Inheritance Over Composition
**Decision:** Deep inheritance hierarchy for services (BaseService → DomainService → ConcreteService)
**Rationale:** Code reuse for common CRUD patterns; consistent operation contracts
**Risk:** Fragile base class problem; requires careful versioning

### 7.7 Unit of Work at Service Layer
**Decision:** Transaction management at service level, not repository level
**Rationale:** Supports multi-repository transactions; aligns with use case boundaries
**Implementation:** `IUnitOfWork` managed by DbContextScope

### 7.8 No Async/Await (Legacy Stack)
**Decision:** Synchronous operations in .NET Framework 4.8 codebase
**Rationale:** Legacy technology choice; works for internal apps; migration cost high
**Status:** New microservices (NET 5.0) will support async patterns

---

## 8. Cross-Cutting Concerns

### 8.1 Validation Framework
- Multi-layer validation:
  1. **Entity-level:** Database constraints
  2. **Service-level:** Business rule validation
  3. **UI-level:** Client-side rules
- `IValidationRule` interface for composable rules
- `ValidationResult` with detailed error messages
- Attribute-based metadata

### 8.2 Logging & Monitoring
- `WriteLog` utility for structured logging
- `StopWatch` for performance monitoring
- Audit trail via log entities (e.g., `SYS_B_USER_GROUP_LOG`)
- TRX_DATE, TRX_USER_KEY tracking in all entities

### 8.3 Caching
- `MemoryCache` helper for in-process caching
- Dictionary caching for lookups
- Cache invalidation on entity updates

### 8.4 Email Notification
- `IEmailNotification` abstraction
- `INotificationService` implementation
- Template-based messages
- Supports async operations

### 8.5 Authorization & Access Control
- `IOpenDataPrincipal` for user context
- Role-based access control
- User group function mapping
- Unit-level (UNI_UNIT) authorization

---

## 9. Testing Strategy

**Test Projects:**
- `IP_Web.Domain.UnitTests` - Domain logic tests
- `IP.Universities.Unittests` - Microservice unit tests
- `IP.Universities.FunctionalTests` - Integration tests
- `ImportExcel.FunctionalTests` - Excel import validation
- Various integration test projects

**Testing Patterns:**
- Repository mock patterns
- Service behavior verification
- Entity state tracking
- Fixture-based setup

---

## 10. Development Workflow & Code Organization

### 10.1 Solution Organization (Root Level)

```
IP_Web.Git/
├── IP_Web.Domain.*                    # Domain projects (mono-layer)
├── IP_Web.Service.*                   # Application services
├── IP_Web.DataAccess.*                # Data access layer
├── IP_Web.DataContext                 # DbContext definitions
├── Infrastructure*                    # Cross-cutting utilities
├── ImportExcel                        # Excel import application
├── ExportExcel                        # Excel export application
├── ExportExcelService                 # Export services
├── ServicesAndWebApps                 # Modern microservices (evolving)
├── Docs/                              # Documentation & specifications
│   ├── ImportExcel/                   # Parser YAML specs
│   ├── Instructions/                  # Transformer specifications
│   └── 統計說明/                       # Statistical definitions (JSON)
├── Tests/                             # Test projects
├── Tools/                             # Utility scripts
└── IP_Web.sln                         # Main solution file
```

### 10.2 Naming Conventions

**Projects:**
- `IP_Web.Domain.{Subdomain}` - Domain layer
- `IP_Web.Service.{Subdomain}` - Application services
- `IP_Web.DataAccess.{Database}` - Data access

**Namespaces:**
- `IP_Web.Domain.{Subdomain}` - Models, entities, domain logic
- `IP_Web.Service.{Subdomain}` - Service implementations
- `IP_Web.Service.{Subdomain}.Interface` - Service contracts
- `IP_Web.Service.{Subdomain}.ViewModel` - UI projections

**Classes:**
- Entity: `[SCHEMA]_[TABLE_NAME]` (e.g., `SYS_B_USER`)
- Service: `{Domain}{Function}Service` (e.g., `SysUserGroupService`)
- ViewModel: `{Domain}{Entity}ViewModel` (e.g., `SysUserGroupViewModel`)
- Repository: `{Entity}Repository` (usually auto-generated)

---

## 11. Architectural Challenges & Evolution

### 11.1 Current Challenges
1. **Monolithic at Scale:** Single database with 500+ entities makes changes risky
2. **Service Inheritance Depth:** Deep inheritance hierarchy difficult to understand
3. **ViewModel Proliferation:** Many ViewModels reduce discoverability
4. **No Async Support:** Blocks scalability improvements
5. **Context Coupling:** Some services depend on multiple DbContexts

### 11.2 Evolution Path (ServicesAndWebApps)
1. **Bounded Contexts:** Extract by domain (Universities, Reports, Finance, etc.)
2. **Microservices:** Independent deployment, scaling, tech choices
3. **Event-Driven:** Domain events instead of direct service calls
4. **CQRS:** Separate read and write models for complex domains
5. **API-First:** Contract-driven development

### 11.3 Key Improvements in Progress
- NET 5.0 migration (microservices layer)
- Entity Framework Core (vs EF 6)
- Async/await support
- DDD aggregate roots and value objects
- Test-driven development
- YAML-based specifications for traceability

---

## 12. Quick Reference: Key Abstractions

### Core Interfaces
```csharp
// Service contracts
IService<TEntity>                      // Single entity operations
IService<TEntity, TViewModel>          // With mapping
IService<TViewModel, TEntity, TRepo>   // Full generic
IServiceViewData<T>                    // View data generation
IServiceLog<M, L>                      // Logging/audit

// Repository patterns
IRepository<T>                         // Read operations
IBaseRepository<T>                     // Full CRUD
IDbContextFactory                      // Context creation
IUnitOfWork                            // Transaction management
IDbContextScope                        // Ambient context

// Domain patterns
IAggregateRoot                         // DDD aggregate root
IDomainEventRepository                 // Event sourcing
ISpecification<T>                      // Business rules
ISelfValidation                        // Self-validating entities

// Cross-cutting
IResult                                // Standard response
IValidationRule                        // Composable validation
IPasswordGenerator                     // Security
IReportTemplatePrinter                 // Rendering
```

---

## 13. Recommended Learning Path

For new developers joining the project:

1. **Start with Legacy Stack Understanding (Week 1)**
   - Read: `IP_Web.Domain.Common`
   - Understand: Entity Framework setup, DbContext
   - Practice: Write simple service

2. **Master Service Patterns (Week 2)**
   - Study: `IP_Web.Service.System` implementations
   - Understand: BaseService inheritance, ViewModels
   - Practice: Implement domain service with CRUD

3. **Data Access Mastery (Week 3)**
   - Study: Repository pattern, DbContextScope
   - Understand: Multi-context management (IP, HEIP)
   - Practice: Write repository with complex LINQ

4. **Excel Import Deep Dive (Week 4)**
   - Study: ExcelToCommandParserService
   - Understand: YAML specifications, Expression Trees
   - Practice: Add new import domain

5. **Microservices Exploration (Week 5)**
   - Study: ServicesAndWebApps structure
   - Understand: DDD patterns (aggregates, repositories)
   - Practice: Migrate one service to NET 5.0

---

## Conclusion

IP_Web is a mature, well-structured enterprise system managing critical higher education data. While the legacy monolithic architecture has served well, the new ServicesAndWebApps initiative represents the strategic evolution toward modern, scalable microservices. The consistent use of design patterns and clear architectural layering makes the codebase maintainable despite its scale.

Key to understanding IP_Web is recognizing the **dual architecture**: maintain the legacy while progressively extracting bounded contexts into independent services. The YAML-driven specifications and Expression Tree-based parsing demonstrate thoughtful, domain-driven engineering decisions that support long-term evolution.

