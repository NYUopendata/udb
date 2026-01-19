# ImportExcel/ExportExcel - 實作詳情

> **父文件**：[CLAUDE.md](../../CLAUDE.md)
> **目的**：Excel 匯入/匯出功能的詳細實作指南

---

## 4.1 ImportExcel 專案結構

**用途：** 用於將 Excel 資料匯入系統的 Windows Forms 應用程式

### 專案組織

```
ImportExcel/
├── OpenDataInputModel/
│   ├── Shared/Services/
│   │   ├── ExcelToCommandParserService.cs      # 核心解析器
│   │   ├── IExcelToCommandParser.cs             # 解析器介面
│   │   └── ExcelToCommandParserService.yaml     # YAML 規格
│   ├── Student/                                  # 學生領域匯入
│   │   ├── SirdStudySituation/
│   │   ├── DepartmentRegistrationRate/
│   │   └── AppService/
│   ├── Finance/                                  # 財務領域匯入
│   ├── Teacher/                                  # 教師領域匯入
│   └── Research/                                 # 研究領域匯入
├── Tool/
│   ├── DictService.cs                           # 字典工具
│   └── ExportService.cs                         # 匯出功能
├── Queries/
│   ├── UniversityQueryService.cs                # 大學查詢
│   ├── HistoryQueryService.cs                   # 歷史資料查詢
│   ├── NationQueryService.cs                    # 國家資料
│   └── OpenData/UniversityContactQueryService.cs
└── UlistInputModel/                             # 大學清單匯入
    └── AppService/
        ├── IUlistAppService.cs
        └── UlistAppService.cs
```

---

## 4.2 ExcelToCommandParserService 架構

### YAML 規格 (v1.1.0)

**位置：** `ImportExcel/OpenDataInputModel/Shared/Services/ExcelToCommandParserService.yaml`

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

### 實作模式

```csharp
public sealed class ExcelToCommandParserService : IExcelToCommandParser
{
    public TCommand Parse<TCommand>(
        string[] columnValues,
        string[] contentHeaders,
        bool findByColumnAttribute = false)
        where TCommand : class, new()
    {
        // 1. 使用反射建立實例
        var newExpression = Expression.New(typeof(TCommand));
        var bindings = new List<MemberBinding>();

        // 2. 對每個屬性找到對應欄位
        foreach (var property in targetType.GetProperties())
        {
            // 透過 HeaderAttribute 或屬性名稱對應
            string rawValue = FindColumnValue(
                property, contentHeaders, columnValues, findByColumnAttribute);

            if (rawValue == null) continue; // 遺失欄位

            // 3. 使用 TypeDescriptor 進行型別轉換
            var converter = TypeDescriptor.GetConverter(property.PropertyType);
            var converted = converter.ConvertFrom(trimmed); // 包含錯誤處理

            // 4. 使用 Expression Tree 建立成員繫結
            bindings.Add(Expression.Bind(property,
                Expression.Constant(converted, property.PropertyType)));
        }

        // 5. 編譯表達式並執行
        var memberInit = Expression.MemberInit(newExpression, bindings);
        return memberInit.Compile()();
    }
}
```

### 設計限制

| 限制 | 理由 |
|------|------|
| **無狀態服務** | 無實例狀態；執行緒安全 |
| **無基礎設施相依性** | 領域服務純粹性 |
| **使用 Expression Tree** | 避免重複反射開銷 |
| **遺失欄位被忽略** | 優雅處理不完整資料 |

### Command 物件模式

```csharp
// 使用 HeaderAttribute 定義 command 以對應 Excel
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

## 4.3 App Services 模式

每個領域（Student、Finance、Teacher 等）遵循一致的 AppService 模式：

### 介面定義

```csharp
public interface IStudySituationAppService
{
    List<ImportResult> ImportFromExcel(string filePath);
    ValidationResult ValidateData(StudySituationCommand[] commands);
    void BatchInsert(StudySituationCommand[] commands);
}
```

### 實作模式

```csharp
public class StudySituationAppService : IStudySituationAppService
{
    private readonly ExcelToCommandParserService _parser;
    private readonly IRepository<STUDENT_STUDY_SITUATION> _repository;
    private readonly IValidationService _validation;

    public List<ImportResult> ImportFromExcel(string filePath)
    {
        // 1. 載入 Excel 檔案
        var excel = LoadExcelFile(filePath);
        var headers = excel.Headers;
        var commands = new List<StudySituationCommand>();

        // 2. 將每列解析為 command
        foreach (var row in excel.Rows)
        {
            var cmd = _parser.Parse<StudySituationCommand>(
                row.Values, headers, findByColumnAttribute: true);
            commands.Add(cmd);
        }

        // 3. 驗證 commands
        var validationResults = _validation.Validate(commands);
        if (!validationResults.IsValid)
            return validationResults.Errors;

        // 4. 對應至實體並插入
        _repository.BatchInsert(MapToEntities(commands));
        return ImportResult.Success(commands.Count);
    }
}
```

### 匯入工作流程

```
┌─────────────────┐
│  載入 Excel     │
│  (GemBox/NPOI)  │
└────────┬────────┘
         ↓
┌─────────────────┐
│  解析列         │
│  (Parser)       │
└────────┬────────┘
         ↓
┌─────────────────┐
│  驗證資料       │
│  (Validation)   │
└────────┬────────┘
         ↓
┌─────────────────┐
│  對應至實體     │
│  (Mapper)       │
└────────┬────────┘
         ↓
┌─────────────────┐
│  批次插入       │
│  (Repository)   │
└─────────────────┘
```

---

## 4.4 ExportExcel 專案結構

**用途：** 將資料匯出至 Excel 供報表與外部使用

### 關鍵特色

| 特色 | 實作 |
|------|------|
| **多種格式** | 透過 GemBox.Document 支援 Excel、Word、PDF |
| **範本基礎** | 預先定義的範本以確保輸出一致性 |
| **資料聚合** | 即時資料轉換 |
| **結構描述驅動** | YAML/JSON 配置匯出規則 |

### 專案組織

```
ExportExcel/
├── Teachers/                    # 教師資料匯出
├── Students/                    # 學生資料匯出
├── Finance/                     # 財務報表
├── Reports/                     # 通用報表匯出器
│   └── (Report-specific exporters)
├── Templates/                   # 匯出範本
│   └── (Excel/Word templates)
└── Services/
    ├── ExportService           # 核心匯出服務
    ├── ReportExporter          # 報表產生
    └── TemplateProcessor       # 範本引擎
```

### 匯出模式

```csharp
public class StudentExportService
{
    private readonly IReportTemplatePrinter _printer;

    public void ExportToExcel(IEnumerable<StudentViewModel> students, string outputPath)
    {
        // 1. 載入範本
        var template = LoadTemplate("StudentReport.xlsx");

        // 2. 繫結資料
        var dataTable = BuildDataTable(students);

        // 3. 產生檔案
        _printer.Print(template, dataTable, outputPath);
    }

    private DataTable BuildDataTable(IEnumerable<StudentViewModel> students)
    {
        var table = new DataTable();

        // 從 ViewModel 的 ColumnSequence 屬性新增欄位
        AddColumnsFromAttributes<StudentViewModel>(table);

        // 新增列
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

### ViewModel 匯出模式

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

## 4.5 與 GemBox.Document 整合

### 文件產生

```csharp
public class ReportGenerator
{
    public void GenerateReport(ReportData data, string outputPath)
    {
        using (var document = DocumentModel.Load("Template.docx"))
        {
            // 替換佔位符
            document.Content.Replace("{{Title}}", data.Title);
            document.Content.Replace("{{Date}}", DateTime.Now.ToString("yyyy-MM-dd"));

            // 插入表格
            var table = document.Sections[0].Blocks.OfType<Table>().First();
            PopulateTable(table, data.Rows);

            // 儲存
            document.Save(outputPath);
        }
    }
}
```

---

## 4.6 錯誤處理與驗證

### 匯入驗證

```csharp
public class ImportValidator
{
    public ValidationResult Validate(IEnumerable<CommandBase> commands)
    {
        var errors = new List<ValidationError>();

        foreach (var command in commands)
        {
            // 必填欄位驗證
            ValidateRequiredFields(command, errors);

            // 業務規則驗證
            ValidateBusinessRules(command, errors);

            // 交叉參照驗證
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

### 錯誤結果格式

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

## 4.7 效能考量

### 批次處理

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

        // 處理剩餘項目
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

### 記憶體管理

- 對大型檔案使用串流
- 批次處理以限制記憶體使用量
- 正確釋放資源（Excel 讀取器、DbContext）

---

## 4.8 測試策略

### Parser 測試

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

### 整合測試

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

## 最佳實務

### 應做事項
✓ 使用 ExcelToCommandParserService 進行型別安全解析
✓ 遵循 YAML 規格定義解析器行為
✓ 批次插入前驗證資料
✓ 使用 `findByColumnAttribute: true` 處理多標頭 Excel 格式
✓ 使用 GemBox.Document 產生專業文件
✓ 批次處理大型檔案
✓ 提供包含列/欄資訊的詳細錯誤訊息

### 應避免事項
✗ 使用字串操作手動解析 Excel 資料
✗ 為了效能跳過驗證
✗ 將整個大型檔案載入記憶體
✗ 直接將解析器例外暴露給 UI
✗ 硬編碼欄位對應

---

*最後更新：2026-01-15*
