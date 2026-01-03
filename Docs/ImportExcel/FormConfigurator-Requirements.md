# FormConfigurator Requirements

## What Is It?

The FormConfigurator architecture is a Strategy Pattern implementation that handles UI configuration for 26 different report types. It replaces a 208-line switch statement with individual, focused classes.

**Target Audience:** Developers who need to add or modify form configuration logic.

---

## Business Requirements

### Functional Requirements

**FR1: Configure Form Titles**
- Each report type must display appropriate title in form title bar
- Titles must be localized (Chinese text)
- Title must be visible before user interaction

**FR2: Configure Dynamic Controls**
- Some reports require ComboBox controls for user input
- ComboBoxes populated from database queries
- User selections stored for processing

**FR3: Handle Simple and Complex Configurations**
- Simple reports: Title only (21 reports)
- Complex reports: Title + ComboBox controls (5 reports)
- Both types use same interface

**FR4: Maintain UI Consistency**
- ComboBox positioning consistent across forms
- Event handlers properly attached
- Controls display in correct order

### Non-Functional Requirements

**NFR1: Maintainability**
- Adding new form configuration: < 5 minutes
- No changes to existing code when adding new configurations
- Each configuration isolated in single file

**NFR2: Separation of Concerns**
- UI configuration separate from processing logic
- Configuration separate from data access
- Dependencies passed via context object

**NFR3: Performance**
- Factory lookup: O(1) time complexity
- Configurator creation: < 5ms
- Database queries only when needed

**NFR4: Flexibility**
- Simple configurators don't need dependencies
- Complex configurators receive dependencies via context
- Easy to add new control types

---

## System Requirements

### Must Have

1. **Interface Contract** (`IFormConfigurator`)
   - Every configurator implements this interface
   - Two overloads for simple and complex cases
   - Guarantees consistent behavior

2. **Base Implementation** (`FormConfiguratorBase`)
   - Provides default behavior for simple configurators
   - Template method for complex configurators
   - No forced dependencies

3. **Context Object** (`FormConfigurationContext`)
   - Carries dependencies for complex configurators
   - Ignored by simple configurators
   - Contains database connection and event handlers

4. **Factory Creation** (`FormConfiguratorFactory`)
   - Single point of configurator instantiation
   - Type-safe creation
   - Registration validation

5. **Centralized Registration** (`FormConfiguratorConfiguration`)
   - All 26 configurators registered explicitly
   - Clear, readable registration code
   - No reflection needed (small count)

### Should Have

1. **Error Handling**
   - Graceful handling of missing configurators
   - Fall back to default title if configurator fails
   - Log configuration errors

2. **Context Validation**
   - Complex configurators validate context properties
   - Return early if dependencies missing
   - No exceptions thrown

### Nice to Have

1. **Declarative Configuration**
   - Define configurations in YAML/JSON
   - Generate configurator classes
   - Reduce manual coding

2. **Control Builder API**
   - Fluent API for control creation
   - Reduce boilerplate in complex configurators
   - Type-safe control configuration

---

## Configurator Types

### Simple Configurators (21 configurators)

**Characteristics:**
- Only set form title
- No controls added
- No dependencies needed

**Requirements:**
- Must inherit from `FormConfiguratorBase`
- Must implement `ReportType` and `FormTitle`
- No need to override `ConfigureControls()`

**Example Scenario:**
```
Report: HRSSV1
Configuration: Set title to "正式學籍在學學生、轉學生、延畢生人數、全學年均在國外"
Controls: None
Dependencies: None
```

### Complex Configurators (5 configurators)

**Characteristics:**
- Set form title AND add ComboBox controls
- ComboBoxes populated from database
- Event handlers attached

**Requirements:**
- Must inherit from `FormConfiguratorBase`
- Must implement `ReportType` and `FormTitle`
- Must override `ConfigureControls(container, context)`
- Must validate context properties
- Must create and configure ComboBox controls

**Example Scenario:**
```
Report: HRS14
Configuration:
  - Title: "畢業生人數統計表匯入作業"
  - ComboBox 1: Student status (from database)
  - ComboBox 2: Gender (from GenderCombo helper)
Dependencies: Database connection, event handler
```

---

## Usage Scenarios

### Scenario 1: Form Loads with Simple Configuration

**Actors:** System, FormConfigurator

**Flow:**
1. RptImportTime form loads
2. ShowFormName() called
3. Factory creates configurator for report type
4. Configurator returns title
5. No controls configured (default behavior)
6. Form displays with title

**Requirements Met:**
- FR1: Title displayed
- FR3: Simple configuration handled
- NFR2: Separation of concerns

### Scenario 2: Form Loads with Complex Configuration

**Actors:** System, FormConfigurator, Database

**Flow:**
1. RptImportTime form loads
2. ShowFormName() called
3. Factory creates configurator
4. Context object created with dependencies
5. Configurator validates context
6. Configurator queries database for ComboBox data
7. Configurator creates ComboBox controls
8. Configurator attaches event handlers
9. Configurator adds controls to form
10. Form displays with title and controls

**Requirements Met:**
- FR1: Title displayed
- FR2: Dynamic controls configured
- FR4: UI consistency maintained
- NFR2: Dependencies via context

### Scenario 3: Developer Adds Simple Configurator

**Actors:** Developer

**Flow:**
1. Developer creates configurator class
2. Developer implements ReportType and FormTitle
3. Developer adds registration line
4. Developer builds solution
5. New configuration immediately available

**Requirements Met:**
- NFR1: < 5 minutes to add
- NFR1: No changes to existing code
- NFR2: Simple remains simple

### Scenario 4: Developer Adds Complex Configurator

**Actors:** Developer

**Flow:**
1. Developer creates configurator class
2. Developer implements ReportType and FormTitle
3. Developer overrides ConfigureControls(container, context)
4. Developer adds ComboBox creation code
5. Developer adds registration line
6. Developer builds solution
7. New configuration with controls available

**Requirements Met:**
- NFR1: < 10 minutes to add (including controls)
- FR2: Dynamic controls supported
- NFR4: Easy to extend

---

## ComboBox Configuration Requirements

### Data Binding

**Requirements:**
- Query database via `context.AgentConnection.GetDataReader()`
- Bind DataTable to ComboBox.DataSource
- Set DisplayMember to visible column name
- Set ValueMember to ID column name
- Set SelectedIndex to -1 (no initial selection)

**Data Sources:**
- `SSYS_COMBOBOX_LIST` table filtered by DATA_TYPE
- Custom helper classes (e.g., `GenderCombo`)
- Must filter by ACTIVE='Y' where applicable

### Layout

**Requirements:**
- Position controls using absolute coordinates (Point)
- Standard spacing: 30 pixels vertical between controls
- X position typically 10 pixels from left
- First control at Y=30, second at Y=60, etc.

### Event Handling

**Requirements:**
- Attach `context.SelectionChangedHandler` to SelectedIndexChanged event
- Handler stores selected value in `context.DynamicArgList`
- Dictionary key is control Text property
- Dictionary value is control SelectedValue

### Validation

**Requirements:**
- Check `context != null` before use
- Check `context.AgentConnection != null` before database queries
- Check `context.SelectionChangedHandler != null` before attaching events
- Return early if validation fails
- Never throw exceptions

---

## Integration Requirements

### With RptImportTime

**Initialization:**
- Factory created in constructor
- All configurators registered before form load

**Runtime (Form Load):**
- Check `IsRegistered()` before `Create()`
- Extract `FormTitle` property
- Create `FormConfigurationContext` with dependencies
- Call `ConfigureControls()` with context
- Assign title to form.Text property
- Handle errors gracefully (fall back to default title)

### With Context Object

**Requirements:**
- Pass `Agent_Conn` for database queries
- Pass `EventHandler` for ComboBox events
- Pass `DynamicArgList` for storing selections
- All properties nullable (simple configurators ignore context)

### With UI Controls

**Requirements:**
- Add controls to specified GroupBox container
- Controls must be properly configured before adding
- Event handlers must be attached before adding
- Multiple controls added in top-to-bottom order

---

## Extension Points

### Adding New Control Types

**When:** Need to add controls other than ComboBox (e.g., DatePicker, TextBox)

**How:**
1. Extend `FormConfigurationContext` with new properties if needed
2. Create control in `ConfigureControls()` override
3. Configure control properties
4. Attach event handlers via context
5. Add to container

**Requirements:**
- Follow same validation pattern
- Use context for dependencies
- Maintain consistent positioning

### Custom Data Sources

**When:** ComboBox data from non-standard source

**How:**
1. Query data using context.AgentConnection
2. Format as DataTable
3. Bind to ComboBox normally

**Requirements:**
- Use same binding pattern
- Handle query errors gracefully
- Cache if appropriate

---

## Quality Attributes

### Simplicity
- Simple configurators are truly simple (2 properties)
- Complex configurators have clear structure
- Context object encapsulates complexity

### Consistency
- All ComboBoxes configured same way
- Event handlers work identically
- Positioning follows standard pattern

### Flexibility
- Easy to add new control types
- Context extensible without breaking existing code
- Simple and complex coexist naturally

### Maintainability
- Each configurator in separate file
- Clear naming conventions
- Minimal dependencies via context

---

## Constraints

### Technical Constraints
- Must work with Windows Forms GroupBox
- Must use existing ComboBox controls
- Must integrate with existing event handling
- Must query existing database tables

### UI Constraints
- Must maintain existing form layout
- Controls must not overlap
- Text must be Chinese localization
- Must work with existing themes

### Development Constraints
- Follow Strategy Pattern consistently
- Use Context Object for dependencies
- Manual registration (no reflection)
- Document complex configurators

---

## Acceptance Criteria

For the architecture:
✅ All 26 configurators implemented
✅ All configurators compile without errors
✅ All configurators registered correctly
✅ Factory creates all configurators successfully
✅ Simple configurators have no dependencies
✅ Complex configurators use context correctly
✅ No switch statements remain

For new configurators:
✅ Implements IFormConfigurator interface
✅ Inherits from FormConfiguratorBase
✅ Implements ReportType and FormTitle
✅ Registered in factory
✅ Simple: No controls added
✅ Complex: Controls configured via context
✅ Never throws exceptions

---

## Configuration Inventory

### By Category

**Student Reports (HRS):** 8 simple + 3 complex = 11 total
**Recruitment Reports (HRR):** 10 simple + 2 complex = 12 total
**Finance Reports (HRF):** 2 simple = 2 total
**Quality Reports (QS):** 1 simple = 1 total

**Total:** 21 simple + 5 complex = 26 configurators

### Complex Configurators Detail

1. **HRS14** - 畢業生人數統計表匯入作業
   - Student status ComboBox
   - Gender ComboBox

2. **HRS2** - 轉學生統計表匯入作業
   - Entry method ComboBox

3. **HRS14_1** - 延畢生人數統計表匯入作業
   - Student status ComboBox
   - Gender ComboBox

4. **HRR8** - 招生人數_報到人數表匯入作業
   - Admission method ComboBox

5. **HRR10** - 註冊率統計表匯入作業
   - Admission method ComboBox

---

## References

**For Implementation Details:**
- YAML Spec: `Domain/Services/FormConfigurator-Contracts.yaml`
- YAML Spec: `Domain/Services/FormConfigurator-Implementation.yaml`

**For Examples:**
- Existing Configurators: `ImportExcel/ReportProcessing/Configurators/`
- Base Class: `ImportExcel/ReportProcessing/FormConfiguratorBase.cs`

**For Architecture Context:**
- Overview: `Architecture-Overview.md`
- Quick Start: `Developer-Quickstart.md`
