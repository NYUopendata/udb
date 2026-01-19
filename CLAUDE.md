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

> **Note**: For information about the documentation structure itself (why we have PRINCIPLES.md, Implementation-principle.md, etc.), see [ADR-001: Documentation Structure for AI Agent Guidance](Docs/ADR/001-documentation-structure-for-ai-agents.md).

---

## 1. Overall Architecture Pattern

### Layered Architecture (4 Tiers)

```
┌─────────────────────────────────────────────────────┐
│  1. Presentation Layer (Forms/UI)                   │
│     - Windows Forms Applications (ImportExcel, etc.)│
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

> **📖 Detailed Implementation**: [Layer-Details.md](Docs/Architecture/Layer-Details.md)

### Layer Summary

| Layer | Key Projects | Primary Responsibility |
|-------|--------------|------------------------|
| **Domain** | `IP_Web.Domain.*` | Define business entities, rules, and ViewModels |
| **Data Access** | `IP_Web.DataAccess.*` | Repository pattern, Entity Framework entities |
| **Application/Service** | `IP_Web.Service.*` | Business logic orchestration, CRUD operations |
| **Infrastructure** | `Infrastructure*` | Cross-cutting utilities, validation, logging |

### Key Concepts

**Domain Layer:**
- 14 domain projects organized by bounded context (Student, Teacher, Finance, etc.)
- Entity Framework generates entities from database schema
- ViewModels with `AbstractViewModel` pattern for UI binding
- Service locator pattern for cross-domain dependencies

**Data Access Layer:**
- ~500+ entity classes from IP database
- Separate HEIP database entities for external integration
- Generic Repository Pattern with `IRepository<T>` and `IBaseRepository<T>`
- Unit of Work pattern via `IUnitOfWork` interface
- Multi-context support (IP, HEIP) via `ContextManager`

**Application/Service Layer:**
- Three-level service inheritance: `BaseService<T>` → `BaseService<T1, T2>` → Domain services
- Standardized `IResult` return types
- CRUD orchestration with validation, logging, audit trails
- ViewModel ↔ Entity conversion

**Infrastructure Layer:**
- Helper utilities (logging, validation, extensions, caching)
- Validation framework (`ISelfValidation`, `IValidationRule`)
- Authorization via `IOpenDataPrincipal`
- GemBox.Document integration for exports

For detailed implementation patterns, code examples, and best practices, see [Layer-Details.md](Docs/Architecture/Layer-Details.md).

---

## 3. Key Design Patterns Used

> **📖 Detailed Implementation**: [Design-Patterns.md](Docs/Architecture/Design-Patterns.md)

### Pattern Overview

| Pattern | Primary Use Case | Key Components |
|---------|------------------|----------------|
| **Repository** | Data access abstraction | `IRepository<T>`, `IBaseRepository<T>` |
| **Unit of Work** | Transaction management | `IUnitOfWork`, `DbContextScope` |
| **Factory** | Object creation | `DbContextFactory`, `GenericRepositoryFactory` |
| **Service Locator** | DbContext retrieval | `ContextManager.GetObjectContext()` |
| **Template Method** | Service operations | `BaseService<T>` hierarchy |
| **Strategy** | Algorithm selection | Multiple DbContext, validation rules, export strategies |
| **Specification** | Business rules | `ISpecification<T>` for composable rules |
| **Adapter** | Data integration | Excel parsing, data source adapters, format converters |
| **Command** | Import operations | Deferred execution, undo/redo support |
| **Parser (YAML)** | Excel parsing | `ExcelToCommandParserService` with YAML specs |

### Architectural Highlights

**Repository + Unit of Work:**
```csharp
using (var scope = new DbContextScope())
{
    var repo = _factory.Create<STUDENT>();
    repo.Add(student);
    // Auto-commit on scope dispose
}
```

**Service Template Method:**
- `BaseService<T>` defines CRUD operation templates
- Subclasses override specific behaviors (validation, pre/post-processing)
- Ensures consistent operation contracts

**YAML-Driven Parser:**
- Type-safe Excel row parsing using Expression Trees
- Behavior defined in YAML specifications
- Performance-optimized for bulk operations

For detailed implementation patterns, usage examples, and best practices, see [Design-Patterns.md](Docs/Architecture/Design-Patterns.md).

---

## 4. ImportExcel/ExportExcel Functionality

> **📖 Detailed Implementation**: [ImportExcel-Implementation.md](Docs/Architecture/ImportExcel-Implementation.md)

### Overview

**ImportExcel:** Windows Forms application for importing Excel data into the system
**ExportExcel:** Export data to Excel for reporting and external consumption

### Key Components

| Component | Purpose | Key Technology |
|-----------|---------|----------------|
| **ExcelToCommandParserService** | Type-safe Excel parsing | Expression Trees, YAML specs |
| **AppServices** | Domain-specific import logic | Command pattern, Validation |
| **Queries** | Lookup services | University, History, Nation data |
| **ExportService** | Template-based exports | GemBox.Document |

### Import Workflow

```
Load Excel → Parse Rows → Validate → Map to Entities → Batch Insert
```

### ExcelToCommandParserService

**Core Innovation:** YAML-driven parser using Expression Trees for performance

**Design Principles:**
- Stateless domain service
- No infrastructure dependencies
- Type-safe command object binding
- Property or `HeaderAttribute` mapping

**YAML Specification:** Defines parser behavior independently of implementation

### Export Features

- Multiple formats (Excel, Word, PDF)
- Template-based generation
- ViewModel pattern with `ColumnSequence` attributes
- GemBox.Document integration

For complete implementation details, code examples, and best practices, see [ImportExcel-Implementation.md](Docs/Architecture/ImportExcel-Implementation.md).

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

### 7.4 YAML-Driven Specifications
**Decision:** Document service contracts in YAML (not just code)
**Rationale:** Source of truth for behavior; enables code generation; improves traceability
**Usage:** ExcelToCommandParserService, Transformer specifications

### 7.5 Service Inheritance Over Composition
**Decision:** Deep inheritance hierarchy for services (BaseService → DomainService → ConcreteService)
**Rationale:** Code reuse for common CRUD patterns; consistent operation contracts
**Risk:** Fragile base class problem; requires careful versioning

### 7.6 Unit of Work at Service Layer
**Decision:** Transaction management at service level, not repository level
**Rationale:** Supports multi-repository transactions; aligns with use case boundaries
**Implementation:** `IUnitOfWork` managed by DbContextScope

### 7.7 No Async/Await (Legacy Stack)
**Decision:** Synchronous operations in .NET Framework 4.8 codebase
**Rationale:** Legacy technology choice; works for internal apps; migration cost high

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

### 11.2 Key Improvements in Progress
- DDD aggregate roots and value objects
- Test-driven development
- YAML-based specifications for traceability
- Enhanced validation framework
- Improved logging and monitoring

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

---

## Conclusion

IP_Web is a mature, well-structured enterprise system managing critical higher education data for Taiwan's institutions. The layered architecture with DDD principles provides a solid foundation for managing complex educational workflows and data relationships. The consistent use of design patterns and clear architectural layering makes the codebase maintainable despite its scale.

Key strengths of IP_Web include the comprehensive Domain Layer organization by bounded contexts, the YAML-driven specifications for parser behavior, and Expression Tree-based parsing for performance-critical import operations. These demonstrate thoughtful, domain-driven engineering decisions that support long-term maintainability and evolution.

---

## Change Log

### Version 1.2 - 2026-01-15
**Restructured documentation for maintainability:**
- Extracted implementation details to sub-documents in `Docs/Architecture/`:
  - `Layer-Details.md` - Detailed layer implementations with code examples
  - `Design-Patterns.md` - Comprehensive pattern guide with usage examples
  - `ImportExcel-Implementation.md` - Excel import/export implementation details
- Simplified CLAUDE.md to focus on architectural overview
- Added cross-references to detailed implementation documents
- Maintained Chinese translation in CLAUDE_zh-TW.md

**Rationale:** Separate implementation details from architectural overview to improve readability and maintainability. Main document now provides high-level understanding, while sub-documents contain detailed technical specifications.

### Version 1.1 - 2026-01-15
**Removed obsolete components:**
- Removed all references to ServicesAndWebApps (modern microservices layer)
- Removed Section 2.5 "API/Web Layer (ServicesAndWebApps)"
- Removed Section 7.4 "Dual Architecture (Legacy + Microservices)"
- Removed Week 5 "Microservices Exploration" from learning path
- Removed SirdContinuingEducationAndExchangeStudents from ImportExcel structure
- Updated Conclusion to reflect current monolithic architecture focus
- Renumbered sections 7.5-7.8 to 7.4-7.7 after removal of dual architecture section

**Rationale:** ServicesAndWebApps, Archive, CICD, ConsoleApp1, and ContinuingEducationAndExchangeStudents.UnitTests are not part of the active codebase and were causing confusion in documentation.

### Version 1.0 - 2026-01-04
Initial comprehensive architecture documentation covering all layers, patterns, and workflows.

