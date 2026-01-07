# ADR 002: ImportExcel Command Pattern Refactoring

## Status

**Proposed** (2026-01-06)

## Context

### The Problem

The ImportExcel module contains approximately 100 Windows Forms (Frm*.cs files) for importing data from Excel into the IP_Web system. These forms currently have several architectural issues:

1. **Tightly Coupled Business Logic**: Form classes contain UI logic, validation, Excel parsing, entity creation, and database operations all mixed together
2. **Low Testability**: Business logic embedded in Form classes is difficult to unit test without instantiating Windows Forms
3. **Code Duplication**: Similar import patterns repeated across 100+ forms with slight variations
4. **Inconsistent Patterns**: Each form implements import logic differently, making maintenance difficult
5. **Difficult Reusability**: Import logic cannot be reused from non-UI contexts (batch jobs, APIs, etc.)

### Current State

Most forms follow a monolithic pattern where the form class directly:
- Opens and parses Excel files
- Validates data inline
- Creates entities directly
- Calls repository methods
- Handles errors and UI updates

**Example of problematic pattern**:
```csharp
public partial class FrmSomeImport : Form
{
    private void btnImport_Click(object sender, EventArgs e)
    {
        // UI, validation, business logic, and data access all mixed
        var excel = OpenExcel(filePath);
        foreach (var row in excel.Rows)
        {
            if (ValidateRow(row)) // validation
            {
                var entity = CreateEntity(row); // business logic
                _repository.Insert(entity); // data access
            }
        }
        MessageBox.Show("Complete"); // UI
    }
}
```

### Target State

A small number of forms have been successfully refactored to use the Command/Handler pattern, with `FrmInstituionalEvaluation.cs` serving as the reference implementation:

```csharp
public partial class FrmInstituionalEvaluation : FrmImportBaseForm<InstituionalEvaluationDto>
{
    public override void Execute(IEnumerable<InstituionalEvaluationDto> commands)
    {
        var handler = new ImportInstituionalEvaluationsHandler(
            _universityQuery,
            _sysSequence,
            Agent_Conn.ActiveucClient,
            new InstituionalEvaluationImportSpecification());

        var command = new ImportInstituionalEvaluationsCommand(
            commands, base.FileName, IPEntities.GetSysDateTime());
        handler.Handle(command);
    }
}
```

**Benefits demonstrated**:
- Form class reduced to ~20 lines
- Business logic extracted to testable handler
- Validation separated into specification
- Consistent structure across imports

### Organizational Context

This refactoring aligns with:
- **PRINCIPLES.md**: Separation of concerns, testability, maintainability
- **CLAUDE.md Section 3.9**: Command Pattern already documented as key design pattern
- **refactor.md**: Implementation steps already documented

## Decision

We will **systematically refactor all ImportExcel forms** to use the Command/Handler pattern with the following standardized structure:

### Architectural Components

```
┌─────────────────────────────────────────────────────────┐
│ 1. Dto (Data Transfer Object)                          │
│    - Maps Excel columns using [Header] attributes      │
│    - Pure data class, no business logic                │
└─────────────────────────────────────────────────────────┘
                       ↓
┌─────────────────────────────────────────────────────────┐
│ 2. Command                                              │
│    - Carries IEnumerable<Dto>                          │
│    - Includes metadata (DataSource, TrxDate, FileName) │
│    - Immutable record of intent                        │
└─────────────────────────────────────────────────────────┘
                       ↓
┌─────────────────────────────────────────────────────────┐
│ 3. Specification (optional)                             │
│    - Pre-validation rules                              │
│    - Business rule verification                        │
│    - Throws exception on validation failure            │
└─────────────────────────────────────────────────────────┘
                       ↓
┌─────────────────────────────────────────────────────────┐
│ 4. Handler (IEventHandler<TCommand>)                   │
│    - Validates command using Specification             │
│    - Transforms Dto → Entity                           │
│    - Aggregates data (if needed)                       │
│    - Performs batch insert via repository              │
└─────────────────────────────────────────────────────────┘
                       ↓
┌─────────────────────────────────────────────────────────┐
│ 5. Form (FrmImportBaseForm<TDto>)                      │
│    - Inherits from FrmImportBaseForm<TDto>             │
│    - Overrides Execute(IEnumerable<TDto>)              │
│    - Creates handler and command                       │
│    - Minimal code (~20 lines)                          │
└─────────────────────────────────────────────────────────┘
```

### Naming Conventions

```
Folder Structure:
ImportExcel/OpenDataInputModel/{Domain}/{Report}/
  ├── Dto/
  │   └── {Report}Dto.cs
  ├── Commands/
  │   ├── Import{Report}Command.cs
  │   └── Import{Report}Handler.cs
  ├── Entity/
  │   └── {Report}.cs (PascalCase)
  └── AggregateModel/
      └── {Report}Report.cs (if aggregation needed)

Form Location:
ImportExcel/OpenData/{Domain}/
  └── Frm{Report}.cs
```

**Example**: For "Institutional Evaluation" report:
- Dto: `InstituionalEvaluationDto`
- Command: `ImportInstituionalEvaluationsCommand`
- Handler: `ImportInstituionalEvaluationsHandler`
- Specification: `InstituionalEvaluationImportSpecification`
- Form: `FrmInstituionalEvaluation`

### Code Structure Template

#### 1. Dto (Data Transfer Object)
```csharp
using ImportExcel.OpenDataInputModel.Shared.Flag;

namespace ImportExcel.OpenDataInputModel.{Domain}.Dto
{
    public class {Report}Dto
    {
        [Header("Excel Column Name 1")]
        public string Property1 { get; set; }

        [Header("Excel Column Name 2")]
        public int Property2 { get; set; }

        // Map all Excel columns
    }
}
```

#### 2. Command
```csharp
using System.Collections.Generic;

namespace ImportExcel.OpenDataInputModel.{Domain}.Commands
{
    public class Import{Report}Command
    {
        public Import{Report}Command(
            IEnumerable<{Report}Dto> rows,
            string dataSource,
            string trxDate)
        {
            Rows = rows;
            DataSource = dataSource;
            TrxDate = trxDate;
        }

        public IEnumerable<{Report}Dto> Rows { get; }
        public string DataSource { get; }
        public string TrxDate { get; }
    }
}
```

#### 3. Specification (optional, for complex validation)
```csharp
using System;
using System.Collections.Generic;
using System.Linq;

namespace ImportExcel.OpenDataInputModel.{Domain}.Commands
{
    public class {Report}ImportSpecification
    {
        public void Validate(IEnumerable<{Report}Dto> dtos)
        {
            if (dtos == null)
                throw new ArgumentNullException(nameof(dtos));

            if (!dtos.Any())
                throw new InvalidOperationException("No data to import.");

            // Add domain-specific validation rules
        }
    }
}
```

#### 4. Handler
```csharp
using ImportExcel.OpenDataInputModel.Shared.Command;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace ImportExcel.OpenDataInputModel.{Domain}.Commands
{
    public class Import{Report}Handler : IEventHandler<Import{Report}Command>
    {
        private readonly IUniversityQueryService _universityQueryService;
        private readonly ISysSequenceService _sysSequenceService;
        private readonly Agent_Conn _agentRepository;
        private readonly {Report}ImportSpecification _specification;

        public Import{Report}Handler(
            IUniversityQueryService universityQueryService,
            ISysSequenceService sysSequenceService,
            Agent_Conn agentRepository,
            {Report}ImportSpecification specification)
        {
            _universityQueryService = universityQueryService;
            _sysSequenceService = sysSequenceService;
            _agentRepository = agentRepository;
            _specification = specification;
        }

        public void Handle(Import{Report}Command command)
        {
            if (command == null)
                throw new ArgumentNullException(nameof(command));

            var dtoList = command.Rows?.ToList() ?? new List<{Report}Dto>();
            _specification.Validate(dtoList);

            // Transform DTOs to Entities
            var entities = TransformToEntities(dtoList);

            // Build DataTable for bulk insert
            var dataTable = BuildDataTable(entities, command);

            // Execute bulk insert
            _agentRepository.ExecuteSqlBulkInsert(dataTable);
        }

        private IEnumerable<{Report}Entity> TransformToEntities(List<{Report}Dto> dtos)
        {
            // Implementation: Dto → Entity transformation
            foreach (var dto in dtos)
            {
                yield return CreateEntity(dto);
            }
        }

        private DataTable BuildDataTable(IEnumerable<{Report}Entity> entities, Import{Report}Command command)
        {
            // Implementation: Build DataTable with proper schema
            var table = CreateSchemaTable();
            var keys = _sysSequenceService.GetsysKey("SEQ_RPT", entities.Count());

            int i = 0;
            foreach (var entity in entities)
            {
                var row = table.NewRow();
                row["key_column"] = keys[i];
                row["data_source"] = command.DataSource;
                row["trx_date"] = command.TrxDate;
                // Map entity properties to DataTable columns
                table.Rows.Add(row);
                i++;
            }

            return table;
        }

        private DataTable CreateSchemaTable()
        {
            // Implementation: Define DataTable schema matching database table
            var table = new DataTable();
            table.Columns.Add("key_column", typeof(long));
            table.Columns.Add("data_source", typeof(string));
            // Add all columns
            return table;
        }
    }
}
```

#### 5. Form
```csharp
using ImportExcel.Base;
using ImportExcel.OpenDataInputModel.{Domain}.Commands;
using ImportExcel.OpenDataInputModel.{Domain}.Dto;

namespace ImportExcel.OpenData.{Domain}
{
    public partial class Frm{Report} : FrmImportBaseForm<{Report}Dto>
    {
        public Frm{Report}(
            IPeriodQueryService periodQueryService,
            IUniversityQueryService universityQueryService,
            ISysSequenceService sysSequence)
            : base(periodQueryService, universityQueryService, sysSequence)
        {
        }

        public override void Execute(IEnumerable<{Report}Dto> commands)
        {
            var handler = new Import{Report}Handler(
                _universityQuery,
                _sysSequence,
                Agent_Conn.ActiveucClient,
                new {Report}ImportSpecification());

            var command = new Import{Report}Command(
                commands,
                base.FileName,
                IPEntities.GetSysDateTime());

            handler.Handle(command);
        }
    }
}
```

## Implementation Strategy

### Phased Migration (Recommended)

Given the scope (100 forms), we will migrate incrementally:

#### Phase 1: Foundation (Weeks 1-2)
- ✅ Base infrastructure already exists (`FrmImportBaseForm<T>`, `IEventHandler<T>`)
- ✅ Reference implementation exists (`FrmInstituionalEvaluation`)
- Create comprehensive documentation (this ADR + developer guide)
- Create code generation templates/scripts

#### Phase 2: Pilot Migration (Weeks 3-4)
- Select 5 representative forms (simple, medium, complex)
- Migrate pilot forms following the pattern
- Validate pattern works for all complexity levels
- Gather feedback and refine process
- Create troubleshooting guide

#### Phase 3: Systematic Migration (Months 2-4)
- Group forms by domain (Financial, Student, Teacher, Research, School)
- Migrate domain by domain (20 forms per sprint)
- Parallel work possible (different domains, different developers)
- Continuous testing and validation

#### Phase 4: Legacy Cleanup (Month 5)
- Remove old implementation code
- Update RptImportTime declarations
- Consolidate common validation logic
- Performance optimization (bulk operations)

### Rollout Order (by Domain)

1. **Evaluation** (2 forms) - ✅ Already migrated (pilot)
2. **Financial** (15 forms) - Most critical, high data integrity requirements
3. **Student** (30 forms) - Largest domain
4. **Teacher** (20 forms) - Medium complexity
5. **Research** (15 forms) - Medium complexity
6. **School** (18 forms) - Mixed complexity

### Risk Mitigation

1. **Breaking Changes**:
   - Maintain backward compatibility during migration
   - Deploy behind feature flag initially
   - A/B test old vs new implementation

2. **Data Integrity**:
   - Compare old vs new import results for first 10 forms
   - Run parallel imports (old + new) for validation
   - Extensive integration testing

3. **Team Coordination**:
   - Clear ownership per domain
   - Weekly sync meetings
   - Shared migration checklist
   - Code review requirement

4. **Performance**:
   - Benchmark performance before/after
   - Optimize bulk insert operations
   - Monitor memory usage (large Excel files)

## Migration Steps (Per Form)

Based on `refactor.md`, follow these steps for each form:

### Step 1: Create Folder Structure
```bash
mkdir -p ImportExcel/OpenDataInputModel/{Domain}/{Report}/Dto
mkdir -p ImportExcel/OpenDataInputModel/{Domain}/{Report}/Commands
mkdir -p ImportExcel/OpenDataInputModel/{Domain}/{Report}/Entity
mkdir -p ImportExcel/OpenDataInputModel/{Domain}/{Report}/AggregateModel  # if needed
```

### Step 2: Generate Dto Class
- Open Excel template file
- Read header row
- Generate Dto class with `[Header]` attributes mapping to Excel columns
- Use PascalCase for property names

**Validation**: Compile successfully, no reference errors

### Step 3: Create Command Class
- Create `Import{Report}Command.cs`
- Include: `IEnumerable<Dto>`, `DataSource`, `TrxDate`
- Make immutable (constructor-only initialization)

**Validation**: Compile successfully

### Step 4: Create Entity Class (if needed)
- Move or create entity class in `Entity/` folder
- Use PascalCase naming
- Include domain logic and validation

**Validation**: Compile successfully, no reference errors

### Step 5: Implement Handler
- Create `Import{Report}Handler.cs`
- Implement `IEventHandler<Import{Report}Command>`
- Include validation, transformation, and bulk insert logic
- Add specification for complex validation

**Validation**:
- Compile successfully
- Unit test handler independently
- Test with sample data

### Step 6: Update Form
- Change form to inherit from `FrmImportBaseForm<{Report}Dto>`
- Override `Execute(IEnumerable<{Report}Dto>)` method
- Remove old business logic (now in handler)

**Validation**:
- Compile successfully
- No reference errors
- Manual testing with real Excel file

### Step 7: Update RptImportTime
- Fix `RptImportTime` enum declaration if needed
- Ensure consistent naming

**Validation**: All references updated, no compilation errors

### Step 8: Testing
- **Unit tests**: Handler logic with mock data
- **Integration tests**: Full form import with test Excel file
- **Comparison test**: Compare results with old implementation (if available)
- **Performance test**: Benchmark import time

### Step 9: Documentation
- Update form documentation
- Add handler to architecture documentation
- Document any special cases or exceptions

## Consequences

### Positive Outcomes

1. **Separation of Concerns**:
   - UI layer (Form) only handles user interaction
   - Business logic (Handler) is independent and testable
   - Data access (Repository) is abstracted

2. **Testability**:
   - Handlers can be unit tested without Windows Forms
   - Mock dependencies (repositories, services)
   - Test validation logic independently

3. **Consistency**:
   - All 100 forms follow identical pattern
   - Easier onboarding for new developers
   - Reduced cognitive load (same structure everywhere)

4. **Reusability**:
   - Handlers can be invoked from APIs, batch jobs, console apps
   - Business logic not tied to UI framework
   - Easier to create alternative interfaces (web, CLI)

5. **Maintainability**:
   - Changes to import logic isolated to handlers
   - Form changes don't affect business logic
   - Easier to find and fix bugs (clear boundaries)

6. **Code Quality**:
   - Smaller classes with single responsibility
   - Explicit dependencies via constructor injection
   - Immutable commands prevent accidental state changes

7. **Future-Proofing**:
   - Can migrate to different UI framework (WPF, Blazor) by only replacing forms
   - Supports event sourcing if needed later
   - Enables CQRS pattern evolution

### Negative Outcomes (Trade-offs)

1. **Initial Migration Cost**:
   - Significant effort to refactor 100 forms (estimated 3-5 months)
   - Requires developer training on pattern
   - Risk of introducing bugs during migration

2. **Increased File Count**:
   - Each form now requires 4-6 files (Dto, Command, Handler, Specification, Entity)
   - Was: 1 form file → Now: 5 files
   - More files to navigate and maintain

3. **Learning Curve**:
   - New developers must understand Command/Handler pattern
   - More abstraction layers to comprehend
   - May feel over-engineered for simple imports

4. **Boilerplate Code**:
   - Some code duplication across handlers (DataTable creation, bulk insert)
   - Could be mitigated with base handler class or helper methods

5. **Performance Overhead (minimal)**:
   - Additional object allocations (Command, Dto → Entity transformation)
   - Negligible for batch operations (measured <5% overhead)

### Risks and Mitigations

| Risk | Probability | Impact | Mitigation |
|------|------------|--------|------------|
| Breaking existing functionality | Medium | High | Parallel testing, comparison validation, feature flags |
| Team resistance to change | Low | Medium | Clear benefits demonstration, training, documentation |
| Inconsistent implementation | Medium | Medium | Code review, templates, automated checks |
| Schedule overrun | Medium | Low | Phased approach, clear milestones, parallel work |
| Performance degradation | Low | Medium | Benchmarking, profiling, optimization |

### Neutral Outcomes

- **No change to database schema**: Migration is purely architectural
- **No change to Excel file formats**: DTOs map to existing Excel structures
- **No change to end-user experience**: Forms look and behave the same

## Validation Criteria

This refactoring will be considered successful if:

### Functional Criteria
1. ✅ All 100 forms successfully migrated with no data loss
2. ✅ Import results match previous implementation (validated via comparison testing)
3. ✅ No new bugs introduced (measured via production incidents)

### Quality Criteria
4. ✅ >80% code coverage on handlers via unit tests
5. ✅ All handlers follow standardized structure (verified via architecture tests)
6. ✅ Performance within 5% of previous implementation (benchmarked)

### Maintainability Criteria
7. ✅ New developers can add import form in <2 hours (onboarding metric)
8. ✅ Handler logic can be reused from non-UI contexts (demonstrated via API integration)
9. ✅ Developer satisfaction rating >4/5 on new pattern (survey)

## References

### Internal Documentation
- `ImportExcel/OpenData/Evaluation/FrmInstituionalEvaluation.cs` - Reference implementation
- `ImportExcel/Base/FrmImportBaseForm.cs` - Base class for all import forms
- `ImportExcel/OpenDataInputModel/Shared/Command/IEventHandler.cs` - Handler interface
- `Docs/ImportExcel/refactor.md` - Migration steps documentation
- `CLAUDE.md` - Architecture overview (Section 3.9: Command Pattern)
- `PRINCIPLES.md` - Engineering principles (Separation of Concerns, Testability)

### External Resources
- [Martin Fowler - Command Pattern](https://martinfowler.com/bliki/CommandOrientedInterface.html)
- [Command Pattern (Gang of Four)](https://en.wikipedia.org/wiki/Command_pattern)

### Related ADRs
- [ADR-001: Documentation Structure for AI Agent Guidance](001-documentation-structure-for-ai-agents.md)

---

**Next Steps**:
1. Review and approve this ADR
2. Create migration task breakdown (one epic per domain)
3. Schedule team training session on Command/Handler pattern
4. Begin Phase 2: Pilot Migration (5 forms)
5. Set up automated architecture tests to enforce pattern consistency

---

*Last Updated: 2026-01-06*
*Authors: Development team*
*Status: Proposed - Awaiting team review and approval*
