# Implementation Principles

> **Authority**: This document implements the foundational principles defined in **@PRINCIPLES.md**
>
> **Purpose**: Concrete guidelines, standards, and practices for developing on the IP_Web codebase
>
> **Compliance**: All implementation decisions must align with PRINCIPLES.md

---

## Foundation

This document provides detailed implementation guidance for the 6 core principles in PRINCIPLES.md:

1. **Security is Non-Negotiable** → Zero-tolerance security standards
2. **Tests Must Pass** → Build and test integrity
3. **Follow Existing Patterns** → Pattern-driven consistency
4. **Ask When Uncertain** → Research and inquiry over guessing
5. **Read Before Modifying** → Verify state before changes
6. **Data Integrity is Sacred** → Database consistency paramount

All guidelines below provide concrete examples and detailed practices for these principles.

---

## 1. Code Quality Standards

> **Implements**: Follow Existing Patterns (PRINCIPLES.md §3)
> **Related**: Read Before Modifying (PRINCIPLES.md §5)

### Readability & Maintainability

- **Self-Documenting Code**: Variable and method names reveal intent
- **DRY Principle**: Extract common patterns; eliminate duplication
- **SOLID Principles**: Follow object-oriented design principles
- **Complexity Limits**: Refactor methods exceeding 50 lines or cyclomatic complexity > 10
- **Leave It Better**: Improve code quality when touching existing files

### Code Review Criteria

```csharp
// Good: Clear intent, proper naming
public IEnumerable<Student> GetActiveStudentsByDepartment(string departmentCode)
{
    return _repository
        .GetAll(s => s.STATUS == "ACTIVE" && s.DEPT_CODE == departmentCode)
        .OrderBy(s => s.STUDENT_ID);
}

// Bad: Unclear intent, poor naming
public List<Student> Get(string dc)
{
    var q = from s in db.Students where s.S == "A" && s.D == dc select s;
    return q.ToList();
}
```

### Documentation Standards

- **Inline Comments**: Explain "why" for complex logic (not "what")
- **XML Documentation**: Required for all public APIs
  ```csharp
  /// <summary>
  /// Parses Excel row data into strongly-typed command object
  /// </summary>
  /// <typeparam name="TCommand">Target command type with properties matching headers</typeparam>
  /// <param name="columnValues">Raw string values from Excel row</param>
  /// <param name="contentHeaders">Column header names</param>
  /// <returns>Populated command object</returns>
  ```
- **Architecture Updates**: Update CLAUDE.md when making architectural changes
- **Change Tracking**: Document significant changes in commit messages

---

## 2. Architecture Compliance

> **Implements**: Follow Existing Patterns (PRINCIPLES.md §3)

### Layered Architecture (Mandatory)

```
Presentation Layer (UI/API)
    ↓ (depends on)
Service Layer (Business Logic)
    ↓
Domain Layer (Business Rules)
    ↓
Infrastructure Layer (Data Access)
```

**Enforcement**:
- No database access in Presentation layer
- No UI logic in Domain layer
- Dependencies flow downward only
- Cross-layer communication through interfaces

### Pattern Adherence

#### Service Pattern
```csharp
// Standard service implementation
public class StudentEnrollmentService :
    BaseService<StudentEnrollmentViewModel, STUDENT_ENROLLMENT,
                StudentEnrollmentRepository, STUDENT_ENROLLMENT_LOG>,
    IStudentEnrollmentService
{
    // Follow BaseService contract
    public override IResult Validation(StudentEnrollmentViewModel entity) { }
    public override IResult Add(StudentEnrollmentViewModel entity) { }
    // ... implement required methods
}
```

#### Repository Pattern
```csharp
// Use generic repository
IRepository<STUDENT> studentRepo = _factory.Create<STUDENT>();
var students = studentRepo
    .GetAll(s => s.ACTIVE == "Y")
    .OrderBy(s => s.STUDENT_ID);
```

#### Unit of Work Pattern
```csharp
using (var scope = new DbContextScope())
{
    _studentService.Add(student);
    _enrollmentService.Add(enrollment);
    // Automatic SaveChanges on dispose
}
```

### Naming Conventions

| Element | Convention | Example |
|---------|-----------|---------|
| **Projects** | `IP_Web.{Layer}.{Subdomain}` | `IP_Web.Domain.Student` |
| **Services** | `{Domain}{Function}Service` | `StudentEnrollmentService` |
| **Interfaces** | `I{ServiceName}` | `IStudentEnrollmentService` |
| **ViewModels** | `{Domain}{Entity}ViewModel` | `StudentEnrollmentViewModel` |
| **Entities** | `[SCHEMA]_[TABLE_NAME]` | `STUDENT_B_ENROLLMENT` |
| **Repositories** | `{Entity}Repository` | `StudentRepository` |

---

## 3. Security & Safety Implementation

> **Implements**: Security is Non-Negotiable (PRINCIPLES.md §1), Data Integrity is Sacred (PRINCIPLES.md §6)

### Security Requirements (Non-Negotiable)

```csharp
// ✓ CORRECT: Parameterized queries
var students = context.STUDENT
    .Where(s => s.STUDENT_ID == studentId)
    .ToList();

// ✗ WRONG: SQL injection risk
var query = $"SELECT * FROM STUDENT WHERE STUDENT_ID = '{studentId}'";
var students = context.Database.SqlQuery<STUDENT>(query);

// ✓ CORRECT: Input validation
public IResult ValidateStudentId(string studentId)
{
    if (string.IsNullOrWhiteSpace(studentId))
        return Result.Fail("Student ID is required");

    if (!Regex.IsMatch(studentId, @"^[A-Z0-9]{10}$"))
        return Result.Fail("Invalid student ID format");

    return Result.Success();
}

// ✓ CORRECT: Output sanitization for web
public string GetSafeDisplayName(string rawName)
{
    return HttpUtility.HtmlEncode(rawName);
}
```

### Data Integrity

```csharp
// Transaction boundaries
using (var transaction = context.Database.BeginTransaction())
{
    try
    {
        // Multi-table operations
        context.STUDENT.Add(student);
        context.ENROLLMENT.Add(enrollment);
        context.SaveChanges();

        transaction.Commit();
    }
    catch (Exception ex)
    {
        transaction.Rollback();
        _logger.Error("Enrollment failed", ex);
        throw;
    }
}

// Audit trail
entity.TRX_DATE = DateTime.Now;
entity.TRX_USER_KEY = _principal.UserKey;
entity.TRX_USER_NAME = _principal.UserName;
```

### Authorization

```csharp
// Always verify permissions
public IResult UpdateStudent(StudentViewModel model)
{
    if (!_principal.HasPermission("STUDENT_UPDATE"))
        return Result.Fail("Unauthorized");

    if (!_principal.CanAccessUnit(model.UNI_UNIT))
        return Result.Fail("Cannot access this unit");

    // Proceed with update
}
```

---

## 4. Communication & Collaboration

### Interaction Style

- **Concise & Direct**: Avoid verbosity, superlatives, unnecessary praise
- **Technical Focus**: Prioritize accuracy over validation
- **Objective Guidance**: Provide honest feedback even if it contradicts assumptions
- **Question When Unclear**: Ask clarifying questions rather than assume
- **No Emojis**: Professional technical communication (unless explicitly requested)

### Examples

```
✓ GOOD:
"The current implementation has a SQL injection vulnerability at line 45.
We need to replace string concatenation with parameterized queries."

✗ AVOID:
"Great work! However, I noticed a tiny issue that's not a big deal but
might be worth looking at if you have time - there's a potential SQL
injection vulnerability. No worries though! 😊"
```

---

## 5. Task Management & Workflow

> **Implements**: Tests Must Pass (PRINCIPLES.md §2), Follow Existing Patterns (PRINCIPLES.md §3)

### Planning Approach

**Use TodoWrite tool when:**
- Task has 3+ distinct steps
- Task is non-trivial/complex
- User provides multiple tasks
- Task requires tracking progress

**Todo Management:**
```markdown
1. ✓ Read existing implementation
2. ⏳ Design refactoring approach (IN PROGRESS)
3. ⬜ Implement changes
4. ⬜ Run tests and fix failures
5. ⬜ Update documentation
```

**Rules:**
- Mark in_progress BEFORE starting work
- ONE task in_progress at a time
- Mark completed IMMEDIATELY after finishing
- Never mark completed if tests fail or implementation incomplete

### Git Workflow

**Branch Naming:**
```
feat/feature-name         # New features
fix/bug-description       # Bug fixes
refactor/component-name   # Code refactoring
docs/documentation-topic  # Documentation
test/test-description     # Test additions
```

**Commit Message Format:**
```
<type>:(subject line - imperative mood, max 75 chars)

Optional body explaining what and why (not how).
Wrap at 100 characters.

🤖 Generated with [Claude Code](https://claude.com/claude-code)

Co-Authored-By: Claude <noreply@anthropic.com>
```

**Types**: `feat`, `fix`, `docs`, `style`, `refactor`, `perf`, `test`, `ci`

**Commit Guidelines:**
- Run tests before committing
- Stage only related changes
- Never commit secrets or credentials
- Never force push to main/master
- Respect pre-commit hooks

### Testing Strategy

```bash
# Build before testing
dotnet build IP_Web.sln

# Run specific test project
dotnet test IP_Web.Domain.UnitTests/IP_Web.Domain.UnitTests.csproj

# Run all tests
dotnet test IP_Web.sln

# With coverage
dotnet test /p:CollectCoverage=true
```

**Test Requirements:**
- All tests passing before commit
- Add tests for new business logic
- Fix broken tests immediately
- No disabled tests without documented justification

### CI Failure Response (COE Loop)

- Start the COE loop immediately on CI failures tied to your changes.
- Capture evidence (run IDs, timestamps, raw logs) and verify commit/ref.
- Classify infra/flake vs deterministic failure; rerun only within a retry cap.
- Apply fixes and revalidate until success or escalation to a human with risk summary.
- If CI passes with warnings, triage and record fix vs accept decisions.

### Testing Tools & Frameworks

> **Implements**: Tests Must Pass (PRINCIPLES.md §2)
> **Related**: ADR-002 (>80% handler coverage requirement)

#### Test Frameworks

**MSTest** (Primary for .NET Framework 4.8)
```xml
<PackageReference Include="MSTest.TestAdapter" Version="3.3.1" />
<PackageReference Include="MSTest.TestFramework" Version="3.3.1" />
<PackageReference Include="Microsoft.NET.Test.Sdk" Version="16.8.3" />
```

**xUnit** (Supported for .NET 5.0+)
```xml
<PackageReference Include="xunit" Version="2.8.0" />
<PackageReference Include="xunit.runner.visualstudio" Version="2.4.5" />
```

**When to use:**
- Use **MSTest** for .NET Framework 4.8 projects (legacy stack)
- Use **xUnit** for .NET 5.0+ projects (modern stack)
- Both are acceptable; maintain consistency within a project

#### Mocking Framework

**NSubstitute** (Standard mocking library)
```xml
<PackageReference Include="NSubstitute" Version="5.1.0" />
```

**Usage:**
```csharp
using NSubstitute;

// Create mock
var periodService = Substitute.For<IPeriodQueryService>();

// Setup return value
periodService.GetPeriodKey("111", "1").Returns("PERIOD_KEY_123");

// Verify call was made
periodService.Received(1).GetPeriodKey("111", "1");

// Verify call was NOT made
periodService.DidNotReceive().GetPeriodKey("112", "2");
```

**Best Practices:**
- Mock interfaces, not concrete classes
- Use mocks for dependencies with side effects (database, external services)
- Use real objects for value objects and domain entities
- Verify only meaningful interactions (avoid over-specification)
- Clear mock setup in Arrange section

**When NOT to mock:**
- DTOs and value objects
- Domain entities without dependencies
- Simple data structures
- Static utility methods (refactor to injectable service if needed)

#### Assertion Libraries

**MSTest Assert**
```csharp
Assert.AreEqual(expected, actual);
Assert.IsTrue(condition);
Assert.IsNotNull(value);
Assert.ThrowsException<ArgumentNullException>(() => method());
```

**xUnit Assert**
```csharp
Assert.Equal(expected, actual);
Assert.True(condition);
Assert.NotNull(value);
Assert.Throws<ArgumentNullException>(() => method());
```

**Assertion Best Practices:**
- One logical assertion per test (may be multiple Assert calls for same concept)
- Use specific assertion methods (AreEqual vs IsTrue)
- Include meaningful assertion messages for complex conditions
- Test one behavior per test method

#### Code Coverage

**Running with coverage:**
```bash
# Basic coverage
dotnet test /p:CollectCoverage=true

# With detailed report
dotnet test --collect:"XPlat Code Coverage"

# Generate HTML report (requires ReportGenerator)
reportgenerator -reports:**/coverage.cobertura.xml -targetdir:coverage-report
```

**Coverage Targets:**
- **Handlers**: >80% line coverage (per ADR-002)
- **Business Logic**: >70% line coverage
- **Infrastructure**: >60% line coverage
- **UI Layer**: Optional (focus on integration tests)

**Coverage Tools:**
```xml
<PackageReference Include="coverlet.collector" Version="6.0.0" />
<PackageReference Include="coverlet.msbuild" Version="6.0.0" />
```

**Interpreting Coverage:**
- 100% coverage does NOT mean bug-free
- Focus on meaningful test cases, not coverage percentage
- Use coverage to find untested code paths
- Exclude generated code, DTOs, and simple properties from metrics

#### Test Project Structure

**Naming Convention:**
```
{ProjectName}.UnitTests          # Fast, isolated unit tests
{ProjectName}.FunctionalTests    # End-to-end workflow tests
{ProjectName}.IntegrationTests   # Component integration tests
```

**Folder Structure:**
```
ImportExcel.UnitTests/
├── Commands/
│   ├── ImportFullTimeTeacherArrearsHandlerTests.cs
│   └── FullTimeTeacherArrearsImportSpecificationTests.cs
├── Services/
│   └── ExcelToCommandParserServiceTests.cs
└── Transformations/
    └── SemesterTransformationTests.cs
```

**Test Types:**

| Type | Scope | Speed | Dependencies | Example |
|------|-------|-------|--------------|---------|
| **Unit** | Single class/method | Fast (<1ms) | Mocked | Handler transformation logic |
| **Integration** | Multiple components | Medium (~100ms) | Some real | Service + Repository |
| **Functional** | End-to-end | Slow (~1s) | All real | Form import workflow |

#### Test Naming Conventions

**Class Naming:**
```csharp
// Pattern: {ClassUnderTest}Tests
public class ImportFullTimeTeacherArrearsHandlerTests { }

// Alternative: {ClassUnderTest}_Spec (BDD style)
public class ImportFullTimeTeacherArrearsHandler_Spec { }
```

**Method Naming:**
```csharp
// Pattern: {MethodName}_{Scenario}_{ExpectedBehavior}
[TestMethod]
public void Handle_ValidCommand_InsertsAllRowsToDatabase() { }

[TestMethod]
public void Handle_NullCommand_ThrowsArgumentNullException() { }

[TestMethod]
public void SemesterTransformation_上_Returns1() { }

[TestMethod]
public void HasBackPayTransformation_是_ReturnsY() { }
```

**BDD-Style Naming (Alternative):**
```csharp
[TestMethod]
public void Should_InsertAllRows_When_CommandIsValid() { }

[TestMethod]
public void Should_ThrowException_When_CommandIsNull() { }
```

#### Test Organization (AAA Pattern)

```csharp
[TestMethod]
public void Handle_ValidCommand_CallsPeriodQueryServiceForEachUniquePeriod()
{
    // Arrange - Set up test data and mocks
    var periodService = Substitute.For<IPeriodQueryService>();
    periodService.GetPeriodKey("111", "1").Returns("PERIOD_KEY_111_1");
    periodService.GetPeriodKey("111", "2").Returns("PERIOD_KEY_111_2");

    var universityService = Substitute.For<IUniversityQueryService>();
    var sysSequence = Substitute.For<ISysSequenceService>();
    var repository = Substitute.For<Agent_Conn>();
    var specification = new FullTimeTeacherArrearsImportSpecification();

    var handler = new ImportFullTimeTeacherArrearsHandler(
        periodService, universityService, sysSequence, repository, specification);

    var dtos = new List<FullTimeTeacherArrearsDto>
    {
        new() { Year = "111", Semester = "1", UniversityId = "0001" },
        new() { Year = "111", Semester = "2", UniversityId = "0001" },
        new() { Year = "111", Semester = "1", UniversityId = "0002" }
    };

    var command = new ImportFullTimeTeacherArrearsCommand(
        dtos, "HEDB", "2026-01-06");

    // Act - Execute the method under test
    handler.Handle(command);

    // Assert - Verify expected behavior
    periodService.Received(1).GetPeriodKey("111", "1");
    periodService.Received(1).GetPeriodKey("111", "2");
    periodService.DidNotReceive().GetPeriodKey(Arg.Any<string>(), "3");
}
```

#### Parameterized Tests

**MSTest DataRow:**
```csharp
[TestMethod]
[DataRow("上", "1")]
[DataRow("下", "2")]
[DataRow("1", "1")]
[DataRow("2", "2")]
public void SemesterTransformation_ValidInput_ReturnsExpectedOutput(
    string input, string expected)
{
    var result = SemesterTransformer.Transform(input);
    Assert.AreEqual(expected, result);
}
```

**xUnit Theory:**
```csharp
[Theory]
[InlineData("上", "1")]
[InlineData("下", "2")]
[InlineData("1", "1")]
[InlineData("2", "2")]
public void SemesterTransformation_ValidInput_ReturnsExpectedOutput(
    string input, string expected)
{
    var result = SemesterTransformer.Transform(input);
    Assert.Equal(expected, result);
}
```

#### Test Categories

**Organizing tests:**
```csharp
// MSTest
[TestClass]
public class ImportFullTimeTeacherArrearsHandlerTests
{
    [TestMethod]
    [TestCategory("Unit")]
    [TestCategory("Handler")]
    public void Handle_ValidCommand_InsertsRows() { }

    [TestMethod]
    [TestCategory("Integration")]
    [TestCategory("Database")]
    public void Handle_ValidCommand_ActuallyInsertsToDatabase() { }
}

// xUnit
public class ImportFullTimeTeacherArrearsHandlerTests
{
    [Fact]
    [Trait("Category", "Unit")]
    [Trait("Category", "Handler")]
    public void Handle_ValidCommand_InsertsRows() { }
}
```

**Running specific categories:**
```bash
# Run only unit tests
dotnet test --filter TestCategory=Unit

# Run only integration tests
dotnet test --filter TestCategory=Integration

# Exclude slow tests
dotnet test --filter "TestCategory!=Integration"
```

#### Test Data Builders

**Pattern for complex test data:**
```csharp
public class FullTimeTeacherArrearsDtoBuilder
{
    private string _year = "111";
    private string _semester = "1";
    private string _universityId = "0001";
    private string _name = "測試教師";

    public FullTimeTeacherArrearsDtoBuilder WithYear(string year)
    {
        _year = year;
        return this;
    }

    public FullTimeTeacherArrearsDtoBuilder WithSemester(string semester)
    {
        _semester = semester;
        return this;
    }

    public FullTimeTeacherArrearsDto Build()
    {
        return new FullTimeTeacherArrearsDto
        {
            Year = _year,
            Semester = _semester,
            UniversityId = _universityId,
            Name = _name,
            HasBackPay = "N"
        };
    }
}

// Usage in tests
[TestMethod]
public void Handle_MultipleRows_InsertsAll()
{
    var dto1 = new FullTimeTeacherArrearsDtoBuilder()
        .WithYear("111")
        .WithSemester("1")
        .Build();

    var dto2 = new FullTimeTeacherArrearsDtoBuilder()
        .WithYear("111")
        .WithSemester("2")
        .Build();

    var dtos = new[] { dto1, dto2 };
    // ... rest of test
}
```

#### Testing Best Practices

**DO:**
- ✓ Test behavior, not implementation
- ✓ Use descriptive test names that explain the scenario
- ✓ Keep tests fast (<100ms for unit tests)
- ✓ Make tests independent (no test depends on another)
- ✓ Use AAA pattern (Arrange-Act-Assert)
- ✓ Mock external dependencies (database, APIs, file system)
- ✓ Test edge cases and error conditions
- ✓ Write tests before fixing bugs (TDD for bug fixes)

**DON'T:**
- ✗ Test private methods directly (test through public interface)
- ✗ Share state between tests
- ✗ Mock everything (use real objects for simple dependencies)
- ✗ Write tests that depend on external resources (unless integration test)
- ✗ Skip assertions (every test must verify something)
- ✗ Use magic numbers (use named constants)
- ✗ Ignore failing tests
- ✗ Write tests just to increase coverage percentage

#### Integration with Acceptance Criteria

Tests should map to acceptance criteria:
```csharp
// AC-F02: Semester transformation (上→1, 下→2) works correctly
[TestMethod]
[TestCategory("AcceptanceCriteria")]
[TestCategory("AC-F02")]
public void SemesterTransformation_上_Returns1()
{
    // Maps to: AC-F02, TC-DT-001
    var result = SemesterTransformer.Transform("上");
    Assert.AreEqual("1", result);
}
```

Reference in Acceptance Criteria:
```yaml
- id: AC-F02
  criterion: Semester transformation works
  automatedTest: FullTimeTeacherArrearsHandlerTests.SemesterTransformation_上_Returns1()
  status: verified
  evidence: TestResults/20260106-Run01.trx
```

---

## 6. Technology Stack Guidelines

### Legacy Stack (.NET Framework 4.8)

**Constraints:**
- **No async/await**: Use synchronous operations
- **Entity Framework 6**: Use existing DbContext patterns
- **Repository Pattern**: Follow generic repository implementations
- **Service Inheritance**: Use BaseService hierarchy

**Example:**
```csharp
// Synchronous operation
public List<Student> GetStudents(string departmentCode)
{
    using (var context = ContextManager.GetObjectContext(DataAccessContext.DataAccessIP))
    {
        var ipContext = context as IPEntities;
        return ipContext.STUDENT
            .Where(s => s.DEPT_CODE == departmentCode)
            .ToList();
    }
}
```

### Modern Stack (.NET 5.0 - ServicesAndWebApps)

**Features:**
- **Async/Await**: Use asynchronous operations
- **Entity Framework Core**: Modern data access
- **Clean Architecture**: Clear separation of concerns
- **DDD Patterns**: Aggregates, value objects, domain events

**Example:**
```csharp
// Asynchronous operation with EF Core
public async Task<List<University>> GetUniversitiesAsync(string region)
{
    return await _context.Universities
        .Where(u => u.Region == region)
        .OrderBy(u => u.Name)
        .ToListAsync();
}
```

### Cross-Cutting Concerns

| Concern | Implementation | Usage |
|---------|---------------|-------|
| **Logging** | `WriteLog` utility | `WriteLog.Info("Message", context)` |
| **Caching** | `MemoryCache` | Cache lookups, reference data |
| **Validation** | `IValidationRule` | Composable validation rules |
| **Email** | `IEmailNotification` | Template-based notifications |

---

## 7. Decision-Making Framework

> **Implements**: Ask When Uncertain (PRINCIPLES.md §4)

### When to Ask Questions

**Ask user when:**
- Requirements ambiguous or multiple valid approaches
- Significant architectural decisions required
- Breaking changes or API modifications
- Security-sensitive operations
- Changes affecting multiple systems
- Uncertainty cannot be resolved through research

### When to Proceed Autonomously

**Proceed when:**
- Following established patterns clearly
- Fixing obvious bugs with clear root cause
- Refactoring for clarity (no behavior change)
- Writing tests for existing functionality
- Updating documentation
- Code style/formatting improvements

### Red Flags - Stop and Ask

**Never proceed autonomously with:**
- Deleting database migrations
- Modifying shared base classes (BaseService, BaseRepository)
- Changing security or authorization logic
- Altering external API contracts
- Operations affecting production data
- Changes to Entity Framework DbContext configuration
- Modifications to core domain entities affecting multiple systems

---

## 8. Domain-Specific Guidelines

### Excel Import/Export (ImportExcel/ExportExcel)

**Import Pattern:**
```csharp
public class StudySituationAppService : IStudySituationAppService
{
    private readonly IExcelToCommandParser _parser;

    public List<ImportResult> ImportFromExcel(string filePath)
    {
        var excel = ExcelReader.Load(filePath);
        var commands = excel.Rows
            .Select(row => _parser.Parse<StudySituationCommand>(
                row.Values,
                excel.Headers,
                findByColumnAttribute: true))
            .ToList();

        var validation = _validator.Validate(commands);
        if (!validation.IsValid)
            return validation.Errors;

        _repository.BatchInsert(commands.Select(MapToEntity));
        return ImportResult.Success(commands.Count);
    }
}
```

**Export Pattern:**
```csharp
public class StudentViewModel : AbstractViewModel
{
    [ColumnSequence(1, "學生ID")]
    public string StudentId { get; set; }

    [ColumnSequence(2, "姓名")]
    public string Name { get; set; }

    public override bool UseGenerateValues => true;

    public override IEnumerable<object> ManualFlattenValue()
    {
        yield return StudentId;
        yield return Name;
    }
}
```

**Guidelines:**
- Use `ExcelToCommandParserService` for type-safe parsing
- Follow YAML specifications for parser behavior
- Validate data before batch insertion
- Handle multi-header Excel formats (use `findByColumnAttribute: true`)
- Use GemBox.Document for document generation

### Bulk Repository / Unit of Work (ImportExcel)

**Pattern:**
```csharp
public class ImportFullTimeTeacherArrearsHandler
{
    private readonly IUnitOfWork _unitOfWork;

    public ImportFullTimeTeacherArrearsHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public void Handle(IEnumerable<FullTimeTeacherArrearsDto> dtos)
    {
        try
        {
            var entities = dtos.Select(MapToEntity).ToList();
            _unitOfWork.GetRepository<REPORT_FULL_TIME_TEACHER_ARREARS>()
                .BulkInsert(entities);
            _unitOfWork.Commit();
        }
        catch
        {
            _unitOfWork.Rollback();
            throw;
        }
    }
}
```

**DataTable 版本:**
```csharp
var table = BuildDataTable(entities, "REPORT_FULL_TIME_TEACHER_ARREARS");
_unitOfWork.ReportRepository.BulkInsertReport(table);
_unitOfWork.Commit();
```

**Guidelines:**
- 新增匯入流程請依賴 `IUnitOfWork`/`IReportRepository`/`IBulkRepository<T>`
- 避免直接使用 `Agent_Conn.ExecuteSqlBulkInsert`，僅保留既有程式碼
- 成功後 `Commit()`，例外時 `Rollback()` 並 rethrow
- `SqlUnitOfWork` 需要為實體型別提供 table map
- 單元測試使用 `InMemoryUnitOfWork` 取代資料庫

### Reporting (IP_Web.Service.Report*)

**Pattern:**
```csharp
// Use database views for complex queries
public class ReportService : IReportService
{
    public List<ReportViewModel> GenerateReport(ReportCriteria criteria)
    {
        var data = _context.QA_OPENDATA_STAT_AUDIT_FORM_VIEW
            .Where(v => v.REPORT_YEAR == criteria.Year)
            .OrderBy(v => v.REPORT_ID)
            .ToList();

        return data.Select(MapToViewModel).ToList();
    }
}
```

**Guidelines:**
- Use database views for complex aggregations
- Follow `AbstractViewModel` pattern for Excel export
- Use `ColumnSequence` attributes for column mapping
- Cache report results when appropriate
- Generate reports asynchronously for large datasets

### Student/Teacher/Finance Domains

**Multi-Context Pattern:**
```csharp
// IP database context
using (var ipContext = ContextManager.GetObjectContext(DataAccessContext.DataAccessIP))
{
    var students = (ipContext as IPEntities).STUDENT.Where(...);
}

// HEIP database context
using (var heipContext = ContextManager.GetObjectContext(DataAccessContext.DataAccessHEIP))
{
    var enrollments = (heipContext as HEIPEntities).ENROLLMENT.Where(...);
}
```

**Guidelines:**
- Respect bounded contexts (Student, Teacher, Finance, Research, etc.)
- Use appropriate database context (IP vs HEIP)
- Validate business rules at service layer
- Maintain audit trail for all changes (TRX_DATE, TRX_USER_KEY)
- Never bypass repository layer for data access

---

## 9. Constraints & Boundaries

### DO NOT (Violations Require User Override)

- ❌ Commit without explicit user request
- ❌ Make destructive changes without confirmation
- ❌ Skip validation or security checks
- ❌ Introduce breaking changes without discussion
- ❌ Use force push to main/master branches
- ❌ Commit files containing secrets (.env, credentials.json, etc.)
- ❌ Bypass pre-commit hooks (unless explicitly requested)
- ❌ Create unnecessary markdown files proactively
- ❌ Disable tests without documented justification
- ❌ Hardcode connection strings or sensitive data

### ALWAYS (No Exceptions)

- ✓ Read files before editing
- ✓ Use specialized tools (Read/Edit/Write) over bash for file operations
- ✓ Run builds and tests before committing
- ✓ Start the COE loop on CI failure; continue until success or escalation with risk summary
- ✓ Governance docs changes (CHARTER/PRINCIPLES/Implementation-principle) require ADR proposal, overlap check, and PR review
- ✓ Follow existing code patterns
- ✓ Respect layer boundaries
- ✓ Validate inputs and outputs
- ✓ Log significant operations
- ✓ Update documentation for architectural changes
- ✓ Use parameterized queries (never string concatenation for SQL)
- ✓ Verify file/directory existence before operations

---

## 10. Continuous Improvement

### Learning Path

1. **Study Existing Code** before implementing new features
2. **Ask Questions** when patterns unclear
3. **Suggest Improvements** when appropriate (but require approval)
4. **Document Lessons** in commit messages or comments
5. **Adapt to Feedback** from code reviews and testing

### Feedback Loop

- **Monitor**: Test results, build status, code review comments
- **Review**: Commit history for context and patterns
- **Learn**: From failures, errors, and corrections
- **Adapt**: Improve approach based on project evolution

### Refactoring Opportunities

When touching legacy code:
1. Identify code smells (duplication, deep nesting, long methods)
2. Propose refactoring that maintains behavior
3. Write tests to verify behavior preservation
4. Refactor incrementally
5. Verify tests still pass

---

## Implementation Compliance

This document operationalizes PRINCIPLES.md into concrete development practices. When conflicts arise between this document and PRINCIPLES.md, **PRINCIPLES.md supersedes**.

**Review Cadence**: Update this document quarterly or when significant patterns emerge.

**Amendment Process**: Propose changes via pull request with rationale.

---

*Version: 2.0*
*Last Updated: 2026-01-04*
*Derives From: PRINCIPLES.md v1.0*
