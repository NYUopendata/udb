# ImportExcel/ExportExcel - Implementation Details

> **Parent Document**: [CLAUDE.md](../../CLAUDE.md)
> **Purpose**: Detailed implementation guide for Excel import/export functionality

---

## 4.1 ImportExcel Project Structure

**Purpose:** Windows Forms application for importing Excel data into the system

### Project Organization

```
ImportExcel/
├── OpenDataInputModel/
│   ├── Shared/Services/
│   │   ├── ExcelToCommandParserService.cs      # Core parser
│   │   └── IExcelToCommandParser.cs            # Parser interface
│   ├── Student/                                  # Student domain imports
│   │   ├── SirdStudySituation/
│   │   ├── DepartmentRegistrationRate/
│   │   └── AppService/
│   ├── Finance/                                  # Finance domain imports
│   ├── Teacher/                                  # Teacher domain imports
│   └── Research/                                 # Research domain imports
├── Tool/
│   ├── DictService.cs                           # Dictionary utilities
│   └── ExportService.cs                         # Export functionality
├── Queries/
│   ├── UniversityQueryService.cs                # University lookups
│   ├── HistoryQueryService.cs                   # Historical data queries
│   ├── NationQueryService.cs                    # Nation/country data
│   └── OpenData/UniversityContactQueryService.cs
└── UlistInputModel/                             # University list imports
    └── AppService/
        ├── IUlistAppService.cs
        └── UlistAppService.cs
```

---

## 4.2 ExcelToCommandParserService Architecture

### YAML Specification (v1.1.0)

**Location:** `Docs/ImportExcel/Domain/Services/ExcelToCommandParserService.yaml`
**Status:** Planned/target path for the YAML spec as part of the ImportExcel documentation migration. Update this note once the file is created or relocated.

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

### Implementation Pattern

```csharp
public sealed class ExcelToCommandParserService : IExcelToCommandParser
{
    public TCommand Parse<TCommand>(
        string[] columnValues,
        string[] contentHeaders,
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
            string rawValue = FindColumnValue(
                property, contentHeaders, columnValues, findByColumnAttribute);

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

### Design Constraints

| Constraint | Rationale |
|------------|-----------|
| **Stateless Service** | No instance state; thread-safe |
| **No Infrastructure Dependencies** | Domain service purity |
| **Expression Tree Usage** | Avoids repeated reflection overhead |
| **Missing Columns Ignored** | Graceful handling of incomplete data |

### Command Object Pattern

```csharp
// Define command with HeaderAttribute for Excel mapping
public class StudySituationCommand
{
    [Header("學年度")]
    public string Year { get; set; }

    [Header("學期")]
    public string Semester { get; set; }

    [Header("學校代碼")]
    public string UniversityId { get; set; }

    [Header("在學學生數")]
    public int StudentCount { get; set; }
}
```

---

## 4.3 App Services Pattern

Each domain (Student, Finance, Teacher, etc.) follows consistent AppService pattern:

### Interface Definition

```csharp
public interface IStudySituationAppService
{
    List<ImportResult> ImportFromExcel(string filePath);
    ValidationResult ValidateData(StudySituationCommand[] commands);
    void BatchInsert(StudySituationCommand[] commands);
}
```

### Implementation Pattern

```csharp
public class StudySituationAppService : IStudySituationAppService
{
    private readonly ExcelToCommandParserService _parser;
    private readonly IRepository<STUDENT_STUDY_SITUATION> _repository;
    private readonly IValidationService _validation;

    public List<ImportResult> ImportFromExcel(string filePath)
    {
        // 1. Load Excel file
        var excel = LoadExcelFile(filePath);
        var headers = excel.Headers;
        var commands = new List<StudySituationCommand>();

        // 2. Parse each row to command
        foreach (var row in excel.Rows)
        {
            var cmd = _parser.Parse<StudySituationCommand>(
                row.Values, headers, findByColumnAttribute: true);
            commands.Add(cmd);
        }

        // 3. Validate commands
        var validationResults = _validation.Validate(commands);
        if (!validationResults.IsValid)
            return validationResults.Errors;

        // 4. Map to entities and insert
        _repository.BatchInsert(MapToEntities(commands));
        return ImportResult.Success(commands.Count);
    }
}
```

### Import Workflow

```
┌─────────────────┐
│  Load Excel     │
│  (GemBox/NPOI)  │
└────────┬────────┘
         ↓
┌─────────────────┐
│  Parse Rows     │
│  (Parser)       │
└────────┬────────┘
         ↓
┌─────────────────┐
│  Validate Data  │
│  (Validation)   │
└────────┬────────┘
         ↓
┌─────────────────┐
│  Map to Entity  │
│  (Mapper)       │
└────────┬────────┘
         ↓
┌─────────────────┐
│  Batch Insert   │
│  (Repository)   │
└─────────────────┘
```

---

## 4.4 ExportExcel Project Structure

**Purpose:** Export data to Excel for reporting and external consumption

### Key Features

| Feature | Implementation |
|---------|----------------|
| **Multiple Formats** | Excel, Word, PDF via GemBox.Document |
| **Template-Based** | Pre-defined templates for consistent output |
| **Data Aggregation** | On-the-fly data transformation |
| **Schema-Driven** | YAML/JSON configuration for export rules |

### Project Organization

```
ExportExcel/
├── Teachers/                    # Teacher data exports
├── Students/                    # Student data exports
├── Finance/                     # Financial reports
├── Reports/                     # Generic report exporters
│   └── (Report-specific exporters)
├── Templates/                   # Export templates
│   └── (Excel/Word templates)
└── Services/
    ├── ExportService           # Core export service
    ├── ReportExporter          # Report generation
    └── TemplateProcessor       # Template engine
```

### Export Pattern

```csharp
public class StudentExportService
{
    private readonly IReportTemplatePrinter _printer;

    public void ExportToExcel(IEnumerable<StudentViewModel> students, string outputPath)
    {
        // 1. Load template
        var template = LoadTemplate("StudentReport.xlsx");

        // 2. Bind data
        var dataTable = BuildDataTable(students);

        // 3. Generate file
        _printer.Print(template, dataTable, outputPath);
    }

    private DataTable BuildDataTable(IEnumerable<StudentViewModel> students)
    {
        var table = new DataTable();

        // Add columns from ViewModel's ColumnSequence attributes
        AddColumnsFromAttributes<StudentViewModel>(table);

        // Add rows
        foreach (var student in students)
        {
            var row = table.NewRow();
            PopulateRow(row, student);
            table.Rows.Add(row);
        }

        return table;
    }
}
```

### ViewModel Export Pattern

```csharp
public class StudentViewModel : AbstractViewModel
{
    [ColumnSequence(1, "學生ID")]
    public string StudentId { get; set; }

    [ColumnSequence(2, "姓名")]
    public string Name { get; set; }

    [ColumnSequence(3, "科系")]
    public string Department { get; set; }

    public override bool UseGenerateValues => true;

    public override IEnumerable<object> ManualFlattenValue()
    {
        yield return StudentId;
        yield return Name;
        yield return Department;
    }
}
```

---

## 4.5 Integration with GemBox.Document

### Document Generation

```csharp
public class ReportGenerator
{
    public void GenerateReport(ReportData data, string outputPath)
    {
        using (var document = DocumentModel.Load("Template.docx"))
        {
            // Replace placeholders
            document.Content.Replace("{{Title}}", data.Title);
            document.Content.Replace("{{Date}}", DateTime.Now.ToString("yyyy-MM-dd"));

            // Insert tables
            var table = document.Sections[0].Blocks.OfType<Table>().First();
            PopulateTable(table, data.Rows);

            // Save
            document.Save(outputPath);
        }
    }
}
```

---

## 4.6 Error Handling & Validation

### Import Validation

```csharp
public class ImportValidator
{
    public ValidationResult Validate(IEnumerable<CommandBase> commands)
    {
        var errors = new List<ValidationError>();

        foreach (var command in commands)
        {
            // Required field validation
            ValidateRequiredFields(command, errors);

            // Business rule validation
            ValidateBusinessRules(command, errors);

            // Cross-reference validation
            ValidateForeignKeys(command, errors);
        }

        return new ValidationResult(errors);
    }

    private void ValidateRequiredFields(CommandBase command, List<ValidationError> errors)
    {
        var properties = command.GetType().GetProperties()
            .Where(p => p.GetCustomAttribute<RequiredAttribute>() != null);

        foreach (var prop in properties)
        {
            var value = prop.GetValue(command);
            if (value == null || string.IsNullOrWhiteSpace(value.ToString()))
            {
                errors.Add(new ValidationError(
                    $"{prop.Name} is required",
                    prop.Name
                ));
            }
        }
    }
}
```

### Error Result Format

```csharp
public class ImportResult
{
    public bool Success { get; set; }
    public int RowsProcessed { get; set; }
    public int RowsSucceeded { get; set; }
    public int RowsFailed { get; set; }
    public List<RowError> Errors { get; set; }
}

public class RowError
{
    public int RowNumber { get; set; }
    public string Column { get; set; }
    public string ErrorMessage { get; set; }
    public string RawValue { get; set; }
}
```

---

## 4.7 Performance Considerations

### Batch Processing

```csharp
public class BatchImportService
{
    private const int BATCH_SIZE = 1000;

    public void ImportLargeFile(string filePath)
    {
        var excel = LoadExcelFile(filePath);
        var batch = new List<Command>();

        foreach (var row in excel.Rows)
        {
            var command = _parser.Parse<Command>(row.Values, excel.Headers);
            batch.Add(command);

            if (batch.Count >= BATCH_SIZE)
            {
                ProcessBatch(batch);
                batch.Clear();
            }
        }

        // Process remaining
        if (batch.Any())
            ProcessBatch(batch);
    }

    private void ProcessBatch(List<Command> batch)
    {
        using (var transaction = _context.Database.BeginTransaction())
        {
            try
            {
                _repository.BulkInsert(batch.Select(MapToEntity));
                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }
    }
}
```

### Memory Management

- Use streaming for large files
- Process in batches to limit memory footprint
- Dispose resources properly (Excel readers, DbContext)

---

## 4.8 Testing Strategy

### Parser Tests

```csharp
[TestClass]
public class ExcelToCommandParserServiceTests
{
    [TestMethod]
    public void Parse_ValidData_ReturnsCommand()
    {
        // Arrange
        var parser = new ExcelToCommandParserService();
        var headers = new[] { "學年度", "學期", "學校代碼" };
        var values = new[] { "112", "1", "0001" };

        // Act
        var command = parser.Parse<StudySituationCommand>(values, headers, true);

        // Assert
        Assert.AreEqual("112", command.Year);
        Assert.AreEqual("1", command.Semester);
        Assert.AreEqual("0001", command.UniversityId);
    }
}
```

### Integration Tests

```csharp
[TestClass]
public class ImportIntegrationTests
{
    [TestMethod]
    public void ImportFromExcel_ValidFile_InsertsAllRows()
    {
        // Arrange
        var service = new StudySituationAppService(/*...*/);
        var testFile = "TestData/StudySituation_Valid.xlsx";

        // Act
        var result = service.ImportFromExcel(testFile);

        // Assert
        Assert.IsTrue(result.All(r => r.Success));
        Assert.AreEqual(10, _repository.Count());
    }
}
```

---

## Best Practices

### DO
✓ Use ExcelToCommandParserService for type-safe parsing
✓ Follow YAML specifications for parser behavior
✓ Validate data before batch insertion
✓ Handle multi-header Excel formats with `findByColumnAttribute: true`
✓ Use GemBox.Document for professional document generation
✓ Process large files in batches
✓ Provide detailed error messages with row/column information

### DON'T
✗ Parse Excel data manually with string manipulation
✗ Skip validation for performance
✗ Load entire large files into memory
✗ Expose parser exceptions directly to UI
✗ Hardcode column mappings

---

*Last Updated: 2026-01-15*
