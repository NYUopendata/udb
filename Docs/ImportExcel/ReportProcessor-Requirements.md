# ReportProcessor Requirements

## What Is It?

The ReportProcessor architecture is a Strategy Pattern implementation that handles the processing of 114 different report types. It replaces a 715-line switch statement with individual, focused classes.

**Target Audience:** Developers who need to add or modify report processing logic.

---

## Business Requirements

### Functional Requirements

**FR1: Process Multiple Report Types**
- System must support 114 different report types
- Each report type has unique processing logic
- Processing must complete within acceptable time (< 30 seconds per report)

**FR2: Handle Dynamic Arguments**
- Reports may require additional parameters from UI (ComboBox selections)
- Arguments passed as key-value dictionary
- Missing arguments should be validated before processing

**FR3: Provide Clear Error Messages**
- Success and failure must be distinguishable
- Error messages must be human-readable and specific
- Errors must be logged for troubleshooting

**FR4: Maintain Data Integrity**
- Reports must process completely or not at all (transaction integrity)
- Database operations must be atomic where applicable
- Failed reports must not leave partial data

### Non-Functional Requirements

**NFR1: Maintainability**
- Adding new report type: < 10 minutes
- No changes to existing code when adding new reports (Open/Closed Principle)
- Each report's logic isolated in single file

**NFR2: Testability**
- Each report processor independently testable
- Mock dependencies for unit testing
- Test coverage potential: 100%

**NFR3: Performance**
- Factory lookup: O(1) time complexity
- Processor creation: < 10ms
- No memory leaks from repeated processor creation

**NFR4: Reliability**
- No exceptions thrown to caller
- All errors captured in Result object
- Graceful degradation on missing processors

---

## System Requirements

### Must Have

1. **Interface Contract** (`IReportProcessor`)
   - Every processor implements this interface
   - Guarantees consistent behavior across all reports
   - Enables polymorphic processing

2. **Base Implementation** (`ReportProcessorBase`)
   - Provides common validation logic
   - Handles exception wrapping
   - Implements Result pattern

3. **Factory Creation** (`ReportProcessorFactory`)
   - Single point of processor instantiation
   - Supports dependency injection for complex processors
   - Validates processor registration

4. **Type-Safe Error Handling** (`Result`)
   - Distinguish success from failure without exceptions
   - Provide structured error information
   - Support error chaining for debugging

5. **Centralized Registration** (`ReportProcessorConfiguration`)
   - All processors registered at startup
   - Auto-discovery for simple processors
   - Manual registration for complex processors with dependencies

### Should Have

1. **Validation Framework**
   - Base validation in `ReportProcessorBase.ValidateArguments()`
   - Override capability for custom validation
   - Consistent validation error messages

2. **Logging Infrastructure**
   - Error logging in `ReportProcessorBase.HandleError()`
   - Override capability for custom logging
   - Diagnostic information for troubleshooting

### Nice to Have

1. **Async Support**
   - Async processing for long-running reports
   - Task-based API (`Task<Result>`)
   - Cancellation token support

2. **Metrics Collection**
   - Processing time tracking
   - Success/failure rates
   - Performance monitoring

---

## Processor Types

### Simple Processors (103 processors)

**Characteristics:**
- No external dependencies
- Only need access to form class
- Parameterless constructor

**Requirements:**
- Must inherit from `ReportProcessorBase`
- Must implement `ReportType`, `FormName`, and `ProcessInternal`
- Automatically discovered via reflection

**Example Scenario:**
```
Report: AccountingBalanceSheet
Processing: Create form, call ProcessSummary(), done
Dependencies: None
Registration: Automatic
```

### Complex Processors (11 processors)

**Characteristics:**
- Require external services (database queries, business logic)
- Constructor dependencies injected
- Manual registration required

**Requirements:**
- Must inherit from `ReportProcessorBase`
- Must accept dependencies in constructor
- Store dependencies in readonly fields
- Explicitly registered in `ReportProcessorConfiguration`

**Example Scenario:**
```
Report: SIRD_JOINT_DUAL_DEGREE_STUDENTS_STATISTICS
Processing: Query university data, validate against business rules, create form
Dependencies: IUniversityQueryService, IEduSystemQueryService, IPeriodQueryService, Agent_Conn
Registration: Manual with dependency injection
```

---

## Usage Scenarios

### Scenario 1: User Processes Standard Report

**Actors:** End user, RptImportTime, ReportProcessor

**Flow:**
1. User selects report type from menu
2. User clicks "OK" button
3. RptImportTime calls `ProcessDate()`
4. ProcessDate checks if processor registered
5. Factory creates appropriate processor
6. Processor validates arguments
7. Processor executes report logic
8. Processor returns Result
9. System displays success/error message to user

**Requirements Met:**
- FR1: Multiple report types supported
- FR2: Dynamic arguments handled
- FR3: Clear error messages
- NFR4: Reliable error handling

### Scenario 2: Developer Adds New Simple Report

**Actors:** Developer

**Flow:**
1. Developer creates new processor class
2. Developer implements three abstract members
3. Developer builds solution
4. System auto-discovers processor via reflection
5. New report immediately available

**Requirements Met:**
- NFR1: < 10 minutes to add
- NFR1: No changes to existing code
- NFR2: Independently testable

### Scenario 3: Developer Adds Complex Report with Dependencies

**Actors:** Developer

**Flow:**
1. Developer creates processor with constructor dependencies
2. Developer implements three abstract members
3. Developer adds manual registration in `ReportProcessorConfiguration`
4. Developer builds solution
5. New report available with dependencies injected

**Requirements Met:**
- NFR1: < 10 minutes to add (with registration)
- NFR1: Dependencies explicitly declared
- NFR2: Dependencies mockable for testing

### Scenario 4: Report Processing Fails

**Actors:** End user, System

**Flow:**
1. User initiates report processing
2. Processor validates arguments
3. Validation fails (missing required field)
4. Processor returns `Result.Fail("Missing field X")`
5. System logs error message
6. System displays error to user
7. No partial data written to database

**Requirements Met:**
- FR3: Clear, specific error message
- FR4: Data integrity maintained
- NFR4: Graceful error handling

---

## Integration Requirements

### With RptImportTime

**Initialization:**
- Factory must be created in constructor
- All processors registered before form load
- Dependencies resolved at registration time

**Runtime:**
- Check `IsRegistered()` before `Create()`
- Handle both success and failure Results
- Display appropriate messages to user

### With Form Classes

**Requirements:**
- Forms must accept `DynamicArgList` property
- Forms must implement `ProcessSummary()` method
- Forms responsible for database operations

### With Result Pattern

**Requirements:**
- Never throw exceptions from `Process()` method
- Always return valid Result object
- Provide specific error messages
- Include exception details when applicable

---

## Extension Points

### Adding Custom Validation

**When:** Report requires specific argument validation

**How:** Override `ValidateArguments()` method

**Requirements:**
- Call `base.ValidateArguments()` first
- Return early if base validation fails
- Return `Result.Fail()` with specific message
- Return `Result.Ok()` if all checks pass

### Adding Custom Error Handling

**When:** Report needs special error logging or notification

**How:** Override `HandleError()` method

**Requirements:**
- Log errors appropriately
- Send notifications if needed
- Do not throw exceptions

### Adding Pre/Post Processing

**When:** Report needs setup or cleanup

**How:** Add logic at start/end of `ProcessInternal()`

**Requirements:**
- Cleanup in finally block if needed
- Do not swallow exceptions
- Return cleanly on errors

---

## Quality Attributes

### Correctness
- All report types process correctly
- No data loss or corruption
- Validation catches invalid inputs

### Reliability
- No unhandled exceptions
- Graceful degradation on errors
- Clear error reporting

### Maintainability
- Each processor in separate file
- Clear naming conventions
- Minimal dependencies

### Testability
- Each processor independently testable
- Dependencies injectable/mockable
- Validation testable separately

### Performance
- Factory lookup O(1)
- No memory leaks
- Acceptable processing time

---

## Constraints

### Technical Constraints
- Must work with .NET Framework 4.8
- Must integrate with Windows Forms
- Must use Entity Framework 6
- Must maintain backward compatibility with existing forms

### Business Constraints
- Cannot modify existing database schema
- Must preserve all 114 report types
- Must maintain identical user experience
- Zero downtime deployment required

### Development Constraints
- Follow existing coding standards
- Maintain SOLID principles
- Use Strategy Pattern consistently
- Document all complex processors

---

## Acceptance Criteria

For the architecture:
✅ All 114 processors implemented
✅ All processors compile without errors
✅ All processors registered correctly
✅ Factory creates all processors successfully
✅ Result pattern used throughout
✅ No switch statements remain

For new processors:
✅ Implements IReportProcessor interface
✅ Inherits from ReportProcessorBase
✅ Implements three abstract members
✅ Registered in factory (auto or manual)
✅ Returns Result (never throws)
✅ Includes unit tests (for Phase 6)

---

## References

**For Implementation Details:**
- YAML Spec: `Domain/Services/ReportProcessor-Contracts.yaml`
- YAML Spec: `Domain/Services/ReportProcessor-Implementation.yaml`

**For Examples:**
- Existing Processors: `ImportExcel/ReportProcessing/Processors/`
- Base Class: `ImportExcel/ReportProcessing/ReportProcessorBase.cs`

**For Architecture Context:**
- Overview: `Architecture-Overview.md`
- Quick Start: `Developer-Quickstart.md`
